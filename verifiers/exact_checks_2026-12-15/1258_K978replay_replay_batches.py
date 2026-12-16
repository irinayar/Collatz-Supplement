import sys, runpy, csv, time, io, contextlib, json

REPLAY_DIR = r'./REPLAY_DATA'
sys.path.insert(0, REPLAY_DIR)

def run_row(d, B, n, m, low_only):
    argv = ['predecessor_gate.py', str(d), str(B), str(n), str(m)]
    if low_only:
        argv.append('--low-only')
    sys.argv = argv
    buf = io.StringIO()
    with contextlib.redirect_stdout(buf):
        runpy.run_path(REPLAY_DIR + r'\predecessor_gate.py', run_name='__main__')
    return json.loads(buf.getvalue())

rows = []
with open(REPLAY_DIR + r'\batch_metrics.csv', newline='') as f:
    r = csv.DictReader(f)
    for row in r:
        rows.append(row)

print("total rows:", len(rows))

import random
random.seed(20261215)
# sample a bounded number of rows across the full set, time-boxed
SAMPLE = int(sys.argv[1]) if len(sys.argv) > 1 else 60
idxs = random.sample(range(len(rows)), min(SAMPLE, len(rows)))

t0 = time.time()
mismatches = []
checked = 0
for idx in idxs:
    row = rows[idx]
    d = int(row['d']); B = int(row['B']); n = int(row['n']); m = int(row['m'])
    low_only = row['low_only'] == '1'
    try:
        out = run_row(d, B, n, m, low_only)
    except Exception as e:
        mismatches.append((idx, row, f"ERROR: {e}"))
        continue
    expected = int(row['scaled_capacity'])
    got = out.get('capacity')
    checked += 1
    if got != expected:
        mismatches.append((idx, row, f"got {got} expected {expected}"))
    if time.time() - t0 > 150:
        print("time budget reached, stopping early at", checked, "checked")
        break

print(f"checked {checked} rows in {time.time()-t0:.1f}s, mismatches: {len(mismatches)}")
for m in mismatches[:20]:
    print(m)

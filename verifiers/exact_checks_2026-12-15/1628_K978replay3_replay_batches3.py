import sys, runpy, csv, time, io, contextlib, json, random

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
        if row['source'] != 'trials':
            rows.append(row)

print("non-trials rows:", len(rows))

random.seed(99120515)
SAMPLE = int(sys.argv[1]) if len(sys.argv) > 1 else 80
idxs = random.sample(range(len(rows)), min(SAMPLE, len(rows)))

t0 = time.time()
mismatches = []
checked = 0
by_source = {}
for idx in idxs:
    row = rows[idx]
    d = int(row['d']); B = int(row['B']); n = int(row['n']); m = int(row['m'])
    low_only = row['low_only'] == '1'
    try:
        out = run_row(d, B, n, m, low_only)
    except Exception as e:
        mismatches.append((idx, row['source'], row['n'], row['d'], row['m'], f"ERROR: {e}"))
        continue
    expected = int(row['scaled_capacity'])
    got = out.get('capacity')
    checked += 1
    by_source[row['source']] = by_source.get(row['source'], 0) + 1
    if got != expected:
        mismatches.append((idx, row['source'], row['n'], row['d'], row['m'], f"got {got} expected {expected}"))
    if time.time() - t0 > 100:
        print("time budget reached, stopping early at", checked, "checked")
        break

print(f"checked {checked} rows in {time.time()-t0:.1f}s, mismatches: {len(mismatches)}")
print("by source:", by_source)
for m in mismatches[:20]:
    print(m)

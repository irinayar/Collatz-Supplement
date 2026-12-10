# Checks that each displayed chain of rounded figures really implies the stated bound. Unit: 1e-12, upper bounds rounded up.
$s79 = [decimal]'0.003172205905'      # 242761/76527504, rounded up
$head = [decimal]'0.000438615694'     # exact head with the 42 rows, rounded up
$headC = [decimal]'0.000265504044'
$H = [decimal]'0.000528023285'        # lower value of the combined head
function Say($name, $ok, $v) { "{0}  {1}: {2}" -f $(if ($ok) { 'ok  ' } else { 'FAIL' }), $name, $v }
$v = $s79 + [decimal]'0.00079' + [decimal]'0.000484';  Say 'two-limit as written (0.00079)' ($v -lt [decimal]'0.00444') $v
$v = $s79 + [decimal]'0.000782' + [decimal]'0.000484'; Say 'two-limit repaired (0.000782)' ($v -lt [decimal]'0.00444') $v
$v = $head + [decimal]'0.000044742'; Say 'two-gain as written, d(UuO) < 0.0004833575' ($v -lt [decimal]'0.0004833575') $v
Say 'two-gain repaired, d(UuO) < 0.000483358' ($v -le [decimal]'0.000483358') $v
$g = [decimal]'0.000528023' - [decimal]'0.000483358'; Say 'gain above 1/22500' ($g -gt ([decimal]1 / 22500)) $g
$v = $headC + [decimal]'0.000044742'; Say 'cores-limit d(U) < 0.000311' ($v -lt [decimal]'0.000311') $v
$v = $head + [decimal]'0.000044742'; Say 'cores-limit d(UuO) < 0.000484' ($v -lt [decimal]'0.000484') $v
Say 'H above the figure used' ($H -ge [decimal]'0.000528023') $H

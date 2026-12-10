// PowerShell program (saved as text). Independent inverse check of the layer:
// starts n = 47+64t (+5184h), endpoint y = T^6(n); all inverse words of length 12 with 9 odd letters.
$ErrorActionPreference = 'Stop'
function T([long]$z) { if ($z % 2) { return [long]((3 * $z + 1) / 2) } else { return [long]($z / 2) } }
$script:found = $null
function Walk([long]$z, [int]$len, [int]$odd) {
  if ($len -eq 12) { if ($odd -eq 9) { $script:found.Add($z) }; return }
  if ($odd + (12 - $len) -lt 9) { return }
  Walk (2 * $z) ($len + 1) $odd
  if ($odd -lt 9 -and ($z % 3) -eq 2) { Walk ([long]((2 * $z - 1) / 3)) ($len + 1) ($odd + 1) }
}
$perLift = @()
foreach ($h in 0, 1, 2) {
  $rows = New-Object System.Collections.Generic.List[string]
  for ($t = 0; $t -lt 81; $t++) {
    [long]$n = 47 + 64 * $t + 5184 * $h
    $y = $n; for ($i = 0; $i -lt 6; $i++) { $y = T $y }
    $script:found = New-Object System.Collections.Generic.List[long]
    Walk $y 0 0
    foreach ($m in $script:found) {
      $z = $m; $o = 0; for ($i = 0; $i -lt 12; $i++) { $o += $z % 2; $z = T $z }
      if ($z -ne $y -or $o -ne 9 -or $m -le 0 -or $m -ge $n) { throw "bad witness t=$t m=$m" }
      $off = (64 * $n - 81 * $m)
      $rows.Add("$t $off")
    }
  }
  $perLift += , ($rows -join ';')
  if ($h -eq 0) {
    $byT = $rows | Group-Object { [int]($_.Split(' ')[0]) }
    "incidences $($rows.Count); residues $($byT.Count)"
    "multiplicities: " + (($byT | Group-Object Count | Sort-Object { [int]$_.Name } | ForEach-Object { "$($_.Count) of size $($_.Name)" }) -join ', ')
    $removed = @(0..80 | Where-Object { $n0 = 47 + 64 * $_; ($n0 % 3) -eq 2 -or ($n0 % 9) -eq 4 })
    "removed by C61 or C110(s=0): $($removed.Count); left $(81 - $removed.Count)"
    $left = @($rows | Where-Object { $removed -notcontains [int]($_.Split(' ')[0]) })
    "incidences left: $($left -join ' | ')"
    $c84 = @(0..80 | Where-Object { ((47 + 64 * $_) % 81) -eq 10 }); $c121 = @(0..80 | Where-Object { ((47 + 64 * $_ - 303) % 5184) -eq 0 })
    "C84 residue t=$($c84 -join ','); C121 residue t=$($c121 -join ',')"
    $rest = 81 - @($removed + $c84 + $c121 | Sort-Object -Unique).Count
    "residues after all four: $rest; incidences there: $(@($left | Where-Object { ($c84 + $c121) -notcontains [int]($_.Split(' ')[0]) }).Count)"
  }
}
"offsets and residues identical for lifts h=0,1,2: $(($perLift[0] -eq $perLift[1]) -and ($perLift[1] -eq $perLift[2]))"

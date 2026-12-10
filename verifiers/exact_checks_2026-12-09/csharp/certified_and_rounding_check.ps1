// PowerShell program (saved as text), 2026-11-30: replay of the two rounding families and the unit-target construction.
function T([System.Numerics.BigInteger]$z){ if($z % 2 -eq 1){ return (3*$z+1)/2 } else { return $z/2 } }
function Run($z,$k){ $w=''; for($i=0;$i -lt $k;$i++){ $w+= [string]($z % 2); $z=T $z }; return ,@($w,$z) }
$badC=0;$badD=0
foreach($t in 0,1,2,3,7,100,123456789){ $bt=[System.Numerics.BigInteger]$t
 $a1=Run (2247+2592*$bt) 5; $b1=Run (1775+2048*$bt) 11; if($a1[0] -ne '11101' -or $b1[0] -ne '11110111100' -or $a1[1] -ne $b1[1] -or $a1[1] -ne (5690+6561*$bt)){$badC++}
 $a2=Run (50847+93312*$bt) 7; $b2=Run (35710+65536*$bt) 16; if($a2[0] -ne '1111101' -or $b2[0] -ne '0111111011111100' -or $a2[1] -ne $b2[1] -or $a2[1] -ne (289595+531441*$bt)){$badD++}
 $s7=Run (7431+10368*$bt) 7; if($s7[0] -ne '1110100' -or $s7[1] -ne (4703+6561*$bt)){$badC++} }
"C failures $badC; D failures $badD"
$badB=0; $cases=0
foreach($u in 5,7,11,13){ foreach($word in '1','0','101','0011'){ foreach($Bp in 1,2){ foreach($sres in 0,1,2){
  $vw=$word+'1'; $L=$vw.Length; $a=0; [System.Numerics.BigInteger]$U=0; for($i=0;$i -lt $L;$i++){ if($vw[$i] -eq '1'){ $U=3*$U+[System.Numerics.BigInteger]::Pow(2,$i); $a++ } }
  $mod=[System.Numerics.BigInteger]::Pow(3,$a+$Bp); $rhs=($U+[System.Numerics.BigInteger]::Pow(3,$a)*$sres) % $mod
  $e=$null; for($c=$L;$c -lt $L+2*[int][Math]::Pow(3,$a+$Bp-1)+1;$c++){ if(([System.Numerics.BigInteger]::Pow(2,$c)*$u) % $mod -eq $rhs -and [System.Numerics.BigInteger]::Pow(2,$c)*$u -gt $U){ $e=$c; break } }
  $cases++; if($null -eq $e){ $badB++; continue }
  $n=([System.Numerics.BigInteger]::Pow(2,$e)*$u-$U)/[System.Numerics.BigInteger]::Pow(3,$a)
  $r=Run $n $e; if(-not $r[0].StartsWith($vw) -or $r[1] -ne $u -or ($n % [System.Numerics.BigInteger]::Pow(3,$Bp)) -ne ($sres % [Math]::Pow(3,$Bp))){ $badB++ } }}}}
"B cases $cases failures $badB"

$ErrorActionPreference='Stop'
Add-Type -Path "$PSScriptRoot/../src/Lab.cs"
if ([Lab]::Supported('v22.23.3') -or [Lab]::Supported('v24.8.9') -or ![Lab]::Supported('v24.9.0') -or ![Lab]::Supported('v26.0.0')) {throw 'Node version'}
$root=Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
$dir=[Lab]::NewLab($root)
function Assert-Result($prefix){
 $result=[Lab]::Check($dir)
 if(!$result.StartsWith($prefix)){throw $result}
}
try {
 Assert-Result '找不到'
 $dst=Join-Path $dir '结果.csv'
 $head="组别,有效人数,均分`n"
 foreach($c in @(
 @("A,3,70`nB,2,80",'通过'),
 @("B,2,80.00`nA,3,70",'通过'),
 @("A,3,70`nB,3,53.33",'B 组有效人数'),
 @("A,3,70`nB,2,53.33",'B 组均分'),
 @("A,3,70`nA,3,70",'缺少 B'),
 @("A,3,70",'应有一行')
 )){
  [IO.File]::WriteAllText($dst,$head+$c[0])
  Assert-Result $c[1]
 }
 [IO.File]::AppendAllText((Join-Path $dir '成绩.csv'),'07,B,5')
 Assert-Result '原表'
 if ([Lab]::NewLab($root) -eq $dir){throw 'overwrite'}
 'PASS: Node versions, CSV checks and fresh workspace'
} finally {Remove-Item -LiteralPath $root -Recurse -Force}

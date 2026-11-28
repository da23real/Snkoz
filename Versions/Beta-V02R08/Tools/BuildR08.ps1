param([ValidateSet('Application','Targeted','InternalCapture','Previous','Regression','Caches','Latencies','Inherited','Capture','GM','Final')][string]$Suite='Application')
$ErrorActionPreference='Stop'
$releaseR08=Split-Path -Parent $PSScriptRoot
$filesR08=@(Get-ChildItem -LiteralPath (Join-Path $releaseR08 'Sources\Windows') -Filter '*.cs' | ForEach-Object {$_.FullName})
$mainR08='UrbanKaoz.DisplayRecorder.Program';$nameR08='Snkoz-Beta-V02R08';$kindR08='winexe';$outR08='Windows'
if($Suite -eq 'Targeted'){$mainR08='TestsR08';$nameR08=$mainR08;$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsR08.cs')}
if($Suite -eq 'InternalCapture'){$mainR08='TestsR06';$nameR08=$mainR08;$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsR06.cs')}
if($Suite -eq 'Final'){$mainR08='TestsFinalR06';$nameR08='TestsFinalR08';$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsFinalR06.cs')}
if($Suite -eq 'Previous'){$mainR08='TestsBeta201';$nameR08=$mainR08;$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsBeta201.cs')}
if($Suite -eq 'Regression'){$mainR08='TestsFinal99';$nameR08=$mainR08;$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsFinal99.cs');$filesR08+=(Join-Path $releaseR08 'Tools\TestsFinal99.Focused.cs')}
if($Suite -eq 'Caches'){$mainR08='TestsR02';$nameR08=$mainR08;$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsR02.cs')}
if($Suite -eq 'Latencies'){$mainR08='TestsR03';$nameR08=$mainR08;$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsR03.cs')}
if($Suite -eq 'Inherited'){$mainR08='TestsR05';$nameR08=$mainR08;$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsR05.cs');$filesR08+=(Join-Path $releaseR08 'Tools\TestsR05.Focused.cs')}
if($Suite -eq 'Capture'){$mainR08='TestsCaptureR1';$nameR08=$mainR08;$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsCaptureR1.cs')}
if($Suite -eq 'GM'){$mainR08='TestsGm204';$nameR08=$mainR08;$kindR08='exe';$outR08='Build';$filesR08+=(Join-Path $releaseR08 'Tools\TestsGm204.cs')}
$logR08=Join-Path $releaseR08 "Validation\build-$nameR08.log"
& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe' /nologo "/target:$kindR08" "/main:$mainR08" /unsafe+ /utf8output "/win32icon:$releaseR08\Sources\Windows\Assets\Snkoz.ico" "/out:$releaseR08\$outR08\$nameR08.exe" /reference:Microsoft.CSharp.dll /reference:System.dll /reference:System.Core.dll /reference:System.Security.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll '/reference:C:\Windows\Microsoft.NET\Framework64\v4.0.30319\Microsoft.VisualBasic.dll' $filesR08 *> $logR08
if($LASTEXITCODE -ne 0){Get-Content -LiteralPath $logR08 | Add-Content -LiteralPath (Join-Path $releaseR08 'Validation\errors.log');throw "Compilation $nameR08 échouée"}
Get-Item -LiteralPath (Join-Path $releaseR08 "$outR08\$nameR08.exe") | Select-Object FullName,Length

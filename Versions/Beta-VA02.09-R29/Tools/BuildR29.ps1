param([string]$Main='UrbanKaoz.DisplayRecorder.Program',[string]$TestSource='')
$ErrorActionPreference='Stop'
$release=Split-Path -Parent $PSScriptRoot
$name=if($TestSource){$Main.Split('.')[-1]}else{'Snkoz-Beta-VA02.09-R29'}
$kind=if($TestSource){'exe'}else{'winexe'}
$folder=if($TestSource){'Build'}else{'Windows'}
$argsR25=@('/nologo',"/target:$kind","/main:$Main",'/unsafe+','/utf8output',('/win32icon:"'+$release+'\Sources\Windows\Assets\Snkoz.ico"'),('/out:"'+$release+'\'+$folder+'\'+$name+'.exe"'))
foreach($assembly in @('Microsoft.CSharp','System','System.Core','System.Security','System.Drawing','System.Windows.Forms','System.Web.Extensions')){$argsR25+="/reference:$assembly.dll"}
$argsR25+='/reference:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\Microsoft.VisualBasic.dll"'
$argsR25+=Get-ChildItem -LiteralPath "$release\Sources\Windows" -Filter '*.cs' | Sort-Object Name | ForEach-Object {'"'+$_.FullName+'"'}
if($TestSource){$argsR25+='"'+(Join-Path $release $TestSource)+'"'}
$response=Join-Path $release "Build\compile-$name.rsp"
$argsR25 | Set-Content -LiteralPath $response -Encoding utf8
$log=Join-Path $release "Validation\compile-$name.log"
& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe' "@$response" *> $log
if($LASTEXITCODE -ne 0){Get-Content $log | Add-Content "$release\Validation\errors.log";throw "Compilation échouée : $log"}
Get-Item (Join-Path $release "$folder\$name.exe") | Select-Object FullName,Length




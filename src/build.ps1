param([switch]$Update)
$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try {
$ver=[version](Get-Content version.txt -Raw).Trim()
if($Update){$ver=[version]::new($ver.Major,($ver.Minor+1))}
$name="PicoAI $ver"
@"
using System.Reflection;
[assembly:AssemblyTitle("$name")]
[assembly:AssemblyProduct("$name")]
[assembly:AssemblyVersion("$ver.0.0")]
[assembly:AssemblyFileVersion("$ver.0.0")]
[assembly:AssemblyInformationalVersion("$ver")]
partial class Buddy { const string Product="$name"; }
"@ | Set-Content Version.cs -Encoding UTF8
$f="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
& "$f\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 "/out:..\$name.exe" /win32icon:pet.ico /r:NAudio.dll /resource:eyes.zip /resource:speech.zip /r:System.IO.Compression.dll,System.IO.Compression.FileSystem.dll /resource:NAudio.dll /resource:NAudio-license.txt /r:System.Net.Http.dll,System.Security.dll,System.Web.Extensions.dll,Microsoft.CSharp.dll /r:"$f\WPF\PresentationFramework.dll" /r:"$f\WPF\PresentationCore.dll" /r:"$f\WPF\WindowsBase.dll" /r:System.Xaml.dll *.cs
if($LASTEXITCODE){throw 'Build failed'}
Copy-Item "..\$name.exe" "..\$name-Setup.exe" -Force
if($Update){Set-Content version.txt -Value "$ver" -Encoding ASCII}
Write-Output $name
} finally {Pop-Location}

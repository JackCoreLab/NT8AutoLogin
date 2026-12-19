[CmdletBinding()]
param(
    [string]$OutputDirectory = (Join-Path $PSScriptRoot '发布')
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem

function New-NT8Archive([string]$Archive, [string]$Base, [string]$Prefix, [string[]]$Files) {
    $zip = [IO.Compression.ZipFile]::Open($Archive, [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($file in $Files) {
            $path = Join-Path $Base $file
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
                $zip, $path, "$Prefix/$file", [IO.Compression.CompressionLevel]::Optimal)
        }
    }
    finally { $zip.Dispose() }

    $check = [IO.Compression.ZipFile]::OpenRead($Archive)
    try {
        if ($check.Entries.Count -ne $Files.Count) { throw "压缩包文件数量不符 $Archive" }
        foreach ($file in $Files) {
            $entry = $check.GetEntry("$Prefix/$file")
            if (!$entry -or !$entry.Length -or $entry.Length -ne (Get-Item -LiteralPath (Join-Path $Base $file) -Force).Length) {
                throw "压缩包文件缺失或长度异常 $file"
            }
        }
    }
    finally { $check.Dispose() }
}

$release = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
[void][IO.Directory]::CreateDirectory($release)
if (Get-ChildItem -LiteralPath $release -Force) {
    throw '请用 -OutputDirectory 指定空目录。已保留现有文件。'
}

# 独立构建目录和空的本地包源，使用本机 .NET SDK 和 .NET Framework 4.8 目标包。
$work = Join-Path ([IO.Path]::GetTempPath()) ("NT8-AutoLogin-" + [Guid]::NewGuid().ToString('N'))
$bin = Join-Path $work 'portable'
$offline = Join-Path $work 'offline'
[void][IO.Directory]::CreateDirectory($offline)
$project = Join-Path $PSScriptRoot 'src/NT8 AutoLogin/NT8 AutoLogin.csproj'
dotnet build $project -c Release --nologo --artifacts-path (Join-Path $work 'artifacts') --output $bin `
    "-p:RestoreSources=$offline" -p:NuGetAudit=false -p:AutomaticallyUseReferenceAssemblyPackages=false
if ($LASTEXITCODE -ne 0) { throw 'Release 构建失败。' }

$exe = Join-Path $bin 'NT8 AutoLogin.exe'
if (Get-ChildItem -LiteralPath $bin -Force | Where-Object { $_.FullName -ne $exe }) {
    throw '构建产生了额外文件，请检查程序是否仍可单独运行。'
}
$version = [Reflection.AssemblyName]::GetAssemblyName($exe).Version
$parts = if ($version.Revision) { 4 } elseif ($version.Build) { 3 } else { 2 }
$name = 'NT8 AutoLogin V' + $version.ToString($parts)

$sources = @(
    'NT8 AutoLogin.sln', '.gitignore', 'build-portable.ps1', 'LICENSE',
    'README.md', 'README.zh-CN.md', 'PORTABLE.md'
)
foreach ($folder in 'src', 'tests', 'docs/images') {
    $dir = Join-Path $PSScriptRoot $folder
    if (!(Test-Path -LiteralPath $dir -PathType Container)) { continue }
    foreach ($file in Get-ChildItem -LiteralPath $dir -Recurse -File | Sort-Object FullName) {
        $relative = $file.FullName.Substring($PSScriptRoot.Length + 1).Replace('\', '/')
        if ($relative -match '/(obj|bin|\.git|\.vs|TestResults)/') { continue }
        if ($relative -match '^src/.+\.(cs|csproj|manifest|ico)$' -or
            $relative -match '^tests/.+\.(cs|csproj|ps1)$' -or
            $relative -match '^docs/images/.+\.png$') {
            $sources += $relative
        }
    }
}

# 用户直接运行 EXE，仅压缩源码。
$srcZip = Join-Path $work "$name Source.zip"
New-NT8Archive $srcZip $PSScriptRoot "$name Source" $sources
$appTarget = Join-Path $release "$name.exe"
$srcTarget = Join-Path $release "$name Source.zip"
[IO.File]::Copy($exe, $appTarget, $false)
[IO.File]::Copy($srcZip, $srcTarget, $false)
Write-Output $appTarget, $srcTarget

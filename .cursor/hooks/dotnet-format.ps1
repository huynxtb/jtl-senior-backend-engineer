$ErrorActionPreference = 'Continue'

try {
    $raw = [Console]::In.ReadToEnd()
    if ([string]::IsNullOrWhiteSpace($raw)) {
        $raw = -join @($input)
    }

    if ([string]::IsNullOrWhiteSpace($raw)) {
        exit 0
    }

    $payload = $raw | ConvertFrom-Json
    $file = [string]$payload.file_path

    if ([string]::IsNullOrWhiteSpace($file) -or -not (Test-Path -LiteralPath $file)) {
        exit 0
    }

    $extension = [System.IO.Path]::GetExtension($file).ToLowerInvariant()
    if ($extension -ne '.cs') {
        exit 0
    }

    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        Write-Error 'dotnet is not on PATH; skipped format'
        exit 0
    }

    Write-Host "afterFileEdit: dotnet format --include $file"
    & dotnet format --include $file --verbosity quiet
    exit 0
}
catch {
    Write-Error $_
    exit 0
}

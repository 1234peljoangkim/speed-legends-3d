[CmdletBinding()]
param(
    [string]$ProjectRoot = "C:\Users\user\Projects\SpeedLegends3D",
    [string]$ExecuteMethod = "AndroidBuildConfig.BuildAndroidApkBatch",
    [string]$AndroidPackageName = "",
    [switch]$InstallAndLaunch,
    [switch]$VerifyOnly
)

$ErrorActionPreference = "Stop"

function Resolve-UnityEditorExe {
    $candidates = New-Object System.Collections.Generic.List[string]

    if (-not [string]::IsNullOrWhiteSpace($env:UNITY_EXE)) {
        $candidates.Add($env:UNITY_EXE)
    }

    $userProfileRoot = [Environment]::GetFolderPath("UserProfile")
    $editorSearchRoots = @(
        (Join-Path $userProfileRoot "Unity\Editors"),
        (Join-Path $userProfileRoot "Unity\Hub\Editor"),
        "C:\Program Files\Unity\Hub\Editor",
        "C:\Program Files\Unity\Editor"
    ) | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Select-Object -Unique

    foreach ($root in $editorSearchRoots) {
        if (Test-Path -LiteralPath $root) {
            $matches = Get-ChildItem -LiteralPath $root -Filter "Unity.exe" -Recurse -ErrorAction SilentlyContinue |
                Sort-Object { $_.Directory.Parent.Name } -Descending |
                Select-Object -ExpandProperty FullName
            foreach ($m in $matches) {
                $candidates.Add($m)
            }
        }
    }

    $cmd = Get-Command -Name "Unity.exe" -ErrorAction SilentlyContinue
    if ($cmd -and -not [string]::IsNullOrWhiteSpace($cmd.Source)) {
        $candidates.Add($cmd.Source)
    }

    foreach ($candidate in ($candidates | Select-Object -Unique)) {
        if (-not [string]::IsNullOrWhiteSpace($candidate) -and (Test-Path -LiteralPath $candidate)) {
            return $candidate
        }
    }

    return $null
}

function Resolve-AdbExe {
    param(
        [string]$UnityExePath
    )

    $candidates = New-Object System.Collections.Generic.List[string]

    if (-not [string]::IsNullOrWhiteSpace($env:ADB_EXE)) {
        $candidates.Add($env:ADB_EXE)
    }

    $userProfileRoot = [Environment]::GetFolderPath("UserProfile")
    $sdkRoots = New-Object System.Collections.Generic.List[string]
    foreach ($r in @(
        $env:ANDROID_HOME,
        $env:ANDROID_SDK_ROOT,
        (Join-Path $userProfileRoot "AppData\Local\Android\Sdk"),
        "C:\Android\android-sdk",
        "C:\Program Files\Android\Android Studio\platform-tools"
    )) {
        if (-not [string]::IsNullOrWhiteSpace($r)) {
            $sdkRoots.Add($r)
        }
    }

    if (-not [string]::IsNullOrWhiteSpace($UnityExePath)) {
        $editorDir = Split-Path -Parent $UnityExePath
        $playbackSdk = Join-Path $editorDir "Data\PlaybackEngines\AndroidPlayer\SDK"
        if (Test-Path -LiteralPath $playbackSdk) {
            $sdkRoots.Add($playbackSdk)
        }
    }

    foreach ($sdkRoot in ($sdkRoots | Select-Object -Unique)) {
        $candidates.Add((Join-Path $sdkRoot "platform-tools\adb.exe"))
        $candidates.Add((Join-Path $sdkRoot "adb.exe"))
    }

    $cmd = Get-Command -Name "adb.exe" -ErrorAction SilentlyContinue
    if ($cmd -and -not [string]::IsNullOrWhiteSpace($cmd.Source)) {
        $candidates.Add($cmd.Source)
    }

    foreach ($candidate in ($candidates | Select-Object -Unique)) {
        if (-not [string]::IsNullOrWhiteSpace($candidate) -and (Test-Path -LiteralPath $candidate)) {
            return $candidate
        }
    }

    return $null
}

try {
    if (-not (Test-Path -LiteralPath $ProjectRoot)) {
        throw "Project root does not exist: $ProjectRoot"
    }

    Write-Host "[1/4] Checking Unity Editor and Android SDK platform-tools..." -ForegroundColor Cyan
    $unityExe = Resolve-UnityEditorExe
    if ([string]::IsNullOrWhiteSpace($unityExe)) {
        throw "Unity.exe was not found under %USERPROFILE%\Unity\Editors or standard paths. Install Unity 6 with Android modules in Unity Hub first."
    }

    $adbExe = Resolve-AdbExe -UnityExePath $unityExe

    Write-Host "  Unity.exe : $unityExe"
    if ([string]::IsNullOrWhiteSpace($adbExe)) {
        Write-Warning "adb.exe was not found yet. Verify Android SDK & NDK Tools are installed for your Unity 6 editor."
    } else {
        Write-Host "  adb.exe   : $adbExe"
    }

    $outputDir = Join-Path $ProjectRoot "Builds\Android"
    $apkPath = Join-Path $outputDir "SpeedLegends3D.apk"
    $logPath = Join-Path $outputDir "unity-android-build.log"

    if ($VerifyOnly) {
        Write-Host "[VerifyOnly] Tool check complete." -ForegroundColor Green
        exit 0
    }

    if (-not (Test-Path -LiteralPath $outputDir)) {
        New-Item -ItemType Directory -Path $outputDir -Force | Out-Null
    }
    if (Test-Path -LiteralPath $logPath) {
        Remove-Item -LiteralPath $logPath -Force
    }

    Write-Host "[2/4] Running batch-mode Android APK build ($ExecuteMethod)..." -ForegroundColor Cyan
    $unityArgs = @(
        "-batchmode",
        "-nographics",
        "-quit",
        "-projectPath", $ProjectRoot,
        "-buildTarget", "Android",
        "-executeMethod", $ExecuteMethod,
        "-logFile", $logPath
    )

    & $unityExe @unityArgs
    $unityExit = $LASTEXITCODE

    Write-Host "[3/4] Scanning Unity build log and verifying APK..." -ForegroundColor Cyan
    if (-not (Test-Path -LiteralPath $logPath)) {
        throw "Unity build log missing at: $logPath"
    }

    $buildErrors = Select-String -Path $logPath -Pattern "(^error\b|:\s*error\s+CS\d+|BuildFailedException|CommandInvokationFailure|Gradle build failed)" -CaseSensitive:$false
    if ($buildErrors) {
        Write-Host "Errors detected in $logPath" -ForegroundColor Red
        $buildErrors | Select-Object -First 30 | ForEach-Object { Write-Host "  $($_.Line)" -ForegroundColor Red }
        throw "Aborting before install/launch due to build errors in $logPath"
    }

    if ($unityExit -ne 0) {
        throw "Unity exited with code $unityExit. Check $logPath"
    }

    if (-not (Test-Path -LiteralPath $apkPath)) {
        throw "APK not found at $apkPath after build."
    }

    $apkFile = Get-Item -LiteralPath $apkPath
    if ($apkFile.Length -le 0) {
        throw "APK exists at $apkPath but is 0 bytes."
    }

    Write-Host "  APK ready : $($apkFile.FullName) ($($apkFile.Length) bytes)" -ForegroundColor Green

    if ($InstallAndLaunch) {
        Write-Host "[4/4] Installing and launching APK via adb..." -ForegroundColor Cyan
        if ([string]::IsNullOrWhiteSpace($adbExe)) {
            throw "Cannot install or launch: adb.exe was not found."
        }

        $adbOut = & $adbExe devices
        if ($LASTEXITCODE -ne 0) {
            throw "adb devices failed with exit code $LASTEXITCODE."
        }

        $readyDevices = @(
            $adbOut |
                Select-Object -Skip 1 |
                ForEach-Object { $_.Trim() } |
                Where-Object { $_ -and ($_ -match "\bdevice$") -and ($_ -notmatch "\boffline$") -and ($_ -notmatch "\bunauthorized$") }
        )

        if ($readyDevices.Count -eq 0) {
            throw "No connected Android device in 'device' state. Enable USB Debugging, accept the RSA prompt on the phone, and verify 'adb devices'."
        }

        & $adbExe install -r $apkPath
        if ($LASTEXITCODE -ne 0) {
            throw "adb install failed with exit code $LASTEXITCODE."
        }

        if (-not [string]::IsNullOrWhiteSpace($AndroidPackageName)) {
            & $adbExe shell monkey -p $AndroidPackageName -c android.intent.category.LAUNCHER 1
            if ($LASTEXITCODE -ne 0) {
                throw "Failed to launch package '$AndroidPackageName'."
            }
            Write-Host "  Launched  : $AndroidPackageName" -ForegroundColor Green
        } else {
            Write-Warning "APK installed. Supply -AndroidPackageName '<com.example.pkg>' to launch automatically."
        }
    } else {
        Write-Host "[4/4] Skipping install/launch (pass -InstallAndLaunch to deploy)." -ForegroundColor Yellow
    }

    exit 0
}
catch {
    Write-Error "Build/deploy error: $($_.Exception.Message)"
    exit 1
}

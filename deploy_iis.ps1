# Script triển khai Website BOTANICA lên IIS (chạy với quyền Administrator)
$ErrorActionPreference = "Stop"

# Tự động yêu cầu quyền Administrator nếu chưa có
$isAdmin = ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Start-Process powershell.exe -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`"" -Verb RunAs -Wait
    exit
}

$sourceDir = Join-Path $PSScriptRoot "Publish_WebBOTANICA"
$targetDir = "C:\inetpub\wwwroot\WebBOTANICA"
$siteName  = "WebBOTANICA"
$poolName  = "WebBOTANICA"
$port      = 8088
$appcmd    = "$env:windir\System32\inetsrv\appcmd.exe"

Write-Host "1. Sao chép mã nguồn đã đóng gói sang $targetDir..." -ForegroundColor Cyan
if (Test-Path $targetDir) {
    Remove-Item "$targetDir\*" -Recurse -Force
} else {
    New-Item -ItemType Directory -Path $targetDir -Force | Out-Null
}
Copy-Item "$sourceDir\*" $targetDir -Recurse -Force

Write-Host "2. Cấu hình Application Pool '$poolName' (.NET v4.0, LocalSystem)..." -ForegroundColor Cyan
& $appcmd list apppool "$poolName" | Out-Null
if ($LASTEXITCODE -ne 0) {
    & $appcmd add apppool /name:"$poolName" /managedRuntimeVersion:"v4.0" /managedPipelineMode:"Integrated"
} else {
    & $appcmd set apppool /apppool.name:"$poolName" /managedRuntimeVersion:"v4.0" /managedPipelineMode:"Integrated"
}
& $appcmd set config -section:system.applicationHost/applicationPools "/[name='$poolName'].processModel.identityType:LocalSystem" /commit:apphost

Write-Host "3. Cấu hình Website '$siteName' trên cổng $port..." -ForegroundColor Cyan
& $appcmd list site "$siteName" | Out-Null
if ($LASTEXITCODE -eq 0) {
    & $appcmd delete site "$siteName"
}
& $appcmd add site /name:"$siteName" /bindings:"http/*:${port}:" /physicalPath:"$targetDir"
& $appcmd set app "$siteName/" /applicationPool:"$poolName"

Write-Host "4. Khởi động Application Pool và Website..." -ForegroundColor Cyan
& $appcmd start apppool /apppool.name:"$poolName" 2>$null
& $appcmd start site /site.name:"$siteName"

Write-Host "5. Cấp quyền SQL Server cho NT AUTHORITY\SYSTEM (nếu chưa có)..." -ForegroundColor Cyan
sqlcmd -S .\SQLEXPRESS -E -Q "IF IS_SRVROLEMEMBER('sysadmin', 'NT AUTHORITY\SYSTEM') = 0 ALTER SERVER ROLE sysadmin ADD MEMBER [NT AUTHORITY\SYSTEM];"

Write-Host "`nHOÀN TẤT! Truy cập: http://localhost:$port/" -ForegroundColor Green

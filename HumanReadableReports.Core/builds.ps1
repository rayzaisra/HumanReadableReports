# Build and Package Script for HumanReadableReports

Write-Host "🔧 Restoring NuGet packages..." -ForegroundColor Yellow
nuget restore HumanReadableReports.sln

Write-Host "🔨 Building in Release mode..." -ForegroundColor Yellow
msbuild HumanReadableReports.csproj /p:Configuration=Release /t:Rebuild /v:minimal

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Build successful!" -ForegroundColor Green
    
    Write-Host "📦 Creating NuGet package..." -ForegroundColor Yellow
    nuget pack HumanReadableReports.nuspec -Properties Configuration=Release
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Package created successfully!" -ForegroundColor Green
        Write-Host "📦 Package: HumanReadableReports.1.0.0.nupkg" -ForegroundColor Cyan
    } else {
        Write-Host "❌ Package creation failed!" -ForegroundColor Red
    }
} else {
    Write-Host "❌ Build failed!" -ForegroundColor Red
}
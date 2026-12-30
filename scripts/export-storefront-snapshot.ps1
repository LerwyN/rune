$ErrorActionPreference = 'Stop'

$projectRoot = Split-Path -Parent $PSScriptRoot
$snapshotPath = Join-Path $projectRoot 'Database/SeedData/development-storefront.json'
$previousAspNetEnvironment = $env:ASPNETCORE_ENVIRONMENT
$previousDotnetEnvironment = $env:DOTNET_ENVIRONMENT

try {
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:DOTNET_ENVIRONMENT = 'Development'
    & dotnet run --project (Join-Path $projectRoot 'RUNE.csproj') --no-launch-profile -- --export-storefront-snapshot
    if ($LASTEXITCODE -ne 0) {
        throw 'Mağaza anlık görüntüsü .NET uygulaması tarafından oluşturulamadı.'
    }
}
finally {
    $env:ASPNETCORE_ENVIRONMENT = $previousAspNetEnvironment
    $env:DOTNET_ENVIRONMENT = $previousDotnetEnvironment
}

if (-not (Test-Path -LiteralPath $snapshotPath)) {
    throw "Mağaza anlık görüntüsü bulunamadı: $snapshotPath"
}

$snapshot = Get-Content -LiteralPath $snapshotPath -Raw | ConvertFrom-Json
$assetPaths = [System.Collections.Generic.List[string]]::new()
foreach ($game in $snapshot.Games) {
    foreach ($path in @($game.CoverImagePath, $game.BannerImagePath, $game.FreeGameImagePath)) {
        if ($path) { $assetPaths.Add($path) }
    }
    foreach ($image in $game.Images) { if ($image.ImageUrl) { $assetPaths.Add($image.ImageUrl) } }
    foreach ($video in $game.Videos) { if ($video.VideoUrl) { $assetPaths.Add($video.VideoUrl) } }
}
foreach ($slide in $snapshot.BannerSlides) {
    foreach ($path in @($slide.ImagePath, $slide.CoverImagePath)) {
        if ($path) { $assetPaths.Add($path) }
    }
}
foreach ($offer in $snapshot.FreeGameOffers) { if ($offer.ImagePath) { $assetPaths.Add($offer.ImagePath) } }

$repositoryAssets = [System.Collections.Generic.List[string]]::new()
foreach ($asset in ($assetPaths | Sort-Object -Unique)) {
    if ($asset -notmatch '^/(uploads|videos)/') { continue }
    $repositoryPath = 'wwwroot/' + $asset.TrimStart('/')
    if (-not (Test-Path -LiteralPath (Join-Path $projectRoot $repositoryPath))) {
        throw "Anlık görüntüde dosyası bulunmayan medya var: $repositoryPath"
    }
    $repositoryAssets.Add($repositoryPath)
}

$pathsToStage = @('Database/SeedData/development-storefront.json') + $repositoryAssets.ToArray()
& git -C $projectRoot add -- $pathsToStage
if ($LASTEXITCODE -ne 0) {
    throw 'Mağaza anlık görüntüsü veya bağlı medya Git indexine eklenemedi.'
}

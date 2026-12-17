$ErrorActionPreference = 'Stop'

$projectRoot = Split-Path -Parent $PSScriptRoot
$databasePath = Join-Path $projectRoot 'App_Data/rune-dev.db'
$sqliteAssemblyPath = Join-Path $projectRoot 'bin/Debug/net10.0/Microsoft.Data.Sqlite.dll'
$sqliteNativePath = Join-Path $projectRoot 'bin/Debug/net10.0/runtimes/win-x64/native'
$snapshotPath = Join-Path $projectRoot 'Database/SeedData/development-storefront.json'

if (-not (Test-Path -LiteralPath $databasePath)) {
    throw "Geliştirme veritabanı bulunamadı: $databasePath"
}
if (-not (Test-Path -LiteralPath $sqliteAssemblyPath)) {
    throw 'SQLite kitaplığı bulunamadı. Önce projeyi bir kez derleyin.'
}

[Environment]::SetEnvironmentVariable(
    'PATH',
    $sqliteNativePath + ';' + [Environment]::GetEnvironmentVariable('PATH', 'Process'),
    'Process')
$null = Add-Type -Path $sqliteAssemblyPath

$builder = [Microsoft.Data.Sqlite.SqliteConnectionStringBuilder]::new()
$builder.DataSource = $databasePath
$builder.Mode = [Microsoft.Data.Sqlite.SqliteOpenMode]::ReadOnly
$connection = [Microsoft.Data.Sqlite.SqliteConnection]::new($builder.ToString())
$connection.Open()

function Read-Rows([string]$Sql) {
    $command = $connection.CreateCommand()
    $command.CommandText = $Sql
    $reader = $command.ExecuteReader()
    $rows = [System.Collections.Generic.List[object]]::new()
    $booleanColumns = @(
        'IsPublished', 'IsBestSeller', 'IsFreeGame', 'ShowInPopular', 'ShowInFeatured',
        'ShowInUpcoming', 'ShowInDeals', 'ShowInFreeToPlay', 'ShowInNewReleases',
        'IsEnabled', 'IsActive')

    while ($reader.Read()) {
        $row = [ordered]@{}
        for ($index = 0; $index -lt $reader.FieldCount; $index++) {
            $name = $reader.GetName($index)
            $value = if ($reader.IsDBNull($index)) { $null } else { $reader.GetValue($index) }
            if ($name -in $booleanColumns -and $null -ne $value) {
                $value = [bool]([int]$value)
            }
            $row[$name] = $value
        }
        $rows.Add([pscustomobject]$row)
    }

    $reader.Close()
    return ,$rows.ToArray()
}

try {
    $games = Read-Rows 'SELECT Id,Title,Description,Price,Slug,Developer,Publisher,ReleaseDate,CoverImagePath,BannerImagePath,IsPublished,IsBestSeller,IsFreeGame,OriginalPrice,FreeGameImagePath,FreeUntilUtc,ShowInPopular,ShowInFeatured,ShowInUpcoming,ShowInDeals,ShowInFreeToPlay,ShowInNewReleases,DisplayOrder FROM Games ORDER BY DisplayOrder,Id'
    $genreLinks = Read-Rows 'SELECT gg.GamesId AS GameId,g.Name FROM GameGenre gg JOIN Genres g ON g.Id=gg.GenreId'
    $tagLinks = Read-Rows 'SELECT gt.GamesId AS GameId,t.Name FROM GameTag gt JOIN Tags t ON t.Id=gt.TagId'
    $images = Read-Rows 'SELECT GameId,DisplayOrder,ImageType,ImageUrl,MediaSource FROM GameImages ORDER BY GameId,DisplayOrder'
    $videos = Read-Rows 'SELECT GameId,DisplayOrder,VideoType,VideoUrl,Title,MediaSource FROM GameVideos ORDER BY GameId,DisplayOrder'
    $options = Read-Rows 'SELECT GameId,Name,Description,Price,DisplayOrder,IsEnabled FROM GamePurchaseOptions ORDER BY GameId,DisplayOrder'
    $requirements = Read-Rows 'SELECT GameId,MinimumOS,MinimumProcessor,MinimumMemory,MinimumGraphics,MinimumStorage,RecommendedOS,RecommendedProcessor,RecommendedMemory,RecommendedGraphics,RecommendedStorage FROM GameSystemRequirements'
    $banners = Read-Rows 'SELECT Position,GameId,Title,Description,ButtonText,TargetUrl,ImagePath,CoverImagePath,IsActive FROM StoreBannerSlides ORDER BY Position'
    $offers = Read-Rows 'SELECT Position,GameId,Title,Description,ImagePath,ButtonText,TargetUrl,FreeUntilUtc,IsActive FROM FreeGameOffers ORDER BY Position'

    $idToTitle = @{}
    foreach ($game in $games) { $idToTitle[[int]$game.Id] = $game.Title }
    $snapshotGames = foreach ($game in $games) {
        $gameId = [int]$game.Id
        [ordered]@{
            Title = $game.Title
            Description = $game.Description
            Price = $game.Price
            Slug = $game.Slug
            Developer = $game.Developer
            Publisher = $game.Publisher
            ReleaseDate = $game.ReleaseDate
            CoverImagePath = $game.CoverImagePath
            BannerImagePath = $game.BannerImagePath
            IsPublished = $game.IsPublished
            IsBestSeller = $game.IsBestSeller
            IsFreeGame = $game.IsFreeGame
            OriginalPrice = $game.OriginalPrice
            FreeGameImagePath = $game.FreeGameImagePath
            FreeUntilUtc = $game.FreeUntilUtc
            ShowInPopular = $game.ShowInPopular
            ShowInFeatured = $game.ShowInFeatured
            ShowInUpcoming = $game.ShowInUpcoming
            ShowInDeals = $game.ShowInDeals
            ShowInFreeToPlay = $game.ShowInFreeToPlay
            ShowInNewReleases = $game.ShowInNewReleases
            DisplayOrder = $game.DisplayOrder
            Genres = @($genreLinks | Where-Object GameId -eq $gameId | ForEach-Object Name)
            Tags = @($tagLinks | Where-Object GameId -eq $gameId | ForEach-Object Name)
            Images = @($images | Where-Object GameId -eq $gameId | ForEach-Object {
                [ordered]@{ DisplayOrder = $_.DisplayOrder; ImageType = $_.ImageType; ImageUrl = $_.ImageUrl; MediaSource = $_.MediaSource }
            })
            Videos = @($videos | Where-Object GameId -eq $gameId | ForEach-Object {
                [ordered]@{ DisplayOrder = $_.DisplayOrder; VideoType = $_.VideoType; VideoUrl = $_.VideoUrl; Title = $_.Title; MediaSource = $_.MediaSource }
            })
            PurchaseOptions = @($options | Where-Object GameId -eq $gameId | ForEach-Object {
                [ordered]@{ Name = $_.Name; Description = $_.Description; Price = $_.Price; DisplayOrder = $_.DisplayOrder; IsEnabled = $_.IsEnabled }
            })
            SystemRequirements = ($requirements | Where-Object GameId -eq $gameId | Select-Object -First 1 | ForEach-Object {
                [ordered]@{
                    MinimumOS = $_.MinimumOS; MinimumProcessor = $_.MinimumProcessor; MinimumMemory = $_.MinimumMemory
                    MinimumGraphics = $_.MinimumGraphics; MinimumStorage = $_.MinimumStorage
                    RecommendedOS = $_.RecommendedOS; RecommendedProcessor = $_.RecommendedProcessor; RecommendedMemory = $_.RecommendedMemory
                    RecommendedGraphics = $_.RecommendedGraphics; RecommendedStorage = $_.RecommendedStorage
                }
            })
        }
    }

    $snapshotBanners = foreach ($banner in $banners) {
        [ordered]@{
            Position = $banner.Position
            GameTitle = if ($null -ne $banner.GameId) { $idToTitle[[int]$banner.GameId] } else { $null }
            Title = $banner.Title
            Description = $banner.Description
            ButtonText = $banner.ButtonText
            TargetUrl = $banner.TargetUrl
            ImagePath = $banner.ImagePath
             CoverImagePath = $banner.CoverImagePath
            IsActive = $banner.IsActive
        }
    }
    $snapshotOffers = foreach ($offer in $offers) {
        [ordered]@{
            Position = $offer.Position
            GameTitle = if ($null -ne $offer.GameId) { $idToTitle[[int]$offer.GameId] } else { $null }
            Title = $offer.Title
            Description = $offer.Description
            ImagePath = $offer.ImagePath
            ButtonText = $offer.ButtonText
            TargetUrl = $offer.TargetUrl
            FreeUntilUtc = $offer.FreeUntilUtc
            IsActive = $offer.IsActive
        }
    }

    $snapshot = [ordered]@{ Version = 1; Games = @($snapshotGames); BannerSlides = @($snapshotBanners); FreeGameOffers = @($snapshotOffers) }

    $assetPaths = [System.Collections.Generic.List[string]]::new()
    foreach ($game in $snapshot.Games) {
        foreach ($path in @($game.CoverImagePath, $game.BannerImagePath, $game.FreeGameImagePath)) {
            if ($path) { $assetPaths.Add($path) }
        }
        foreach ($image in $game.Images) { if ($image.ImageUrl) { $assetPaths.Add($image.ImageUrl) } }
        foreach ($video in $game.Videos) { if ($video.VideoUrl) { $assetPaths.Add($video.VideoUrl) } }
    }
    foreach ($slide in $snapshot.BannerSlides) { foreach ($path in @($slide.ImagePath, $slide.CoverImagePath)) { if ($path) { $assetPaths.Add($path) } } }
    foreach ($offer in $snapshot.FreeGameOffers) { if ($offer.ImagePath) { $assetPaths.Add($offer.ImagePath) } }

    foreach ($asset in ($assetPaths | Sort-Object -Unique)) {
        if ($asset -notmatch '^/(uploads|videos)/') { continue }
        $repositoryPath = 'wwwroot/' + $asset.TrimStart('/').Replace('/', [IO.Path]::DirectorySeparatorChar)
        if (-not (Test-Path -LiteralPath (Join-Path $projectRoot $repositoryPath))) {
            throw "Anlık görüntüde dosyası bulunmayan medya var: $repositoryPath"
        }
        $null = & git -C $projectRoot ls-files --error-unmatch -- $repositoryPath 2>$null
        if ($LASTEXITCODE -ne 0) {
            Write-Warning "Bu medya henüz Git tarafından takip edilmiyor; push için ayrıca ekle: $repositoryPath"
        }
    }

    $json = ConvertTo-Json -InputObject $snapshot -Depth 30
    [IO.File]::WriteAllText($snapshotPath, $json, [Text.UTF8Encoding]::new($false))
    Write-Output "Anlık görüntü güncellendi: $($games.Count) oyun, $($banners.Count) banner, $($offers.Count) ücretsiz oyun kaydı."
}
finally {
    $connection.Dispose()
}

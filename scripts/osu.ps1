<#
  osu.ps1 - outils du skill osu-mapping (Windows PowerShell 5.1, aucune installation requise)

  find      -Query "texte"                 cherche un son dans Songs et liste ses difficultes (avec etoiles osu!)
  list      -Path  "dossier du son"        liste les difficultes d'un dossier
  inspect   -Path  "map.osu" [-Divisor 4]  timing, kiai, pauses + grille rythmique mesure par mesure
  analyze   -Path  "map.osu"               resume des patterns + etoiles estimees
  stars     -Path  "map.osu"               etoiles estimees (et reelles si la map est dans osu!.db)
  profile   -Path  "map.osu|dossier|.osz" [-Name nom]   style d'une map envoyee -> profil JSON pour "style"
  mapper    -Name  "Sotarks" [-MinStars 0 -MaxStars 99]  style d'un mappeur (toutes ses diffs de la bibliotheque)
  mappers   [-Limit 40]                    classement des mappeurs presents dans la bibliotheque
  generate  -Path  "plan.json"             genere le .osu (et le .osz si "osz": true) puis affiche le controle
  spread    -Path  "spread.json"           genere plusieurs diffs visant des etoiles (ex. 2 a 10) dans un seul .osz
  remap     -Path  "remap.json"            MODIFIE des diffs existantes (placement du mappeur garde, sauts agrandis/reduits,
            miroirs aux bords, CS/AR/OD) pour viser des etoiles -> un .osz ; a preferer quand la map existe deja
  jumpstyle -Path  "map.osu"              GRAMMAIRE DES SAUTS d'une map envoyee (1/4 compris) : formes, paires, echelles, ecran, NC
            + consignes a recopier dans le brief ; obligatoire avant de s'inspirer d'une map
  joueur    [-Limit 1500] [-Name pseudo]   PROFIL DU JOUEUR : analyse toute la bibliotheque, les maps jouees, les notes, les collections
            et ses propres maps -> osu-mapping-workspace\profil-joueur.md (+ .json) ; a lire avant de mapper pour lui
  preview   -Path  "map.osu" -From ms [-To ms] [-Measures 1] [-Out x.png]   dessine les patterns
  library   [-Limit N]                     re-analyse toute la bibliotheque (statistiques par tier d'AR)
  calibrate [-Limit N]                     recalibre le calcul d'etoiles sur osu!.db

  --- son absent du dossier Songs ---
  online    -Query "artiste titre" [-Limit 15]   cherche des maps du son sur internet (API de recherche catboy.best, lecture seule)
  fetch     -Id <beatmap id> [-Name dossier]      telecharge le .osu d'une diff (https://osu.ppy.sh/osu/<id>) dans osu-mapping-workspace\online\<dossier>
  audio     -Path "son.mp3" [-MinBpm 120 -MaxBpm 220]   BPM, offset et structure par mesure detectes dans l'audio
  align     -Path "son.mp3" -Ref "map.osu" [-Name dossier] [-Window 1500]   cale une map trouvee en ligne sur CE fichier audio ;
            ecrit une copie decalee + l'audio dans osu-mapping-workspace\online\<dossier> -> utilisable comme "reference"
            -Ref "a.osu;b.osu" = diffs du MEME set calees ensemble ; -Shift ms impose le decalage
  bg        -Query "mots" [-Limit 8]     cherche des fonds d'ecran (wallhaven.cc, tout public, 16:9, >= 1920x1080) ; lecture seule
  bg        -Id <id wallhaven> [-Name dossier]   telecharge l'image, la redimensionne aux normes osu! (<= 1920x1080, < 2.5 Mo)
            -> osu-mapping-workspace\backgrounds\<dossier>\bg.jpg, a mettre dans "background" du plan / spread
  libindex  [-Limit 8000]                 indexe toutes les mesures de la bibliotheque (rythme exact + placement du mappeur)
            -> osu-mapping-workspace\library-mesures.tsv, utilise par "patterning": "library"
  densify   -Path "ref.osu" -Ranges "16-31,36-51"   grilles densifiees (sliders -> cercles tous les 1/2, buzz -> triples)
            pour depasser un plafond d'etoiles en gardant le rythme de la reference
#>
param(
    [Parameter(Position = 0, Mandatory = $true)][ValidateSet('review', 'find', 'list', 'inspect', 'analyze', 'stars', 'profile', 'mapper', 'mappers', 'generate', 'spread', 'preview', 'library', 'calibrate', 'online', 'fetch', 'audio', 'align', 'densify', 'patterns', 'bg', 'libindex', 'bursts', 'remap', 'jumpstyle', 'joueur')][string]$Command,
    [string]$Id,
    [string]$Ref,
    [double]$MinBpm = 120,
    [double]$MaxBpm = 220,
    [double]$Window = 1500,
    [double]$Shift,
    [string]$Ranges,
    [string]$Path,
    [string]$Query,
    [string]$Name,
    [int]$Divisor = 4,
    [int]$Limit = 0,
    [double]$MinStars = 0,
    [double]$MaxStars = 99,
    [string]$Songs = "$env:LOCALAPPDATA\osu!\Songs",
    [string]$OsuDb = "$env:LOCALAPPDATA\osu!\osu!.db",
    [string]$OutDir,
    [double]$From = 0,
    [double]$To = 0,
    [double]$Measures = 2,
    [string]$Out
)
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.Encoding]::UTF8
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
# Dossier de travail : $env:OSU_MAPPING_HOME s'il est defini, sinon Documents\osu-mapping.
# Les maps vont dans <dossier>\osu-maps-generees, les plans et analyses dans <dossier>\osu-mapping-workspace.
$projectRoot = if ($env:OSU_MAPPING_HOME) { $env:OSU_MAPPING_HOME } else { Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'osu-mapping' }
foreach ($sub in 'osu-maps-generees', 'osu-mapping-workspace') { $d = Join-Path $projectRoot $sub; if (-not (Test-Path $d)) { New-Item -ItemType Directory -Force -Path $d | Out-Null } }
if (-not $OutDir) { $OutDir = Join-Path $projectRoot 'osu-mapping-workspace' }

if (-not ('OsuMapping.Spread' -as [type])) {
    Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem, System.Web.Extensions, System.Drawing
    $src = 'OsuReview', 'OsuCore', 'OsuAnalyzer', 'OsuInspect', 'OsuGenerator', 'OsuPreview', 'OsuDb', 'OsuStars', 'OsuProfile', 'OsuSpread', 'OsuAudio', 'OsuPatterns', 'OsuLibrary', 'OsuRemap', 'OsuJumpStyle', 'OsuCompose', 'OsuPlayer' | ForEach-Object { Join-Path $here "$_.cs" }
    Add-Type -Path $src -ReferencedAssemblies System.Web.Extensions, System.IO.Compression, System.IO.Compression.FileSystem, System.Core, System.Drawing -IgnoreWarnings
}
[OsuMapping.StarCalc]::LoadCalibration($here)
[OsuMapping.Library]::DefaultPath = Join-Path $OutDir 'library-mesures.tsv'

function Get-DbIndex {
    if (-not (Test-Path -LiteralPath $OsuDb)) { return @{} }
    $h = @{}
    foreach ($e in [OsuMapping.OsuDb]::Read($OsuDb)) { $h[$e.Key] = $e }
    return $h
}

switch ($Command) {
    'find' {
        if (-not $Query) { throw "-Query requis" }
        $words = $Query.ToLower().Split(' ', [StringSplitOptions]::RemoveEmptyEntries)
        $dirs = Get-ChildItem -LiteralPath $Songs -Directory | Where-Object { $n = $_.Name.ToLower(); -not ($words | Where-Object { -not $n.Contains($_) }) }
        if (-not $dirs) { "Aucun dossier ne contient : $Query"; break }
        $idx = Get-DbIndex
        "{0} dossier(s) trouve(s)" -f @($dirs).Count
        foreach ($d in ($dirs | Select-Object -First 8)) {
            ""; "== " + $d.FullName
            foreach ($line in ([OsuMapping.Inspector]::ListFolder($d.FullName) -split "`r?`n")) {
                if (-not $line) { continue }
                $file = ($line -split ' \| ')[-1]
                $e = $idx[($d.Name + '\' + $file).ToLower()]
                if ($e -and -not [double]::IsNaN($e.Stars)) { "{0:0.00}* (osu!) {1}" -f $e.Stars, $line } else { $line }
            }
        }
    }
    'list' { [OsuMapping.Inspector]::ListFolder($Path) }
    'inspect' { [OsuMapping.Inspector]::Inspect($Path, $Divisor) }
    'analyze' { [OsuMapping.Report]::Summary([OsuMapping.OsuParser]::Parse($Path)) }
    'stars' {
        $bm = [OsuMapping.OsuParser]::Parse($Path); $r = [OsuMapping.StarCalc]::Compute($bm)
        "estime : {0:0.00}* (aim {1:0.00}, vitesse {2:0.00})" -f $r.Stars, $r.Aim, $r.Speed
        $key = ((Split-Path -Leaf (Split-Path -Parent $Path)) + '\' + (Split-Path -Leaf $Path)).ToLower()
        $e = (Get-DbIndex)[$key]; if ($e) { "osu! : {0:0.00}*" -f $e.Stars }
    }
    'profile' {
        $files = @()
        if ($Path.ToLower().EndsWith('.osz')) {
            $dest = Join-Path $OutDir ('imports\' + [IO.Path]::GetFileNameWithoutExtension($Path))
            if (Test-Path -LiteralPath $dest) { Remove-Item -LiteralPath $dest -Recurse -Force -Confirm:$false }
            [IO.Compression.ZipFile]::ExtractToDirectory($Path, $dest)
            $files = (Get-ChildItem -LiteralPath $dest -Filter *.osu -Recurse).FullName
            "osz extrait dans $dest"
        } elseif (Test-Path -LiteralPath $Path -PathType Container) { $files = (Get-ChildItem -LiteralPath $Path -Filter *.osu).FullName }
        else { $files = @($Path) }
        if (-not $Name) { $Name = [IO.Path]::GetFileNameWithoutExtension($Path) }
        $safe = ($Name -replace '[\\/:*?"<>|\[\]]', '_')
        [OsuMapping.Profiler]::Build([string[]]$files, $Name, (Join-Path $OutDir "profils\$safe.json"), $null)
    }
    'mapper' {
        if (-not $Name) { throw "-Name requis" }
        $files = New-Object System.Collections.Generic.List[string]
        foreach ($e in [OsuMapping.OsuDb]::Read($OsuDb)) {
            if ($e.Mode -ne 0) { continue }
            if ([OsuMapping.Profiler]::MapperOf($e.Creator, $e.Version) -ne $Name) { continue }
            if (-not [double]::IsNaN($e.Stars) -and ($e.Stars -lt $MinStars -or $e.Stars -gt $MaxStars)) { continue }
            $f = Join-Path $Songs (Join-Path $e.Folder $e.OsuFile)
            if (Test-Path -LiteralPath $f) { $files.Add($f) }
        }
        if ($files.Count -eq 0) { "Aucune diff de '$Name' trouvee (le nom doit correspondre exactement, majuscules comprises ; voir la commande mappers)"; break }
        $label = if ($MinStars -gt 0 -or $MaxStars -lt 99) { "$Name ($MinStars-$MaxStars*)" } else { $Name }
        $safe = ($label -replace '[\\/:*?"<>|\[\]]', '_')
        [OsuMapping.Profiler]::Build($files.ToArray(), $label, (Join-Path $OutDir "profils\$safe.json"), $null)
    }
    'mappers' {
        $n = if ($Limit -gt 0) { $Limit } else { 40 }
        [OsuMapping.OsuDb]::Read($OsuDb) | Where-Object { $_.Mode -eq 0 } | Group-Object { [OsuMapping.Profiler]::MapperOf($_.Creator, $_.Version) } |
            Sort-Object Count -Descending | Select-Object -First $n |
            ForEach-Object { $s = $_.Group | Where-Object { -not [double]::IsNaN($_.Stars) } | ForEach-Object Stars | Sort-Object; "{0,-22} {1,4} diffs  {2:0.0}-{3:0.0}*" -f $_.Name, $_.Count, $s[0], $s[-1] }
    }
    'review' { [OsuMapping.Review]::FileReport((Resolve-Path -LiteralPath $Path).Path) }
    'generate' {
        $g = New-Object OsuMapping.Generator
        $g.Generate([IO.File]::ReadAllText($Path), $OutDir)
    }
    'joueur' {
        # profil du joueur : toute la bibliotheque + parties jouees, notes, collections, ses propres maps (lecture seule)
        $osuDir = Split-Path -Parent $OsuDb
        $pname = $Name
        if (-not $pname) { $cfg = Get-ChildItem -LiteralPath $osuDir -Filter 'osu!.*.cfg' -ErrorAction SilentlyContinue | Select-Object -First 1; if ($cfg) { $pname = $cfg.Name -replace '^osu!\.(.+)\.cfg$', '$1' } }
        $n = if ($Limit -gt 0) { $Limit } else { 1500 }
        [OsuMapping.Player]::Run($Songs, $OsuDb, (Join-Path $osuDir 'collection.db'), $OutDir, $pname, $n)
    }
    'jumpstyle' {
        if (-not $Path) { $n = if ($Limit -gt 0) { $Limit } else { 3000 }; [OsuMapping.JumpStyle]::Library($Songs, $OsuDb, (Join-Path $OutDir 'vocabulaire-report.md'), $n); break }
        [OsuMapping.JumpStyle]::Run((Resolve-Path -LiteralPath $Path).Path)
    }
    'remap' { [OsuMapping.Remap]::Run([IO.File]::ReadAllText($Path), (Join-Path $projectRoot 'osu-maps-generees')) }
    'spread' { [OsuMapping.Spread]::Run([IO.File]::ReadAllText($Path), (Join-Path $projectRoot 'osu-maps-generees')) }
    'preview' {
        if (-not $Out) { $Out = [IO.Path]::ChangeExtension($Path, ('.' + [int]$From + '.png')) }
        [OsuMapping.Preview]::Render($Path, $From, $To, $Measures, $Out)
    }
    'library' {
        $files = (Get-ChildItem -LiteralPath $Songs -Recurse -Filter *.osu -File).FullName
        if ($Limit -gt 0) { $files = $files | Get-Random -Count $Limit }
        [OsuMapping.Batch]::Run([string[]]$files, (Join-Path $OutDir 'library-maps.csv'), (Join-Path $OutDir 'library-report.md'))
    }
    'calibrate' { [OsuMapping.StarCalc]::Calibrate($Songs, $OsuDb, $here, $Limit) }

    'online' {
        if (-not $Query) { throw "-Query requis" }
        $n = if ($Limit -gt 0) { $Limit } else { 15 }
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        $url = 'https://catboy.best/api/v2/search?q=' + [Uri]::EscapeDataString($Query)
        $res = Invoke-RestMethod -Uri $url -UserAgent 'osu-mapping-skill' -TimeoutSec 60
        $sets = @($res) | Where-Object { $_.beatmaps | Where-Object { $_.mode -eq 'osu' } } | Select-Object -First $n
        if (-not $sets) { "Aucune map osu!standard trouvee en ligne pour : $Query"; break }
        foreach ($s in $sets) {
            ""; "== set {0} | {1} - {2} | {3} | {4} BPM | {5}" -f $s.id, $s.artist, $s.title, $s.creator, $s.bpm, $s.status
            foreach ($b in ($s.beatmaps | Where-Object { $_.mode -eq 'osu' } | Sort-Object difficulty_rating)) {
                "   id {0,-9} {1,5:0.00}*  {2,4} s  {3,4} objets  AR{4} OD{5} CS{6}  [{7}]" -f $b.id, $b.difficulty_rating, $b.total_length, ($b.count_circles + $b.count_sliders + $b.count_spinners), $b.ar, $b.accuracy, $b.cs, $b.version
            }
        }
    }
    'fetch' {
        if (-not $Id) { throw "-Id requis (id de la difficulte, pas du set)" }
        if (-not $Name) { $Name = "map-$Id" }
        $dest = Join-Path $OutDir ('online\' + ($Name -replace '[\\/:*?"<>|]', '_'))
        New-Item -ItemType Directory -Force -Path $dest | Out-Null
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        $wc = New-Object Net.WebClient; $wc.Headers['User-Agent'] = 'osu-mapping-skill'; $wc.Encoding = [Text.Encoding]::UTF8
        $text = $wc.DownloadString("https://osu.ppy.sh/osu/$Id")
        if (-not $text.StartsWith('osu file format')) { throw "La reponse n'est pas un fichier .osu (id $Id inexistant ou acces refuse)" }
        $ver = ([regex]::Match($text, '(?m)^Version:(.*)$').Groups[1].Value.Trim()) -replace '[\\/:*?"<>|]', '_'
        $file = Join-Path $dest ("$Id [$ver].osu")
        [IO.File]::WriteAllText($file, $text, (New-Object Text.UTF8Encoding $false))
        "ecrit : $file"
        [OsuMapping.Inspector]::ListFolder($dest)
    }
    'audio' {
        if (-not $Path) { throw "-Path requis (fichier audio)" }
        [AudioTools.Analyzer]::Run((Resolve-Path -LiteralPath $Path).Path, $MinBpm, $MaxBpm)
    }
    'align' {
        if (-not $Path -or -not $Ref) { throw "-Path (audio) et -Ref (.osu) requis" }
        $audioFull = (Resolve-Path -LiteralPath $Path).Path
        if (-not $Name) { $Name = [IO.Path]::GetFileNameWithoutExtension($Path) }
        $dest = Join-Path $OutDir ('online\' + ($Name -replace '[\\/:*?"<>|]', '_') + '\aligne')
        New-Item -ItemType Directory -Force -Path $dest | Out-Null
        $audioName = 'audio' + [IO.Path]::GetExtension($audioFull).ToLower()
        $audioDest = Join-Path $dest $audioName
        if (-not (Test-Path -LiteralPath $audioDest)) { Copy-Item -LiteralPath $audioFull -Destination $audioDest }
        # plusieurs diffs du MEME set : -Ref "a.osu;b.osu;c.osu" -> un seul calage pour toutes (plus fiable)
        $refs = [string[]]@($Ref -split ';' | Where-Object { $_ } | ForEach-Object { (Resolve-Path -LiteralPath $_.Trim()).Path })
        [AudioTools.Analyzer]::ForcedShift = if ($PSBoundParameters.ContainsKey('Shift')) { $Shift } else { [double]::NaN }
        [AudioTools.Analyzer]::AlignSet($audioFull, $refs, $dest, $audioName, $Window)
    }
    'densify' {
        if (-not $Path -or -not $Ranges) { throw "-Path (.osu) et -Ranges `"16-31,36-51`" requis (mesures de inspect)" }
        $grid = @{}
        foreach ($l in ([OsuMapping.Inspector]::Inspect($Path, 4) -split "`r?`n")) {
            if ($l -match '^m(\d{3}) \|[^|]*\|[^|]*\| (.{19}) \|') { $grid[[int]$Matches[1]] = ($Matches[2] -replace '\|', '') }
        }
        foreach ($rg in ($Ranges -split ',')) {
            $a, $b = $rg.Split('-') | ForEach-Object { [int]$_ }
            $s = ''; for ($m = $a; $m -le $b; $m++) { if ($grid.ContainsKey($m)) { $s += $grid[$m] } else { $s += '................' } }
            if ($s -match '3') { "ATTENTION m$a-m$b : objets hors grille 1/4 (triolets) -> garder `"rhythm`": `"reference`" sur ces mesures" }
            $c = $s.ToCharArray(); $dst = $c.Clone()
            for ($i = 0; $i -lt $c.Length; $i++) {
                $h = $c[$i]; if ('oOrRzZ'.IndexOf($h) -lt 0) { continue }
                $j = $i + 1; while ($j -lt $c.Length -and $c[$j] -eq '-') { $j++ }
                $len = $j - $i; $step = if ('zZ'.IndexOf($h) -ge 0) { 1 } else { 2 }
                for ($k = $i; $k -lt $j; $k++) { $dst[$k] = '.' }
                for ($k = $i; $k -lt $j; $k += $step) { $dst[$k] = 'x' }
                if ($len -ge 3 -and $step -eq 2 -and (($len - 1) % 2 -eq 0)) { $dst[$j - 1] = 'x' }
                if ([char]::IsUpper($h)) { $dst[$i] = 'X' }
                $i = $j - 1
            }
            for ($i = 0; $i -lt $dst.Length; $i++) {
                if ($dst[$i] -ne '-') { continue }
                $j = $i; while ($j -lt $dst.Length -and $dst[$j] -eq '-') { $j++ }
                for ($k = $i; $k -lt $j; $k++) { $dst[$k] = '.' }
                for ($k = $i + 1; $k -lt $j; $k++) { if ($k % 2 -eq 0) { $dst[$k] = 'x' } }
                $i = $j - 1
            }
            $txt = -join $dst; $meas = @(); for ($i = 0; $i -lt $txt.Length; $i += 16) { $meas += '"' + $txt.Substring($i, 16) + '"' }
            "m$a-m$b ({0} mesures) : [{1}]" -f ($b - $a + 1), ($meas -join ', ')
        }
    }
    'patterns' {
        # -Path "a.osu;b.osu" : analyse ces fichiers (ex. une map generee) avec les memes mesures que la bibliotheque
        if ($Path) { [OsuMapping.PatternStudy]::RunFiles([string[]]@($Path -split ';'), (Join-Path $OutDir 'patterns-fichier.md')); break }
        $n = if ($Limit -gt 0) { $Limit } else { 1500 }
        [OsuMapping.PatternStudy]::Run($Songs, $OsuDb, (Join-Path $OutDir 'patterns-report.md'), $n, 7)
    }
    'bg' {
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        if ($Query) {
            $n = if ($Limit -gt 0) { $Limit } else { 8 }
            $url = 'https://wallhaven.cc/api/v1/search?q=' + [Uri]::EscapeDataString($Query) + '&categories=110&purity=100&ratios=16x9&atleast=1920x1080&sorting=relevance'
            $res = Invoke-RestMethod -Uri $url -UserAgent 'osu-mapping-skill' -TimeoutSec 60
            $items = @($res.data) | Select-Object -First $n
            if (-not $items) { "Aucun fond trouve pour : $Query (essayer des mots plus generaux : genre, ambiance, couleurs, personnage)"; break }
            foreach ($w in $items) { "id {0} | {1} | {2} | vues {3} | favoris {4} | page {5} | apercu {6}" -f $w.id, $w.resolution, $w.category, $w.views, $w.favorites, $w.url, $w.thumbs.small }
            break
        }
        if (-not $Id) { throw "-Query (recherche) ou -Id (telechargement) requis" }
        $info = Invoke-RestMethod -Uri ("https://wallhaven.cc/api/v1/w/{0}" -f $Id) -UserAgent 'osu-mapping-skill' -TimeoutSec 60
        $w = $info.data; if ($w.purity -ne 'sfw') { throw "Image non tout-public : refusee." }
        if (-not $Name) { $Name = "wallhaven-$Id" }
        $dest = Join-Path $OutDir ('backgrounds\' + ($Name -replace '[\\/:*?"<>|]', '_')); New-Item -ItemType Directory -Force -Path $dest | Out-Null
        $raw = Join-Path $dest ('original' + [IO.Path]::GetExtension($w.path))
        (New-Object Net.WebClient).DownloadFile($w.path, $raw)
        $img = [Drawing.Image]::FromFile($raw)
        try {
            $sc = [Math]::Min(1.0, [Math]::Min(1920.0 / $img.Width, 1080.0 / $img.Height))
            $bw = [int]($img.Width * $sc); $bh = [int]($img.Height * $sc)
            $bmp = New-Object Drawing.Bitmap $bw, $bh
            $g = [Drawing.Graphics]::FromImage($bmp); $g.InterpolationMode = 'HighQualityBicubic'; $g.DrawImage($img, 0, 0, $bw, $bh); $g.Dispose()
        } finally { $img.Dispose() }
        $out = Join-Path $dest 'bg.jpg'
        $enc = [Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object { $_.MimeType -eq 'image/jpeg' }
        foreach ($q in 90, 80, 70, 60) {
            $ep = New-Object Drawing.Imaging.EncoderParameters 1; $ep.Param[0] = New-Object Drawing.Imaging.EncoderParameter ([Drawing.Imaging.Encoder]::Quality), ([long]$q)
            $bmp.Save($out, $enc, $ep); if ((Get-Item -LiteralPath $out).Length -lt 2.4MB) { break }
        }
        $bmp.Dispose(); Remove-Item -LiteralPath $raw -Force
        "ecrit : $out ({0}x{1}, {2:0} Ko) | source : {3} (a citer dans la description de la map)" -f $bw, $bh, ((Get-Item -LiteralPath $out).Length / 1KB), $w.url
    }
    'libindex' {
        $n = if ($Limit -gt 0) { $Limit } else { 0 }
        $dest = if ($Out) { $Out } else { Join-Path $OutDir 'library-mesures.tsv' }
        [OsuMapping.Library]::Build($Songs, $OsuDb, $dest, $n, 11)
    }    'bursts' {
        $lib = Join-Path $OutDir 'library-mesures.tsv'
        foreach ($rg in @(@(3,4.5),@(4.5,5.5),@(5.5,6.5),@(6.5,7.5),@(7.5,99))) { [OsuMapping.Library]::BurstStats($lib, $rg[0], $rg[1]) }
    }}

# Sade düzen mock'u (30.11.2026): pasif tekil anten. Doğrulama, fotoğraf ve şablon klasörleri yok;
# stok sayfasında zaman çizelgesi, yapılacaklar, kullanılan araçlar, talepler, yazılım (bilgi). Klasörler kullanıcının.
# Çalıştırma: powershell -NoProfile -ExecutionPolicy Bypass -STA -File docs\mock\sade_stok_mock.ps1
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
# Ortak yardımcılar (Chip, Grid6, T, Note, başlık / son) esnek_mocklar.ps1'in başından.
$common = [IO.File]::ReadAllText((Join-Path $here 'esnek_mocklar.ps1'))
. ([scriptblock]::Create($common.Substring($common.IndexOf('function Esc'), $common.IndexOf('# ---------------- 1)') - $common.IndexOf('function Esc'))))
$render = Join-Path $here '..\..\tools\Mock-Ciz.ps1'

function Card([string]$title, [string]$button, [string]$inner)
{
    $b = if ($button) { '<Border HorizontalAlignment="Right" Style="{StaticResource Btn}"><TextBlock Text="' + (Esc $button) + '" /></Border>' } else { '' }
    '<Border Style="{StaticResource Card}"><StackPanel><Grid Margin="0,0,0,8"><TextBlock FontWeight="SemiBold" VerticalAlignment="Center" Text="' + (Esc $title) + '" />' + $b + '</Grid>' + $inner + '</StackPanel></Border>'
}

function Ev([string]$date, [string]$kind, [string]$title, [string]$text, [string]$chip = '', [string]$tone = '')
{
    $c = if ($chip) { Chip $chip $tone } else { '' }
    '<Border Padding="0,6" BorderThickness="0,0,0,1" BorderBrush="{DynamicResource CardStrokeColorDefaultBrush}"><StackPanel>' +
    '<StackPanel Orientation="Horizontal"><TextBlock Width="52" Style="{StaticResource Faint}" Text="' + (Esc $date) + '" />' + (Chip $kind 'gen') +
    '<TextBlock FontWeight="SemiBold" VerticalAlignment="Center" Margin="2,0,8,0" Text="' + (Esc $title) + '" />' + $c + '</StackPanel>' +
    '<TextBlock Margin="52,3,0,0" Style="{StaticResource Dim}" TextWrapping="Wrap" Text="' + (Esc $text) + '" /></StackPanel></Border>'
}

function Task([bool]$done, [string]$text, [string]$meta)
{
    $box = if ($done) { '&#xE73A;' } else { '&#xE739;' }
    '<StackPanel Orientation="Horizontal" Margin="0,3"><TextBlock FontFamily="Segoe Fluent Icons" FontSize="14" VerticalAlignment="Center" Foreground="{DynamicResource TextSecondaryBrush}" Text="' + $box + '" />' +
    '<TextBlock Margin="8,0,8,0" VerticalAlignment="Center" Text="' + (Esc $text) + '" /><TextBlock Style="{StaticResource Faint}" Text="' + (Esc $meta) + '" /></StackPanel>'
}

# Klasör ağacı (örnek, kullanıcının açtığı klasörler)
$tree = @(
    @('7000_MILKON\', 0, 'proje · Pusula açar'),
    @('AB-7000-0005\', 1, 'stok · Pusula açar'),
    @('AB-7000-0005.md', 2, 'ana not · Pusula açar (Günlük, Yapılacaklar, serbest notlar)'),
    @('_TAKIP\stok.json', 2, 'Pusula''nın bilgisi (araç bağları, yazılım, talepler)'),
    @('Dokumanlar\', 2, 'senin: DOORS''tan alınan doküman, şartname'),
    @('Olcumler\', 2, 'senin: VNA, SATIMO dosyaları'),
    @('Fotograflar\', 2, 'senin (Pusula okumaz)'),
    @('ENVANTER\', 0, 'araçların kaydı · klasör isteğe bağlı'),
    @('JIG-1000-0009_SATIMO_plaka\', 1, 'senin (numarayla başlıyorsa Pusula "Klasör" düğmesi gösterir)')
)
$treeX = ''
foreach ($n in $tree)
{
    $mine = $n[2].StartsWith('senin')
    $col = if ($mine) { '{DynamicResource TextSecondaryBrush}' } else { '{DynamicResource TextPrimaryBrush}' }
    $treeX += '<StackPanel Orientation="Horizontal" Margin="' + (18 * $n[1]) + ',2,0,2"><TextBlock FontFamily="Consolas" FontSize="13" Foreground="' + $col + '" Text="' + (Esc $n[0]) + '" /><TextBlock Margin="10,0,0,0" Style="{StaticResource Faint}" FontSize="12" Text="' + (Esc $n[2]) + '" /></StackPanel>'
}

$timeline = (Ev '28.11' 'Test' 'VNA ölçümü SN01' '2–18 GHz VSWR < 1.6; dosyalar Olcumler\VNA altında.' 'Geçti' 'ok') +
    (Ev '27.11' 'Talep' 'Montaj jigi talebi' 'Mekanik atölye, İE-2240, istenen 05.12.' 'Açık' 'warn') +
    (Ev '25.11' 'Toplantı' 'Tasarım gözden geçirme' 'Konnektör N tipi olacak; @Ali_Demirci, @katan.') +
    (Ev '20.11' 'Not' 'DOORS dokümanı alındı' '261 rev AA Dokumanlar klasörüne kondu.')
$tasks = (Task $false 'SATIMO ölçümü SN01' '· 05.12 · @katan') + (Task $false 'Jig gelince montaj' '· JIG-1000-0044') + (Task $true 'VNA ölçümü SN01' '· 28.11')
$toolW = '130,*,100'
$tools = (Grid6 @((T 'JIG-1000-0009' '' 'FontWeight="SemiBold"'), (T 'SATIMO adaptör plakası' 'Dim'), (T 'Mekanik jig' 'Faint')) $toolW) +
    (Grid6 @((T 'KB-0012' '' 'FontWeight="SemiBold"'), (T 'RF kablo 3 m' 'Dim'), (T 'Kablo' 'Faint')) $toolW) +
    (Grid6 @((T 'JT-1000-0031' '' 'FontWeight="SemiBold"'), (T '20 dB zayıflatıcı' 'Dim'), (T 'Cihaz' 'Faint')) $toolW $false $false)
$reqs = (Grid6 @((T 'Montaj jigi' 'Dim'), (T 'Mekanik · İE-2240' 'Faint'), (Chip 'Açık · 05.12' 'warn')) '*,150,110' $false $false)
$soft = '<TextBlock Style="{StaticResource Faint}" TextWrapping="Wrap" Text="Pasif antende yazılım yok. Olursa: no · tanım · rev · kaydedildiği tarih (yalnız bilgi)." />'

$header = '<Grid Margin="0,0,0,12"><StackPanel><TextBlock FontSize="22" FontWeight="SemiBold"><Run Text="AB-7000-0005" /><Run FontWeight="Normal" Foreground="{DynamicResource TextSecondaryBrush}" Text="  Boynuz anten 2–18 GHz (pasif)" /></TextBlock>' +
    '<TextBlock Margin="0,4,0,0" Style="{StaticResource Faint}" Text="7000_MILKON · 2 açık iş · 1 açık talep · son kayıt 28.11" /></StackPanel>' +
    '<StackPanel HorizontalAlignment="Right" VerticalAlignment="Top" Orientation="Horizontal"><Border Style="{StaticResource Btn}" Margin="0,0,6,0"><TextBlock Text="Notu aç (md)" /></Border><Border Style="{StaticResource Btn}" Margin="0,0,6,0"><TextBlock Text="Klasör" /></Border><Border Style="{StaticResource Btn}" Background="{DynamicResource AccentFillColorDefaultBrush}"><TextBlock Foreground="Black" Text="+ Kayıt" /></Border></StackPanel></Grid>'

$left = '<StackPanel Grid.Column="0" Margin="0,0,12,0">' + (Card 'Zaman çizelgesi · ne zaman ne yaptık' 'Bu hafta ▾' $timeline) + '</StackPanel>'
$right = '<StackPanel Grid.Column="1">' + (Card 'Yapılacaklar · 2' '+ İş' $tasks) + (Card 'Kullanılan araçlar · 3' '+ Araç (ara)' $tools) + (Card 'Talepler · 1' '+ Talep' $reqs) + (Card 'Yazılım' '+ Yazılım' $soft) + '</StackPanel>'
$page = $header + '<Grid><Grid.ColumnDefinitions><ColumnDefinition Width="*" /><ColumnDefinition Width="470" /></Grid.ColumnDefinitions>' + $left + $right + '</Grid>'

$folder = (Card 'Klasör yapısı (örnek) · Pusula yalnız proje, stok ve ana notu açar; gerisi senin' '' $treeX)
$rules = Note 'Kurallar (sade düzen)' @(
    'Kalan: proje / stok klasörü, ana md (not yeri), zaman çizelgesi, yapılacaklar, talepler, kullanılan araçlar, yazılım bilgisi, Rapor + Excel.',
    'Kalkan: doğrulama maddeleri (gereksinim / plan / rapor), fotoğraf kartı, şablon klasörleri ve modüller, 261 / doküman izleme.',
    'Pusula klasör açmaz ve klasörlerin içine bakıp sonuç çıkarmaz; yalnız "Klasör" düğmesiyle götürür.',
    'Var olan dosyalara dokunulmaz: eski doğrulama md''leri ve klasörler yerinde kalır, yalnız Pusula onları göstermez.')

$x = $head.Replace('WIDTH', '1280').Replace('CAPTION', 'MOCK · SADE DÜZEN · pasif tekil anten (AB-7000-0005)') + $page + $folder + $rules + $tail
$xaml = Join-Path $here 'sade_stok.xaml'
[IO.File]::WriteAllText($xaml, $x, (New-Object Text.UTF8Encoding $true))
& powershell -NoProfile -ExecutionPolicy Bypass -STA -File $render -Xaml $xaml -Png (Join-Path $here 'sade_stok.png')

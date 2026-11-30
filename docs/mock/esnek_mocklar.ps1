# Esnek düzen mock'ları (30.11.2026): araçlar tek listede (klasör isteğe bağlı), stok sayfasında yargısız izleme.
# Çalıştırma: powershell -NoProfile -ExecutionPolicy Bypass -STA -File docs\mock\esnek_mocklar.ps1
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$render = Join-Path $here '..\..\tools\Mock-Ciz.ps1'
function Esc([string]$s) { [Security.SecurityElement]::Escape($s) }

$head = @'
<Border xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Width="WIDTH" Background="{DynamicResource SurfaceBaseBrush}" Padding="24,20" TextElement.FontFamily="Segoe UI"
        TextElement.Foreground="{DynamicResource TextPrimaryBrush}" TextElement.FontSize="13">
    <Border.Resources>
        <Style x:Key="Card" TargetType="Border">
            <Setter Property="Background" Value="{DynamicResource LayerBrush}" />
            <Setter Property="BorderBrush" Value="{DynamicResource CardStrokeColorDefaultBrush}" />
            <Setter Property="BorderThickness" Value="1" />
            <Setter Property="CornerRadius" Value="8" />
            <Setter Property="Padding" Value="16,12,16,14" />
            <Setter Property="Margin" Value="0,0,0,12" />
        </Style>
        <Style x:Key="Chip" TargetType="Border">
            <Setter Property="Background" Value="{DynamicResource SubtleFillColorSecondaryBrush}" />
            <Setter Property="CornerRadius" Value="10" />
            <Setter Property="Padding" Value="9,1,9,2" />
            <Setter Property="Margin" Value="0,0,6,0" />
            <Setter Property="VerticalAlignment" Value="Center" />
        </Style>
        <Style x:Key="Btn" TargetType="Border">
            <Setter Property="Background" Value="{DynamicResource ControlFillColorDefaultBrush}" />
            <Setter Property="BorderBrush" Value="{DynamicResource ControlStrokeColorDefaultBrush}" />
            <Setter Property="BorderThickness" Value="1" />
            <Setter Property="CornerRadius" Value="5" />
            <Setter Property="Padding" Value="10,3" />
            <Setter Property="VerticalAlignment" Value="Center" />
        </Style>
        <Style x:Key="Dim" TargetType="TextBlock">
            <Setter Property="Foreground" Value="{DynamicResource TextSecondaryBrush}" />
            <Setter Property="VerticalAlignment" Value="Center" />
            <Setter Property="TextTrimming" Value="CharacterEllipsis" />
        </Style>
        <Style x:Key="Faint" TargetType="TextBlock">
            <Setter Property="Foreground" Value="{DynamicResource TextTertiaryBrush}" />
            <Setter Property="VerticalAlignment" Value="Center" />
        </Style>
        <Style x:Key="H" TargetType="TextBlock">
            <Setter Property="FontSize" Value="12" />
            <Setter Property="FontWeight" Value="SemiBold" />
            <Setter Property="Foreground" Value="{DynamicResource TextTertiaryBrush}" />
        </Style>
    </Border.Resources>
    <StackPanel>
        <TextBlock FontSize="11.5" FontWeight="SemiBold" Foreground="{DynamicResource AccentTextFillColorPrimaryBrush}" Margin="0,0,0,12" Text="CAPTION" />
'@
$tail = @'
    </StackPanel>
</Border>
'@

function Chip([string]$text, [string]$tone = '')
{
    switch ($tone)
    {
        'ok'   { return '<Border Style="{StaticResource Chip}" Background="{DynamicResource SystemFillColorSuccessBackgroundBrush}"><TextBlock FontSize="11.5" Foreground="{DynamicResource SystemFillColorSuccessBrush}" Text="' + (Esc $text) + '" /></Border>' }
        'warn' { return '<Border Style="{StaticResource Chip}" Background="{DynamicResource SystemFillColorCautionBackgroundBrush}"><TextBlock FontSize="11.5" Foreground="{DynamicResource SystemFillColorCautionBrush}" Text="' + (Esc $text) + '" /></Border>' }
        'link' { return '<Border Style="{StaticResource Chip}" Background="Transparent" BorderThickness="1" BorderBrush="{DynamicResource AccentTextFillColorPrimaryBrush}"><TextBlock FontSize="11.5" Foreground="{DynamicResource AccentTextFillColorPrimaryBrush}" Text="' + (Esc $text) + '" /></Border>' }
        'gen'  { return '<Border Style="{StaticResource Chip}" Background="Transparent" BorderThickness="1" BorderBrush="{DynamicResource ControlStrokeColorDefaultBrush}"><TextBlock FontSize="11.5" Foreground="{DynamicResource TextSecondaryBrush}" Text="' + (Esc $text) + '" /></Border>' }
        default { return '<Border Style="{StaticResource Chip}"><TextBlock FontSize="11.5" Text="' + (Esc $text) + '" /></Border>' }
    }
}

function Grid6([string[]]$cells, [string]$widths, [bool]$header = $false, [bool]$line = $true)
{
    $cols = ($widths.Split(',') | ForEach-Object { '<ColumnDefinition Width="' + $_ + '" />' }) -join ''
    $x = '<Border Padding="6,7" ' + ($(if ($line) { 'BorderThickness="0,0,0,1" BorderBrush="{DynamicResource CardStrokeColorDefaultBrush}"' } else { '' })) + '><Grid><Grid.ColumnDefinitions>' + $cols + '</Grid.ColumnDefinitions>'
    for ($i = 0; $i -lt $cells.Count; $i++)
    {
        $c = $cells[$i]
        if ($header) { $c = '<TextBlock Style="{StaticResource H}" Text="' + (Esc $c) + '" />' }
        $x += '<ContentControl Grid.Column="' + $i + '" VerticalAlignment="Center" Margin="0,0,10,0">' + $c + '</ContentControl>'
    }
    return $x + '</Grid></Border>'
}

function T([string]$s, [string]$style = '', [string]$extra = '')
{
    $st = if ($style) { ' Style="{StaticResource ' + $style + '}"' } else { ' VerticalAlignment="Center"' }
    '<TextBlock' + $st + ' ' + $extra + ' Text="' + (Esc $s) + '" />'
}
function Wrap([string]$inner) { '<WrapPanel>' + $inner + '</WrapPanel>' }
function Folder([bool]$has, [string]$info = '')
{
    if ($has) { return '<StackPanel Orientation="Horizontal"><TextBlock FontFamily="Segoe Fluent Icons" FontSize="14" Foreground="#E8C15A" VerticalAlignment="Center" Text="&#xE8B7;" /><TextBlock Margin="6,0,0,0" Style="{StaticResource Dim}" Text="' + (Esc $info) + '" /></StackPanel>' }
    return '<TextBlock Style="{StaticResource Faint}" FontSize="12" Text="+ Klasör aç" />'
}
function Note([string]$title, [string[]]$lines)
{
    $x = '<Border Style="{StaticResource Card}" Background="Transparent" BorderThickness="1" BorderBrush="{DynamicResource AccentTextFillColorPrimaryBrush}"><StackPanel><TextBlock FontWeight="SemiBold" Margin="0,0,0,6" Text="' + (Esc $title) + '" />'
    foreach ($l in $lines) { $x += '<TextBlock TextWrapping="Wrap" Margin="0,0,0,4" Foreground="{DynamicResource TextSecondaryBrush}" Text="• ' + (Esc $l) + '" />' }
    return $x + '</StackPanel></Border>'
}

# ---------------- 1) Test yardımcı araçları: tek liste ----------------
$w = '130,220,110,*,170,120'
$rows = @(
    @('JIG-1000-0009', 'SATIMO adaptör plakası', 'Mekanik jig', (Wrap ((Chip 'AB-7000-0002' 'link') + (Chip 'AB-7000-0003' 'link'))), 'Rev AC · raf 3', (Folder $true '4 dosya')),
    @('JIG-1000-0030', 'Test aparatı', 'Mekanik jig', (Wrap (Chip '7000_MILKON · proje' 'link')), '', (Folder $true '2 dosya')),
    @('JIG-1000-0041', 'Vida tutucu (basit)', 'Mekanik jig', (Wrap (Chip 'AB-7000-0003' 'link')), 'Çizime gerek yok', (Folder $false)),
    @('KB-0045', 'SMA–N kablo seti 1 m', 'Kablo', (Wrap (Chip 'AB-7000-0003' 'link')), '', (Folder $false)),
    @('KB-0012', 'RF kablo 3 m', 'Kablo', (Wrap (Chip 'Genel' 'gen')), 'Lab dolabı', (Folder $false)),
    @('JT-1000-0031', '20 dB zayıflatıcı', 'Cihaz', (Wrap (Chip 'Genel' 'gen')), 'Kal. 05.12.2026', (Folder $true '2 PDF'))
)
$table = Grid6 @('No', 'Ad', 'Tür', 'Kullanıldığı yer', 'Not', 'Klasör') $w $true
foreach ($r in $rows) { $table += Grid6 @((T $r[0] '' 'FontWeight="SemiBold"'), (T $r[1] 'Dim'), (T $r[2] 'Dim'), $r[3], $(if ($r[4]) { T $r[4] 'Dim' } else { T '—' 'Faint' }), $r[5]) $w }
$add = '<Border Margin="0,10,0,0" Padding="8,6" CornerRadius="6" BorderThickness="1" BorderBrush="{DynamicResource AccentTextFillColorPrimaryBrush}"><Grid><Grid.ColumnDefinitions><ColumnDefinition Width="130" /><ColumnDefinition Width="220" /><ColumnDefinition Width="110" /><ColumnDefinition Width="*" /><ColumnDefinition Width="Auto" /></Grid.ColumnDefinitions>' +
    '<TextBlock Style="{StaticResource Faint}" Text="JIG-1000-0042" />' +
    '<TextBlock Grid.Column="1" Style="{StaticResource Faint}" Text="Adı…" />' +
    '<TextBlock Grid.Column="2" Style="{StaticResource Faint}" Text="Mekanik jig ▾" />' +
    '<TextBlock Grid.Column="3" Style="{StaticResource Faint}" Text="Kullanıldığı yer (isteğe bağlı) — stok ya da proje ara…" />' +
    '<Border Grid.Column="4" Style="{StaticResource Btn}" Background="{DynamicResource AccentFillColorDefaultBrush}"><TextBlock Foreground="Black" Text="Ekle (Enter)" /></Border></Grid></Border>'
$filters = '<StackPanel Orientation="Horizontal" Margin="0,0,0,10">' + (Chip 'Hepsi · 6' 'link') + (Chip 'Mekanik jig · 3') + (Chip 'Kablo · 2') + (Chip 'Cihaz · 1') + (Chip 'Yazılım · 0') + '<TextBlock Margin="14,0,0,0" Style="{StaticResource Faint}" Text="🔍 Ara: no, ad, stok…" /></StackPanel>'
$body1 = '<Border Style="{StaticResource Card}"><StackPanel><Grid Margin="0,0,0,10"><TextBlock FontSize="18" FontWeight="SemiBold" Text="Test yardımcı araçları" /><Border HorizontalAlignment="Right" Style="{StaticResource Btn}"><TextBlock Text="+ Araç" /></Border></Grid>' + $filters + $table + $add + '</StackPanel></Border>'
$body1 += Note 'Kurallar (öneri)' @(
    'Araçlar tek yerde: ENVANTER. Bir jig birden çok stokta ya da projede kullanılabildiği için stok klasörünün içine konmaz.',
    'Kullanıldığı yer isteğe bağlı: stok, proje ya da "Genel" (hiç bağ yok). Bağ buradan ya da stok sayfasından kurulur; iki tarafta da görünür.',
    'Klasör kendiliğinden açılmaz. Çizim / belge gerekince "+ Klasör aç" → ENVANTER\Mekanik_Jigler\JIG-1000-0041\ açılır. Basit jig yalnız bir satırdır.',
    'Zorunlu alan yalnız No ve Ad. Not serbest (revizyon, raf, kalibrasyon…). Satır eklendikçe büyür; sütunlar genişletilebilir.')
$x1 = $head.Replace('WIDTH', '1240').Replace('CAPTION', 'MOCK · TEST YARDIMCI ARAÇLARI · tek liste, klasör isteğe bağlı') + $body1 + $tail

# ---------------- 2) Stok sayfası: araçlar + yargısız izleme ----------------
$tools = '<Border Style="{StaticResource Card}"><StackPanel><Grid Margin="0,0,0,8"><TextBlock FontWeight="SemiBold" Text="Kullanılan araçlar · 3" /><Border HorizontalAlignment="Right" Style="{StaticResource Btn}"><TextBlock Text="+ Araç (ara)" /></Border></Grid>'
$tw = '130,*,110'
$tools += Grid6 @((T 'JIG-1000-0009' '' 'FontWeight="SemiBold"'), (T 'SATIMO adaptör plakası' 'Dim'), (T 'Mekanik jig' 'Faint')) $tw
$tools += Grid6 @((T 'JIG-1000-0041' '' 'FontWeight="SemiBold"'), (T 'Vida tutucu (basit)' 'Dim'), (T 'Mekanik jig' 'Faint')) $tw
$tools += Grid6 @((T 'KB-0045' '' 'FontWeight="SemiBold"'), (T 'SMA–N kablo seti 1 m' 'Dim'), (T 'Kablo' 'Faint')) $tw $false $false
$tools += '</StackPanel></Border>'

$iw = '70,*,330'
$track = '<Border Style="{StaticResource Card}"><StackPanel><Grid Margin="0,0,0,4"><TextBlock FontWeight="SemiBold" Text="İzleme · Gereksinimler" /><StackPanel HorizontalAlignment="Right" Orientation="Horizontal"><Border Style="{StaticResource Btn}" Margin="0,0,6,0"><TextBlock Text="Excel''den al" /></Border><Border Style="{StaticResource Btn}"><TextBlock Text="+ Madde" /></Border></StackPanel></Grid>'
$track += '<TextBlock Style="{StaticResource Dim}" Margin="0,0,0,8" Text="6 madde · 4''ünde kayıt var" />'
$track += Grid6 @('No', 'Madde', 'Son kayıt (zaman çizelgesinden)') $iw $true
$items = @(
    @('TG-1', 'Çalışma gerilimi 24–32 V', ('<StackPanel Orientation="Horizontal">' + (T '26.11 · Test · 501.5 tekrar  ' 'Dim') + (Chip 'Geçti' 'ok') + '</StackPanel>')),
    @('TG-2', 'Yüksek sıcaklık +71 °C', ('<StackPanel Orientation="Horizontal">' + (T '25.11 · Test · SN02  ' 'Dim') + (Chip 'Kaldı · not var' 'warn') + '</StackPanel>')),
    @('TG-3', 'Işıma RE102', (T '—' 'Faint')),
    @('TG-4', 'Etiket ve işaretleme', ('<StackPanel Orientation="Horizontal">' + (T '26.11 · 261 rev AA  ' 'Dim') + (Chip 'Bilgi') + '</StackPanel>')),
    @('TG-5', 'Kütle ≤ 2,5 kg', (T '24.11 · Ölçüm · 2,31 kg' 'Dim')),
    @('TG-6', 'Titreşim 514.6', (T '—' 'Faint'))
)
foreach ($it in $items) { $track += Grid6 @((T $it[0] '' 'FontWeight="SemiBold"'), (T $it[1] 'Dim'), $it[2]) $iw }
$track += '</StackPanel></Border>'

$rec = '<Border Style="{StaticResource Card}"><StackPanel><TextBlock FontWeight="SemiBold" Margin="0,0,0,8" Text="+ Kayıt (zaman çizelgesi) · ilgili maddeler isteğe bağlı" />' +
    '<TextBlock Style="{StaticResource Dim}" Text="Genel ölçüm: RF performans taraması, SN01" />' +
    '<StackPanel Orientation="Horizontal" Margin="0,8,0,0"><TextBlock Style="{StaticResource Faint}" Margin="0,0,8,0" Text="İlgili maddeler:" />' + (Chip 'TG-1 ×' 'link') + (Chip 'TG-3 ×' 'link') + (Chip 'TG-5 ×' 'link') + '<TextBlock Style="{StaticResource Faint}" Text="+ madde" /></StackPanel>' +
    '<TextBlock Style="{StaticResource Faint}" Margin="0,8,0,0" TextWrapping="Wrap" Text="Bir kayıt birden çok maddeye bağlanabilir ya da hiçbirine bağlanmaz. Durum isteğe bağlı (Geçti / Kaldı / Bilgi / boş)." /></StackPanel></Border>'

$left = '<StackPanel Grid.Column="0" Margin="0,0,12,0">' + $tools + $rec + '</StackPanel>'
$right = '<StackPanel Grid.Column="1">' + $track + '</StackPanel>'
$body2 = '<TextBlock FontSize="20" FontWeight="SemiBold" Margin="0,0,0,12"><Run Text="AB-7000-0003" /><Run FontWeight="Normal" Foreground="{DynamicResource TextSecondaryBrush}" Text="  Anten kontrol birimi" /></TextBlock>' +
    '<Grid><Grid.ColumnDefinitions><ColumnDefinition Width="470" /><ColumnDefinition Width="*" /></Grid.ColumnDefinitions>' + $left + $right + '</Grid>'
$body2 += Note 'İzleme dili (öneri)' @(
    'Yalnız görme: "doğrulanmadı", "bağlı değil", "eksik" gibi ifadeler ve kırmızı uyarılar yok. Kaydı olmayan madde "—" ile soluk görünür.',
    'Son kayıt zaman çizelgesinden gelir: maddeye bağlanmış en son kayıt (tarih · tür · başlık · varsa durum).',
    'Plan / rapor tabloları isteğe bağlı (ayarlarda açılır); varsayılan görünüm bu sade liste.',
    'Excel''den al kalır: gereksinimler listeye dolar, başka bir şey zorunlu olmaz.')
$x2 = $head.Replace('WIDTH', '1240').Replace('CAPTION', 'MOCK · STOK SAYFASI · kullanılan araçlar ve yargısız izleme') + $body2 + $tail

foreach ($m in @(@('esnek_araclar', $x1), @('esnek_izleme', $x2)))
{
    $xaml = Join-Path $here ($m[0] + '.xaml')
    [IO.File]::WriteAllText($xaml, $m[1], (New-Object Text.UTF8Encoding $true))
    & powershell -NoProfile -ExecutionPolicy Bypass -STA -File $render -Xaml $xaml -Png (Join-Path $here ($m[0] + '.png'))
}

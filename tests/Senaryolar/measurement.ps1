param([string]$Bin, [string]$Out, [string]$Data, [string]$Sample)
. (Join-Path $PSScriptRoot '..\_Ortak.ps1')
# Ölçüm kaydı: işlem Ölçüm seçilince isteğe bağlı Sonuç (— / Geçti / Kaldı / Bilgi) açılır, Günlük'e yazılır; kartta rozet.
$settingsFile = Join-Path $env:LOCALAPPDATA 'Pusula\ayarlar.json'
$savedSettings = if (Test-Path $settingsFile) { [IO.File]::ReadAllText($settingsFile) } else { $null }
try {
    [System.Threading.SynchronizationContext]::SetSynchronizationContext((New-Object System.Windows.Threading.DispatcherSynchronizationContext))
    $app = New-Object Pusula.Wpf.App; $app.InitializeComponent(); $app.ShutdownMode = 'OnExplicitShutdown'
    $win = New-Object Pusula.Wpf.MainWindow
    $win.WindowStartupLocation = 'Manual'; $win.Left = -20000; $win.Top = -20000; $win.ShowActivated = $false; $win.Width = 1240; $win.Height = 860
    $win.Show(); Pump
    $vm = $win.DataContext; $vm.RootPath = $Data; $vm.OpenCreatedFolders = $false; Pump
    $stock = Join-Path $Data '7000_MILKON\AB-7000-0002'
    $note = Join-Path $stock 'AB-7000-0002.md'
    $vm.SelectNodeByPath($stock); Wait; Wait
    "--- Alanlar"
    Check 'pencere açılır' ($vm.OpenJournalHere() -and $vm.IsJournalOpen)
    $vm.JournalKind = 'Hazırlık'
    Check 'Hazırlık: ölçüm alanları yok' (-not $vm.IsJournalMeasurement)
    $vm.JournalKind = 'Ölçüm'
    Check 'Ölçüm: ölçüm alanları açılır' ($vm.IsJournalMeasurement)
    Check 'sonuç seçenekleri: —, Geçti, Kaldı, Bilgi; seçili yok' ((@($vm.JournalResultChoices | ForEach-Object Text) -join ',') -eq '—,Geçti,Kaldı,Bilgi' -and $vm.JournalResult -eq '') (@($vm.JournalResultChoices | ForEach-Object Text) -join ',')
    $vm.JournalHeading = 'İlk VSWR ölçümü'; $vm.JournalBody = '8,2 GHz''de 1,72.'; $vm.JournalTags = '#SN-003'
    Check 'sonuç seçmeden de Ekle var' ($vm.JournalPrimaryText -ne '')
    (@($vm.JournalResultChoices) | Where-Object { $_.Key -eq 'Kaldı' }).IsChecked = $true
    Snap $win "$Out\measurement-dialog.png"
    Check 'eklenir' ($vm.ConfirmJournal()); Wait; Wait
    $txt = [IO.File]::ReadAllText($note)
    Check 'Günlük: sonuç, madde yok' ($txt -match 'İlk VSWR ölçümü\r?\n[^\n]*sonuç: Kaldı' -and -not ($txt -match 'İlk VSWR ölçümü\r?\n[^\n]*madde:'))
    $vm.IsRangeAll = $true; Wait
    $card = @($vm.StockDays | ForEach-Object { $_.Cards }) | Where-Object { $_.Title -eq 'İlk VSWR ölçümü' } | Select-Object -First 1
    Check 'kart rozeti: Kaldı' ($card -and $card.ResultText -eq 'Kaldı' -and $card.ResultKind -eq 2) $card.ResultText
    "--- MD'de eklenen ayrıntı"
    $txt = [IO.File]::ReadAllText($note)
    Check 'kayda boş Ayrıntı başlığı yazılır' ($txt -match "8,2 GHz'de 1,72\.\r?\n\r?\n#### Ayrıntı\r?\n")
    $txt = [regex]::Replace($txt, "(8,2 GHz'de 1,72\.\r?\n\r?\n#### Ayrıntı)(\r?\n)", '$1$2MD''de yazılan uzun ayrıntı.$2', 1)
    [IO.File]::WriteAllText($note, $txt, (New-Object Text.UTF8Encoding $true))
    $vm.RefreshCommand.Execute($null); Wait; Wait; $vm.IsRangeAll = $true; Wait
    $card = @($vm.StockDays | ForEach-Object { $_.Cards }) | Where-Object { $_.Title -eq 'İlk VSWR ölçümü' } | Select-Object -First 1
    Check 'kartta yalnız Ayrıntı başlığından öncesi' ($card -and $card.Description -eq "8,2 GHz'de 1,72." -and $card.FullDescription -eq "8,2 GHz'de 1,72.") $card.FullDescription
    $edit = [Pusula.Core.Notes.Journal]::Read($note) | Where-Object { $_.Title -eq 'İlk VSWR ölçümü' } | Select-Object -First 1
    $vm.OpenJournalEdit($edit)
    Check 'düzenlemede yalnız açıklama' ($vm.JournalBody -eq "8,2 GHz'de 1,72.") $vm.JournalBody
    $vm.JournalBody = "8,2 GHz'de 1,72 (düzeltildi)."
    Check 'düzenleme kaydedilir' ($vm.ConfirmJournal()); Wait
    $txt = [IO.File]::ReadAllText($note)
    Check 'ayrıntı korunur, başlık tek' ($txt.Contains("MD'de yazılan uzun ayrıntı.") -and ([regex]::Matches($txt, 'düzeltildi\)\.\r?\n\r?\n#### Ayrıntı\r?\nMD''de yazılan')).Count -eq 1)

    $vm.IsTimelineDone = $true; $win.Height = 1500
    Snap $win "$Out\measurement-card.png"
} finally {
    if ($savedSettings -ne $null) { [IO.File]::WriteAllText($settingsFile, $savedSettings) }
}
"SONUÇ OK=$ok HATA=$fail"

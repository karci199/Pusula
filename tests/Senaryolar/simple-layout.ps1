param([string]$Bin, [string]$Out, [string]$Data, [string]$Sample)
. (Join-Path $PSScriptRoot '..\_Ortak.ps1')
# 30.11.2026 sade düzen: stok notunda "## Kullanılanlar" satırları; stok eklerken tanım zorunlu, klasörler isteğe bağlı.
$U = [Pusula.Core.Notes.UsedList]
"--- Kullanılanlar bölümü"
$src = "# AB-1`r`n`r`nserbest not`r`n`r`n## Günlük`r`n`r`n### 01.11.2026 · Not · a`r`n"
$a = $U::Apply($src, 'KB-0001', 'Kablaj · RF set')
Check 'bölüm Günlük''ten önce açılır' ($a.IndexOf('## Kullanılanlar') -gt 0 -and $a.IndexOf('## Kullanılanlar') -lt $a.IndexOf('## Günlük') -and $a.Contains('- KB-0001 · Kablaj · RF set')) $a
$b = $U::Apply($a, 'JIG-1', 'Jig · plaka')
Check 'ikinci satır bölümün altına' ($b.IndexOf('- KB-0001') -lt $b.IndexOf('- JIG-1') -and $b.IndexOf('- JIG-1') -lt $b.IndexOf('## Günlük'))
$c = $U::Apply($b, 'KB-0001', 'Kablaj · RF set 2')
Check 'aynı numara güncellenir, tek satır' (([regex]::Matches($c, '- KB-0001 ')).Count -eq 1 -and $c.Contains('RF set 2'))
$d = $U::Apply($c, 'KB-0001', '')
Check 'boş metin satırı kaldırır, gerisi durur' (-not $d.Contains('KB-0001') -and $d.Contains('- JIG-1') -and $d.Contains('serbest not') -and $d.Contains('### 01.11.2026'))
Check 'benzer numara karışmaz' ($U::Apply($b, 'JIG', '').Contains('- JIG-1'))
Check 'olmayan satırı kaldırmak bir şey değiştirmez' ($U::Apply($src, 'KB-9', '') -eq $src)

"--- Stok ekleme"
[System.Threading.SynchronizationContext]::SetSynchronizationContext((New-Object System.Windows.Threading.DispatcherSynchronizationContext))
$app = New-Object Pusula.Wpf.App; $app.InitializeComponent(); $app.ShutdownMode = 'OnExplicitShutdown'
$win = New-Object Pusula.Wpf.MainWindow
$win.WindowStartupLocation = 'Manual'; $win.Left = -20000; $win.Top = -20000; $win.ShowActivated = $false; $win.Width = 1360; $win.Height = 900
$win.Show(); Pump
$vm = $win.DataContext; $vm.RootPath = $Data; Wait
$vm.SelectNodeByPath((Join-Path $Data '7000_MILKON')); Wait
$vm.NewStockCommand.Execute($null); Wait
Check 'dört klasör kutusu, hepsi boş' ($vm.StockFolderOptions.Count -eq 4 -and @($vm.StockFolderOptions | Where-Object IsChecked).Count -eq 0)
$vm.NewStockNo = 'AB-7000-0077'
Check 'tanımsız açılmaz' (-not $vm.ConfirmNewStock() -and $vm.StockError.Length -gt 0)
$vm.NewStockName = 'Deneme anteni'; $vm.StockFolderOptions[1].IsChecked = $true
Check 'açılır' ($vm.ConfirmNewStock()) $vm.StockError
Wait
$stock = Join-Path $Data '7000_MILKON\AB-7000-0077'
$dirs = @(Get-ChildItem $stock -Directory | ForEach-Object Name) -join ','
Check 'yalnız işaretlenen klasör' ($dirs -eq '02_Test_Sonuclari') $dirs
Check 'stok notu açılır' (Test-Path (Join-Path $stock 'AB-7000-0077.md'))

"--- Stoka özel araç"
$vm.SelectNodeByPath($stock); Wait; Wait
$cable = @($vm.InventoryTypes | Where-Object Key -eq 'cable')[0]
$vm.OpenNewInventory($cable); Pump
$vm.NewInventoryNumber = 'JT-7000-0777'; $vm.NewInventoryName = 'RF set'
Check 'kayıt açılır' ($vm.ConfirmNewInventory()) $vm.InventoryError
Wait
$note = [IO.File]::ReadAllText((Join-Path $stock 'AB-7000-0077.md'))
Check 'stok notunda tek satır, stoka özel' ($note -match '- JT-7000-0777 · [^\r\n]*RF set \(stoka özel\) · \d\d\.\d\d\.\d{4}') $note
Check 'görünür klasör açılmaz' ((@(Get-ChildItem $stock -Directory | ForEach-Object Name) -join ',') -eq '02_Test_Sonuclari')
$win.Close()
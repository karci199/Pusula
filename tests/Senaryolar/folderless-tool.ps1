param([string]$Bin, [string]$Out, [string]$Data, [string]$Sample)
. (Join-Path $PSScriptRoot '..\_Ortak.ps1')
# 30.11.2026: klasörsüz aracın notu görünür yerde; "Kullanılanlar" satırı ad / silme ile güncel; aramalar Türkçe harf duyarsız.
$IS = [Pusula.Core.Inventory.InventoryService]
"--- Arama"
$SM = [Pusula.Wpf.ViewModels.SearchMatch]
Check 'ı / İ / ş eşleşir' ($SM::Contains('IŞIK ÖLÇÜM', 'isik olcum') -and $SM::Contains('satimo', 'SATIMO') -and $SM::Contains('Işık', 'ışık') -and -not $SM::Contains('jig', 'kablo'))

[System.Threading.SynchronizationContext]::SetSynchronizationContext((New-Object System.Windows.Threading.DispatcherSynchronizationContext))
$app = New-Object Pusula.Wpf.App; $app.InitializeComponent(); $app.ShutdownMode = 'OnExplicitShutdown'
$win = New-Object Pusula.Wpf.MainWindow
$win.WindowStartupLocation = 'Manual'; $win.Left = -20000; $win.Top = -20000; $win.ShowActivated = $false; $win.Width = 1800; $win.Height = 900
$win.Show(); Pump
$vm = $win.DataContext; $vm.OpenCreatedFolders = $false; $vm.RootPath = $Data; Wait
$project = Join-Path $Data '7000_MILKON'
function New-Stock($no, $name) { $vm.SelectNodeByPath($project); Wait; $vm.NewStockCommand.Execute($null); Wait; $vm.NewStockNo = $no; $vm.NewStockName = $name; [void]$vm.ConfirmNewStock(); Wait; Join-Path $project $no }
$stock = New-Stock 'AB-7000-0077' 'Deneme anteni'
[void](New-Stock 'AB-7000-0078' 'Işık Ölçüm Probu')
function New-Tool($no, $name) {
    $vm.SelectNodeByPath($stock); Wait; Wait
    $cable = @($vm.InventoryTypes | Where-Object Key -eq 'cable')[0]
    $vm.OpenNewInventory($cable); Pump
    $vm.NewInventoryNumber = $no; $vm.NewInventoryName = $name
    $ok = $vm.ConfirmNewInventory(); Wait; $ok
}

"--- Bileşen arama"
$vm.SelectNodeByPath($stock); Wait; Wait
$box = $win.FindName('ComponentBox')
$vm.IsAddingComponent = $true; Pump
$box.Open(); Pump
$all = $box.ShownItems.Count
$box.SearchText = 'isik olcum'; Pump
Check 'adın içinden aranınca stok çıkar' ($box.ShownItems.Count -eq 1 -and $box.ShownItems[0].Label -eq 'AB-7000-0078') ("$($box.ShownItems.Count) / $all")
$box.PickFirst(); Pump
Check 'seçince bileşen eklenir' (@($vm.StockComponentChips | Where-Object Number -eq 'AB-7000-0078').Count -eq 1)

"--- Klasörsüz aracın işi ve notu"
Check 'araç açılır' (New-Tool 'JT-7000-0777' 'RF set') $vm.InventoryError
$tool = Join-Path $stock '_TAKIP\Araclar\JT-7000-0777'
Check 'kendiliğinden araç notu yok' (-not (Test-Path (Join-Path $stock 'JT-7000-0777.md')))
$vm.ShowInventory($tool); Wait; Wait
$vm.NewTaskText = 'konnektör değişecek'
Check 'araca iş eklenir' ($vm.AddTask()) $vm.Status
Wait
$toolNote = Join-Path $stock 'JT-7000-0777.md'
Check 'not görünür yerde, gizli klasörde değil' ((Test-Path $toolNote) -and -not (Test-Path (Join-Path $tool 'JT-7000-0777.md')))
$found = @([Pusula.Core.Notes.OpenTask]::ReadAll($Data, $false) | Where-Object { $_.NotePath -eq $toolNote })
Check 'ana sayfa taraması işi görür' ($found.Count -eq 1) (($found | ForEach-Object Text) -join '|')
Check 'klasör açılmadı' (@(Get-ChildItem $stock -Directory).Count -eq 0)
Check 'stok notu hâlâ stokun notu' ([Pusula.Core.Notes.NoteFile]::Find($stock, 'AB-7000-0077') -like '*AB-7000-0077.md')
Remove-Item (Join-Path $stock 'AB-7000-0077.md') -Force
Check 'stok notu yoksa araç notu stok notu sayılmaz' ([Pusula.Core.Notes.NoteFile]::Find($stock, 'AB-7000-0077') -eq '')
$vm.SelectNodeByPath($stock); Wait; $vm.CreateStockNote(); Wait

"--- Kullanıcının açtığı klasör"
Check 'ikinci araç' (New-Tool 'JT-7000-0778' 'DC set')
$tool2 = Join-Path $stock '_TAKIP\Araclar\JT-7000-0778'
$user = Join-Path $stock '05_Kablaj\JT-7000-0778_DC_set'
New-Item -ItemType Directory -Force $user | Out-Null
Check 'not kullanıcı klasörüne yazılır' ($IS::NotePathFor($tool2, 'JT-7000-0778') -eq (Join-Path $user 'JT-7000-0778.md'))

"--- Ad değişince satır"
$stockNote = Join-Path $stock 'AB-7000-0077.md'
[void](New-Tool 'JT-7000-0779' 'Eski ad')
$before = ([IO.File]::ReadAllText($stockNote) -split "`r?`n" | Where-Object { $_ -like '- JT-7000-0779*' })
[IO.File]::WriteAllText($stockNote, [IO.File]::ReadAllText($stockNote).Replace($before, $before + ' · elle ek'))
$tool3 = Join-Path $stock '_TAKIP\Araclar\JT-7000-0779'
[void]$vm.OpenEdit($tool3); $vm.EditName = 'Yeni ad'
Check 'düzenleme kaydedilir' ($vm.ConfirmEdit()) $vm.EditError
Wait
$text = [IO.File]::ReadAllText($stockNote)
Check 'satırda yeni ad, tarih ve ek korunur' ($text -match '- JT-7000-0779 · [^\r\n]*Yeni ad \(stoka özel\) · \d\d\.\d\d\.\d{4} · elle ek' -and -not $text.Contains('Eski ad')) $text

"--- Rapor: araç ve proje kayıtları"
function Add-Entry($note, $title) { $e = New-Object Pusula.Core.Notes.JournalEntry; $e.Title = $title; [Pusula.Core.Notes.Journal]::Add($note, $e) }
Check 'araç kaydı yazılır' ((Add-Entry $toolNote 'lehim yenilendi') -eq '')
$projectNote = Join-Path $project '7000_MILKON.md'
Check 'proje kaydı yazılır' ((Add-Entry $projectNote 'proje toplantisi') -eq '')
$vm.GoHome(); Wait; $vm.RefreshCommand.Execute($null); Wait; Pump; Wait
$vm.HomeTab = 0; $vm.IsRangeAll = $true; Wait
$vm.OpenWorkReportCommand.Execute($null); Wait; Pump
$toolLine = @($vm.WorkReportLines | Where-Object { $_.Work -like 'JT-7000-0777 · lehim*' })
Check 'araç kaydı raporda, stokun altında' ($toolLine.Count -eq 1 -and $toolLine[0].Stock -eq 'AB-7000-0077' -and $toolLine[0].Project -eq '7000_MILKON') (($vm.WorkReportLines | ForEach-Object { "$($_.Project)|$($_.Stock)|$($_.Work)" }) -join '; ')
$projectLine = @($vm.WorkReportLines | Where-Object { $_.Work -eq 'proje toplantisi' })
Check 'proje kaydı raporda, stoksuz' ($projectLine.Count -eq 1 -and $projectLine[0].Stock -eq '')
$vm.ReportStock = 'AB-7000-0077'; Wait
Check 'stok süzgeci araç kaydını tutar, projeninkini eler' (@($vm.WorkReportLines | Where-Object { $_.Work -like '*lehim*' }).Count -eq 1 -and @($vm.WorkReportLines | Where-Object { $_.Work -eq 'proje toplantisi' }).Count -eq 0)
$vm.ReportStock = 'Tüm stoklar'; Wait
$card = @($vm.HomeTimeline | ForEach-Object { $_.Cards } | Where-Object { $_.ToolNumber -eq 'JT-7000-0777' })[0]
$vm.OpenRecordPath($card.SourcePath); Wait; Wait
Check 'karttan araç sayfası açılır' ($vm.Inventory.Item.Record.Number -eq 'JT-7000-0777')

"--- Tür adı değişince satır"
$typeSet = [Pusula.Core.Types.TypeStore]::LoadOrCreate($Data)
$cableType = @($typeSet.InventoryTypes | Where-Object Key -eq 'cable')[0]
$cableType.Name = 'Kablo takımı'
Check 'tür kaydedilir' ([Pusula.Core.Types.TypeStore]::Save($Data, $typeSet) -eq '')
$vm.ReloadTypes(); Wait; Pump; Wait
$text = [IO.File]::ReadAllText($stockNote)
Check 'satırda yeni tür adı, ek korunur' ($text -match '- JT-7000-0779 · Kablo takımı · Yeni ad \(stoka özel\) · \d\d\.\d\d\.\d{4} · elle ek') $text
"--- Takipten çıkarma ve silme"
[void]$vm.OpenUntrack($tool3); Check 'takipten çıkar' ($vm.ConfirmUntrack()); Wait
Check 'satır kalkar' (-not [IO.File]::ReadAllText($stockNote).Contains('JT-7000-0779'))
Check 'aynı numara yeniden açılır' (New-Tool 'JT-7000-0779' 'Tekrar') $vm.InventoryError
[void]$vm.OpenDelete($tool3); $vm.DeleteTyped = 'JT-7000-0779'
Check 'sil' ($vm.ConfirmDelete()) $vm.Status
Wait
$text = [IO.File]::ReadAllText($stockNote)
Check 'silince satır kalkar, ötekiler durur' (-not $text.Contains('JT-7000-0779') -and $text.Contains('JT-7000-0778'))

"--- Ölçüm klasörü ve araç listesi"
$vm.SelectNodeByPath($stock); Wait; Wait
[void]$vm.OpenJournalHere(); Pump
Check 'ölçüm klasörü kutusu boş gelir' (-not $vm.JournalCreateFolder)
$vm.IsJournalOpen = $false; Pump
$vm.ShowAllTools(); Wait; Pump; Wait
$col = $win.FindName('InventoryNameColumn')
Check 'tanım sütunu genişler' ($col.Width -gt 190) ([string]$col.Width)
Snap $win (Join-Path $Out 'folderless-tool-list.png')
$win.Close()

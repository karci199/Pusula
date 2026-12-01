using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Pusula.Core.Inventory;
using Pusula.Core.Markdown;
using Pusula.Core.Tracking;
using Pusula.Core.Types;
using Pusula.Wpf.Properties;

namespace Pusula.Wpf.ViewModels
{
    /// <summary>Yeni kayıt diyaloğunda düzey seçeneği.</summary>
    public sealed class LevelOption
    {
        /// <summary>Seçeneği oluşturur.</summary>
        public LevelOption(string label, InventoryLevel level, string owner)
            : this(label, level, owner, string.Empty)
        {
        }

        /// <summary>Seçeneği açıklamasıyla oluşturur (kullanım yeri listesi: numara + stok adı).</summary>
        public LevelOption(string label, InventoryLevel level, string owner, string detail)
            : this(label, level, owner, detail, string.Empty)
        {
        }

        /// <summary>Stok seçeneğini ait olduğu projeyle oluşturur (stok numarası projeyi göstermeyebilir: AB-0000-…).</summary>
        public LevelOption(string label, InventoryLevel level, string owner, string detail, string project)
        {
            Label = label;
            Level = level;
            Owner = owner;
            Detail = detail;
            Project = project;
        }

        /// <summary>Görünen metin (stok / proje numarası ya da "Genel"); listede yazarak aramada da bu kullanılır.</summary>
        public string Label { get; }

        /// <summary>Sağda soluk açıklama: stokun adı ya da "bütün projeler".</summary>
        public string Detail { get; }

        /// <summary>Stokun ait olduğu proje klasörünün adı (7000_MILKON); proje ve Genel için boş.</summary>
        public string Project { get; }

        /// <summary>Seçili yerin özeti: "TAKIM ANTEN BOYNUZ Y · 7000_MILKON".</summary>
        public string Summary
        {
            get { return string.Join(" · ", new[] { Detail, Project }.Where(s => s.Length > 0)); }
        }

        /// <summary>Yazılan metin bu seçeneğe uyuyor mu (numara, ad ya da proje içinde geçiyorsa; büyük/küçük harf ve Türkçe harf duyarsız).</summary>
        public bool Matches(string text)
        {
            return new[] { Label, Detail, Project }.Any(s => s.Length > 0 && SearchMatch.Contains(s, text));
        }

        /// <summary>Soldaki küçük rozet: Genel · Proje · Stok.</summary>
        public string Badge
        {
            get
            {
                switch (Level)
                {
                    case InventoryLevel.Project:
                        return Resources.Inv_BadgeProject;
                    case InventoryLevel.Stock:
                        return Resources.Inv_BadgeStock;
                    default:
                        return Resources.Inv_BadgeGeneral;
                }
            }
        }

        /// <summary>Rozet rengi düzeye göre (stok yeşil, proje sarı, genel gri).</summary>
        public bool IsStock
        {
            get { return Level == InventoryLevel.Stock; }
        }

        /// <summary>Proje düzeyi mi.</summary>
        public bool IsProject
        {
            get { return Level == InventoryLevel.Project; }
        }

        /// <summary>Düzey.</summary>
        public InventoryLevel Level { get; }

        /// <summary>Proje / stok klasörü (genelde boş).</summary>
        public string Owner { get; }

        /// <inheritdoc />
        public override string ToString()
        {
            return Label;
        }
    }

    /// <summary>Kayıt sayfası, Kullanan stoklar kartında bir satır.</summary>
    public sealed class UsingStockRow : Pusula.Wpf.Mvvm.ViewModelBase
    {
        private bool isConfirming;

        /// <summary>Satırı oluşturur.</summary>
        public UsingStockRow(string number, string name, string path, bool isOwner)
        {
            Number = number;
            Name = name;
            Path = path;
            IsOwner = isOwner;
        }

        /// <summary>Stok numarası.</summary>
        public string Number { get; }

        /// <summary>Stokun adı (stok.json); yoksa boş.</summary>
        public string Name { get; }

        /// <summary>Stok klasörü.</summary>
        public string Path { get; }

        /// <summary>Aracın klasörü bu stokun içinde mi ("Klasörü burada"; bağı kaldırılamaz).</summary>
        public bool IsOwner { get; }

        /// <summary>Bağ (stok.json) üzerinden mi kullanıyor.</summary>
        public bool IsLinked
        {
            get { return !IsOwner; }
        }

        /// <summary>Rozet metni: "Klasörü burada" ya da "Bağlı".</summary>
        public string Badge
        {
            get { return IsOwner ? Resources.UsingStock_Owner : Resources.UsingStock_Linked; }
        }

        /// <summary>"Bağı kaldır" bir kez tıklandı, ikinci tıklama kaldırır.</summary>
        public bool IsConfirming
        {
            get { return isConfirming; }
            set { SetProperty(ref isConfirming, value); }
        }
    }

    /// <summary>Ana pencere: envanter (kablo, jig …) — ağaç düğümleri, kayıt sayfası, yeni kayıt ve durum olayı.</summary>
    public sealed partial class MainViewModel
    {
        private List<InventoryItem> inventoryItems = new List<InventoryItem>();

        private bool isInventoryDialogOpen;
        private bool isInventoryMarkMode;
        private string markInventoryFolder = string.Empty;
        private string newInventoryStatus = string.Empty;
        private TypeDefinition? newInventoryType;
        private LevelOption? newInventoryLevel;
        private string newInventoryNumber = string.Empty;
        private string newInventoryName = string.Empty;
        private string newInventorySubType = string.Empty;
        private string newInventoryNote = string.Empty;
        private string inventoryError = string.Empty;

        private bool isEventDialogOpen;
        private string eventStatus = string.Empty;
        private DateTime eventDate = DateTime.Today;
        private string eventPerson = string.Empty;
        private string eventLocation = string.Empty;
        private string eventNote = string.Empty;

        /// <summary>Envanter seçiliyken sağ panel.</summary>
        public InventoryDetailViewModel Inventory { get; } = new InventoryDetailViewModel();

        private static string userName = string.Empty;

        /// <summary>Kullanıcı (ben): Ayarlar'daki ad; boşsa Windows kullanıcı adı. Talep eden ve olay kişisinde varsayılan.</summary>
        public static string CurrentUser
        {
            get { return userName.Length > 0 ? userName : Environment.UserName; }
        }

        /// <summary>
        /// Ayarlar'daki kullanıcı adı (ad soyad); değişince ayarlara yazılır. Kullanıcı da bir kişidir: kişi listesinde yoksa
        /// eklenir (listedeki satırlar değiştirilmez, başka bir kişinin satırı yanlışlıkla değişmesin).
        /// </summary>
        public string UserName
        {
            get { return userName; }
            set
            {
                var text = string.Join(" ", (value ?? string.Empty).Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                if (text == userName)
                {
                    return;
                }

                userName = text;
                settings.UserName = text;
                settings.Save();
                UpdateUserPerson(null, null);

                OnPropertyChanged();
                OnPropertyChanged(nameof(UserRole));
                OnPropertyChanged(nameof(UserTeam));
            }
        }

        /// <summary>Kullanıcının rolü (kişi listesindeki satırı); değişince tür dosyasına yazılır.</summary>
        public string UserRole
        {
            get { return types.FindPerson(CurrentUser)?.Role ?? string.Empty; }
            set
            {
                UpdateUserPerson(value, null);
                OnPropertyChanged();
            }
        }

        /// <summary>Kullanıcının ekibi (kişi listesindeki satırı); değişince tür dosyasına yazılır.</summary>
        public string UserTeam
        {
            get { return types.FindPerson(CurrentUser)?.Team ?? string.Empty; }
            set
            {
                UpdateUserPerson(null, value);
                OnPropertyChanged();
            }
        }

        /// <summary>Kişi rolleri: Kişi türünün alt türleri (Ayarlar'da kullanıcının rol seçimi).</summary>
        public System.Collections.Generic.List<string> PersonRoles
        {
            get { return types.Person.SubTypes; }
        }

        /// <summary>Ekipler: Kişi türündeki Ekip alanının seçenekleri (Ayarlar'da kullanıcının ekip seçimi).</summary>
        public System.Collections.Generic.List<string> PersonTeams
        {
            get { return types.Person.Fields.FirstOrDefault(f => string.Equals(f.Key, TypeSet.TeamKey, StringComparison.OrdinalIgnoreCase))?.Choices ?? new System.Collections.Generic.List<string>(); }
        }

        // Kullanıcının kişi satırını ekler / günceller (kök seçiliyse ve ad yazılmışsa); değişiklik varsa tür dosyasına yazar.
        private void UpdateUserPerson(string? role, string? team)
        {
            if (rootPath.Length == 0 || userName.Length == 0)
            {
                return;
            }

            var person = types.FindPerson(userName);
            var changed = false;
            if (person == null)
            {
                person = new PersonDefinition { Name = userName };
                types.People.Add(person);
                changed = true;
            }

            if (role != null && role.Trim() != person.Role)
            {
                person.Role = role.Trim();
                changed = true;
            }

            if (team != null && team.Trim() != person.Team)
            {
                person.Fields[TypeSet.TeamKey] = team.Trim();
                changed = true;
            }

            if (changed)
            {
                SaveTypes();
            }
        }

        private void SaveTypes()
        {
            var failure = TypeStore.Save(rootPath, types);
            if (failure.Length > 0)
            {
                Status = string.Format(Resources.Types_ErrorSave, failure);
            }
        }

        #region Ağaç

        // Genel düzey kök klasörü (örn. "ENVANTER"): ağaçta klasör olarak değil, Envanter bölümü olarak görünür.
        private bool IsGeneralInventoryRoot(string path)
        {
            return types.InventoryTypes
                .Select(t => t.GeneralFolder.Split('\\', '/').FirstOrDefault() ?? string.Empty)
                .Where(first => first.Length > 0)
                .Any(first => string.Equals(Path.GetFileName(path), first, StringComparison.OrdinalIgnoreCase));
        }

        // Envanter bölümü: bölüm → türler (Kablolar, Jigler) → kayıtlar (üç düzeyden).
        private void AddInventoryNodes(HashSet<string> expanded)
        {
            var inventoryTypes = types.InventoryTypes.ToList();
            inventoryItems = InventoryService.ReadAll(rootPath, inventoryTypes);
            var unmarked = InventoryService.ReadUnmarked(rootPath, inventoryTypes);
            if (inventoryTypes.Count == 0)
            {
                return;
            }

            var groupPath = Path.Combine(rootPath, inventoryTypes[0].GeneralFolder.Split('\\', '/')[0]);
            var group = new TreeNodeViewModel(new FolderEntry(groupPath, FolderKind.InventoryGroup, Resources.Tree_Inventory), null, null, string.Empty);
            foreach (var type in inventoryTypes)
            {
                var items = inventoryItems.Where(i => string.Equals(i.Record.Type, type.Key, StringComparison.OrdinalIgnoreCase)).ToList();
                var typePath = InventoryService.LevelFolder(type, InventoryLevel.General, rootPath, string.Empty);
                var typeNode = new TreeNodeViewModel(
                    new FolderEntry(typePath, FolderKind.InventoryType, type.PluralName.Length > 0 ? type.PluralName : type.Name),
                    type,
                    null,
                    items.Count.ToString());
                foreach (var entry in items)
                {
                    typeNode.HiddenItems.Add(new TreeNodeViewModel(new FolderEntry(entry.Folder, FolderKind.InventoryItem, entry.Record.Number), type, entry, entry.Record.Name));
                }

                // 25.11.2026: kayıtlar ağaçta listelenmez (sağdaki tür listesinde); seçme / arama için gizli tutulur.
                // Elle açılmış, kaydı olmayan klasörler ağaçta kalır: soluk, sağ tıkla "… olarak işaretle".
                foreach (var entry in unmarked.Where(i => string.Equals(i.Record.Type, type.Key, StringComparison.OrdinalIgnoreCase)))
                {
                    typeNode.Children.Add(new TreeNodeViewModel(new FolderEntry(entry.Folder, FolderKind.Plain, entry.Record.Number), type, null, Resources.Inv_Unmarked));
                }

                typeNode.IsExpanded = expanded.Contains(typePath);
                group.Children.Add(typeNode);
            }

            group.IsExpanded = expanded.Count == 0 || expanded.Contains(groupPath);
            Nodes.Add(group);
            InventoryNodes.Add(group);
            OnPropertyChanged(nameof(InventoryTypeNodes));
        }

        #endregion

        #region Yeni kayıt

        /// <summary>"Yeni kablo" gibi menü / başlık metni (tür adı küçük harfle).</summary>
        public static string NewMenuText(TypeDefinition? type)
        {
            var name = type?.Name ?? string.Empty;
            return string.Format(Resources.Inv_NewTitle, name.ToLower(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")));
        }

        /// <summary>"+" menüsünde gösterilecek envanter türleri.</summary>
        public IEnumerable<TypeDefinition> InventoryTypes
        {
            get { return types.InventoryTypes; }
        }

        /// <summary>Yeni kayıt diyaloğu açık mı.</summary>
        public bool IsInventoryDialogOpen
        {
            get { return isInventoryDialogOpen; }
            set { SetDialogOpen(ref isInventoryDialogOpen, value); }
        }

        /// <summary>Diyalog başlığı ("Yeni kablo" ya da "Jig olarak işaretle · klasör").</summary>
        public string InventoryDialogTitle
        {
            get
            {
                return isInventoryMarkMode
                    ? MarkMenuText(newInventoryType) + " · " + Path.GetFileName(markInventoryFolder)
                    : Resources.Inv_AddToolTitle;
            }
        }

        /// <summary>Diyalog işaretleme için mi (elle açılmış klasör); değilse yeni kayıt.</summary>
        public bool IsInventoryMarkMode
        {
            get { return isInventoryMarkMode; }
            private set { SetProperty(ref isInventoryMarkMode, value); }
        }

        /// <summary>İşaretlemede seçilebilen durumlar (klasör zaten var; çoğu zaman "Kullanımda").</summary>
        public ObservableCollection<string> InventoryStatuses { get; } = new ObservableCollection<string>();

        /// <summary>İşaretlemede seçilen durum.</summary>
        public string NewInventoryStatus
        {
            get { return newInventoryStatus; }
            set { SetProperty(ref newInventoryStatus, value ?? string.Empty); }
        }

        /// <summary>Seçili düğüm elle açılmış bir envanter klasörü mü (sağ tık menüsü için).</summary>
        public bool CanMarkAsInventory
        {
            get { return selectedNode != null && selectedNode.IsUnmarkedInventory; }
        }

        /// <summary>Sağ tık menüsündeki "Jig olarak işaretle" metni.</summary>
        public string MarkInventoryMenuText
        {
            get { return MarkMenuText(selectedNode?.Type); }
        }

        /// <summary>Seçili elle açılmış klasörü işaretleme diyaloğunu açar.</summary>
        public System.Windows.Input.ICommand MarkAsInventoryCommand { get; }

        /// <summary>"Jig olarak işaretle" metni.</summary>
        public static string MarkMenuText(TypeDefinition? type)
        {
            return string.Format(Resources.Inv_MarkAs, type?.Name ?? string.Empty);
        }

        private void OpenMarkInventory()
        {
            if (selectedNode == null || !selectedNode.IsUnmarkedInventory || selectedNode.Type == null)
            {
                return;
            }

            var type = selectedNode.Type;
            newInventoryType = type;
            markInventoryFolder = selectedNode.Path;
            IsInventoryMarkMode = true;
            var suggestion = InventoryService.SuggestFromFolderName(type, Path.GetFileName(markInventoryFolder));
            InventorySubTypes.Clear();
            foreach (var subType in type.SubTypes)
            {
                InventorySubTypes.Add(subType);
            }

            InventoryStatuses.Clear();
            foreach (var status in type.Statuses.Concat(type.SideStatuses))
            {
                InventoryStatuses.Add(status.Name);
            }

            NewInventoryNumber = suggestion.Item1;
            NewInventoryName = suggestion.Item2;
            newInventoryValues.Clear();
            newInventorySubType = string.Empty;
            NewInventorySubType = InventorySubTypes.FirstOrDefault() ?? string.Empty;
            BuildNewInventoryFields();
            NewInventoryStatus = InventoryStatuses.Contains(Resources.Inv_DefaultMarkStatus) ? Resources.Inv_DefaultMarkStatus : type.InitialStatus;
            NewInventoryNote = string.Empty;
            NewInventoryRequestDate = DateTime.Today;
            NewInventoryRequestDateText = DateTime.Today.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
            NewInventoryRequester = CurrentUser;
            NewInventoryTags = string.Empty;
            InventoryError = string.Empty;
            OnPropertyChanged(nameof(InventoryDialogTitle));
            OnPropertyChanged(nameof(InventoryNumberHint));
            OnPropertyChanged(nameof(InventoryNumberFormatText));
            OnPropertyChanged(nameof(NewInventoryNamePlaceholder));
            OnPropertyChanged(nameof(HasInventorySubTypes));
            IsInventoryDialogOpen = true;
        }

        /// <summary>Düzey seçenekleri (Genel; seçime göre proje ve stok).</summary>
        public ObservableCollection<LevelOption> InventoryLevels { get; } = new ObservableCollection<LevelOption>();

        /// <summary>Seçili düzey (kullanım yeri). Değişince arama kutusundaki yazı seçilenin numarası olur (Genel'de boş).</summary>
        public LevelOption? NewInventoryLevel
        {
            get { return newInventoryLevel; }
            set
            {
                if (SetProperty(ref newInventoryLevel, value))
                {
                    SetUsePlaceTextQuietly(value == null || value.Level == InventoryLevel.General ? string.Empty : value.Label);
                    OnPropertyChanged(nameof(UsePlaceSummary));
                }
            }
        }

        private string usePlaceText = string.Empty;
        private bool isUsePlaceOpen;

        /// <summary>
        /// Kullanım yeri arama kutusu. Boşsa yer Genel olur; yazınca uyan projeler (her zaman üstte) ve stoklar listelenir
        /// (numara, ad ya da stokun projesi içinde geçenler). Seçim listeden yapılır.
        /// </summary>
        public string UsePlaceText
        {
            get { return usePlaceText; }
            set
            {
                if (!SetProperty(ref usePlaceText, value ?? string.Empty))
                {
                    return;
                }

                var text = usePlaceText.Trim();
                UsePlaceMatches.Clear();
                if (text.Length == 0)
                {
                    var general = InventoryLevels.FirstOrDefault(o => o.Level == InventoryLevel.General);
                    if (!ReferenceEquals(newInventoryLevel, general))
                    {
                        newInventoryLevel = general;
                        OnPropertyChanged(nameof(NewInventoryLevel));
                        OnPropertyChanged(nameof(UsePlaceSummary));
                    }

                    IsUsePlaceOpen = false;
                    return;
                }

                foreach (var option in InventoryLevels.Where(o => o.Level == InventoryLevel.Project && o.Matches(text))
                    .Concat(InventoryLevels.Where(o => o.Level == InventoryLevel.Stock && o.Matches(text))).Take(40))
                {
                    UsePlaceMatches.Add(option);
                }

                IsUsePlaceOpen = UsePlaceMatches.Count > 0;
            }
        }

        /// <summary>Arama kutusunun altındaki liste: önce projeler, sonra stoklar.</summary>
        public ObservableCollection<LevelOption> UsePlaceMatches { get; } = new ObservableCollection<LevelOption>();

        /// <summary>Liste açık mı.</summary>
        public bool IsUsePlaceOpen
        {
            get { return isUsePlaceOpen; }
            set { SetProperty(ref isUsePlaceOpen, value); }
        }

        /// <summary>Seçili yerin özeti (stok adı · proje) ya da Genel açıklaması.</summary>
        public string UsePlaceSummary
        {
            get
            {
                if (newInventoryLevel == null)
                {
                    return string.Empty;
                }

                return newInventoryLevel.Level == InventoryLevel.General ? Resources.Inv_UsePlaceGeneral : newInventoryLevel.Summary;
            }
        }

        /// <summary>Listeden seçer: yer o olur, liste kapanır.</summary>
        public void ChooseUsePlace(LevelOption? option)
        {
            if (option != null)
            {
                newInventoryLevel = null;
                NewInventoryLevel = option;
            }

            IsUsePlaceOpen = false;
        }

        /// <summary>Kutudan çıkılırken listeden seçilmemiş yazı atılır; kutuda yine seçili yerin numarası görünür.</summary>
        public void RestoreUsePlaceText()
        {
            IsUsePlaceOpen = false;
            if (usePlaceText.Trim().Length == 0)
            {
                return;
            }

            SetUsePlaceTextQuietly(newInventoryLevel == null || newInventoryLevel.Level == InventoryLevel.General ? string.Empty : newInventoryLevel.Label);
        }

        // Yazıyı süzgeç çalıştırmadan değiştirir (seçim yapılınca kutuda numara görünsün diye).
        private void SetUsePlaceTextQuietly(string text)
        {
            usePlaceText = text;
            OnPropertyChanged(nameof(UsePlaceText));
        }

        /// <summary>Alt tür seçenekleri.</summary>
        public ObservableCollection<string> InventorySubTypes { get; } = new ObservableCollection<string>();

        /// <summary>Türün alt türü var mı (yoksa pencerede Alt tür satırı gizli; örn. yazılım).</summary>
        public bool HasInventorySubTypes
        {
            get { return InventorySubTypes.Count > 0; }
        }

        /// <summary>Girilen numara.</summary>
        public string NewInventoryNumber
        {
            get { return newInventoryNumber; }
            set { SetProperty(ref newInventoryNumber, value ?? string.Empty); }
        }

        /// <summary>Girilen tanım.</summary>
        public string NewInventoryName
        {
            get { return newInventoryName; }
            set { SetProperty(ref newInventoryName, value ?? string.Empty); }
        }

        /// <summary>Seçilen alt tür; değişince türe özel alanlar o alt türe göre yeniden kurulur (girilenler kaybolmaz).</summary>
        public string NewInventorySubType
        {
            get { return newInventorySubType; }
            set
            {
                // Seçenekler yenilenirken açılır kutu boş yazar; yok sayılır.
                if (value != null && SetProperty(ref newInventorySubType, value))
                {
                    BuildNewInventoryFields();
                }
            }
        }

        private readonly System.Collections.Generic.Dictionary<string, string> newInventoryValues = new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Yeni kayıtta türe özel alanlar (alt türe göre: Adet, Malzeme, Tork …).</summary>
        public ObservableCollection<FieldInput> NewInventoryFields { get; } = new ObservableCollection<FieldInput>();

        /// <summary>Yeni kayıtta alan var mı.</summary>
        public bool HasNewInventoryFields
        {
            get { return NewInventoryFields.Count > 0; }
        }

        /// <summary>Alan bölümünün başlığı: "Özellikler · Mekanik".</summary>
        public string NewInventoryFieldsHeader
        {
            get { return FieldsHeader(newInventorySubType); }
        }

        /// <summary>"Özellikler" ya da "Özellikler · alt tür".</summary>
        public static string FieldsHeader(string subType)
        {
            return string.IsNullOrEmpty(subType) ? Resources.Fields_Header : string.Format(Resources.Fields_HeaderSub, subType);
        }

        private void BuildNewInventoryFields()
        {
            foreach (var input in NewInventoryFields)
            {
                newInventoryValues[input.Key] = input.Value;
            }

            NewInventoryFields.Clear();
            if (newInventoryType != null)
            {
                foreach (var field in newInventoryType.FieldsFor(newInventorySubType))
                {
                    string value;
                    NewInventoryFields.Add(new FieldInput(field, newInventoryValues.TryGetValue(field.Key, out value) ? value : string.Empty, newInventorySubType));
                }
            }

            OnPropertyChanged(nameof(HasNewInventoryFields));
            OnPropertyChanged(nameof(NewInventoryFieldsHeader));
        }

        private DateTime? newInventoryRequestDate = DateTime.Today;
        private string newInventoryRequester = string.Empty;

        /// <summary>Talep tarihi (ilk durum olayının tarihi); varsayılan bugün.</summary>
        public DateTime? NewInventoryRequestDate
        {
            get { return newInventoryRequestDate; }
            set
            {
                if (SetProperty(ref newInventoryRequestDate, value) && value.HasValue && ParseDay(newInventoryRequestDateText) != value.Value.Date)
                {
                    newInventoryRequestDateText = value.Value.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    OnPropertyChanged(nameof(NewInventoryRequestDateText));
                }
            }
        }

        private string newInventoryRequestDateText = DateTime.Today.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);

        /// <summary>Talep tarihi, elle yazıldığı gibi (<c>12.10.2026</c>; <c>12.10.26</c>, <c>2026-10-12</c> de olur). Geçersizse oluştururken uyarılır.</summary>
        public string NewInventoryRequestDateText
        {
            get { return newInventoryRequestDateText; }
            set
            {
                if (SetProperty(ref newInventoryRequestDateText, value ?? string.Empty))
                {
                    var day = ParseDay(newInventoryRequestDateText);
                    if (day.HasValue)
                    {
                        newInventoryRequestDate = day;
                        OnPropertyChanged(nameof(NewInventoryRequestDate));
                    }
                }
            }
        }

        /// <summary>Gün metnini okur (gg.aa.yyyy, g.a.yyyy, gg.aa.yy, yyyy-aa-gg); okunamazsa <c>null</c>.</summary>
        public static DateTime? ParseDay(string text)
        {
            DateTime value;
            var formats = new[] { "dd.MM.yyyy", "d.M.yyyy", "dd.MM.yy", "d.M.yy", "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy" };
            return DateTime.TryParseExact((text ?? string.Empty).Trim(), formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out value) ? value.Date : (DateTime?)null;
        }

        /// <summary>Yeni kayıtta Tanım kutusunun ipucu, türe göre.</summary>
        public string NewInventoryNamePlaceholder
        {
            get { return NamePlaceholder(newInventoryType?.Key); }
        }

        /// <summary>Talep eden (ilk durum olayının kişisi); varsayılan bu bilgisayarın kullanıcısı.</summary>
        public string NewInventoryRequester
        {
            get { return newInventoryRequester; }
            set { SetProperty(ref newInventoryRequester, value ?? string.Empty); }
        }

        private string newInventoryTags = string.Empty;

        /// <summary>Yeni kaydın etiketleri, kutuda yazıldığı gibi: <c>#SATIMO #faz_kararli</c>.</summary>
        public string NewInventoryTags
        {
            get { return newInventoryTags; }
            set { SetProperty(ref newInventoryTags, value ?? string.Empty); }
        }

        /// <summary>Girilen not.</summary>
        public string NewInventoryNote
        {
            get { return newInventoryNote; }
            set { SetProperty(ref newInventoryNote, value ?? string.Empty); }
        }

        /// <summary>Kabul edilen numara biçimleri (örnekle).</summary>
        public string InventoryNumberHint
        {
            get
            {
                if (newInventoryType == null)
                {
                    return string.Empty;
                }

                // Yalnız ilk (güncel) biçim gösterilir; eski biçimler (JIG-, TG-) geçerli kalır ama önerilmez.
                return newInventoryType.NumberFormats.Count == 0 ? string.Empty : NumberPattern.Example(newInventoryType.NumberFormats[0].Pattern);
            }
        }

        /// <summary>Numara kutusunun yanındaki biçim yazısı: "Biçim: JT-0000-0000" (türe göre).</summary>
        public string InventoryNumberFormatText
        {
            get { return InventoryNumberHint.Length == 0 ? string.Empty : string.Format(Resources.Inv_NumberFormat, InventoryNumberHint); }
        }

        /// <summary>Diyalogdaki hata; boşsa gizlidir.</summary>
        public string InventoryError
        {
            get { return inventoryError; }
            private set { SetProperty(ref inventoryError, value); }
        }

        private bool isAddingSubType;
        private string newSubTypeText = string.Empty;

        /// <summary>Ekleme penceresinde "yeni alt tür" kutusu açık mı.</summary>
        public bool IsAddingSubType
        {
            get { return isAddingSubType; }
            set
            {
                if (SetProperty(ref isAddingSubType, value) && !value)
                {
                    NewSubTypeText = string.Empty;
                }
            }
        }

        /// <summary>Yazılan yeni alt tür adı.</summary>
        public string NewSubTypeText
        {
            get { return newSubTypeText; }
            set { SetProperty(ref newSubTypeText, value ?? string.Empty); }
        }

        /// <summary>
        /// Yazılan alt türü seçili türün listesine kalıcı ekler (tür dosyasına yazılır) ve seçer. Listede zaten varsa
        /// (büyük/küçük harf duyarsız) yalnız seçer. Boşsa bir şey yapmaz.
        /// </summary>
        public bool AddSubType()
        {
            var name = string.Join(" ", NewSubTypeText.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
            var type = newInventoryType;
            if (name.Length == 0 || type == null)
            {
                return false;
            }

            // "satimo" = "SATIMO" (i/I) ve "İzolatör" = "izolatör" (Türkçe İ/i) ikisi de aynı sayılır.
            var turkish = System.Globalization.CultureInfo.GetCultureInfo("tr-TR").CompareInfo;
            var existing = type.SubTypes.FirstOrDefault(s => string.Equals(s, name, StringComparison.OrdinalIgnoreCase)
                || turkish.Compare(s, name, System.Globalization.CompareOptions.IgnoreCase) == 0);
            if (existing == null)
            {
                type.SubTypes.Add(name);
                SaveTypes();
                InventorySubTypes.Add(name);
                OnPropertyChanged(nameof(HasInventorySubTypes));
                existing = name;
            }

            NewInventorySubType = existing;
            IsAddingSubType = false;
            return true;
        }

        /// <summary>Ekleme penceresinde seçilebilen türler (Mekanik jig, Kablaj, Yazılım …).</summary>
        public ObservableCollection<TypeDefinition> InventoryTypeOptions { get; } = new ObservableCollection<TypeDefinition>();

        /// <summary>
        /// Ekleme penceresinde seçili tür. Değişince alt tür listesi, numara ipucu ve tanım ipucu o türe göre yenilenir;
        /// yazılan tanım, numara, not ve etiket korunur.
        /// </summary>
        public TypeDefinition? InventoryTypeChoice
        {
            get { return newInventoryType; }
            set
            {
                // Seçenekler yenilenirken açılır kutu boş yazar; yok sayılır.
                if (value == null || ReferenceEquals(value, newInventoryType))
                {
                    return;
                }

                newInventoryType = value;
                InventorySubTypes.Clear();
                foreach (var subType in value.SubTypes)
                {
                    InventorySubTypes.Add(subType);
                }

                newInventoryValues.Clear();
                newInventorySubType = string.Empty;
                NewInventorySubType = InventorySubTypes.FirstOrDefault() ?? string.Empty;
                OnPropertyChanged(nameof(NewInventorySubType));
                BuildNewInventoryFields();
                OnPropertyChanged();
                OnPropertyChanged(nameof(InventoryNumberHint));
                OnPropertyChanged(nameof(InventoryNumberFormatText));
                OnPropertyChanged(nameof(NewInventoryNamePlaceholder));
                OnPropertyChanged(nameof(HasInventorySubTypes));
            }
        }

        // Kullanım yeri listesi: Genel, bütün projeler, bütün stoklar. Varsayılan ağaçta seçili olan (stok > proje > Genel).
        private void BuildUsePlaces()
        {
            InventoryLevels.Clear();
            var general = new LevelOption(Resources.Inv_LevelGeneral, InventoryLevel.General, string.Empty, Resources.Inv_UsePlaceGeneral);
            InventoryLevels.Add(general);
            var projects = Nodes.Where(n => n.Kind == FolderKind.Project).OrderBy(n => n.Title, StringComparer.CurrentCultureIgnoreCase).ToList();
            foreach (var project in projects)
            {
                InventoryLevels.Add(new LevelOption(Path.GetFileName(project.Path), InventoryLevel.Project, project.Path, string.Empty));
            }

            foreach (var stock in projects.SelectMany(p => p.Children).Where(c => c.Kind == FolderKind.Stock).OrderBy(c => c.Title, StringComparer.CurrentCultureIgnoreCase))
            {
                var info = JsonFile.TryRead<StockInfo>(TrackingFiles.StockFile(stock.Path));
                InventoryLevels.Add(new LevelOption(stock.Title, InventoryLevel.Stock, stock.Path, info?.Name ?? string.Empty, Path.GetFileName(Path.GetDirectoryName(stock.Path) ?? string.Empty)));
            }

            LevelOption? chosen = null;
            if (selectedNode != null && selectedNode.Kind == FolderKind.Stock)
            {
                chosen = InventoryLevels.FirstOrDefault(o => o.Level == InventoryLevel.Stock && string.Equals(o.Owner, selectedNode.Path, StringComparison.OrdinalIgnoreCase));
            }

            var projectFolder = SelectedProjectFolder();
            if (chosen == null && projectFolder.Length > 0)
            {
                chosen = InventoryLevels.FirstOrDefault(o => o.Level == InventoryLevel.Project && string.Equals(o.Owner, projectFolder, StringComparison.OrdinalIgnoreCase));
            }

            newInventoryLevel = null;
            NewInventoryLevel = chosen ?? general;
            UsePlaceMatches.Clear();
            IsUsePlaceOpen = false;
        }

        /// <summary>Ortak ekleme penceresini açar: tür son seçilen (ilk açılışta listenin ilki), kullanım yeri ağaçtaki seçim.</summary>
        public void OpenAddTool()
        {
            var first = types.InventoryTypes.FirstOrDefault();
            if (first == null)
            {
                return;
            }

            var last = lastToolTypeKey.Length > 0 ? types.InventoryTypes.FirstOrDefault(t => string.Equals(t.Key, lastToolTypeKey, StringComparison.OrdinalIgnoreCase)) : null;
            OpenNewInventory(last ?? first);
        }

        private string lastToolTypeKey = string.Empty;

        /// <summary>Verilen tür için yeni kayıt diyaloğunu açar; kullanım yeri ağaçtaki seçime göre gelir.</summary>
        public void OpenNewInventory(TypeDefinition type)
        {
            if (!HasRoot)
            {
                Status = Resources.Status_SelectRootFirst;
                return;
            }

            IsInventoryMarkMode = false;
            IsAddingSubType = false;
            BuildUsePlaces();
            InventoryTypeOptions.Clear();
            // Sıra: Mekanik jig, Kablaj, Yazılım, Cihaz, Diğer; kullanıcının eklediği türler sonda.
            var order = new[] { "jig", "cable", "software", TypeSet.EquipmentKey, TypeSet.OtherKey };
            foreach (var option in types.InventoryTypes.OrderBy(t => { var i = Array.IndexOf(order, t.Key); return i < 0 ? order.Length : i; }))
            {
                InventoryTypeOptions.Add(option);
            }

            NewInventoryNumber = string.Empty;
            NewInventoryName = string.Empty;
            newInventoryValues.Clear();
            newInventoryType = null;
            InventoryTypeChoice = InventoryTypeOptions.FirstOrDefault(t => string.Equals(t.Key, type.Key, StringComparison.OrdinalIgnoreCase)) ?? type;
            NewInventoryNote = string.Empty;
            NewInventoryRequestDate = DateTime.Today;
            NewInventoryRequestDateText = DateTime.Today.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture);
            NewInventoryRequester = CurrentUser;
            NewInventoryTags = string.Empty;
            InventoryError = string.Empty;
            OnPropertyChanged(nameof(InventoryDialogTitle));
            OnPropertyChanged(nameof(InventoryNumberHint));
            OnPropertyChanged(nameof(InventoryNumberFormatText));
            OnPropertyChanged(nameof(NewInventoryNamePlaceholder));
            OnPropertyChanged(nameof(HasInventorySubTypes));
            IsInventoryDialogOpen = true;
        }

        /// <summary>Kaydı açar. Başarısızsa <c>false</c> döner ve hata metnini doldurur; çağıran diyaloğu yeniden açar.</summary>
        public bool ConfirmNewInventory()
        {
            if (newInventoryType == null || (!isInventoryMarkMode && newInventoryLevel == null))
            {
                return true;
            }

            // Elle yazılan talep tarihi denetlenir: okunamazsa ya da ileri bir günse kayıt açılmaz.
            if (!isInventoryMarkMode)
            {
                var day = ParseDay(NewInventoryRequestDateText);
                if (!day.HasValue || day.Value > DateTime.Today)
                {
                    InventoryError = day.HasValue ? Resources.Date_Future : string.Format(Resources.Date_Invalid, NewInventoryRequestDateText);
                    return false;
                }

                NewInventoryRequestDate = day;
            }

            var result = isInventoryMarkMode
                ? InventoryService.Mark(rootPath, newInventoryType, markInventoryFolder, NewInventoryNumber, NewInventoryName, NewInventorySubType, NewInventoryStatus, CurrentUser, NewInventoryNote)
                : InventoryService.Create(rootPath, newInventoryType, newInventoryLevel!.Level, newInventoryLevel.Owner,
                    NewInventoryNumber, NewInventoryName, NewInventorySubType, NewInventoryNote,
                    NewInventoryRequester.Trim().Length > 0 ? NewInventoryRequester.Trim() : CurrentUser, NewInventoryRequestDate);
            if (!result.Succeeded)
            {
                InventoryError = result.Error == CreateError.NumberFormat
                    ? string.Format(Resources.Error_StockNumberFormat, InventoryNumberHint)
                    : ErrorText(result);
                return false;
            }

            // Türe özel alanlar: kayıt açıldıktan sonra kayda ve notun YAML başlığına yazılır.
            foreach (var input in NewInventoryFields)
            {
                newInventoryValues[input.Key] = input.Value;
            }

            var newTags = MarkdownEditing.ParseTags(NewInventoryTags);
            if (NewInventoryFields.Any(i => i.Value.Trim().Length > 0) || newTags.Count > 0)
            {
                var fieldsError = RecordEdit.EditInventory(result.Folder, NewInventoryName, NewInventorySubType, NewInventoryNote, newInventoryValues, newTags);
                if (fieldsError.Length == 0)
                {
                    WriteFieldsToNote(result.Folder, newInventoryType, NewInventoryName, NewInventorySubType, newInventoryValues, newTags);
                }
                else
                {
                    Status = string.Format(Resources.Error_Io, fieldsError);
                }
            }

            if (!isInventoryMarkMode)
            {
                lastToolTypeKey = newInventoryType.Key;
            }

            Refresh();
            ShowInventory(result.Folder);
            Done(string.Format(Resources.Inv_Created, result.Folder));

            // Stoka özel araç: stok notuna tek satır bilgi.
            if (!isInventoryMarkMode && newInventoryLevel!.Level == InventoryLevel.Stock)
            {
                WriteUsedLine(newInventoryLevel.Owner, NewInventoryNumber.Trim().ToUpperInvariant(), true);
            }

            return true;
        }

        // Envanter listesi (tür / bölüm) için bağ bilgisi: stok → proje, kayıt → bağlayan stoklar (stok.json). Başka düğümde boş.
        private InventoryLinks InventoryLinksFor(TreeNodeViewModel? node)
        {
            var links = new InventoryLinks();
            if (node == null || (node.Kind != FolderKind.InventoryType && node.Kind != FolderKind.InventoryGroup))
            {
                return links;
            }

            foreach (var project in Nodes.Where(n => n.Kind == FolderKind.Project))
            {
                var folder = Path.GetFileName(project.Path);
                foreach (var stock in project.Children.Where(c => c.Kind == FolderKind.Stock))
                {
                    links.StockProject[stock.Title] = folder;
                    var info = JsonFile.TryRead<StockInfo>(TrackingFiles.StockFile(stock.Path));
                    foreach (var number in info?.Inventory ?? new List<string>())
                    {
                        List<string> list;
                        if (!links.LinkedStocks.TryGetValue(number, out list))
                        {
                            list = new List<string>();
                            links.LinkedStocks[number] = list;
                        }

                        if (!list.Contains(stock.Title, StringComparer.OrdinalIgnoreCase))
                        {
                            list.Add(stock.Title);
                        }
                    }
                }
            }

            return links;
        }

        /// <summary>Sol listede "Test yardımcı araçları" başlığının altındaki türler (bölüm düğümü ağaçta gösterilmez; 25.11.2026).</summary>
        public IEnumerable<TreeNodeViewModel> InventoryTypeNodes
        {
            get { return InventoryNodes.Count > 0 ? (IEnumerable<TreeNodeViewModel>)InventoryNodes[0].Children : new TreeNodeViewModel[0]; }
        }

        /// <summary>"Test yardımcı araçları" başlığı: bütün araçların listesi (bölüm düğümü) açılır.</summary>
        public void ShowAllTools()
        {
            if (InventoryNodes.Count == 0)
            {
                return;
            }

            if (selectedNode != null && !ReferenceEquals(selectedNode, InventoryNodes[0]))
            {
                selectedNode.IsSelected = false;
            }

            SelectedNode = InventoryNodes[0];
        }

        /// <summary>Kaydı bulur ve sayfasını açar (kayıtlar ağaçta gizli; bkz. <see cref="TreeNodeViewModel.HiddenItems"/>).</summary>
        public void ShowInventory(string folder)
        {
            foreach (var group in Nodes.Where(n => n.Kind == FolderKind.InventoryGroup))
            {
                group.IsExpanded = true;
            }

            SelectNodeByPath(folder);
        }

        /// <summary>
        /// Seçili stoka bağlanabilecek kayıtlar: türün genel ve proje düzeyindeki kayıtlarından henüz bağlı olmayanlar.
        /// </summary>
        public List<InventoryItem> LinkCandidates(TypeDefinition type)
        {
            var stock = selectedNode;
            if (stock == null || stock.Kind != FolderKind.Stock)
            {
                return new List<InventoryItem>();
            }

            var info = JsonFile.TryRead<StockInfo>(TrackingFiles.StockFile(stock.Path));
            var links = info?.Inventory ?? new List<string>();
            return inventoryItems
                .Where(i => i.Level != InventoryLevel.Stock
                    && string.Equals(i.Record.Type, type.Key, StringComparison.OrdinalIgnoreCase)
                    && !links.Contains(i.Record.Number, StringComparer.OrdinalIgnoreCase))
                .OrderBy(i => i.Level)
                .ThenBy(i => i.Record.Number, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>Seçili stoka kaydı bağlar ya da bağı kaldırır; kaydın klasörüne dokunulmaz.</summary>
        public void SetStockLink(string number, bool linked)
        {
            var stock = selectedNode;
            if (stock == null || stock.Kind != FolderKind.Stock)
            {
                return;
            }

            if (!InventoryService.SetStockLink(stock.Path, number, linked))
            {
                Status = Resources.StockInv_LinkFailed;
                return;
            }

            Status = string.Format(linked ? Resources.StockInv_Linked : Resources.StockInv_Unlinked, number, stock.Title);
            WriteUsedLine(stock.Path, number, linked);
            Detail.Reload();
        }

        #region Kullanan stoklar

        private bool isLinkingStock;

        /// <summary>Kayıt sayfasında aracı kullanan stoklar: klasörü içinde olan stok ve stok.json'da bağı olanlar.</summary>
        public ObservableCollection<UsingStockRow> UsingStocks { get; } = new ObservableCollection<UsingStockRow>();

        /// <summary>Kart başlığındaki sayı: "· 3".</summary>
        public string UsingStockCountText
        {
            get { return "· " + UsingStocks.Count.ToString(System.Globalization.CultureInfo.CurrentCulture); }
        }

        /// <summary>Hiçbir stok kullanmıyor mu (kartta "Henüz hiçbir stoka bağlı değil.").</summary>
        public bool HasNoUsingStocks
        {
            get { return UsingStocks.Count == 0; }
        }

        /// <summary>"+ Stoka bağla" seçenekleri: henüz kullanmayan stoklar (numara · ad).</summary>
        public ObservableCollection<LevelOption> StockLinkOptions { get; } = new ObservableCollection<LevelOption>();

        /// <summary>Stok seçme kutusu açık mı.</summary>
        public bool IsLinkingStock
        {
            get { return isLinkingStock; }
            set { SetProperty(ref isLinkingStock, value); }
        }

        /// <summary>Kutudan seçilen stok: seçilince araç o stoka bağlanır ve kutu kapanır.</summary>
        public LevelOption? StockLinkChoice
        {
            get { return null; }
            set
            {
                if (value != null && LinkShownToStock(value.Owner))
                {
                    IsLinkingStock = false;
                }

                OnPropertyChanged();
            }
        }

        // Ağaçtaki bütün stoklar (projelerin altındakiler ve kökteki stoklar).
        private IEnumerable<TreeNodeViewModel> AllStockNodes()
        {
            return Nodes.Where(n => n.Kind == FolderKind.Stock)
                .Concat(Nodes.Where(n => n.Kind == FolderKind.Project).SelectMany(p => p.Children).Where(c => c.Kind == FolderKind.Stock))
                .OrderBy(n => n.Title, StringComparer.CurrentCultureIgnoreCase);
        }

        /// <summary>Gösterilen kaydı kullanan stokları ve bağlanabilecek stokları yeniden okur.</summary>
        public void FillUsingStocks()
        {
            UsingStocks.Clear();
            StockLinkOptions.Clear();
            IsLinkingStock = false;
            var shown = Inventory.Item;
            if (shown != null)
            {
                foreach (var stock in AllStockNodes())
                {
                    var info = JsonFile.TryRead<StockInfo>(TrackingFiles.StockFile(stock.Path));
                    var name = info?.Name ?? string.Empty;
                    var isOwner = shown.Level == InventoryLevel.Stock
                        && shown.Folder.StartsWith(stock.Path.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase);
                    var isLinked = info != null && info.Inventory.Contains(shown.Record.Number, StringComparer.OrdinalIgnoreCase);
                    if (isOwner || isLinked)
                    {
                        UsingStocks.Add(new UsingStockRow(stock.Title, name, stock.Path, isOwner));
                    }
                    else
                    {
                        StockLinkOptions.Add(new LevelOption(stock.Title, InventoryLevel.Stock, stock.Path, name));
                    }
                }

                // Klasörü içinde olan stok en üstte.
                var owner = UsingStocks.FirstOrDefault(r => r.IsOwner);
                if (owner != null && UsingStocks.IndexOf(owner) > 0)
                {
                    UsingStocks.Move(UsingStocks.IndexOf(owner), 0);
                }
            }

            OnPropertyChanged(nameof(UsingStockCountText));
            OnPropertyChanged(nameof(HasNoUsingStocks));
        }

        // Stok notunun "## Kullanılanlar" bölümünde aracın tek satırını yazar ya da kaldırır:
        // "- KB-0001 · Kablaj · RF set (stoka özel) · 20.11.2026". Notun geri kalanına dokunulmaz.
        private void WriteUsedLine(string stockPath, string number, bool linked)
        {
            var note = Pusula.Core.Notes.NoteFile.Find(stockPath, Path.GetFileName(stockPath.TrimEnd('\\')));
            var text = string.Empty;
            if (linked)
            {
                var item = inventoryItems.FirstOrDefault(i => string.Equals(i.Record.Number, number, StringComparison.OrdinalIgnoreCase));
                if (item == null)
                {
                    return;
                }

                var type = types.InventoryTypes.FirstOrDefault(x => string.Equals(x.Key, item.Record.Type, StringComparison.OrdinalIgnoreCase));
                var name = item.Record.Name + (item.Level == InventoryLevel.Stock ? " " + Resources.Used_OwnSuffix : string.Empty);
                text = string.Join(" · ", new[] { type?.Name ?? item.Record.Type, name, DateTime.Today.ToString("dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture) });
            }

            var error = Pusula.Core.Notes.UsedList.Set(note, number, text);
            if (error.Length > 0)
            {
                Status = string.Format(Resources.Error_Io, error);
            }
        }

        // Stoka özel araç takipten çıkınca / silinince stok notundaki satırı da kalkar (stok klasörü, numara); değilse boş.
        private Tuple<string, string>? OwnedToolLine(string folder)
        {
            var item = inventoryItems.FirstOrDefault(i => string.Equals(i.Folder, folder, StringComparison.OrdinalIgnoreCase));
            if (item == null || item.Level != InventoryLevel.Stock)
            {
                return null;
            }

            var stock = AllStockNodes().FirstOrDefault(s => folder.StartsWith(s.Path.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase));
            return stock == null ? null : Tuple.Create(stock.Path, item.Record.Number);
        }

        private void RemoveOwnedToolLine(Tuple<string, string>? owned)
        {
            if (owned != null)
            {
                WriteUsedLine(owned.Item1, owned.Item2, false);
            }
        }

        // Araç adı değişince stok notlarındaki "## Kullanılanlar" satırının adı da güncellenir (tarih ve eklenenler kalır).
        private void RenameUsedLines(string folder, string oldName)
        {
            var record = JsonFile.TryRead<InventoryRecord>(InventoryService.RecordFile(folder));
            if (record == null || oldName.Length == 0 || string.Equals(record.Name, oldName, StringComparison.Ordinal))
            {
                return;
            }

            var typeName = types.InventoryTypes.FirstOrDefault(x => string.Equals(x.Key, record.Type, StringComparison.OrdinalIgnoreCase))?.Name ?? record.Type;
            RenameUsedLine(record.Number, typeName + " · " + oldName, typeName + " · " + record.Name);
        }

        // Tür dosyası yüklendiğindeki tür adları (tür anahtarı → ad); tür adı değişince eski satırlar bununla bulunur.
        private Dictionary<string, string> loadedTypeNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private static Dictionary<string, string> TypeNames(TypeSet set)
        {
            return set.InventoryTypes.GroupBy(x => x.Key, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First().Name, StringComparer.OrdinalIgnoreCase);
        }

        // Türler penceresinde tür adı değiştiyse o türdeki araçların "## Kullanılanlar" satırları da yeni adı alır.
        private void RenameUsedTypeNames()
        {
            if (rootPath.Length == 0)
            {
                return;
            }

            var current = TypeNames(TypeStore.LoadOrCreate(rootPath));
            foreach (var item in inventoryItems)
            {
                if (loadedTypeNames.TryGetValue(item.Record.Type, out var oldType) && current.TryGetValue(item.Record.Type, out var newType)
                    && !string.Equals(oldType, newType, StringComparison.Ordinal))
                {
                    RenameUsedLine(item.Record.Number, oldType + " · " + item.Record.Name, newType + " · " + item.Record.Name);
                }
            }
        }

        // Tüm stok notlarında aracın üretilmiş satır başını değiştirir ("stoka özel" ekiyle ve eksiz).
        private void RenameUsedLine(string number, string oldHead, string newHead)
        {
            foreach (var stock in AllStockNodes().ToList())
            {
                var note = Pusula.Core.Notes.NoteFile.Find(stock.Path, stock.Title);
                foreach (var suffix in new[] { " " + Resources.Used_OwnSuffix, string.Empty })
                {
                    var error = Pusula.Core.Notes.UsedList.Rename(note, number, oldHead + suffix, newHead + suffix);
                    if (error.Length > 0)
                    {
                        Status = string.Format(Resources.Error_Io, error);
                    }
                }
            }
        }

        // Gösterilen kaydı stoka bağlar (stok.json); kaydın klasörüne dokunulmaz.
        private bool LinkShownToStock(string stockPath)
        {
            var shown = Inventory.Item;
            if (shown == null || stockPath.Length == 0)
            {
                return false;
            }

            if (!InventoryService.SetStockLink(stockPath, shown.Record.Number, true))
            {
                Status = Resources.StockInv_LinkFailed;
                return false;
            }

            Status = string.Format(Resources.StockInv_Linked, shown.Record.Number, Path.GetFileName(stockPath));
            WriteUsedLine(stockPath, shown.Record.Number, true);
            FillUsingStocks();
            return true;
        }

        /// <summary>
        /// Satırdaki "Bağı kaldır": ilk tıklamada onay ister (satır "Kaldır?" olur), ikincide stok.json'daki bağı siler.
        /// Klasörü stokun içinde olan araçta bir şey yapmaz. Aracın klasörüne ve stoka dokunulmaz.
        /// </summary>
        public bool UnlinkUsingStock(UsingStockRow row)
        {
            var shown = Inventory.Item;
            if (shown == null || row == null || row.IsOwner)
            {
                return false;
            }

            if (!row.IsConfirming)
            {
                foreach (var other in UsingStocks)
                {
                    other.IsConfirming = false;
                }

                row.IsConfirming = true;
                return false;
            }

            if (!InventoryService.SetStockLink(row.Path, shown.Record.Number, false))
            {
                Status = Resources.StockInv_LinkFailed;
                return false;
            }

            Status = string.Format(Resources.StockInv_Unlinked, shown.Record.Number, row.Number);
            WriteUsedLine(row.Path, shown.Record.Number, false);
            FillUsingStocks();
            return true;
        }

        #endregion

        /// <summary>Seçili stokun notunu (<c>&lt;stok no&gt;.md</c>) oluşturur ve açar; varsa yalnızca açar.</summary>
        public void CreateStockNote()
        {
            var stock = selectedNode;
            if (stock == null || stock.Kind != FolderKind.Stock)
            {
                return;
            }

            var info = JsonFile.TryRead<StockInfo>(TrackingFiles.StockFile(stock.Path)) ?? new StockInfo { StockNo = stock.Title };
            var project = Path.GetFileName(Path.GetDirectoryName(stock.Path) ?? string.Empty);
            var note = Pusula.Core.Notes.StockCover.CreateNote(stock.Path, info, project);
            if (note.Length == 0)
            {
                Status = Resources.Inv_NoteFailed;
                return;
            }

            Detail.Reload();
            OpenNoteOrFolder(note, stock.Path);
        }

        /// <summary>Seçili kaydın notunu (<c>&lt;numara&gt;.md</c>) oluşturur ve açar; varsa yalnızca açar.</summary>
        public async System.Threading.Tasks.Task CreateInventoryNoteAsync()
        {
            var shown = Inventory.Item;
            if (shown == null)
            {
                return;
            }

            var note = InventoryService.CreateNote(shown.Folder, shown.Record);
            if (note.Length == 0)
            {
                Status = Resources.Inv_NoteFailed;
                return;
            }

            await Inventory.ReloadContentsAsync().ConfigureAwait(true);
            OpenNoteOrFolder(note, shown.Folder);
        }

        #endregion

        #region Durum olayı

        /// <summary>Durum değiştirme diyaloğu açık mı.</summary>
        public bool IsEventDialogOpen
        {
            get { return isEventDialogOpen; }
            set { SetDialogOpen(ref isEventDialogOpen, value); }
        }

        /// <summary>Diyalog başlığı ("Durum → Kullanımda").</summary>
        public string EventTitle
        {
            get { return string.Format(Resources.Inv_EventTitle, eventStatus); }
        }

        /// <summary>Olay tarihi.</summary>
        public DateTime EventDate
        {
            get { return eventDate; }
            set { SetProperty(ref eventDate, value); }
        }

        /// <summary>Olaydaki kişi.</summary>
        public string EventPerson
        {
            get { return eventPerson; }
            set { SetProperty(ref eventPerson, value ?? string.Empty); }
        }

        /// <summary>Olaydaki konum (boşsa önceki konum geçerli kalır).</summary>
        public string EventLocation
        {
            get { return eventLocation; }
            set { SetProperty(ref eventLocation, value ?? string.Empty); }
        }

        /// <summary>Olay notu.</summary>
        public string EventNote
        {
            get { return eventNote; }
            set { SetProperty(ref eventNote, value ?? string.Empty); }
        }

        /// <summary>Gösterilen kayıt için durum değiştirme diyaloğunu açar.</summary>
        public void AskInventoryEvent(string status)
        {
            if (Inventory.Item == null)
            {
                return;
            }

            eventStatus = status;
            OnPropertyChanged(nameof(EventTitle));
            EventDate = DateTime.Today;
            EventPerson = CurrentUser;
            EventLocation = string.Empty;
            EventNote = string.Empty;
            IsEventDialogOpen = true;
        }

        /// <summary>Olayı kayda yazar ve sayfayı yeniler.</summary>
        public void ConfirmInventoryEvent()
        {
            var shown = Inventory.Item;
            if (shown == null)
            {
                return;
            }

            var inventoryEvent = InventoryEvent.Create(eventStatus, EventDate, EventPerson, EventLocation, EventNote);
            if (!InventoryService.AddEvent(shown.Folder, inventoryEvent))
            {
                Status = string.Format(Resources.Error_Io, shown.Folder);
                return;
            }

            var folder = shown.Folder;
            Refresh();
            ShowInventory(folder);
            Done(string.Format(Resources.Status_StatusChanged, shown.Record.Number, eventStatus));
        }

        #endregion
    }
}

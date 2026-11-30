using System.Globalization;
using System.Resources;

namespace Pusula.Wpf.Properties
{
    /// <summary>
    /// Arayüz metinlerine tür güvenli erişim (<c>Resources.resx</c>).
    /// Komut satırı MSBuild'de de derlensin diye elle yazılmıştır; resx'e anahtar eklenince buraya da eklenir.
    /// </summary>
    public static class Resources
    {
        #region Altyapı

        private static ResourceManager? resourceManager;
        private static CultureInfo? resourceCulture;

        /// <summary>Bu sınıfın kullandığı <see cref="System.Resources.ResourceManager"/>.</summary>
        public static ResourceManager ResourceManager
        {
            get
            {
                if (resourceManager == null)
                {
                    resourceManager = new ResourceManager("Pusula.Wpf.Properties.Resources", typeof(Resources).Assembly);
                }

                return resourceManager;
            }
        }

        /// <summary>Tüm aramalarda kullanılacak kültürü değiştirir.</summary>
        public static CultureInfo? Culture
        {
            get { return resourceCulture; }
            set { resourceCulture = value; }
        }

        private static string Get(string name)
        {
            return ResourceManager.GetString(name, resourceCulture) ?? name;
        }

        #endregion
        #region Pencere

        /// <summary>Ana pencerenin başlık metni.</summary>
        public static string Window_Title { get { return Get("Window_Title"); } }

        #endregion

        #region Kök klasör

        /// <summary>Kök klasör alanı boşken görünen metin.</summary>
        public static string Root_Placeholder { get { return Get("Root_Placeholder"); } }

        /// <summary>Kök klasör seçme düğmesi.</summary>
        public static string Root_Browse { get { return Get("Root_Browse"); } }

        /// <summary>Klasör seçme penceresinin başlığı.</summary>
        public static string Root_DialogTitle { get { return Get("Root_DialogTitle"); } }

        #endregion

        #region Ağaç

        /// <summary>Ağaç bölümünün başlığı.</summary>
        public static string Tree_Header { get { return Get("Tree_Header"); } }

        /// <summary>Kök klasör seçilmemişken ağaç alanında görünen metin.</summary>
        public static string Tree_NoRoot { get { return Get("Tree_NoRoot"); } }

        /// <summary>Ekle düğmesinin ipucu.</summary>
        public static string Button_Add { get { return Get("Button_Add"); } }

        /// <summary>Yenile düğmesinin ipucu.</summary>
        public static string Button_Refresh { get { return Get("Button_Refresh"); } }

        /// <summary>Proje türünün adı.</summary>
        public static string Kind_Project { get { return Get("Kind_Project"); } }

        /// <summary>Stok türünün adı.</summary>
        public static string Kind_Stock { get { return Get("Kind_Stock"); } }

        /// <summary>İşaretsiz klasörün tür adı.</summary>
        public static string Kind_Plain { get { return Get("Kind_Plain"); } }

        #endregion

        #region Menü

        /// <summary>Yeni proje menü öğesi.</summary>
        public static string Menu_NewProject { get { return Get("Menu_NewProject"); } }

        /// <summary>Yeni stok menü öğesi (hedef proje yokken).</summary>
        public static string Menu_NewStock { get { return Get("Menu_NewStock"); } }

        /// <summary>Yeni stok menü öğesi; {0} hedef proje.</summary>
        public static string Menu_NewStockFor { get { return Get("Menu_NewStockFor"); } }

        /// <summary>Klasörü Windows Gezgini'nde açar.</summary>
        public static string Menu_OpenFolder { get { return Get("Menu_OpenFolder"); } }

        /// <summary>Yenile menü öğesi.</summary>
        public static string Menu_Refresh { get { return Get("Menu_Refresh"); } }

        /// <summary>Yeni proje kısayolu.</summary>
        public static string Gesture_NewProject { get { return Get("Gesture_NewProject"); } }

        /// <summary>Yeni stok kısayolu.</summary>
        public static string Gesture_NewStock { get { return Get("Gesture_NewStock"); } }

        #endregion

        #region İçerik

        /// <summary>Hiçbir düğüm seçilmemişken sağ panelin başlığı.</summary>
        public static string Content_EmptyTitle { get { return Get("Content_EmptyTitle"); } }

        /// <summary>Hiçbir düğüm seçilmemişken sağ panelde görünen ipucu.</summary>
        public static string Content_EmptyHint { get { return Get("Content_EmptyHint"); } }

        #endregion

        #region Diyalog

        /// <summary>Yeni proje diyaloğunun başlığı.</summary>
        public static string Dialog_NewProjectTitle { get { return Get("Dialog_NewProjectTitle"); } }

        /// <summary>Yeni stok diyaloğunun başlığı; {0} proje.</summary>
        public static string Dialog_NewStockTitleFor { get { return Get("Dialog_NewStockTitleFor"); } }

        /// <summary>Diyaloğun oluştur düğmesi.</summary>
        public static string Dialog_Create { get { return Get("Dialog_Create"); } }

        /// <summary>Diyaloğun vazgeç düğmesi.</summary>
        public static string Dialog_Cancel { get { return Get("Dialog_Cancel"); } }

        /// <summary>Proje numarası alanı.</summary>
        public static string Field_ProjectNo { get { return Get("Field_ProjectNo"); } }

        /// <summary>Proje adı alanı.</summary>
        public static string Field_ProjectName { get { return Get("Field_ProjectName"); } }

        /// <summary>Stok numarası alanı.</summary>
        public static string Field_StockNo { get { return Get("Field_StockNo"); } }

        /// <summary>Stok adı alanı (isteğe bağlı).</summary>
        public static string Field_StockName { get { return Get("Field_StockName"); } }

        #endregion

        #region Durum

        /// <summary>Kök seçilmeden yeni proje istenince.</summary>
        public static string Status_SelectRootFirst { get { return Get("Status_SelectRootFirst"); } }

        /// <summary>Proje seçilmeden yeni stok istenince.</summary>
        public static string Status_SelectProjectFirst { get { return Get("Status_SelectProjectFirst"); } }

        /// <summary>Proje oluşunca; {0} klasör yolu.</summary>
        public static string Status_ProjectCreated { get { return Get("Status_ProjectCreated"); } }

        /// <summary>Stok oluşunca; {0} klasör yolu.</summary>
        public static string Status_StockCreated { get { return Get("Status_StockCreated"); } }

        #endregion

        #region Hata

        /// <summary>Üst klasör yok.</summary>
        public static string Error_ParentMissing { get { return Get("Error_ParentMissing"); } }

        /// <summary>Numara boş.</summary>
        public static string Error_NumberEmpty { get { return Get("Error_NumberEmpty"); } }

        /// <summary>Ad boş.</summary>
        public static string Error_NameEmpty { get { return Get("Error_NameEmpty"); } }

        /// <summary>Geçersiz karakter.</summary>
        public static string Error_InvalidCharacters { get { return Get("Error_InvalidCharacters"); } }

        /// <summary>Klasör zaten var; {0} yol.</summary>
        public static string Error_AlreadyExists { get { return Get("Error_AlreadyExists"); } }

        /// <summary>Boş kutu yazısı: "örn. {0}".</summary>
        public static string Placeholder_Example { get { return Get("Placeholder_Example"); } }

        /// <summary>Yeni proje: kod kutusunun boşken yazısı.</summary>
        public static string Placeholder_ProjectNo { get { return Get("Placeholder_ProjectNo"); } }

        /// <summary>Yeni proje: ad kutusunun boşken yazısı.</summary>
        public static string Placeholder_ProjectName { get { return Get("Placeholder_ProjectName"); } }

        /// <summary>Yeni stok: tanım kutusunun boşken yazısı.</summary>
        public static string Placeholder_StockName { get { return Get("Placeholder_StockName"); } }

        /// <summary>Numara başka bir proje / stokta kullanılıyor; {0} o klasörün adı.</summary>
        public static string Error_NumberInUse { get { return Get("Error_NumberInUse"); } }

        /// <summary>Disk hatası; {0} sistem mesajı.</summary>
        public static string Error_Io { get { return Get("Error_Io"); } }

        #endregion

        #region Şablon

        /// <summary>Şablon seçimi alanı.</summary>
        public static string Field_Template { get { return Get("Field_Template"); } }

        /// <summary>Modül onay kutularının başlığı.</summary>
        public static string Field_Modules { get { return Get("Field_Modules"); } }

        /// <summary>Stokta zaten bulunan modülün etiketi.</summary>
        public static string Module_Exists { get { return Get("Module_Exists"); } }

        /// <summary>Modül ekle menü öğesi.</summary>
        public static string Menu_AddModules { get { return Get("Menu_AddModules"); } }

        /// <summary>Modül ekle diyaloğunun başlığı; {0} stok.</summary>
        public static string Dialog_AddModulesTitle { get { return Get("Dialog_AddModulesTitle"); } }

        /// <summary>Modül ekle diyaloğunun ekle düğmesi.</summary>
        public static string Dialog_Add { get { return Get("Dialog_Add"); } }

        /// <summary>Modül eklenince; {0} sayı, {1} stok.</summary>
        public static string Status_ModulesAdded { get { return Get("Status_ModulesAdded"); } }

        /// <summary>Hiç yeni modül işaretlenmeden ekle denince.</summary>
        public static string Status_NothingToAdd { get { return Get("Status_NothingToAdd"); } }

        /// <summary>Stok seçilmeden modül ekle istenince.</summary>
        public static string Status_SelectStockFirst { get { return Get("Status_SelectStockFirst"); } }

        /// <summary>Şablon düzenleyici kaydedilince.</summary>
        public static string Status_TemplatesSaved { get { return Get("Status_TemplatesSaved"); } }

        /// <summary>Şablon düzenleyiciyi açan düğme ve menü öğesi.</summary>
        public static string Button_EditTemplates { get { return Get("Button_EditTemplates"); } }

        #endregion

        #region Düzenleyici

        /// <summary>Şablon düzenleyici başlığı.</summary>
        public static string Editor_Title { get { return Get("Editor_Title"); } }

        /// <summary>Şablon dosyası bilgisi; {0} yol.</summary>
        public static string Editor_SharedNote { get { return Get("Editor_SharedNote"); } }

        /// <summary>Modül listesi başlığı.</summary>
        public static string Editor_Modules { get { return Get("Editor_Modules"); } }

        /// <summary>Modül adı alanı.</summary>
        public static string Editor_Name { get { return Get("Editor_Name"); } }

        /// <summary>Modül klasörü alanı (numara ve ad).</summary>
        public static string Editor_Folder { get { return Get("Editor_Folder"); } }

        /// <summary>Alt klasör ağacının başlığı.</summary>
        public static string Editor_SubFolders { get { return Get("Editor_SubFolders"); } }

        /// <summary>Modül klasörünün altına klasör ekler.</summary>
        public static string Editor_AddSubFolder { get { return Get("Editor_AddSubFolder"); } }

        /// <summary>Düğümün altına klasör ekler.</summary>
        public static string Editor_AddChild { get { return Get("Editor_AddChild"); } }

        /// <summary>Sil düğmesinin ipucu.</summary>
        public static string Editor_Delete { get { return Get("Editor_Delete"); } }

        /// <summary>Silme açıklaması.</summary>
        public static string Editor_DeleteHint { get { return Get("Editor_DeleteHint"); } }

        /// <summary>Şablon listesi başlığı.</summary>
        public static string Editor_Templates { get { return Get("Editor_Templates"); } }

        /// <summary>Şablon ekle düğmesi.</summary>
        public static string Editor_AddTemplate { get { return Get("Editor_AddTemplate"); } }

        /// <summary>Yeni şablonun varsayılan adı.</summary>
        public static string Editor_NewTemplate { get { return Get("Editor_NewTemplate"); } }

        /// <summary>Yeni klasörün varsayılan adı.</summary>
        public static string Editor_NewFolder { get { return Get("Editor_NewFolder"); } }

        /// <summary>Kaydet düğmesi.</summary>
        public static string Editor_Save { get { return Get("Editor_Save"); } }

        /// <summary>Boş modül adı.</summary>
        public static string Editor_ErrorModuleName { get { return Get("Editor_ErrorModuleName"); } }

        /// <summary>Geçersiz modül klasörü; {0} ad.</summary>
        public static string Editor_ErrorFolder { get { return Get("Editor_ErrorFolder"); } }

        /// <summary>Tekrarlı modül klasörü; {0} ad.</summary>
        public static string Editor_ErrorDuplicateFolder { get { return Get("Editor_ErrorDuplicateFolder"); } }

        /// <summary>Geçersiz alt klasör; {0} modül, {1} ad.</summary>
        public static string Editor_ErrorSubFolder { get { return Get("Editor_ErrorSubFolder"); } }

        /// <summary>Geçersiz şablon adı.</summary>
        public static string Editor_ErrorTemplateName { get { return Get("Editor_ErrorTemplateName"); } }

        /// <summary>Şablona modül ekleme düğmesi.</summary>
        public static string Editor_AddModule { get { return Get("Editor_AddModule"); } }

        /// <summary>Şablon silme düğmesi.</summary>
        public static string Editor_DeleteTemplate { get { return Get("Editor_DeleteTemplate"); } }

        /// <summary>Şablon seçili değilken.</summary>
        public static string Editor_SelectTemplate { get { return Get("Editor_SelectTemplate"); } }

        /// <summary>Modül düzenle düğmesinin ipucu.</summary>
        public static string Editor_EditModule { get { return Get("Editor_EditModule"); } }

        /// <summary>Modülü şablondan çıkaran düğmenin ipucu.</summary>
        public static string Editor_RemoveFromTemplate { get { return Get("Editor_RemoveFromTemplate"); } }

        /// <summary>Seçili modülün kullanım bilgisi; {0} ad, {1} sayı.</summary>
        public static string Editor_ModuleUsage { get { return Get("Editor_ModuleUsage"); } }

        /// <summary>Modülün alt klasör sayısı.</summary>
        public static string Editor_SubFolderCount { get { return Get("Editor_SubFolderCount"); } }

        /// <summary>Modül ekle menüsü boşken.</summary>
        public static string Editor_NoMoreModules { get { return Get("Editor_NoMoreModules"); } }

        /// <summary>Modül ekle menüsünün son öğesi.</summary>
        public static string Editor_CreateModule { get { return Get("Editor_CreateModule"); } }

        /// <summary>Modül penceresindeki alt klasör başlığı.</summary>
        public static string Editor_SubFoldersOptional { get { return Get("Editor_SubFoldersOptional"); } }

        #endregion

        #region Modül penceresi

        /// <summary>Yeni modül penceresinin başlığı.</summary>
        public static string ModuleDialog_NewTitle { get { return Get("ModuleDialog_NewTitle"); } }

        /// <summary>Modül düzenleme penceresinin başlığı.</summary>
        public static string ModuleDialog_EditTitle { get { return Get("ModuleDialog_EditTitle"); } }

        /// <summary>Oluşacak klasör adı; {0} klasör.</summary>
        public static string ModuleDialog_FolderPreview { get { return Get("ModuleDialog_FolderPreview"); } }

        /// <summary>Modül düzenlemesini uygulayan düğme.</summary>
        public static string ModuleDialog_Apply { get { return Get("ModuleDialog_Apply"); } }

        /// <summary>Modül penceresinin açıklaması.</summary>
        public static string ModuleDialog_Hint { get { return Get("ModuleDialog_Hint"); } }

        #endregion

        #region Özet

        /// <summary>Özet hesaplanırken.</summary>
        public static string Detail_Loading { get { return Get("Detail_Loading"); } }

        /// <summary>Başlıktaki "Birim bilgisi" düğmesi.</summary>
        public static string Header_UnitInfo { get { return Get("Header_UnitInfo"); } }

        /// <summary>"Birim bilgisi" düğmesinin ipucu.</summary>
        public static string Header_UnitInfoHint { get { return Get("Header_UnitInfoHint"); } }

        /// <summary>Başlıktaki "Klasör" düğmesi.</summary>
        public static string Header_Folder { get { return Get("Header_Folder"); } }

        /// <summary>"Klasör" düğmesinin ipucu.</summary>
        public static string Header_FolderHint { get { return Get("Header_FolderHint"); } }

        /// <summary>Şablon listesinde boş seçenek.</summary>
        public static string Template_None { get { return Get("Template_None"); } }

        /// <summary>Sol üstteki "Ana sayfa" düğmesi.</summary>
        public static string Home_Button { get { return Get("Home_Button"); } }

        /// <summary>Ana sayfa sekmesi: Günlük.</summary>
        public static string Home_TabJournal { get { return Get("Home_TabJournal"); } }

        /// <summary>Ana sayfa sekmesi: Yapılacaklar.</summary>
        public static string Home_TabTasks { get { return Get("Home_TabTasks"); } }

        /// <summary>Ana sayfa sekmesi: Kayıtlar.</summary>
        public static string Home_TabRecords { get { return Get("Home_TabRecords"); } }

        /// <summary>Günlük sekmesinin örnek olduğunu söyleyen not.</summary>
        public static string Home_JournalSample { get { return Get("Home_JournalSample"); } }

        /// <summary>Günlükte seçili aralıkta olay yokken.</summary>
        public static string Home_NoEvents { get { return Get("Home_NoEvents"); } }

        /// <summary>"Bugün".</summary>
        public static string Day_Today { get { return Get("Day_Today"); } }

        /// <summary>"Dün".</summary>
        public static string Day_Yesterday { get { return Get("Day_Yesterday"); } }

        /// <summary>Ana sayfa "İşlerim" başlığı.</summary>
        public static string Home_Tasks { get { return Get("Home_Tasks"); } }

        /// <summary>"{0} açık".</summary>
        public static string Home_TasksOpen { get { return Get("Home_TasksOpen"); } }

        /// <summary>"{0} geciken".</summary>
        public static string Home_TasksLate { get { return Get("Home_TasksLate"); } }

        /// <summary>Süzgeç: Bugün.</summary>
        public static string Home_RangeToday { get { return Get("Home_RangeToday"); } }

        /// <summary>Süzgeç: Bu hafta.</summary>
        public static string Home_RangeWeek { get { return Get("Home_RangeWeek"); } }

        /// <summary>Süzgeç: Bu ay.</summary>
        public static string Home_RangeMonth { get { return Get("Home_RangeMonth"); } }

        /// <summary>Süzgeç: Hepsi.</summary>
        public static string Home_RangeAll { get { return Get("Home_RangeAll"); } }

        /// <summary>Süzgeçte iş yokken.</summary>
        public static string Home_NoTasks { get { return Get("Home_NoTasks"); } }

        /// <summary>Son açılan yokken.</summary>
        public static string Home_NoRecent { get { return Get("Home_NoRecent"); } }

        /// <summary>Kayıtlar sekmesi: Projeler.</summary>
        public static string Records_ViewProjects { get { return Get("Records_ViewProjects"); } }

        /// <summary>Kayıtlar sekmesi: Stoklar.</summary>
        public static string Records_ViewStocks { get { return Get("Records_ViewStocks"); } }

        /// <summary>Kayıtlar sekmesi: Test yardımcı araçları.</summary>
        public static string Records_ViewTools { get { return Get("Records_ViewTools"); } }

        /// <summary>Kayıtlar sekmesi: Tüm projeler.</summary>
        public static string Scope_AllProjects { get { return Get("Scope_AllProjects"); } }

        /// <summary>Kayıtlar sekmesi: {0} proje.</summary>
        public static string Scope_Projects { get { return Get("Scope_Projects"); } }

        /// <summary>Kayıtlar sekmesi: Tüm stoklar.</summary>
        public static string Scope_AllStocks { get { return Get("Scope_AllStocks"); } }

        /// <summary>Kayıtlar sekmesi: {0} stok.</summary>
        public static string Scope_Stocks { get { return Get("Scope_Stocks"); } }

        /// <summary>Kayıtlar sekmesi: Tümünü seç.</summary>
        public static string Scope_SelectAll { get { return Get("Scope_SelectAll"); } }

        /// <summary>Kayıtlar sekmesi: Temizle.</summary>
        public static string Scope_Clear { get { return Get("Scope_Clear"); } }

        /// <summary>Kayıtlar sekmesi: {0} proje · {1} stok · {2} araç · {3} açık iş.</summary>
        public static string Records_Totals { get { return Get("Records_Totals"); } }

        /// <summary>Kayıtlar sekmesi: {0} dosya · {1}.</summary>
        public static string Records_TotalsSize { get { return Get("Records_TotalsSize"); } }

        /// <summary>Kayıtlar sekmesi: Genel.</summary>
        public static string Records_General { get { return Get("Records_General"); } }

        /// <summary>Kayıtlar sekmesi: Ara: numara, ad….</summary>
        public static string Records_Search { get { return Get("Records_Search"); } }

        /// <summary>Kayıtlar sekmesi: Tüm alt türler.</summary>
        public static string Records_SubTypeAll { get { return Get("Records_SubTypeAll"); } }

        /// <summary>Kayıtlar sekmesi: Kod.</summary>
        public static string Col_Code { get { return Get("Col_Code"); } }

        /// <summary>Kayıtlar sekmesi: Ad.</summary>
        public static string Col_Name { get { return Get("Col_Name"); } }

        /// <summary>Kayıtlar sekmesi: Araç.</summary>
        public static string Col_Tools { get { return Get("Col_Tools"); } }

        /// <summary>Kayıtlar sekmesi: Açık iş.</summary>
        public static string Col_OpenTasks { get { return Get("Col_OpenTasks"); } }

        /// <summary>Kayıtlar sekmesi: Numara.</summary>
        public static string Col_Number { get { return Get("Col_Number"); } }

        /// <summary>Kayıtlar sekmesi: Tanım.</summary>
        public static string Col_Description { get { return Get("Col_Description"); } }

        /// <summary>Kayıtlar sekmesi: Proje.</summary>
        public static string Col_Project { get { return Get("Col_Project"); } }

        /// <summary>Kayıtlar sekmesi: Tür.</summary>
        public static string Col_Type { get { return Get("Col_Type"); } }

        /// <summary>Kayıtlar sekmesi: Alt tür.</summary>
        public static string Col_SubType { get { return Get("Col_SubType"); } }

        /// <summary>Kayıtlar sekmesi: Bağlı.</summary>
        public static string Col_Attached { get { return Get("Col_Attached"); } }

        /// <summary>Kayıtlar sekmesi: Konum.</summary>
        public static string Col_Location { get { return Get("Col_Location"); } }


        /// <summary>Kayıtlar tablo başlığının ipucu.</summary>
        public static string Records_ColumnsHint { get { return Get("Records_ColumnsHint"); } }

        /// <summary>"{0} araç".</summary>
        public static string Records_ToolCount { get { return Get("Records_ToolCount"); } }

        /// <summary>Kapsam süzgecinde hiçbir şey işaretli değil.</summary>
        public static string Scope_None { get { return Get("Scope_None"); } }

        /// <summary>Proje başlığında: "son değişiklik {0}".</summary>
        public static string Project_LastChange { get { return Get("Project_LastChange"); } }

        /// <summary>Stok sayfası: Açık iş {0}</summary>
        public static string Stock_OpenTasks { get { return Get("Stock_OpenTasks"); } }

        /// <summary>Stok sayfası: ({0} geciken)</summary>
        public static string Stock_LateTasks { get { return Get("Stock_LateTasks"); } }

        /// <summary>Stok sayfası: Gecikmiş</summary>
        public static string Group_Late { get { return Get("Group_Late"); } }

        /// <summary>Stok sayfası: Sonra</summary>
        public static string Group_Later { get { return Get("Group_Later"); } }

        /// <summary>Stok sayfası: Tarihsiz</summary>
        public static string Group_NoDate { get { return Get("Group_NoDate"); } }

        /// <summary>Stok sayfası: Zaman çizelgesi</summary>
        public static string Stock_Timeline { get { return Get("Stock_Timeline"); } }

        /// <summary>Stok sayfası: Doğrulamalar</summary>
        public static string Stock_TabVerification { get { return Get("Stock_TabVerification"); } }

        /// <summary>Stok sayfası: Bu aralıkta kayıt yok.</summary>
        public static string Stock_NoEvents { get { return Get("Stock_NoEvents"); } }

        /// <summary>Stok sayfası: Açık iş yok.</summary>
        public static string Stock_NoTasks { get { return Get("Stock_NoTasks"); } }

        /// <summary>Stok sayfası: Bu stoka bağlı test yardımcı aracı yok.</summary>
        public static string Stock_NoTools { get { return Get("Stock_NoTools"); } }

        /// <summary>Stok sayfası: Seri no</summary>
        public static string Stock_Serials { get { return Get("Stock_Serials"); } }

        /// <summary>Stok sayfası: Doğrulama listesi henüz yok</summary>
        public static string Stock_VerificationTitle { get { return Get("Stock_VerificationTitle"); } }

        /// <summary>Stok sayfası: İşler ve maddeler 03_Testler\&lt;stok&gt;_Test_Gereksinimleri.md dosyasından okunacak (iş · DM no · yöntem · altyapı · durum · hazırlık). Bu bölüm sıradaki adımda bağlanacak.</summary>
        public static string Stock_VerificationHint { get { return Get("Stock_VerificationHint"); } }

        /// <summary>Stok sayfası: kapak fotoğrafı yokken.</summary>
        public static string Stock_NoCover { get { return Get("Stock_NoCover"); } }

        /// <summary>Proje kartında stok sayısı; {0} sayı.</summary>
        public static string Card_Stocks { get { return Get("Card_Stocks"); } }

        /// <summary>Ana sayfada hiç proje yokken.</summary>
        public static string Card_NoProjects { get { return Get("Card_NoProjects"); } }

        /// <summary>Proje / stok sayfasının içi yerine geçici yer tutucu (yeniden tasarlanıyor).</summary>
        public static string Detail_Redesign { get { return Get("Detail_Redesign"); } }

        /// <summary>Proje özetinin notu; {0} dosya sayısı.</summary>
        public static string Detail_General { get { return Get("Detail_General"); } }

        /// <summary>Stok başlığı üstü; {0} şablon, {1} proje.</summary>
        public static string Detail_StockSubtitle { get { return Get("Detail_StockSubtitle"); } }

        /// <summary>Şablonsuz stok başlığı üstü; {0} proje.</summary>
        public static string Detail_StockSubtitleNoTemplate { get { return Get("Detail_StockSubtitleNoTemplate"); } }

        /// <summary>Stok tablosunun notu.</summary>
        public static string Detail_RowHint { get { return Get("Detail_RowHint"); } }

        /// <summary>Kutucuk: stok sayısı.</summary>
        public static string Tile_Stocks { get { return Get("Tile_Stocks"); } }

        /// <summary>Kutucuk: dosya sayısı.</summary>
        public static string Tile_Files { get { return Get("Tile_Files"); } }

        /// <summary>Kutucuk: toplam boyut.</summary>
        public static string Tile_Size { get { return Get("Tile_Size"); } }

        /// <summary>Kutucuk: son değişiklik tarihi.</summary>
        public static string Tile_LastChange { get { return Get("Tile_LastChange"); } }

        /// <summary>Kutucuk: son değişen dosya.</summary>
        public static string Tile_LastFile { get { return Get("Tile_LastFile"); } }

        /// <summary>Sütun: stok.</summary>
        public static string Col_Stock { get { return Get("Col_Stock"); } }

        /// <summary>Sütun: şablon.</summary>
        public static string Col_Template { get { return Get("Col_Template"); } }

        /// <summary>Sütun: dosya sayısı.</summary>
        public static string Col_Files { get { return Get("Col_Files"); } }

        /// <summary>Sütun: boyut.</summary>
        public static string Col_Size { get { return Get("Col_Size"); } }

        /// <summary>Sütun: son değişiklik.</summary>
        public static string Col_LastChange { get { return Get("Col_LastChange"); } }

        /// <summary>Sütun: klasör.</summary>
        public static string Col_Folder { get { return Get("Col_Folder"); } }

        /// <summary>Sütun: son değişen dosya.</summary>
        public static string Col_LastFile { get { return Get("Col_LastFile"); } }

        /// <summary>Dosyası olmayan klasör.</summary>
        public static string Row_Empty { get { return Get("Row_Empty"); } }

        /// <summary>Şablonda olup diskte olmayan klasör.</summary>
        public static string Row_Missing { get { return Get("Row_Missing"); } }

        /// <summary>Alt çizgiyle başlayan özel klasör.</summary>
        public static string Row_Special { get { return Get("Row_Special"); } }

        #endregion

        #region Biçim

        /// <summary>Boyut: bayt.</summary>
        public static string Size_Bytes { get { return Get("Size_Bytes"); } }

        /// <summary>Boyut: KB.</summary>
        public static string Size_KB { get { return Get("Size_KB"); } }

        /// <summary>Boyut: MB.</summary>
        public static string Size_MB { get { return Get("Size_MB"); } }

        /// <summary>Boyut: GB.</summary>
        public static string Size_GB { get { return Get("Size_GB"); } }

        /// <summary>Tarih ve saat biçimi.</summary>
        public static string Format_DateTime { get { return Get("Format_DateTime"); } }

        /// <summary>Tarih biçimi.</summary>
        public static string Format_Date { get { return Get("Format_Date"); } }

        /// <summary>Bugünkü tarih; {0} saat.</summary>
        public static string Format_Today { get { return Get("Format_Today"); } }

        #endregion

        #region Durum

        /// <summary>Sütun: durum.</summary>
        public static string Col_Status { get { return Get("Col_Status"); } }

        /// <summary>Durumu verilmemiş stoklar (dağılımda).</summary>
        public static string Status_None { get { return Get("Status_None"); } }

        /// <summary>Durumun verildiği tarih; {0} tarih.</summary>
        public static string Status_Since { get { return Get("Status_Since"); } }

        /// <summary>Durum etiketinin ipucu.</summary>
        public static string Status_ChangeHint { get { return Get("Status_ChangeHint"); } }

        /// <summary>Durum değişince alt çubuk; {0} stok, {1} durum.</summary>
        public static string Status_StatusChanged { get { return Get("Status_StatusChanged"); } }

        /// <summary>Durum notu alanı.</summary>
        public static string Field_StatusNote { get { return Get("Field_StatusNote"); } }

        /// <summary>Biçime uymayan stok numarası; {0} biçimler.</summary>
        public static string Error_StockNumberFormat { get { return Get("Error_StockNumberFormat"); } }

        #endregion

        #region Biçim

        /// <summary>Saatsiz bugünkü tarih.</summary>
        public static string Format_TodayOnly { get { return Get("Format_TodayOnly"); } }

        #endregion

        #region Durum

        /// <summary>Durum bugün verildiyse.</summary>
        public static string Status_SinceToday { get { return Get("Status_SinceToday"); } }

        #endregion

        #region İşaretle

        /// <summary>Elle açılmış klasörü proje yapar.</summary>
        public static string Menu_MarkAsProject { get { return Get("Menu_MarkAsProject"); } }

        /// <summary>Elle açılmış klasörü stok yapar.</summary>
        public static string Menu_MarkAsStock { get { return Get("Menu_MarkAsStock"); } }

        /// <summary>Diyalog başlığı; {0} klasör.</summary>
        public static string Mark_ProjectTitle { get { return Get("Mark_ProjectTitle"); } }

        /// <summary>Diyalog başlığı; {0} klasör.</summary>
        public static string Mark_StockTitle { get { return Get("Mark_StockTitle"); } }

        /// <summary>İşaretleme açıklaması.</summary>
        public static string Mark_Hint { get { return Get("Mark_Hint"); } }

        /// <summary>İşaretle düğmesi.</summary>
        public static string Mark_Confirm { get { return Get("Mark_Confirm"); } }

        /// <summary>Proje işaretlenince; {0} yol.</summary>
        public static string Status_MarkedProject { get { return Get("Status_MarkedProject"); } }

        /// <summary>Stok işaretlenince; {0} yol.</summary>
        public static string Status_MarkedStock { get { return Get("Status_MarkedStock"); } }

        /// <summary>Zaten işaretli klasör.</summary>
        public static string Error_AlreadyMarked { get { return Get("Error_AlreadyMarked"); } }

        #endregion

        #region Menü

        /// <summary>Yenile kısayolu.</summary>
        public static string Gesture_Refresh { get { return Get("Gesture_Refresh"); } }

        #endregion

        #region Sekmeler

        /// <summary>Sekme: genel.</summary>
        public static string Tab_General { get { return Get("Tab_General"); } }

        /// <summary>Sekme: testler; {0} koşu sayısı.</summary>
        public static string Tab_Tests { get { return Get("Tab_Tests"); } }

        /// <summary>Sekme: kalifikasyon; {0} koşu sayısı.</summary>
        public static string Tab_Qualification { get { return Get("Tab_Qualification"); } }

        /// <summary>Sekme: klasörler.</summary>
        public static string Tab_Folders { get { return Get("Tab_Folders"); } }

        /// <summary>Genel: dikkat başlığı.</summary>
        public static string General_Attention { get { return Get("General_Attention"); } }

        /// <summary>Genel: dikkat maddesi yokken.</summary>
        public static string General_NoAttention { get { return Get("General_NoAttention"); } }

        /// <summary>Genel: son sonuçlar başlığı.</summary>
        public static string General_Latest { get { return Get("General_Latest"); } }

        /// <summary>Genel: olayların akışı (testler, notlar, Obsidian olay notları).</summary>
        public static string General_Timeline { get { return Get("General_Timeline"); } }

        /// <summary>Genel: koşu yokken.</summary>
        public static string General_NoRuns { get { return Get("General_NoRuns"); } }

        /// <summary>Klasörler sekmesinin notu.</summary>
        public static string Folders_Hint { get { return Get("Folders_Hint"); } }

        #endregion

        #region Testler

        /// <summary>Sütun: seri numarası.</summary>
        public static string Col_Serial { get { return Get("Col_Serial"); } }

        /// <summary>Sütun: tur.</summary>
        public static string Col_Round { get { return Get("Col_Round"); } }

        /// <summary>Sütun: sistem.</summary>
        public static string Col_System { get { return Get("Col_System"); } }

        /// <summary>Sütun: sonuç.</summary>
        public static string Col_Result { get { return Get("Col_Result"); } }

        /// <summary>Sütun: tarih.</summary>
        public static string Col_Date { get { return Get("Col_Date"); } }

        /// <summary>Sütun: kişi.</summary>
        public static string Col_Person { get { return Get("Col_Person"); } }

        /// <summary>Sütun: not.</summary>
        public static string Col_Note { get { return Get("Col_Note"); } }

        /// <summary>Sonuç: geçti.</summary>
        public static string Result_Passed { get { return Get("Result_Passed"); } }

        /// <summary>Sonuç: kaldı.</summary>
        public static string Result_Failed { get { return Get("Result_Failed"); } }

        /// <summary>Sonuç: devam ediyor.</summary>
        public static string Result_InProgress { get { return Get("Result_InProgress"); } }

        /// <summary>Sonuç girilmemiş.</summary>
        public static string Result_Unknown { get { return Get("Result_Unknown"); } }

        /// <summary>Kalifikasyon sistemi; {0} sistem.</summary>
        public static string Test_QualificationSystem { get { return Get("Test_QualificationSystem"); } }

        /// <summary>Ağaçta dosya sayısı.</summary>
        public static string Tree_FileCount { get { return Get("Tree_FileCount"); } }

        #endregion

        #region Genel

        /// <summary>Özet kartı: koşu sayısı.</summary>
        public static string Kpi_Runs { get { return Get("Kpi_Runs"); } }

        /// <summary>Özet kartı: geçen.</summary>
        public static string Kpi_Passed { get { return Get("Kpi_Passed"); } }

        /// <summary>Özet kartı: kalan.</summary>
        public static string Kpi_Failed { get { return Get("Kpi_Failed"); } }

        /// <summary>Özet kartı: son koşu.</summary>
        public static string Kpi_Last { get { return Get("Kpi_Last"); } }

        /// <summary>Dikkat kartı başlığı: açık test.</summary>
        public static string Alert_OpenTitle { get { return Get("Alert_OpenTitle"); } }

        /// <summary>Açık test açıklamasının sonu.</summary>
        public static string Alert_OpenSuffix { get { return Get("Alert_OpenSuffix"); } }

        /// <summary>Dikkat kartı başlığı: kalan son tur.</summary>
        public static string Alert_FailedTitle { get { return Get("Alert_FailedTitle"); } }

        /// <summary>Dikkat kartı başlığı: jig revizyonu.</summary>
        public static string Alert_JigTitle { get { return Get("Alert_JigTitle"); } }

        /// <summary>Dikkat kartı başlığı: sonucu olmayan koşular.</summary>
        public static string Alert_UnknownTitle { get { return Get("Alert_UnknownTitle"); } }

        /// <summary>Sonucu olmayan koşu sayısı.</summary>
        public static string Alert_UnknownDetail { get { return Get("Alert_UnknownDetail"); } }

        /// <summary>Açılan kartta plan satırı.</summary>
        public static string Timeline_Plan { get { return Get("Timeline_Plan"); } }

        /// <summary>Açılan kartta jig satırı.</summary>
        public static string Timeline_Jig { get { return Get("Timeline_Jig"); } }

        /// <summary>Koşunun notunu açar.</summary>
        public static string Run_OpenNote { get { return Get("Run_OpenNote"); } }

        /// <summary>Koşunun klasörünü açar.</summary>
        public static string Run_OpenFolder { get { return Get("Run_OpenFolder"); } }

        /// <summary>Koşunun Ham klasörünü açar.</summary>
        public static string Run_OpenRaw { get { return Get("Run_OpenRaw"); } }

        /// <summary>Koşunun Foto klasörünü açar.</summary>
        public static string Run_OpenPhotos { get { return Get("Run_OpenPhotos"); } }

        #endregion

        #region Biçim

        /// <summary>Gün.ay biçimi.</summary>
        public static string Format_DayMonth { get { return Get("Format_DayMonth"); } }

        #endregion

        #region Envanter

        /// <summary>Ağaçta envanter bölümü.</summary>
        public static string Tree_Inventory { get { return Get("Tree_Inventory"); } }

        /// <summary>Yeni kayıt menüsü ve diyalog başlığı; {0} tür adı.</summary>
        public static string Inv_NewTitle { get { return Get("Inv_NewTitle"); } }

        /// <summary>Kayıt açılınca; {0} klasör.</summary>
        public static string Inv_Created { get { return Get("Inv_Created"); } }

        /// <summary>Durum olayı diyaloğu; {0} yeni durum.</summary>
        public static string Inv_EventTitle { get { return Get("Inv_EventTitle"); } }

        /// <summary>Alan: numara.</summary>
        public static string Inv_Number { get { return Get("Inv_Number"); } }

        /// <summary>Alan: tanım.</summary>
        public static string Inv_Name { get { return Get("Inv_Name"); } }

        /// <summary>Alan: tür.</summary>
        public static string Inv_Type { get { return Get("Inv_Type"); } }

        /// <summary>Alan: alt tür.</summary>
        public static string Inv_SubType { get { return Get("Inv_SubType"); } }

        /// <summary>Alan: not.</summary>
        public static string Inv_Note { get { return Get("Inv_Note"); } }

        /// <summary>Alan: düzey.</summary>
        public static string Inv_Level { get { return Get("Inv_Level"); } }

        /// <summary>Düzey: genel.</summary>
        public static string Inv_LevelGeneral { get { return Get("Inv_LevelGeneral"); } }

        /// <summary>Düzey: proje; {0} proje.</summary>
        public static string Inv_LevelProject { get { return Get("Inv_LevelProject"); } }

        /// <summary>Düzey: stok; {0} stok.</summary>
        public static string Inv_LevelStock { get { return Get("Inv_LevelStock"); } }

        /// <summary>Bilgi: talep tarihi ve kişi.</summary>
        public static string Inv_Requested { get { return Get("Inv_Requested"); } }

        /// <summary>Bilgi: hazırlayan kişi.</summary>
        public static string Inv_MadeBy { get { return Get("Inv_MadeBy"); } }

        /// <summary>Bilgi: teslim tarihi.</summary>
        public static string Inv_Delivered { get { return Get("Inv_Delivered"); } }

        /// <summary>Alan: konum.</summary>
        public static string Inv_Location { get { return Get("Inv_Location"); } }

        /// <summary>Alan: tarih.</summary>
        public static string Inv_Date { get { return Get("Inv_Date"); } }

        /// <summary>Alan: kişi.</summary>
        public static string Inv_Person { get { return Get("Inv_Person"); } }

        /// <summary>Kayıt sayfası: bilgiler başlığı.</summary>
        public static string Inv_Facts { get { return Get("Inv_Facts"); } }

        /// <summary>Kayıt sayfası: geçmiş başlığı.</summary>
        public static string Inv_History { get { return Get("Inv_History"); } }

        /// <summary>Ağaçta kaydı olmayan klasörün eki.</summary>
        public static string Inv_Unmarked { get { return Get("Inv_Unmarked"); } }

        /// <summary>Sağ tık: elle açılmış klasörü kayıt yapar; {0} tür adı.</summary>
        public static string Inv_MarkAs { get { return Get("Inv_MarkAs"); } }

        /// <summary>İşaretlemede varsayılan durum (listede varsa).</summary>
        public static string Inv_DefaultMarkStatus { get { return Get("Inv_DefaultMarkStatus"); } }

        /// <summary>Yeni kayıt diyaloğunun notu.</summary>
        public static string Inv_TemplateHint { get { return Get("Inv_TemplateHint"); } }

        /// <summary>Kayıt sayfası: alt klasör kutucukları başlığı.</summary>
        public static string Inv_Files { get { return Get("Inv_Files"); } }

        /// <summary>Kutucukta dosyası olmayan klasör.</summary>
        public static string Inv_FolderEmpty { get { return Get("Inv_FolderEmpty"); } }

        /// <summary>Kutucuk: dosya sayısı ve son revizyon.</summary>
        public static string Inv_FilesWithRevision { get { return Get("Inv_FilesWithRevision"); } }

        /// <summary>Kayıt sayfası: not kartı başlığı.</summary>
        public static string Inv_NoteTitle { get { return Get("Inv_NoteTitle"); } }

        /// <summary>Notun gövdesi boşsa.</summary>
        public static string Inv_NoteEmpty { get { return Get("Inv_NoteEmpty"); } }

        /// <summary>Klasörde md notu yoksa.</summary>
        public static string Inv_NoNote { get { return Get("Inv_NoNote"); } }

        /// <summary>Notu Obsidian'da (varsayılan uygulamada) açar.</summary>
        public static string Inv_OpenNote { get { return Get("Inv_OpenNote"); } }

        /// <summary>Kaydın md notunu YAML bloğuyla oluşturur.</summary>
        public static string Inv_CreateNote { get { return Get("Inv_CreateNote"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Inv_NoteFailed { get { return Get("Inv_NoteFailed"); } }

        #endregion

        #region Stok envanteri

        /// <summary>Genel sekmesinde özet başlığı.</summary>
        public static string StockInv_Section { get { return Get("StockInv_Section"); } }

        /// <summary>Özet: sıra dışı durumdaki kayıt sayısı.</summary>
        public static string StockInv_Attention { get { return Get("StockInv_Attention"); } }

        /// <summary>Özet: bulunamayan bağ sayısı.</summary>
        public static string StockInv_Missing { get { return Get("StockInv_Missing"); } }

        /// <summary>Bağlı numaranın kaydı yok.</summary>
        public static string Inv_LinkMissing { get { return Get("Inv_LinkMissing"); } }

        /// <summary>Dikkat kartı; {0} tür adı.</summary>
        public static string Alert_InvMissingTitle { get { return Get("Alert_InvMissingTitle"); } }

        /// <summary>Genel / proje kaydını stoka bağlar.</summary>
        public static string StockInv_AddExisting { get { return Get("StockInv_AddExisting"); } }

        /// <summary>İpucu.</summary>
        public static string StockInv_AddHint { get { return Get("StockInv_AddHint"); } }

        /// <summary>Stok düzeyinde yeni kayıt açar.</summary>
        public static string StockInv_New { get { return Get("StockInv_New"); } }

        /// <summary>İpucu.</summary>
        public static string StockInv_NewHint { get { return Get("StockInv_NewHint"); } }

        /// <summary>Ekle menüsü boşsa.</summary>
        public static string StockInv_NoCandidates { get { return Get("StockInv_NoCandidates"); } }

        /// <summary>Boş bölüm ipucu.</summary>
        public static string StockInv_Empty { get { return Get("StockInv_Empty"); } }

        /// <summary>Satır menüsü.</summary>
        public static string StockInv_OpenRecord { get { return Get("StockInv_OpenRecord"); } }

        /// <summary>Satır menüsü; kayda dokunmaz.</summary>
        public static string StockInv_Unlink { get { return Get("StockInv_Unlink"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string StockInv_Linked { get { return Get("StockInv_Linked"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string StockInv_Unlinked { get { return Get("StockInv_Unlinked"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string StockInv_LinkFailed { get { return Get("StockInv_LinkFailed"); } }

        #endregion

        #region Türler

        /// <summary>Ayarlar düğmesi ipucu.</summary>
        public static string Button_Settings { get { return Get("Button_Settings"); } }

        /// <summary>Türler penceresini açar.</summary>
        public static string Button_EditTypes { get { return Get("Button_EditTypes"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Status_TypesSaved { get { return Get("Status_TypesSaved"); } }

        /// <summary>Pencere başlığı.</summary>
        public static string Types_Title { get { return Get("Types_Title"); } }

        /// <summary>Sol liste başlığı.</summary>
        public static string Types_List { get { return Get("Types_List"); } }

        /// <summary>Yeni tür.</summary>
        public static string Types_Add { get { return Get("Types_Add"); } }

        /// <summary>Sol alt ipucu.</summary>
        public static string Types_ListHint { get { return Get("Types_ListHint"); } }

        /// <summary>Yeni türün başlangıç adı.</summary>
        public static string Types_NewName { get { return Get("Types_NewName"); } }

        /// <summary>Yeni türün başlangıç çoğul adı.</summary>
        public static string Types_NewPlural { get { return Get("Types_NewPlural"); } }

        /// <summary>Tür adı.</summary>
        public static string Types_Name { get { return Get("Types_Name"); } }

        /// <summary>Çoğul ad.</summary>
        public static string Types_Plural { get { return Get("Types_Plural"); } }

        /// <summary>Simge.</summary>
        public static string Types_Icon { get { return Get("Types_Icon"); } }

        /// <summary>Renk.</summary>
        public static string Types_Color { get { return Get("Types_Color"); } }

        /// <summary>Bölüm başlığı.</summary>
        public static string Types_Formats { get { return Get("Types_Formats"); } }

        /// <summary>Sütun.</summary>
        public static string Types_Pattern { get { return Get("Types_Pattern"); } }

        /// <summary>Sütun.</summary>
        public static string Types_Label { get { return Get("Types_Label"); } }

        /// <summary>Numara deneme kutusu.</summary>
        public static string Types_Try { get { return Get("Types_Try"); } }

        /// <summary>Numara uyan biçim; {0} etiket.</summary>
        public static string Types_TryMatch { get { return Get("Types_TryMatch"); } }

        /// <summary>Numara uymuyor.</summary>
        public static string Types_TryNoMatch { get { return Get("Types_TryNoMatch"); } }

        /// <summary>Bölüm başlığı.</summary>
        public static string Types_SubTypes { get { return Get("Types_SubTypes"); } }

        /// <summary>Sütun.</summary>
        public static string Types_SubType { get { return Get("Types_SubType"); } }

        /// <summary>Bölüm başlığı.</summary>
        public static string Types_RecordFolders { get { return Get("Types_RecordFolders"); } }

        /// <summary>Sütun.</summary>
        public static string Types_Folder { get { return Get("Types_Folder"); } }

        /// <summary>Bölüm başlığı.</summary>
        public static string Types_Fields { get { return Get("Types_Fields"); } }

        /// <summary>Sütun.</summary>
        public static string Types_FieldName { get { return Get("Types_FieldName"); } }

        /// <summary>Sütun.</summary>
        public static string Types_FieldKind { get { return Get("Types_FieldKind"); } }

        /// <summary>Sütun.</summary>
        public static string Types_FieldUnit { get { return Get("Types_FieldUnit"); } }

        /// <summary>Sütun.</summary>
        public static string Types_FieldChoices { get { return Get("Types_FieldChoices"); } }

        /// <summary>Sütun.</summary>
        public static string Types_FieldSubTypes { get { return Get("Types_FieldSubTypes"); } }

        /// <summary>Alan ipucu.</summary>
        public static string Types_FieldsHint { get { return Get("Types_FieldsHint"); } }

        /// <summary>Bölüm başlığı.</summary>
        public static string Types_Statuses { get { return Get("Types_Statuses"); } }

        /// <summary>Sütun.</summary>
        public static string Types_StatusName { get { return Get("Types_StatusName"); } }

        /// <summary>Sütun.</summary>
        public static string Types_StatusTone { get { return Get("Types_StatusTone"); } }

        /// <summary>Sütun.</summary>
        public static string Types_StatusSide { get { return Get("Types_StatusSide"); } }

        /// <summary>Sütun.</summary>
        public static string Types_StatusNote { get { return Get("Types_StatusNote"); } }

        /// <summary>Durum ipucu.</summary>
        public static string Types_StatusesHint { get { return Get("Types_StatusesHint"); } }

        /// <summary>Bölüm başlığı.</summary>
        public static string Types_LevelFolders { get { return Get("Types_LevelFolders"); } }

        /// <summary>İpucu.</summary>
        public static string Types_LevelFoldersHint { get { return Get("Types_LevelFoldersHint"); } }

        /// <summary>Hata.</summary>
        public static string Types_ErrorName { get { return Get("Types_ErrorName"); } }

        /// <summary>Hata.</summary>
        public static string Types_ErrorPattern { get { return Get("Types_ErrorPattern"); } }

        /// <summary>Hata.</summary>
        public static string Types_ErrorField { get { return Get("Types_ErrorField"); } }

        /// <summary>Hata.</summary>
        public static string Types_ErrorStatus { get { return Get("Types_ErrorStatus"); } }

        /// <summary>Hata.</summary>
        public static string Types_ErrorDuplicate { get { return Get("Types_ErrorDuplicate"); } }

        /// <summary>Hata.</summary>
        public static string Types_ErrorSave { get { return Get("Types_ErrorSave"); } }

        /// <summary>Alan çeşidi.</summary>
        public static string FieldKind_Text { get { return Get("FieldKind_Text"); } }

        /// <summary>Alan çeşidi.</summary>
        public static string FieldKind_Number { get { return Get("FieldKind_Number"); } }

        /// <summary>Alan çeşidi.</summary>
        public static string FieldKind_YesNo { get { return Get("FieldKind_YesNo"); } }

        /// <summary>Alan çeşidi.</summary>
        public static string FieldKind_Choice { get { return Get("FieldKind_Choice"); } }

        /// <summary>Durum rengi.</summary>
        public static string Tone_Neutral { get { return Get("Tone_Neutral"); } }

        /// <summary>Durum rengi.</summary>
        public static string Tone_Waiting { get { return Get("Tone_Waiting"); } }

        /// <summary>Durum rengi.</summary>
        public static string Tone_Active { get { return Get("Tone_Active"); } }

        /// <summary>Durum rengi.</summary>
        public static string Tone_Done { get { return Get("Tone_Done"); } }

        /// <summary>Durum rengi.</summary>
        public static string Tone_Warning { get { return Get("Tone_Warning"); } }

        /// <summary>Durum rengi.</summary>
        public static string Tone_Failed { get { return Get("Tone_Failed"); } }

        #endregion

        #region Stok

        /// <summary>Kapak kartı.</summary>
        public static string Stock_NoNote { get { return Get("Stock_NoNote"); } }

        /// <summary>Kapak kartı: fotoğraf klasörü düğmesi.</summary>
        public static string Stock_Photos { get { return Get("Stock_Photos"); } }

        /// <summary>Kapak kartı: doküman klasörü düğmesi.</summary>
        public static string Stock_Documents { get { return Get("Stock_Documents"); } }

        #endregion

        #region Süzgeç

        /// <summary>Ağaç arama kutusu.</summary>
        public static string Tree_Search { get { return Get("Tree_Search"); } }

        /// <summary>Envanter listesi arama kutusu.</summary>
        public static string Filter_Search { get { return Get("Filter_Search"); } }

        /// <summary>Süzgeçte her şey.</summary>
        public static string Filter_All { get { return Get("Filter_All"); } }

        /// <summary>Liste sayısı.</summary>
        public static string Filter_Count { get { return Get("Filter_Count"); } }

        /// <summary>Süzülmüş liste sayısı.</summary>
        public static string Filter_CountOf { get { return Get("Filter_CountOf"); } }

        #endregion

        #region Kısa not

        /// <summary>Zaman çizelgesi / geçmişte not etiketi.</summary>
        public static string QuickNote_Chip { get { return Get("QuickNote_Chip"); } }

        /// <summary>Kısa not düğmesi.</summary>
        public static string QuickNote_Add { get { return Get("QuickNote_Add"); } }

        /// <summary>Tablo sağ tık menüsü.</summary>
        public static string QuickNote_AddMenu { get { return Get("QuickNote_AddMenu"); } }

        /// <summary>Not kutusu ipucu.</summary>
        public static string QuickNote_Hint { get { return Get("QuickNote_Hint"); } }

        /// <summary>Proje sayfası kart başlığı.</summary>
        public static string QuickNote_Section { get { return Get("QuickNote_Section"); } }

        /// <summary>Diyalog başlığı.</summary>
        public static string QuickNote_DialogTitle { get { return Get("QuickNote_DialogTitle"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string QuickNote_Added { get { return Get("QuickNote_Added"); } }

        /// <summary>Tablo sağ tık: sayfasına git.</summary>
        public static string Row_Open { get { return Get("Row_Open"); } }

        /// <summary>Zaman çizelgesinde notun başlığı.</summary>
        public static string QuickNote_Title { get { return Get("QuickNote_Title"); } }

        #endregion

        #region Olay

        /// <summary>olay: toplanti</summary>
        public static string Event_Meeting { get { return Get("Event_Meeting"); } }

        /// <summary>olay: karar</summary>
        public static string Event_Decision { get { return Get("Event_Decision"); } }

        /// <summary>olay: numune</summary>
        public static string Event_Sample { get { return Get("Event_Sample"); } }

        /// <summary>olay: sevkiyat</summary>
        public static string Event_Shipment { get { return Get("Event_Shipment"); } }

        /// <summary>olay: revizyon</summary>
        public static string Event_Revision { get { return Get("Event_Revision"); } }

        /// <summary>olay: ariza</summary>
        public static string Event_Fault { get { return Get("Event_Fault"); } }

        #endregion

        #region Türler

        /// <summary>Hata.</summary>
        public static string Types_ErrorFolder { get { return Get("Types_ErrorFolder"); } }

        #endregion

        #region Dosya türleri

        /// <summary>Ayarlar menüsü.</summary>
        public static string Button_EditFileTypes { get { return Get("Button_EditFileTypes"); } }

        /// <summary>Pencere başlığı.</summary>
        public static string FileTypes_Title { get { return Get("FileTypes_Title"); } }

        /// <summary>Pencere ipucu.</summary>
        public static string FileTypes_Hint { get { return Get("FileTypes_Hint"); } }

        /// <summary>Sütun.</summary>
        public static string FileTypes_Name { get { return Get("FileTypes_Name"); } }

        /// <summary>Sütun.</summary>
        public static string FileTypes_Extensions { get { return Get("FileTypes_Extensions"); } }

        /// <summary>Sütun.</summary>
        public static string FileTypes_Group { get { return Get("FileTypes_Group"); } }

        /// <summary>Hata.</summary>
        public static string FileTypes_ErrorRow { get { return Get("FileTypes_ErrorRow"); } }

        /// <summary>Hata.</summary>
        public static string FileTypes_ErrorDuplicate { get { return Get("FileTypes_ErrorDuplicate"); } }

        /// <summary>Tanımsız uzantılar.</summary>
        public static string FileType_Other { get { return Get("FileType_Other"); } }

        #endregion

        #region Ayarlar

        /// <summary>Ayarlar penceresinin başlığı.</summary>
        public static string Settings_Title { get { return Get("Settings_Title"); } }

        /// <summary>Kök klasör başlığı.</summary>
        public static string Settings_Root { get { return Get("Settings_Root"); } }

        /// <summary>Kök klasör açıklaması.</summary>
        public static string Settings_RootHint { get { return Get("Settings_RootHint"); } }

        /// <summary>Tema başlığı.</summary>
        public static string Settings_Theme { get { return Get("Settings_Theme"); } }

        /// <summary>Şablon, tür ve dosya türü düğmelerinin başlığı.</summary>
        public static string Settings_Definitions { get { return Get("Settings_Definitions"); } }

        /// <summary>Kapat düğmesi.</summary>
        public static string Settings_Close { get { return Get("Settings_Close"); } }

        /// <summary>Tema adı.</summary>
        public static string Theme_FluentLight { get { return Get("Theme_FluentLight"); } }

        /// <summary>Tema adı.</summary>
        public static string Theme_FluentDark { get { return Get("Theme_FluentDark"); } }

        /// <summary>Tema adı.</summary>
        public static string Theme_Night { get { return Get("Theme_Night"); } }

        /// <summary>Tema adı.</summary>
        public static string Theme_Amber { get { return Get("Theme_Amber"); } }

        /// <summary>Tema adı.</summary>
        public static string Theme_Forest { get { return Get("Theme_Forest"); } }

        /// <summary>Tema adı.</summary>
        public static string Theme_Plum { get { return Get("Theme_Plum"); } }

        /// <summary>Tema adı.</summary>
        public static string Theme_Glacier { get { return Get("Theme_Glacier"); } }

        /// <summary>Tema adı.</summary>
        public static string Theme_Sand { get { return Get("Theme_Sand"); } }

        /// <summary>Tema adı.</summary>
        public static string Theme_Mint { get { return Get("Theme_Mint"); } }

        #endregion

        #region Kapak

        /// <summary>Kapak fotoğrafının köşesindeki düğme.</summary>
        public static string Cover_Open { get { return Get("Cover_Open"); } }

        #endregion

        #region Düzenle

        /// <summary>Ağaç ve tablo menüsü.</summary>
        public static string Menu_Edit { get { return Get("Menu_Edit"); } }

        /// <summary>Ağaç ve tablo menüsü.</summary>
        public static string Menu_Untrack { get { return Get("Menu_Untrack"); } }

        /// <summary>Düzenleme diyaloğu başlığı.</summary>
        public static string Edit_Title { get { return Get("Edit_Title"); } }

        /// <summary>Salt okunur numara.</summary>
        public static string Edit_Number { get { return Get("Edit_Number"); } }

        /// <summary>Numara açıklaması.</summary>
        public static string Edit_NumberHint { get { return Get("Edit_NumberHint"); } }

        /// <summary>Ad alanı.</summary>
        public static string Edit_Name { get { return Get("Edit_Name"); } }

        /// <summary>Stok şablonu alanı.</summary>
        public static string Edit_Template { get { return Get("Edit_Template"); } }

        /// <summary>Envanter alt türü alanı.</summary>
        public static string Edit_SubType { get { return Get("Edit_SubType"); } }

        /// <summary>Envanter kısa açıklaması.</summary>
        public static string Edit_Note { get { return Get("Edit_Note"); } }

        /// <summary>Kaydet düğmesi.</summary>
        public static string Edit_Save { get { return Get("Edit_Save"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Edit_Saved { get { return Get("Edit_Saved"); } }

        /// <summary>Onay başlığı.</summary>
        public static string Untrack_Title { get { return Get("Untrack_Title"); } }

        /// <summary>Onay metni.</summary>
        public static string Untrack_Text { get { return Get("Untrack_Text"); } }

        /// <summary>Onay düğmesi.</summary>
        public static string Untrack_Confirm { get { return Get("Untrack_Confirm"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Untrack_Done { get { return Get("Untrack_Done"); } }

        #endregion

        #region Sil

        /// <summary>Ağaç ve tablo menüsü.</summary>
        public static string Menu_Delete { get { return Get("Menu_Delete"); } }

        /// <summary>Silme onayı başlığı.</summary>
        public static string Delete_Title { get { return Get("Delete_Title"); } }

        /// <summary>Silme onayı metni.</summary>
        public static string Delete_Text { get { return Get("Delete_Text"); } }

        /// <summary>Onay kutusu ipucu.</summary>
        public static string Delete_TypeHint { get { return Get("Delete_TypeHint"); } }

        /// <summary>Sil düğmesi (ad doğru yazılınca görünür).</summary>
        public static string Delete_Confirm { get { return Get("Delete_Confirm"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Delete_NotTyped { get { return Get("Delete_NotTyped"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Delete_Done { get { return Get("Delete_Done"); } }

        /// <summary>Ayarlar düğmesi.</summary>
        public static string Settings_Trash { get { return Get("Settings_Trash"); } }

        #endregion

        #region Ayarlar

        /// <summary>Ayarlar başlığı.</summary>
        public static string Settings_NoteApp { get { return Get("Settings_NoteApp"); } }

        /// <summary>Ayarlar açıklaması.</summary>
        public static string Settings_NoteAppHint { get { return Get("Settings_NoteAppHint"); } }

        /// <summary>Seçenek.</summary>
        public static string NoteApp_Obsidian { get { return Get("NoteApp_Obsidian"); } }

        /// <summary>Seçenek.</summary>
        public static string NoteApp_VsCode { get { return Get("NoteApp_VsCode"); } }

        /// <summary>Seçenek.</summary>
        public static string NoteApp_Default { get { return Get("NoteApp_Default"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string NoteApp_Missing { get { return Get("NoteApp_Missing"); } }

        #endregion

        #region Genel

        /// <summary>Stok Genel sayfası: md notlarındaki - [ ] maddeleri.</summary>
        public static string General_OpenTasks { get { return Get("General_OpenTasks"); } }

        #endregion

        #region Plan

        /// <summary>Plan türü.</summary>
        public static string Plan_Kiwi { get { return Get("Plan_Kiwi"); } }

        /// <summary>Adım sayısı.</summary>
        public static string Plan_Steps { get { return Get("Plan_Steps"); } }

        /// <summary>Limit sayısı.</summary>
        public static string Plan_Limits { get { return Get("Plan_Limits"); } }

        /// <summary>Plan revizyonu.</summary>
        public static string Plan_Revision { get { return Get("Plan_Revision"); } }

        /// <summary>Plana bağlı koşu sayısı.</summary>
        public static string Plan_Runs { get { return Get("Plan_Runs"); } }

        /// <summary>Koşu yok.</summary>
        public static string Plan_NoRuns { get { return Get("Plan_NoRuns"); } }

        /// <summary>Düğme ipucu.</summary>
        public static string Plan_Open { get { return Get("Plan_Open"); } }

        #endregion

        #region Ekle

        /// <summary>+ düğmesinin yazısı.</summary>
        public static string Button_New { get { return Get("Button_New"); } }

        /// <summary>Proje seçili değilken.</summary>
        public static string Menu_NewStockNoProject { get { return Get("Menu_NewStockNoProject"); } }

        /// <summary>+ menüsü.</summary>
        public static string Add_Project { get { return Get("Add_Project"); } }

        /// <summary>+ menüsü, seçili projeye.</summary>
        public static string Add_StockFor { get { return Get("Add_StockFor"); } }

        /// <summary>+ menüsü, proje seçili değil.</summary>
        public static string Add_StockNoProject { get { return Get("Add_StockNoProject"); } }

        #endregion

        #region Ayarlar

        /// <summary>Ayarlar düğmesi.</summary>
        public static string Settings_ResetLayout { get { return Get("Settings_ResetLayout"); } }

        /// <summary>Düğme ipucu.</summary>
        public static string Settings_ResetLayoutHint { get { return Get("Settings_ResetLayoutHint"); } }

        #endregion

        #region Başlık

        /// <summary>Başlıktaki proje / stok bağlantısı.</summary>
        public static string Header_GoParent { get { return Get("Header_GoParent"); } }

        /// <summary>Başlıktaki ⋯ düğmesi.</summary>
        public static string Header_More { get { return Get("Header_More"); } }

        /// <summary>⋯ menüsü.</summary>
        public static string Header_CopyPath { get { return Get("Header_CopyPath"); } }

        #endregion

        #region Günlük

        /// <summary>Olay türü.</summary>
        public static string Event_Delivery { get { return Get("Event_Delivery"); } }

        /// <summary>Önem.</summary>
        public static string Importance_High { get { return Get("Importance_High"); } }

        /// <summary>Önem.</summary>
        public static string Importance_Normal { get { return Get("Importance_Normal"); } }

        /// <summary>Önem.</summary>
        public static string Importance_Low { get { return Get("Importance_Low"); } }

        /// <summary>Günlük başlığındaki düğme.</summary>
        public static string Journal_Button { get { return Get("Journal_Button"); } }

        /// <summary>Düğme ipucu.</summary>
        public static string Journal_ButtonHint { get { return Get("Journal_ButtonHint"); } }

        /// <summary>Pencere başlığı.</summary>
        public static string Journal_Title { get { return Get("Journal_Title"); } }

        /// <summary>Ekle düğmesi.</summary>
        public static string Journal_Add { get { return Get("Journal_Add"); } }

        /// <summary>Alan.</summary>
        public static string Journal_Kind { get { return Get("Journal_Kind"); } }

        /// <summary>Alan.</summary>
        public static string Journal_Date { get { return Get("Journal_Date"); } }

        /// <summary>Alan.</summary>
        public static string Journal_Heading { get { return Get("Journal_Heading"); } }

        /// <summary>Alan.</summary>
        public static string Journal_Body { get { return Get("Journal_Body"); } }

        /// <summary>Alan.</summary>
        public static string Journal_Importance { get { return Get("Journal_Importance"); } }

        /// <summary>Alan.</summary>
        public static string Journal_Tags { get { return Get("Journal_Tags"); } }

        /// <summary>Etiket ipucu.</summary>
        public static string Journal_TagsHint { get { return Get("Journal_TagsHint"); } }

        /// <summary>İlgili listesi başlığı.</summary>
        public static string Journal_Related { get { return Get("Journal_Related"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Journal_NoTitle { get { return Get("Journal_NoTitle"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Journal_Added { get { return Get("Journal_Added"); } }

        /// <summary>Olay türü.</summary>
        public static string Event_TestStart { get { return Get("Event_TestStart"); } }

        /// <summary>Olay türü.</summary>
        public static string Event_TestEnd { get { return Get("Event_TestEnd"); } }

        /// <summary>Olay türü.</summary>
        public static string Event_ToProduction { get { return Get("Event_ToProduction"); } }

        /// <summary>Olay türü.</summary>
        public static string Event_Repair { get { return Get("Event_Repair"); } }

        /// <summary>Alan.</summary>
        public static string Journal_RelatedShort { get { return Get("Journal_RelatedShort"); } }

        /// <summary>Pencerenin alt başlığı.</summary>
        public static string Journal_Target { get { return Get("Journal_Target"); } }

        /// <summary>Tarih ipucu.</summary>
        public static string Journal_DateHint { get { return Get("Journal_DateHint"); } }

        /// <summary>Pencere başlığı.</summary>
        public static string Journal_EditTitle { get { return Get("Journal_EditTitle"); } }

        /// <summary>Günlük olayı menüsü / düğme.</summary>
        public static string Journal_Delete { get { return Get("Journal_Delete"); } }

        /// <summary>Onay başlığı.</summary>
        public static string Journal_DeleteTitle { get { return Get("Journal_DeleteTitle"); } }

        /// <summary>Onay metni.</summary>
        public static string Journal_DeleteText { get { return Get("Journal_DeleteText"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Journal_Deleted { get { return Get("Journal_Deleted"); } }

        #endregion

        #region Genel

        /// <summary>Jig / kablo kutucuğu ipucu.</summary>
        public static string StockInv_TileHint { get { return Get("StockInv_TileHint"); } }

        #endregion

        #region Seri

        /// <summary>SNP ile başlayan.</summary>
        public static string Serial_Prototype { get { return Get("Serial_Prototype"); } }

        /// <summary>SN ile başlayan.</summary>
        public static string Serial_Production { get { return Get("Serial_Production"); } }

        /// <summary>Tur sayısı.</summary>
        public static string Serial_Summary { get { return Get("Serial_Summary"); } }

        /// <summary>Son test tarihi.</summary>
        public static string Serial_Last { get { return Get("Serial_Last"); } }

        /// <summary>Hücre ipucu.</summary>
        public static string Serial_OpenHint { get { return Get("Serial_OpenHint"); } }

        #endregion

        #region Alanlar

        /// <summary>Evet/hayır alanı.</summary>
        public static string Field_Yes { get { return Get("Field_Yes"); } }

        /// <summary>Evet/hayır alanı.</summary>
        public static string Field_No { get { return Get("Field_No"); } }

        #endregion

        #region Ağaç

        /// <summary>Dışarıdan değişiklik olunca Yenile düğmesinin ipucu.</summary>
        public static string Button_RefreshChanged { get { return Get("Button_RefreshChanged"); } }

        #endregion

        #region Analiz

        /// <summary>Test koşusu sağ tık menüsü.</summary>
        public static string Run_Analysis { get { return Get("Run_Analysis"); } }

        /// <summary>Analiz penceresinin başlığı.</summary>
        public static string Analysis_Title { get { return Get("Analysis_Title"); } }

        /// <summary>Analiz penceresi alt başlığı: koşu ve test tarihi.</summary>
        public static string Analysis_Target { get { return Get("Analysis_Target"); } }

        /// <summary>Alan adı.</summary>
        public static string Field_AnalysisDate { get { return Get("Field_AnalysisDate"); } }

        /// <summary>Alan adı.</summary>
        public static string Field_AnalysisNote { get { return Get("Field_AnalysisNote"); } }

        /// <summary>Analiz penceresindeki ipucu.</summary>
        public static string Analysis_Hint { get { return Get("Analysis_Hint"); } }

        /// <summary>Analiz tarihi okunamadı.</summary>
        public static string Analysis_BadDate { get { return Get("Analysis_BadDate"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Analysis_Saved { get { return Get("Analysis_Saved"); } }

        /// <summary>Testler tablosu sütunu: test gününden ayrıysa analiz tarihi.</summary>
        public static string Col_Analysis { get { return Get("Col_Analysis"); } }

        /// <summary>Günlük kartında test tarihinin yanında analiz tarihi.</summary>
        public static string Timeline_Analysis { get { return Get("Timeline_Analysis"); } }

        #endregion

        #region Bahis

        /// <summary>Başka notlarda bu kayda yapılan bahisler kartının başlığı.</summary>
        public static string Mentions_Header { get { return Get("Mentions_Header"); } }

        /// <summary>Bahis [[…]] bağlantısıyla yapılmış (ipucu).</summary>
        public static string Mentions_Link { get { return Get("Mentions_Link"); } }

        /// <summary>Bahis düz yazılmış numara (ipucu).</summary>
        public static string Mentions_Text { get { return Get("Mentions_Text"); } }

        #endregion

        #region Envanter

        /// <summary>Bilgiler kartındaki türe özel alanlar bölümü: alt tür, dolu ve toplam alan sayısı.</summary>
        public static string Inv_Properties { get { return Get("Inv_Properties"); } }

        #endregion

        #region Not

        /// <summary>Not açma seçeneği: Pusula içindeki md penceresi.</summary>
        public static string NoteApp_Pusula { get { return Get("NoteApp_Pusula"); } }

        /// <summary>Görünüm: yalnız md metni.</summary>
        public static string Note_ViewEdit { get { return Get("Note_ViewEdit"); } }

        /// <summary>Görünüm: metin ve görünüm yan yana.</summary>
        public static string Note_ViewSplit { get { return Get("Note_ViewSplit"); } }

        /// <summary>Görünüm: yalnız biçimli görünüm.</summary>
        public static string Note_ViewPreview { get { return Get("Note_ViewPreview"); } }

        /// <summary>Kaydet düğmesi.</summary>
        public static string Note_Save { get { return Get("Note_Save"); } }

        /// <summary>Durum: kayıt saati.</summary>
        public static string Note_Saved { get { return Get("Note_Saved"); } }

        /// <summary>Durum.</summary>
        public static string Note_Unsaved { get { return Get("Note_Unsaved"); } }

        /// <summary>Durum: kelime sayısı.</summary>
        public static string Note_Words { get { return Get("Note_Words"); } }

        /// <summary>Durum: imleç.</summary>
        public static string Note_Caret { get { return Get("Note_Caret"); } }

        /// <summary>Durum: görünümdeki resim sayısı.</summary>
        public static string Note_Images { get { return Get("Note_Images"); } }

        /// <summary>Durum: görünümde bulunamayan resim / dosya.</summary>
        public static string Note_MissingFiles { get { return Get("Note_MissingFiles"); } }

        /// <summary>Notun klasörünü aç.</summary>
        public static string Note_OpenFolder { get { return Get("Note_OpenFolder"); } }

        /// <summary>Notu dışarıda aç.</summary>
        public static string Note_OpenExternal { get { return Get("Note_OpenExternal"); } }

        /// <summary>Ayarlar düğmesi.</summary>
        public static string Note_Settings { get { return Get("Note_Settings"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Bold { get { return Get("Note_Bold"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Italic { get { return Get("Note_Italic"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Strike { get { return Get("Note_Strike"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Highlight { get { return Get("Note_Highlight"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Heading { get { return Get("Note_Heading"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_List { get { return Get("Note_List"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_NumberList { get { return Get("Note_NumberList"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Task { get { return Get("Note_Task"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Quote { get { return Get("Note_Quote"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Code { get { return Get("Note_Code"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Link { get { return Get("Note_Link"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Table { get { return Get("Note_Table"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Callout { get { return Get("Note_Callout"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Image { get { return Get("Note_Image"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Divider { get { return Get("Note_Divider"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_Comment { get { return Get("Note_Comment"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_FullScreen { get { return Get("Note_FullScreen"); } }

        /// <summary>Eklenen tablo şablonunun başlık hücresi.</summary>
        public static string Note_TableHeader { get { return Get("Note_TableHeader"); } }

        /// <summary>Eklenen uyarı kutusunun başlığı.</summary>
        public static string Note_CalloutTitle { get { return Get("Note_CalloutTitle"); } }

        /// <summary>Ayar.</summary>
        public static string Note_EditorFont { get { return Get("Note_EditorFont"); } }

        /// <summary>Ayar.</summary>
        public static string Note_EditorSize { get { return Get("Note_EditorSize"); } }

        /// <summary>Ayar.</summary>
        public static string Note_PreviewSize { get { return Get("Note_PreviewSize"); } }

        /// <summary>Ayar.</summary>
        public static string Note_Width { get { return Get("Note_Width"); } }

        /// <summary>Ayar seçeneği.</summary>
        public static string Note_WidthFull { get { return Get("Note_WidthFull"); } }

        /// <summary>Ayar.</summary>
        public static string Note_Wrap { get { return Get("Note_Wrap"); } }

        /// <summary>Ayar.</summary>
        public static string Note_LineBreaks { get { return Get("Note_LineBreaks"); } }

        /// <summary>Ayar.</summary>
        public static string Note_FrontMatter { get { return Get("Note_FrontMatter"); } }

        /// <summary>Ayar: yazmayı bırakınca 2 sn sonra.</summary>
        public static string Note_AutoSave { get { return Get("Note_AutoSave"); } }

        /// <summary>Ayar.</summary>
        public static string Note_StartMaximized { get { return Get("Note_StartMaximized"); } }

        /// <summary>Kapatırken soru başlığı.</summary>
        public static string Note_CloseTitle { get { return Get("Note_CloseTitle"); } }

        /// <summary>Kapatırken soru.</summary>
        public static string Note_CloseText { get { return Get("Note_CloseText"); } }

        /// <summary>Kapatırken: değişikliği at.</summary>
        public static string Note_CloseDiscard { get { return Get("Note_CloseDiscard"); } }

        /// <summary>Dış değişiklik uyarısı.</summary>
        public static string Note_ExternalChanged { get { return Get("Note_ExternalChanged"); } }

        /// <summary>Dış değişiklik: yeniden yükle.</summary>
        public static string Note_Reload { get { return Get("Note_Reload"); } }

        /// <summary>Dış değişiklik: yok say.</summary>
        public static string Note_KeepMine { get { return Get("Note_KeepMine"); } }

        /// <summary>Durum: bağlantı hedefi yok.</summary>
        public static string Note_LinkMissing { get { return Get("Note_LinkMissing"); } }

        /// <summary>Öneri türü.</summary>
        public static string Note_KindPerson { get { return Get("Note_KindPerson"); } }

        /// <summary>Öneri türü.</summary>
        public static string Note_KindNote { get { return Get("Note_KindNote"); } }

        /// <summary>Durum.</summary>
        public static string Note_ImageCopied { get { return Get("Note_ImageCopied"); } }

        /// <summary>Resim seçme penceresinin süzgeci.</summary>
        public static string Note_ImagesFilter { get { return Get("Note_ImagesFilter"); } }

        /// <summary>Durum.</summary>
        public static string Note_SaveError { get { return Get("Note_SaveError"); } }

        /// <summary>Üstü çizili düğmesindeki harf.</summary>
        public static string Note_GlyphStrike { get { return Get("Note_GlyphStrike"); } }

        /// <summary>Okuma genişliği seçeneği.</summary>
        public static string Note_WidthPx { get { return Get("Note_WidthPx"); } }

        /// <summary>Başlık düğmesindeki harf.</summary>
        public static string Note_GlyphHeading { get { return Get("Note_GlyphHeading"); } }

        /// <summary>Not penceresi başlığı: dosya adı ve kaydedilmemiş işareti.</summary>
        public static string Note_WindowTitle { get { return Get("Note_WindowTitle"); } }

        /// <summary>Bul kutusu yer tutucu.</summary>
        public static string Note_FindPlaceholder { get { return Get("Note_FindPlaceholder"); } }

        /// <summary>Değiştir kutusu yer tutucu.</summary>
        public static string Note_ReplacePlaceholder { get { return Get("Note_ReplacePlaceholder"); } }

        /// <summary>Bul çubuğu.</summary>
        public static string Note_FindToggleReplace { get { return Get("Note_FindToggleReplace"); } }

        /// <summary>Bul seçeneği.</summary>
        public static string Note_FindMatchCase { get { return Get("Note_FindMatchCase"); } }

        /// <summary>Bul seçeneği.</summary>
        public static string Note_FindWholeWord { get { return Get("Note_FindWholeWord"); } }

        /// <summary>Bul seçeneği.</summary>
        public static string Note_FindRegex { get { return Get("Note_FindRegex"); } }

        /// <summary>Büyük / küçük harf düğmesindeki yazı.</summary>
        public static string Note_FindGlyphCase { get { return Get("Note_FindGlyphCase"); } }

        /// <summary>Tam kelime düğmesindeki yazı.</summary>
        public static string Note_FindGlyphWord { get { return Get("Note_FindGlyphWord"); } }

        /// <summary>Düzenli ifade düğmesindeki yazı.</summary>
        public static string Note_FindGlyphRegex { get { return Get("Note_FindGlyphRegex"); } }

        /// <summary>Bul çubuğu.</summary>
        public static string Note_FindPrevious { get { return Get("Note_FindPrevious"); } }

        /// <summary>Bul çubuğu.</summary>
        public static string Note_FindNext { get { return Get("Note_FindNext"); } }

        /// <summary>Bul çubuğu.</summary>
        public static string Note_FindClose { get { return Get("Note_FindClose"); } }

        /// <summary>Değiştir düğmesi.</summary>
        public static string Note_Replace { get { return Get("Note_Replace"); } }

        /// <summary>Değiştir ipucu.</summary>
        public static string Note_ReplaceHint { get { return Get("Note_ReplaceHint"); } }

        /// <summary>Tümünü değiştir düğmesi.</summary>
        public static string Note_ReplaceAll { get { return Get("Note_ReplaceAll"); } }

        /// <summary>Tümünü değiştir ipucu.</summary>
        public static string Note_ReplaceAllHint { get { return Get("Note_ReplaceAllHint"); } }

        /// <summary>Tümünü değiştir sonucu.</summary>
        public static string Note_ReplacedCount { get { return Get("Note_ReplacedCount"); } }

        /// <summary>Düzenli ifade hatası.</summary>
        public static string Note_FindInvalid { get { return Get("Note_FindInvalid"); } }

        /// <summary>Eşleşme yok.</summary>
        public static string Note_FindNone { get { return Get("Note_FindNone"); } }

        /// <summary>Eşleşme sırası / toplam.</summary>
        public static string Note_FindCount { get { return Get("Note_FindCount"); } }

        /// <summary>Toplam eşleşme.</summary>
        public static string Note_FindTotal { get { return Get("Note_FindTotal"); } }

        /// <summary>Başlık paneli başlığı.</summary>
        public static string Note_Outline { get { return Get("Note_Outline"); } }

        /// <summary>Başlık paneli başlığı ve sayı.</summary>
        public static string Note_OutlineCount { get { return Get("Note_OutlineCount"); } }

        /// <summary>Başlık yokken.</summary>
        public static string Note_OutlineEmpty { get { return Get("Note_OutlineEmpty"); } }

        /// <summary>Araç çubuğu.</summary>
        public static string Note_OutlineToggle { get { return Get("Note_OutlineToggle"); } }

        /// <summary>Ayar.</summary>
        public static string Note_SyncScroll { get { return Get("Note_SyncScroll"); } }

        /// <summary>Ayar.</summary>
        public static string Note_AutoPair { get { return Get("Note_AutoPair"); } }

        /// <summary>Tablo yokken durum çubuğu.</summary>
        public static string Note_NoTable { get { return Get("Note_NoTable"); } }

        /// <summary>Stok tablosu özeti.</summary>
        public static string Filter_StockCount { get { return Get("Filter_StockCount"); } }

        /// <summary>Süzülmüş stok tablosu özeti.</summary>
        public static string Filter_StockCountOf { get { return Get("Filter_StockCountOf"); } }

        /// <summary>Koşu tablosu özeti.</summary>
        public static string Filter_RunCount { get { return Get("Filter_RunCount"); } }

        /// <summary>Süzülmüş koşu tablosu özeti.</summary>
        public static string Filter_RunCountOf { get { return Get("Filter_RunCountOf"); } }

        /// <summary>Koşu süzgeci etiketi.</summary>
        public static string Filter_Result { get { return Get("Filter_Result"); } }

        /// <summary>Koşu süzgeci etiketi.</summary>
        public static string Filter_System { get { return Get("Filter_System"); } }

        /// <summary>Süzgeç temizleme düğmesi.</summary>
        public static string Filter_Clear { get { return Get("Filter_Clear"); } }

        /// <summary>Koşu arama yer tutucusu.</summary>
        public static string Filter_RunSearch { get { return Get("Filter_RunSearch"); } }

        /// <summary>Stok arama yer tutucusu.</summary>
        public static string Filter_StockSearch { get { return Get("Filter_StockSearch"); } }

        /// <summary>Son yapılan iş: mesaj ve saat.</summary>
        public static string LastAction_Format { get { return Get("LastAction_Format"); } }

        /// <summary>Durum çubuğu ipucu.</summary>
        public static string LastAction_Hint { get { return Get("LastAction_Hint"); } }

        /// <summary>Not penceresinde kaydedildi.</summary>
        public static string Note_SavedAction { get { return Get("Note_SavedAction"); } }

        /// <summary>Türe özel alanlar başlığı.</summary>
        public static string Fields_Header { get { return Get("Fields_Header"); } }

        /// <summary>Türe özel alanlar başlığı ve alt tür.</summary>
        public static string Fields_HeaderSub { get { return Get("Fields_HeaderSub"); } }

        /// <summary>Kayıt sayfası: düzey, talep, yapan, teslim, not kartı.</summary>
        public static string Inv_Process { get { return Get("Inv_Process"); } }

        /// <summary>Kısa not kutusunun ipucu metni.</summary>
        public static string QuickNote_Placeholder { get { return Get("QuickNote_Placeholder"); } }

        /// <summary>Yeni kayıt: numara alanının adı.</summary>
        public static string Inv_StockNo { get { return Get("Inv_StockNo"); } }

        /// <summary>Yeni kayıt: ilk durumun kişisi.</summary>
        public static string Inv_RequestedBy { get { return Get("Inv_RequestedBy"); } }

        /// <summary>Yeni kayıt: ilk durumun tarihi.</summary>
        public static string Inv_RequestDate { get { return Get("Inv_RequestDate"); } }

        /// <summary>Kayıt penceresi: etiket kutusu.</summary>
        public static string Inv_Tags { get { return Get("Inv_Tags"); } }

        /// <summary>Etiket kutusu ipucu.</summary>
        public static string Tag_Placeholder { get { return Get("Tag_Placeholder"); } }

        /// <summary>Öneri listesinde tür adı.</summary>
        public static string Tag_Kind { get { return Get("Tag_Kind"); } }

        /// <summary>Etiketin kapsamı: her yerde.</summary>
        public static string Tag_Everywhere { get { return Get("Tag_Everywhere"); } }

        /// <summary>Türler penceresi: etiket bölümü.</summary>
        public static string Types_Tags { get { return Get("Types_Tags"); } }

        /// <summary>Etiket tablosu sütunu.</summary>
        public static string Types_TagName { get { return Get("Types_TagName"); } }

        /// <summary>Etiket tablosu sütunu.</summary>
        public static string Types_TagScope { get { return Get("Types_TagScope"); } }

        /// <summary>Etiket tablosu ipucu.</summary>
        public static string Types_TagsHint { get { return Get("Types_TagsHint"); } }

        /// <summary>Tarih kutusu ipucu.</summary>
        public static string Date_Placeholder { get { return Get("Date_Placeholder"); } }

        /// <summary>Geçersiz tarih.</summary>
        public static string Date_Invalid { get { return Get("Date_Invalid"); } }

        /// <summary>İleri tarih.</summary>
        public static string Date_Future { get { return Get("Date_Future"); } }

        /// <summary>Kablo tanım örneği.</summary>
        public static string Placeholder_NameCable { get { return Get("Placeholder_NameCable"); } }

        /// <summary>Jig tanım örneği.</summary>
        public static string Placeholder_NameJig { get { return Get("Placeholder_NameJig"); } }

        /// <summary>Yazılım tanım örneği.</summary>
        public static string Placeholder_NameSoftware { get { return Get("Placeholder_NameSoftware"); } }

        /// <summary>Not kutusu ipucu.</summary>
        public static string Placeholder_Note { get { return Get("Placeholder_Note"); } }

        /// <summary>Kişi kutusu ipucu.</summary>
        public static string Placeholder_Person { get { return Get("Placeholder_Person"); } }

        /// <summary>Sayı alanı ipucu.</summary>
        public static string Placeholder_Number { get { return Get("Placeholder_Number"); } }

        /// <summary>Birimli sayı alanı ipucu.</summary>
        public static string Placeholder_NumberUnit { get { return Get("Placeholder_NumberUnit"); } }

        /// <summary>Yazı alanı ipucu.</summary>
        public static string Placeholder_Text { get { return Get("Placeholder_Text"); } }

        /// <summary>Süreç: doküman satırı.</summary>
        public static string Inv_Docs { get { return Get("Inv_Docs"); } }

        /// <summary>Doküman hazır.</summary>
        public static string Inv_DocsReady { get { return Get("Inv_DocsReady"); } }

        /// <summary>Düzenle: süreç bölümü.</summary>
        public static string Edit_Process { get { return Get("Edit_Process"); } }

        /// <summary>Yeni kayıt ipucu.</summary>
        public static string Inv_DetailsLater { get { return Get("Inv_DetailsLater"); } }

        /// <summary>Ayarlar: kullanıcı başlığı.</summary>
        public static string Settings_User { get { return Get("Settings_User"); } }

        /// <summary>Ayarlar: kullanıcı açıklaması.</summary>
        public static string Settings_UserHint { get { return Get("Settings_UserHint"); } }

        /// <summary>Türler: kişiler bölümü.</summary>
        public static string Types_People { get { return Get("Types_People"); } }

        /// <summary>Türler: kişi adı sütunu.</summary>
        public static string Types_PersonName { get { return Get("Types_PersonName"); } }

        /// <summary>Türler: kişi rolü sütunu.</summary>
        public static string Types_PersonRole { get { return Get("Types_PersonRole"); } }

        /// <summary>Türler: kişi ekibi sütunu.</summary>
        public static string Types_PersonTeam { get { return Get("Types_PersonTeam"); } }

        /// <summary>Türler: kişiler açıklaması.</summary>
        public static string Types_PeopleHint { get { return Get("Types_PeopleHint"); } }

        /// <summary>Türler: rol listesi başlığı.</summary>
        public static string Types_Roles { get { return Get("Types_Roles"); } }

        /// <summary>Türler: rol listesi açıklaması.</summary>
        public static string Types_RolesHint { get { return Get("Types_RolesHint"); } }

        /// <summary>Tanım ipucu: test gereci.</summary>
        public static string Placeholder_NameEquipment { get { return Get("Placeholder_NameEquipment"); } }

        /// <summary>Çizelge süzgeci: hepsi.</summary>
        public static string Timeline_FilterAll { get { return Get("Timeline_FilterAll"); } }

        /// <summary>Çizelge süzgeci: aşama olayları.</summary>
        public static string Timeline_FilterStage { get { return Get("Timeline_FilterStage"); } }

        /// <summary>Çizelge süzgeci: revizyonlar.</summary>
        public static string Timeline_FilterRevision { get { return Get("Timeline_FilterRevision"); } }

        /// <summary>Çizelge süzgeci: konum değişiklikleri.</summary>
        public static string Timeline_FilterLocation { get { return Get("Timeline_FilterLocation"); } }

        /// <summary>Çizelge süzgeci: notlar.</summary>
        public static string Timeline_FilterNote { get { return Get("Timeline_FilterNote"); } }

        /// <summary>Çizelge süzgeci: yalnız stokun kendi olayları.</summary>
        public static string Timeline_FilterOwn { get { return Get("Timeline_FilterOwn"); } }




        /// <summary>Geçmiş: konum değişikliği (eski → yeni).</summary>
        public static string Inv_LocationChange { get { return Get("Inv_LocationChange"); } }

        /// <summary>Türler: kişi ayrıldı sütunu (önerilerde çıkmaz).</summary>
        public static string Types_PersonLeft { get { return Get("Types_PersonLeft"); } }

        /// <summary>Yapılacaklar: iş kutusu ipucu.</summary>
        public static string Task_Placeholder { get { return Get("Task_Placeholder"); } }

        /// <summary>Yapılacaklar: son tarih kutusu ipucu.</summary>
        public static string Task_DuePlaceholder { get { return Get("Task_DuePlaceholder"); } }

        /// <summary>Yapılacaklar: ekle düğmesi.</summary>
        public static string Task_Add { get { return Get("Task_Add"); } }

        /// <summary>Yapılacaklar süzgeci: açık işler.</summary>
        public static string Task_FilterOpen { get { return Get("Task_FilterOpen"); } }

        /// <summary>Yapılacaklar süzgeci: kullanıcının açık işleri.</summary>
        public static string Task_FilterMine { get { return Get("Task_FilterMine"); } }

        /// <summary>Yapılacaklar süzgeci: biten işler.</summary>
        public static string Task_FilterDone { get { return Get("Task_FilterDone"); } }

        /// <summary>Durum: iş eklendi.</summary>
        public static string Task_Added { get { return Get("Task_Added"); } }

        /// <summary>Durum: iş bitti olarak işaretlendi.</summary>
        public static string Task_Closed { get { return Get("Task_Closed"); } }

        /// <summary>Durum: biten iş yeniden açıldı.</summary>
        public static string Task_Reopened { get { return Get("Task_Reopened"); } }

        /// <summary>Durum: görev satırı okunduğundan beri değişmiş.</summary>
        public static string Task_Changed { get { return Get("Task_Changed"); } }

        /// <summary>Durum: son tarih geçersiz.</summary>
        public static string Task_BadDate { get { return Get("Task_BadDate"); } }

        /// <summary>Yapılacaklar: son tarihi geçmiş iş.</summary>
        public static string Task_Late { get { return Get("Task_Late"); } }

        /// <summary>Yapılacaklar: bitiş tarihi.</summary>
        public static string Task_DoneOn { get { return Get("Task_DoneOn"); } }

        /// <summary>Yapılacaklar: açıklama.</summary>
        public static string Task_Hint { get { return Get("Task_Hint"); } }

        /// <summary>Yapılacak iş kutusunun ipucu</summary>
        public static string Task_InputHint { get { return Get("Task_InputHint"); } }

        /// <summary>Özellikler kartı: hiçbir alan dolu değil</summary>
        public static string Inv_PropertiesEmpty { get { return Get("Inv_PropertiesEmpty"); } }

        /// <summary>Başlangıç sayfası: son açılan proje, stok ve kayıtlar</summary>
        public static string Home_Recent { get { return Get("Home_Recent"); } }

        /// <summary>Başlangıç sayfası: son tarihi geçmiş açık işler</summary>
        public static string Home_Late { get { return Get("Home_Late"); } }

        /// <summary>Başlangıç sayfası: kullanıcının açık işleri</summary>
        public static string Home_Mine { get { return Get("Home_Mine"); } }

        /// <summary>Başlangıç sayfası: iş satırının ipucu</summary>
        public static string Home_TaskHint { get { return Get("Home_TaskHint"); } }

        /// <summary>İş kapatma onayının başlığı</summary>
        public static string Task_ConfirmCloseTitle { get { return Get("Task_ConfirmCloseTitle"); } }

        /// <summary>İş yeniden açma onayının başlığı</summary>
        public static string Task_ConfirmReopenTitle { get { return Get("Task_ConfirmReopenTitle"); } }

        /// <summary>İş kapatma onay düğmesi</summary>
        public static string Task_ConfirmClose { get { return Get("Task_ConfirmClose"); } }

        /// <summary>İş yeniden açma onay düğmesi</summary>
        public static string Task_ConfirmReopen { get { return Get("Task_ConfirmReopen"); } }

        /// <summary>Başlangıç sayfası: proje sayısı (tür adı yoksa)</summary>
        public static string Home_Projects { get { return Get("Home_Projects"); } }

        /// <summary>Başlangıç sayfası: en genel sayılar başlığı</summary>
        public static string Home_All { get { return Get("Home_All"); } }

        /// <summary>Başlangıç sayfası: kullanıcının sayıları başlığı</summary>
        public static string Home_Me { get { return Get("Home_Me"); } }

        /// <summary>Başlangıç sayfası: kullanıcının açık işleri</summary>
        public static string Home_MyOpen { get { return Get("Home_MyOpen"); } }

        /// <summary>Başlangıç sayfası: kullanıcının geciken işleri</summary>
        public static string Home_MyLate { get { return Get("Home_MyLate"); } }

        /// <summary>Başlangıç sayfası: kullanıcının adının geçtiği kayıtlar (talep, yapan …)</summary>
        public static string Home_MyRecords { get { return Get("Home_MyRecords"); } }

        /// <summary>Başlangıç sayfası: stok sayısı (tür adı yoksa)</summary>
        public static string Home_Stocks { get { return Get("Home_Stocks"); } }

        /// <summary>Dikkat kartı başlığı: son tarihi geçmiş açık iş.</summary>
        public static string Alert_LateTaskTitle { get { return Get("Alert_LateTaskTitle"); } }

        /// <summary>Beklenmeyen hata iletisi: {0} hata metni, {1} hata dosyası.</summary>
        public static string Error_Unexpected { get { return Get("Error_Unexpected"); } }

        /// <summary>Beklenmeyen hata penceresinin başlığı.</summary>
        public static string Error_UnexpectedTitle { get { return Get("Error_UnexpectedTitle"); } }

        #endregion

        #region Doğrulamalar

        /// <summary>Doğrulama grubu: İşlevsel</summary>
        public static string Verify_GroupFunctional { get { return Get("Verify_GroupFunctional"); } }

        /// <summary>Doğrulama grubu: Özellik</summary>
        public static string Verify_GroupFeature { get { return Get("Verify_GroupFeature"); } }

        /// <summary>Doğrulama grubu: ÇK (26.11.2026 öncesi ÇK/EMC)</summary>
        public static string Verify_GroupEmc { get { return Get("Verify_GroupEmc"); } }

        /// <summary>Doğrulama grubu: Diğer</summary>
        public static string Verify_GroupOther { get { return Get("Verify_GroupOther"); } }

        /// <summary>Doğrulama durumu: Bekliyor</summary>
        public static string Verify_StatusPending { get { return Get("Verify_StatusPending"); } }

        /// <summary>Doğrulama durumu: Geçti</summary>
        public static string Verify_StatusPassed { get { return Get("Verify_StatusPassed"); } }

        /// <summary>Doğrulama durumu: Kaldı</summary>
        public static string Verify_StatusFailed { get { return Get("Verify_StatusFailed"); } }

        /// <summary>Doğrulama grubu başlığında geçen madde sayısı; {0} sayı.</summary>
        public static string Verify_Passed { get { return Get("Verify_Passed"); } }

        /// <summary>Stok sayı satırı: geçen / toplam madde.</summary>
        public static string Verify_Summary { get { return Get("Verify_Summary"); } }

        /// <summary>Doğrulamalar: madde ekleme düğmesi (+ simgesiyle).</summary>
        public static string Verify_Add { get { return Get("Verify_Add"); } }

        /// <summary>Madde ekleme penceresinin başlığı.</summary>
        public static string Verify_DialogTitle { get { return Get("Verify_DialogTitle"); } }

        /// <summary>Pencere alanı: madde metni.</summary>
        public static string Verify_FieldText { get { return Get("Verify_FieldText"); } }

        /// <summary>Pencere alanı: grup.</summary>
        public static string Verify_FieldGroup { get { return Get("Verify_FieldGroup"); } }

        /// <summary>Pencere alanı ve sütun: alt grup.</summary>
        public static string Verify_FieldSubGroup { get { return Get("Verify_FieldSubGroup"); } }

        /// <summary>Pencere alanı ve sütun: altyapı.</summary>
        public static string Verify_FieldFacility { get { return Get("Verify_FieldFacility"); } }

        /// <summary>Pencere alanı ve sütun: TG no.</summary>
        public static string Verify_FieldTgNo { get { return Get("Verify_FieldTgNo"); } }

        /// <summary>Pencere alanı ve sütun: durum.</summary>
        public static string Verify_FieldStatus { get { return Get("Verify_FieldStatus"); } }

        /// <summary>Sütun: sıra numarası.</summary>
        public static string Verify_ColumnNo { get { return Get("Verify_ColumnNo"); } }

        /// <summary>Madde metni ipucu.</summary>
        public static string Verify_PlaceholderText { get { return Get("Verify_PlaceholderText"); } }

        /// <summary>Alt grup ipucu.</summary>
        public static string Verify_PlaceholderSubGroup { get { return Get("Verify_PlaceholderSubGroup"); } }

        /// <summary>Altyapı ipucu.</summary>
        public static string Verify_PlaceholderFacility { get { return Get("Verify_PlaceholderFacility"); } }

        /// <summary>TG no ipucu.</summary>
        public static string Verify_PlaceholderTgNo { get { return Get("Verify_PlaceholderTgNo"); } }

        /// <summary>Altyapı alanının altındaki açıklama.</summary>
        public static string Verify_FacilityHint { get { return Get("Verify_FacilityHint"); } }

        /// <summary>Pencerede: arka arkaya madde girme kutusu.</summary>
        public static string Verify_KeepOpen { get { return Get("Verify_KeepOpen"); } }

        /// <summary>Madde metni boşken hata.</summary>
        public static string Verify_TextRequired { get { return Get("Verify_TextRequired"); } }

        /// <summary>Md yazılamadığında hata; {0} ayrıntı.</summary>
        public static string Verify_WriteFailed { get { return Get("Verify_WriteFailed"); } }

        /// <summary>Durum çubuğu: madde eklendi; {0} numara, {1} metin.</summary>
        public static string Verify_Added { get { return Get("Verify_Added"); } }

        /// <summary>Doğrulamalar boşken.</summary>
        public static string Verify_Empty { get { return Get("Verify_Empty"); } }

        /// <summary>Yeni doğrulama dosyasının içeriği; {0} stok no.</summary>
        public static string Verify_FileTemplate { get { return Get("Verify_FileTemplate"); } }

        /// <summary>Yeni altyapı listesinin içeriği.</summary>
        public static string Verify_FacilityTemplate { get { return Get("Verify_FacilityTemplate"); } }

        /// <summary>Seçim listesinde boş seçenek.</summary>
        public static string Verify_None { get { return Get("Verify_None"); } }

        /// <summary>Toplantı: mail dosyası alanı.</summary>
        public static string Journal_Mail { get { return Get("Journal_Mail"); } }

        /// <summary>Mail dosyası seçme düğmesi.</summary>
        public static string Journal_MailPick { get { return Get("Journal_MailPick"); } }

        /// <summary>Mail seçme penceresinin başlığı.</summary>
        public static string Journal_MailPickTitle { get { return Get("Journal_MailPickTitle"); } }

        /// <summary>Mail alanının açıklaması.</summary>
        public static string Journal_MailHint { get { return Get("Journal_MailHint"); } }

        /// <summary>Mail seçilmemişse.</summary>
        public static string Journal_MailNone { get { return Get("Journal_MailNone"); } }

        /// <summary>Mail alanına başka dosya verilince.</summary>
        public static string Journal_MailOnlyMsg { get { return Get("Journal_MailOnlyMsg"); } }

        /// <summary>Kayıttaki mail dosyası yoksa.</summary>
        public static string Journal_MailMissing { get { return Get("Journal_MailMissing"); } }

        /// <summary>Mail kaldırma düğmesinin ipucu.</summary>
        public static string Journal_MailRemove { get { return Get("Journal_MailRemove"); } }

        /// <summary>Kartın mail düğmesinin ipucu.</summary>
        public static string Timeline_OpenMail { get { return Get("Timeline_OpenMail"); } }

        /// <summary>Revizyon: stok no alanı.</summary>
        public static string Revision_Stock { get { return Get("Revision_Stock"); } }

        /// <summary>Stok no açıklaması.</summary>
        public static string Revision_StockHint { get { return Get("Revision_StockHint"); } }

        /// <summary>Revizyon: yeni rev alanı.</summary>
        public static string Revision_New { get { return Get("Revision_New"); } }

        /// <summary>Önceki revizyon bilgisi.</summary>
        public static string Revision_Previous { get { return Get("Revision_Previous"); } }

        /// <summary>Önceki revizyon yoksa.</summary>
        public static string Revision_First { get { return Get("Revision_First"); } }

        /// <summary>Revizyon: değişiklik no alanı.</summary>
        public static string Revision_ChangeNo { get { return Get("Revision_ChangeNo"); } }

        /// <summary>Değişiklik no açıklaması.</summary>
        public static string Revision_ChangeNoHint { get { return Get("Revision_ChangeNoHint"); } }

        /// <summary>Malzeme talebinde kalem ekleme düğmesi.</summary>
        public static string Request_AddItem { get { return Get("Request_AddItem"); } }

        /// <summary>&quot;Talep&quot; işlemi.</summary>
        public static string Event_Request { get { return Get("Event_Request"); } }

        /// <summary>Talep türü: mekanik jig.</summary>
        public static string Request_Mechanic { get { return Get("Request_Mechanic"); } }

        /// <summary>Talep türü: kablaj.</summary>
        public static string Request_Cable { get { return Get("Request_Cable"); } }

        /// <summary>Talep türü: cihaz.</summary>
        public static string Request_Device { get { return Get("Request_Device"); } }

        /// <summary>Talep türü: malzeme (ambar).</summary>
        public static string Request_Material { get { return Get("Request_Material"); } }

        /// <summary>Talep türü: test altyapısı.</summary>
        public static string Request_Infra { get { return Get("Request_Infra"); } }

        /// <summary>Talep türü: test destek.</summary>
        public static string Request_Support { get { return Get("Request_Support"); } }

        /// <summary>Talep türü: diğer.</summary>
        public static string Request_Other { get { return Get("Request_Other"); } }

        /// <summary>Talep durumu: açık.</summary>
        public static string Request_StatusOpen { get { return Get("Request_StatusOpen"); } }

        /// <summary>Talep durumu: teslim alındı.</summary>
        public static string Request_StatusDelivered { get { return Get("Request_StatusDelivered"); } }

        /// <summary>Talep durumu: iptal.</summary>
        public static string Request_StatusCancelled { get { return Get("Request_StatusCancelled"); } }

        /// <summary>Talep: istenen tarih geçti.</summary>
        public static string Request_DueLate { get { return Get("Request_DueLate"); } }

        /// <summary>Teslim kaydının açıklaması.</summary>
        public static string Request_DeliveredBody { get { return Get("Request_DeliveredBody"); } }

        /// <summary>Teslim alınınca durum mesajı.</summary>
        public static string Request_Delivered { get { return Get("Request_Delivered"); } }

        /// <summary>Talep: tür alanı.</summary>
        public static string Request_Type { get { return Get("Request_Type"); } }

        /// <summary>Talep: numara alanı.</summary>
        public static string Request_No { get { return Get("Request_No"); } }

        /// <summary>Talep no açıklaması.</summary>
        public static string Request_NoHint { get { return Get("Request_NoHint"); } }

        /// <summary>Talep: istendiği yer alanı.</summary>
        public static string Request_From { get { return Get("Request_From"); } }

        /// <summary>Kimden açıklaması.</summary>
        public static string Request_FromHint { get { return Get("Request_FromHint"); } }

        /// <summary>Talep: istenen tarih alanı.</summary>
        public static string Request_Due { get { return Get("Request_Due"); } }

        /// <summary>Talep: ilgili envanter kaydı alanı.</summary>
        public static string Request_Record { get { return Get("Request_Record"); } }

        /// <summary>İlgili kayıt açıklaması.</summary>
        public static string Request_RecordHint { get { return Get("Request_RecordHint"); } }

        /// <summary>Talep: malzeme kalemleri alanı.</summary>
        public static string Request_Items { get { return Get("Request_Items"); } }

        /// <summary>Kalemler açıklaması.</summary>
        public static string Request_ItemsHint { get { return Get("Request_ItemsHint"); } }

        /// <summary>Kalem: stok no sütunu.</summary>
        public static string Request_ItemStock { get { return Get("Request_ItemStock"); } }

        /// <summary>Kalem: tanım sütunu.</summary>
        public static string Request_ItemName { get { return Get("Request_ItemName"); } }

        /// <summary>Kalem: adet sütunu.</summary>
        public static string Request_ItemQty { get { return Get("Request_ItemQty"); } }

        /// <summary>Talep: istenen anlatımı alanı.</summary>
        public static string Request_Detail { get { return Get("Request_Detail"); } }

        /// <summary>Test altyapı talebinde istenen ipucu.</summary>
        public static string Request_InfraHint { get { return Get("Request_InfraHint"); } }

        /// <summary>Test destek talebinde istenen ipucu.</summary>
        public static string Request_SupportHint { get { return Get("Request_SupportHint"); } }

        /// <summary>Kartta talebi kapatan düğme.</summary>
        public static string Request_DeliverButton { get { return Get("Request_DeliverButton"); } }

        /// <summary>Yapılacaklar sekmesinde açık talepler başlığı.</summary>
        public static string Request_OpenTitle { get { return Get("Request_OpenTitle"); } }

        /// <summary>Karar: karar veren alanı.</summary>
        public static string Journal_DecidedBy { get { return Get("Journal_DecidedBy"); } }

        /// <summary>Karar veren alanının açıklaması.</summary>
        public static string Journal_DecidedByHint { get { return Get("Journal_DecidedByHint"); } }

        /// <summary>Kararda ilgili madde açıklaması.</summary>
        public static string Journal_DecisionItemHint { get { return Get("Journal_DecisionItemHint"); } }

        /// <summary>Karar: ilgili madde alanı.</summary>
        public static string Journal_DecisionItem { get { return Get("Journal_DecisionItem"); } }

        /// <summary>Ortam: Outlook (e-postayla yazışma).</summary>
        public static string Setting_Email { get { return Get("Setting_Email"); } }

        /// <summary>Toplantıda açıklama alanının adı.</summary>
        public static string Journal_Notes { get { return Get("Journal_Notes"); } }

        /// <summary>Toplantı: katılımcılar alanı.</summary>
        public static string Journal_Participants { get { return Get("Journal_Participants"); } }

        /// <summary>Toplantı: ortam alanı.</summary>
        public static string Journal_Setting { get { return Get("Journal_Setting"); } }

        /// <summary>Ortam alanının açıklaması.</summary>
        public static string Journal_SettingHint { get { return Get("Journal_SettingHint"); } }

        /// <summary>Toplantı: kararlar alanı.</summary>
        public static string Journal_Decisions { get { return Get("Journal_Decisions"); } }

        /// <summary>Kararlar alanının açıklaması.</summary>
        public static string Journal_DecisionsHint { get { return Get("Journal_DecisionsHint"); } }

        /// <summary>Ortam: yüz yüze.</summary>
        public static string Setting_FaceToFace { get { return Get("Setting_FaceToFace"); } }

        /// <summary>Ortam: Teams.</summary>
        public static string Setting_Teams { get { return Get("Setting_Teams"); } }

        /// <summary>Ortam: Skype.</summary>
        public static string Setting_Skype { get { return Get("Setting_Skype"); } }

        /// <summary>Ortam: Zoom.</summary>
        public static string Setting_Zoom { get { return Get("Setting_Zoom"); } }

        /// <summary>Ortam: telefon.</summary>
        public static string Setting_Phone { get { return Get("Setting_Phone"); } }

        /// <summary>Kartta kararlar kutusunun başlığı.</summary>
        public static string Timeline_Decisions { get { return Get("Timeline_Decisions"); } }

        /// <summary>Kart kapalıyken kararlar rozeti.</summary>
        public static string Timeline_HasDecisions { get { return Get("Timeline_HasDecisions"); } }

        /// <summary>Ölçüm kutusu: klasör alanı.</summary>
        public static string Journal_FolderLabel { get { return Get("Journal_FolderLabel"); } }

        /// <summary>Ölçüm klasörü kutusu.</summary>
        public static string Journal_CreateFolder { get { return Get("Journal_CreateFolder"); } }

        /// <summary>Ölçüm klasörünün yolu.</summary>
        public static string Journal_FolderHint { get { return Get("Journal_FolderHint"); } }

        /// <summary>Klasör açılınca durum mesajı.</summary>
        public static string Journal_FolderCreated { get { return Get("Journal_FolderCreated"); } }

        /// <summary>Kart menüsü: ölçüm klasörü oluştur.</summary>
        public static string Timeline_CreateFolder { get { return Get("Timeline_CreateFolder"); } }

        /// <summary>Kart menüsü: kaydı düzenle.</summary>
        public static string Timeline_Edit { get { return Get("Timeline_Edit"); } }

        /// <summary>Kartın klasör düğmesinin ipucu.</summary>
        public static string Timeline_OpenFolder { get { return Get("Timeline_OpenFolder"); } }

        /// <summary>Doğrulama satırında deneme sayısı.</summary>
        public static string Verify_AttemptCount { get { return Get("Verify_AttemptCount"); } }

        /// <summary>&quot;Ölçüm&quot; işlemi.</summary>
        public static string Event_Measurement { get { return Get("Event_Measurement"); } }

        /// <summary>Kayıt penceresi: bağlı doğrulama maddesi alanı.</summary>
        public static string Journal_Item { get { return Get("Journal_Item"); } }

        /// <summary>Madde listesi: maddeye bağlı olmayan ölçüm.</summary>
        public static string Journal_ItemNone { get { return Get("Journal_ItemNone"); } }

        /// <summary>Madde listesi: yeni ek madde açma seçeneği.</summary>
        public static string Journal_ItemNew { get { return Get("Journal_ItemNew"); } }

        /// <summary>Madde alanının açıklaması.</summary>
        public static string Journal_ItemHint { get { return Get("Journal_ItemHint"); } }

        /// <summary>Kayıt penceresi: ölçüm sonucu alanı.</summary>
        public static string Journal_Result { get { return Get("Journal_Result"); } }

        /// <summary>Ölçüm sonucu: bilgi amaçlı.</summary>
        public static string Journal_ResultInfo { get { return Get("Journal_ResultInfo"); } }

        /// <summary>Sonuç seçilince maddenin durum değişimi.</summary>
        public static string Journal_ResultChange { get { return Get("Journal_ResultChange"); } }

        /// <summary>Madde yokken sonuç açıklaması.</summary>
        public static string Journal_ResultNoItem { get { return Get("Journal_ResultNoItem"); } }

        /// <summary>Madde seçiliyken sonuç açıklaması.</summary>
        public static string Journal_ResultHint { get { return Get("Journal_ResultHint"); } }

        /// <summary>Yeni ek madde kutusunun başlığı.</summary>
        public static string Journal_NewItemCaption { get { return Get("Journal_NewItemCaption"); } }

        /// <summary>Yeni ek madde: metin alanı.</summary>
        public static string Journal_NewItemText { get { return Get("Journal_NewItemText"); } }

        /// <summary>Yeni ek madde: kaynak alanı.</summary>
        public static string Journal_NewItemSource { get { return Get("Journal_NewItemSource"); } }

        /// <summary>Yeni ek madde: kaynak ipucu.</summary>
        public static string Journal_NewItemSourceHint { get { return Get("Journal_NewItemSourceHint"); } }

        /// <summary>Yeni ek madde: metin ipucu.</summary>
        public static string Journal_NewItemPlaceholder { get { return Get("Journal_NewItemPlaceholder"); } }

        /// <summary>Doğrulama satırı: ölçüm kaydı ekleme düğmesi.</summary>
        public static string Verify_AddAttempt { get { return Get("Verify_AddAttempt"); } }

        /// <summary>Deneme düğmesinin ipucu.</summary>
        public static string Verify_AddAttemptHint { get { return Get("Verify_AddAttemptHint"); } }

        /// <summary>Açık satırda deneme listesi başlığı.</summary>
        public static string Verify_Attempts { get { return Get("Verify_Attempts"); } }

        /// <summary>Açık satırda deneme yoksa.</summary>
        public static string Verify_NoAttempts { get { return Get("Verify_NoAttempts"); } }

        /// <summary>Yapılacak iş penceresi: başlık.</summary>
        public static string TaskDialog_Title { get { return Get("TaskDialog_Title"); } }

        /// <summary>Yapılacak iş penceresi: hangi nota yazıldığı.</summary>
        public static string TaskDialog_Target { get { return Get("TaskDialog_Target"); } }

        /// <summary>Yapılacak iş penceresi: iş alanı.</summary>
        public static string Task_FieldTitle { get { return Get("Task_FieldTitle"); } }

        /// <summary>Yapılacak iş penceresi: işlem ipucu.</summary>
        public static string Task_KindHint { get { return Get("Task_KindHint"); } }

        /// <summary>Yapılacak iş penceresi: açıklama ipucu.</summary>
        public static string Task_BodyHint { get { return Get("Task_BodyHint"); } }

        /// <summary>Yapılacak iş penceresi: kişi alanı.</summary>
        public static string Task_FieldPeople { get { return Get("Task_FieldPeople"); } }

        /// <summary>Yapılacak iş penceresi: kişi kutusu ipucu.</summary>
        public static string Task_PeoplePlaceholder { get { return Get("Task_PeoplePlaceholder"); } }

        /// <summary>Yapılacak iş penceresi: kişi açıklaması.</summary>
        public static string Task_PeopleHint { get { return Get("Task_PeopleHint"); } }

        /// <summary>Yapılacak iş penceresi: son tarih alanı.</summary>
        public static string Task_FieldDue { get { return Get("Task_FieldDue"); } }

        /// <summary>Yapılacak iş penceresi: son tarih ipucu.</summary>
        public static string Task_DueHint { get { return Get("Task_DueHint"); } }

        /// <summary>Son tarih kısayolu: bugün.</summary>
        public static string Task_DueToday { get { return Get("Task_DueToday"); } }

        /// <summary>Son tarih kısayolu: yarın.</summary>
        public static string Task_DueTomorrow { get { return Get("Task_DueTomorrow"); } }

        /// <summary>Son tarih kısayolu: bu cuma.</summary>
        public static string Task_DueWeek { get { return Get("Task_DueWeek"); } }

        /// <summary>Son tarih kısayolu: bir hafta sonra.</summary>
        public static string Task_DueNext { get { return Get("Task_DueNext"); } }

        /// <summary>Son tarih kısayolu: tarihsiz.</summary>
        public static string Task_DueNone { get { return Get("Task_DueNone"); } }

        /// <summary>Yapılacak iş penceresi: ilgili doğrulama maddesi.</summary>
        public static string Task_FieldItem { get { return Get("Task_FieldItem"); } }

        /// <summary>Yapılacak iş penceresi: ilgili madde ipucu.</summary>
        public static string Task_ItemHint { get { return Get("Task_ItemHint"); } }

        /// <summary>İlgili madde: seçilmedi.</summary>
        public static string Task_NoItem { get { return Get("Task_NoItem"); } }

        /// <summary>Zaman çizelgesi: yapılacak iş ekle düğmesi.</summary>
        public static string Timeline_AddTask { get { return Get("Timeline_AddTask"); } }

        /// <summary>Zaman çizelgesi: iş ekle düğmesi ipucu.</summary>
        public static string Timeline_AddTaskHint { get { return Get("Timeline_AddTaskHint"); } }

        /// <summary>Not Obsidian kasası dışında: Pusula'da açıldı uyarısı.</summary>
        public static string NoteApp_NotInVault { get { return Get("NoteApp_NotInVault"); } }

        /// <summary>Zaman çizelgesi kartı: notta aç düğmesinin kısa adı.</summary>
        public static string Timeline_OpenNoteShort { get { return Get("Timeline_OpenNoteShort"); } }

        /// <summary>Durum çubuğu: kök yok.</summary>
        public static string StatusBar_NoRoot { get { return Get("StatusBar_NoRoot"); } }

        /// <summary>Durum çubuğu: izleme güncel.</summary>
        public static string StatusBar_UpToDate { get { return Get("StatusBar_UpToDate"); } }

        /// <summary>Durum çubuğu: diskte değişiklik var.</summary>
        public static string StatusBar_Changed { get { return Get("StatusBar_Changed"); } }

        /// <summary>Durum çubuğu: stok ve açık iş sayısı.</summary>
        public static string StatusBar_Counts { get { return Get("StatusBar_Counts"); } }

        /// <summary>Durum çubuğu: geciken iş sayısı.</summary>
        public static string StatusBar_Late { get { return Get("StatusBar_Late"); } }

        /// <summary>Durum çubuğu: son işin dosyasını aç ipucu.</summary>
        public static string StatusBar_OpenLast { get { return Get("StatusBar_OpenLast"); } }

        /// <summary>Zaman çizelgesi kartı: notta aç düğmesinin ipucu.</summary>
        public static string Timeline_OpenNote { get { return Get("Timeline_OpenNote"); } }

        /// <summary>Doğrulama satırı menüsü: maddenin dosyasını aç.</summary>
        public static string Verify_OpenInFile { get { return Get("Verify_OpenInFile"); } }

        /// <summary>Kayıt penceresi: olay seçiliyken açıklama.</summary>
        public static string Journal_RecordHintDone { get { return Get("Journal_RecordHintDone"); } }

        /// <summary>Kayıt penceresi: yapılacak iş seçiliyken açıklama.</summary>
        public static string Journal_RecordHintPlanned { get { return Get("Journal_RecordHintPlanned"); } }

        /// <summary>İş bitirme onayı: zaman çizelgesine de yaz seçeneği.</summary>
        public static string Task_AlsoJournal { get { return Get("Task_AlsoJournal"); } }

        /// <summary>İşlem türü.</summary>
        public static string Event_Preparation { get { return Get("Event_Preparation"); } }

        /// <summary>İşlem türü.</summary>
        public static string Event_Issue { get { return Get("Event_Issue"); } }

        /// <summary>İşlem türü.</summary>
        public static string Event_Solution { get { return Get("Event_Solution"); } }

        /// <summary>Önem: kritik.</summary>
        public static string Importance_Critical { get { return Get("Importance_Critical"); } }

        /// <summary>Eski notlardaki önem (Önemli sayılır).</summary>
        public static string Importance_Legacy { get { return Get("Importance_Legacy"); } }

        /// <summary>Saatsiz kayıt.</summary>
        public static string Timeline_AllDay { get { return Get("Timeline_AllDay"); } }

        /// <summary>Yapılacak bölümü / çipi.</summary>
        public static string Timeline_Planned { get { return Get("Timeline_Planned"); } }

        /// <summary>Yeni işlem türleri dosyasının şablonu.</summary>
        public static string Timeline_KindsTemplate { get { return Get("Timeline_KindsTemplate"); } }

        /// <summary>Zaman çizelgesi: + Kayıt.</summary>
        public static string Timeline_Add { get { return Get("Timeline_Add"); } }

        /// <summary>+ Kayıt ipucu.</summary>
        public static string Timeline_AddHint { get { return Get("Timeline_AddHint"); } }

        /// <summary>Süzgeç.</summary>
        public static string Timeline_FilterDone { get { return Get("Timeline_FilterDone"); } }

        /// <summary>Süzgeç.</summary>
        public static string Timeline_FilterPlanned { get { return Get("Timeline_FilterPlanned"); } }

        /// <summary>Süzgeç.</summary>
        public static string Timeline_FilterImportant { get { return Get("Timeline_FilterImportant"); } }

        /// <summary>Pencere: yapıldı / yapılacak.</summary>
        public static string Journal_Record { get { return Get("Journal_Record"); } }

        /// <summary>Pencere.</summary>
        public static string Journal_Done { get { return Get("Journal_Done"); } }

        /// <summary>Pencere.</summary>
        public static string Journal_PlannedChoice { get { return Get("Journal_PlannedChoice"); } }

        /// <summary>Pencere alanı.</summary>
        public static string Journal_DateTime { get { return Get("Journal_DateTime"); } }

        /// <summary>Pencere ipucu.</summary>
        public static string Journal_DateTimeHint { get { return Get("Journal_DateTimeHint"); } }

        /// <summary>Yapılacak seçilince ipucu.</summary>
        public static string Journal_PlannedHint { get { return Get("Journal_PlannedHint"); } }

        /// <summary>+ Yeni işlem.</summary>
        public static string Journal_NewKind { get { return Get("Journal_NewKind"); } }

        /// <summary>Yeni işlem adı yer tutucu.</summary>
        public static string Journal_NewKindName { get { return Get("Journal_NewKindName"); } }

        /// <summary>Yeni işlemi ekle.</summary>
        public static string Journal_NewKindAdd { get { return Get("Journal_NewKindAdd"); } }

        /// <summary>Yeni işlem açıklaması.</summary>
        public static string Journal_NewKindHint { get { return Get("Journal_NewKindHint"); } }

        /// <summary>Doğrulama tablosu sütun ayırıcısının ipucu.</summary>
        public static string Verify_ColumnGripHint { get { return Get("Verify_ColumnGripHint"); } }

        /// <summary>Doğrulama durumu: hazırlık (jig, kablo, yazılım, altyapı).</summary>
        public static string Verify_StatusPreparing { get { return Get("Verify_StatusPreparing"); } }

        /// <summary>Doğrulama durumu: ölçüldü, analiz / rapor.</summary>
        public static string Verify_StatusEvaluating { get { return Get("Verify_StatusEvaluating"); } }

        /// <summary>Doğrulama durumu: sapma / feragat ile kabul.</summary>
        public static string Verify_StatusConditional { get { return Get("Verify_StatusConditional"); } }

        /// <summary>Yöntem.</summary>
        public static string Verify_MethodTest { get { return Get("Verify_MethodTest"); } }

        /// <summary>Yöntem.</summary>
        public static string Verify_MethodInspection { get { return Get("Verify_MethodInspection"); } }

        /// <summary>Yöntem.</summary>
        public static string Verify_MethodDocument { get { return Get("Verify_MethodDocument"); } }

        /// <summary>Yöntem.</summary>
        public static string Verify_MethodDemonstration { get { return Get("Verify_MethodDemonstration"); } }

        /// <summary>Yöntem.</summary>
        public static string Verify_MethodOther { get { return Get("Verify_MethodOther"); } }

        /// <summary>Tür: şartnamede yazan.</summary>
        public static string Verify_KindBasic { get { return Get("Verify_KindBasic"); } }

        /// <summary>Tür: temel için tasarımcının koyduğu.</summary>
        public static string Verify_KindDerived { get { return Get("Verify_KindDerived"); } }

        /// <summary>Grup özeti; {0} madde sayısı.</summary>
        public static string Verify_GroupCount { get { return Get("Verify_GroupCount"); } }

        /// <summary>Grup özeti; {0} kalan.</summary>
        public static string Verify_Failed { get { return Get("Verify_Failed"); } }

        /// <summary>Açılan satır: plan özeti altyapı.</summary>
        public static string Verify_PlanFacility { get { return Get("Verify_PlanFacility"); } }

        /// <summary>Açılan satır: plan yok.</summary>
        public static string Verify_PlanEmpty { get { return Get("Verify_PlanEmpty"); } }

        /// <summary>Açılan satır: rapor yok.</summary>
        public static string Verify_ReportEmpty { get { return Get("Verify_ReportEmpty"); } }

        /// <summary>Doküman numarası yok.</summary>
        public static string Verify_DocNone { get { return Get("Verify_DocNone"); } }

        /// <summary>Doküman yayınlandı (revizyon eki).</summary>
        public static string Verify_DocPublished { get { return Get("Verify_DocPublished"); } }

        /// <summary>Doküman hazırlanıyor (_XX ya da sonu rakamlı).</summary>
        public static string Verify_DocDraft { get { return Get("Verify_DocDraft"); } }

        /// <summary>Doküman türü.</summary>
        public static string Verify_DocRequirement { get { return Get("Verify_DocRequirement"); } }

        /// <summary>Doküman türü.</summary>
        public static string Verify_DocDesigner { get { return Get("Verify_DocDesigner"); } }

        /// <summary>Doküman türü.</summary>
        public static string Verify_DocPlan { get { return Get("Verify_DocPlan"); } }

        /// <summary>Doküman türü.</summary>
        public static string Verify_DocReport { get { return Get("Verify_DocReport"); } }

        /// <summary>Doküman alanı yer tutucusu.</summary>
        public static string Verify_DocRequirementHint { get { return Get("Verify_DocRequirementHint"); } }

        /// <summary>Doküman alanı yer tutucusu.</summary>
        public static string Verify_DocDesignerHint { get { return Get("Verify_DocDesignerHint"); } }

        /// <summary>Doküman alanı yer tutucusu.</summary>
        public static string Verify_DocPlanHint { get { return Get("Verify_DocPlanHint"); } }

        /// <summary>Doküman alanı yer tutucusu.</summary>
        public static string Verify_DocReportHint { get { return Get("Verify_DocReportHint"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Verify_DocsSaved { get { return Get("Verify_DocsSaved"); } }

        /// <summary>Doküman düğmesi ve pencere başlığı.</summary>
        public static string Verify_Documents { get { return Get("Verify_Documents"); } }

        /// <summary>Açılan satır: bu temele bağlı türetilmiş maddeler.</summary>
        public static string Verify_Children { get { return Get("Verify_Children"); } }

        /// <summary>Sütun başlığı.</summary>
        public static string Verify_ColRequirement { get { return Get("Verify_ColRequirement"); } }

        /// <summary>Sütun başlığı.</summary>
        public static string Verify_ColKind { get { return Get("Verify_ColKind"); } }

        /// <summary>Sütun başlığı.</summary>
        public static string Verify_ColMethod { get { return Get("Verify_ColMethod"); } }

        /// <summary>Sütun başlığı.</summary>
        public static string Verify_ColPlan { get { return Get("Verify_ColPlan"); } }

        /// <summary>Sütun başlığı.</summary>
        public static string Verify_ColReport { get { return Get("Verify_ColReport"); } }

        /// <summary>Pencere alanı.</summary>
        public static string Verify_FieldTitle { get { return Get("Verify_FieldTitle"); } }

        /// <summary>Pencere alanı.</summary>
        public static string Verify_FieldDescription { get { return Get("Verify_FieldDescription"); } }

        /// <summary>Pencere alanı.</summary>
        public static string Verify_FieldRequirement { get { return Get("Verify_FieldRequirement"); } }

        /// <summary>Pencere alanı.</summary>
        public static string Verify_FieldSource { get { return Get("Verify_FieldSource"); } }

        /// <summary>Pencere alanı.</summary>
        public static string Verify_FieldKind { get { return Get("Verify_FieldKind"); } }

        /// <summary>Pencere alanı.</summary>
        public static string Verify_FieldParent { get { return Get("Verify_FieldParent"); } }

        /// <summary>Pencere alanı.</summary>
        public static string Verify_FieldMethod { get { return Get("Verify_FieldMethod"); } }

        /// <summary>Pencere alanı.</summary>
        public static string Verify_FieldPlanReport { get { return Get("Verify_FieldPlanReport"); } }

        /// <summary>Yer tutucu.</summary>
        public static string Verify_PlaceholderTitle { get { return Get("Verify_PlaceholderTitle"); } }

        /// <summary>Yer tutucu.</summary>
        public static string Verify_PlaceholderDescription { get { return Get("Verify_PlaceholderDescription"); } }

        /// <summary>Yer tutucu.</summary>
        public static string Verify_PlaceholderRequirement { get { return Get("Verify_PlaceholderRequirement"); } }

        /// <summary>Yer tutucu.</summary>
        public static string Verify_PlaceholderSource { get { return Get("Verify_PlaceholderSource"); } }

        /// <summary>Yer tutucu.</summary>
        public static string Verify_PlaceholderTp { get { return Get("Verify_PlaceholderTp"); } }

        /// <summary>Yer tutucu.</summary>
        public static string Verify_PlaceholderTr { get { return Get("Verify_PlaceholderTr"); } }

        /// <summary>Doğrulama durumu: Planlandı.</summary>
        public static string Verify_StatusPlanned { get { return Get("Verify_StatusPlanned"); } }

        /// <summary>Sütun / alan: test planı numarası.</summary>
        public static string Verify_FieldTpNo { get { return Get("Verify_FieldTpNo"); } }

        /// <summary>Sütun / alan: test raporu numarası.</summary>
        public static string Verify_FieldTrNo { get { return Get("Verify_FieldTrNo"); } }

        /// <summary>Pencerede TG / TP / TR numaralarının alanı.</summary>
        public static string Verify_FieldDocs { get { return Get("Verify_FieldDocs"); } }

        /// <summary>Doküman no alanının açıklaması.</summary>
        public static string Verify_DocsHint { get { return Get("Verify_DocsHint"); } }

        /// <summary>Metni boş satırda (yalnız alt grup) gösterilen yazı.</summary>
        public static string Verify_TextLater { get { return Get("Verify_TextLater"); } }

        /// <summary>Metin ve alt grup boşken hata.</summary>
        public static string Verify_TextOrSubGroup { get { return Get("Verify_TextOrSubGroup"); } }

        /// <summary>Doğrulama durumu: Yapılıyor.</summary>
        public static string Verify_StatusInProgress { get { return Get("Verify_StatusInProgress"); } }

        /// <summary>Doğrulama durumu: Tekrarlanacak.</summary>
        public static string Verify_StatusRepeat { get { return Get("Verify_StatusRepeat"); } }

        /// <summary>Doğrulama durumu: Kapsam dışı (ilerlemeye sayılmaz).</summary>
        public static string Verify_StatusNotApplicable { get { return Get("Verify_StatusNotApplicable"); } }

        /// <summary>Düzenleme penceresi başlığı.</summary>
        public static string Verify_EditTitle { get { return Get("Verify_EditTitle"); } }

        /// <summary>Düzenleme penceresi onay düğmesi.</summary>
        public static string Verify_Save { get { return Get("Verify_Save"); } }

        /// <summary>Satır menüsü: düzenle.</summary>
        public static string Verify_Edit { get { return Get("Verify_Edit"); } }

        /// <summary>Satır menüsü / onay düğmesi: sil.</summary>
        public static string Verify_Delete { get { return Get("Verify_Delete"); } }

        /// <summary>Silme onayı başlığı.</summary>
        public static string Verify_DeleteTitle { get { return Get("Verify_DeleteTitle"); } }

        /// <summary>Silme onayı metni; {0} numara, {1} madde.</summary>
        public static string Verify_DeleteText { get { return Get("Verify_DeleteText"); } }

        /// <summary>Durum çubuğu: madde silindi.</summary>
        public static string Verify_Deleted { get { return Get("Verify_Deleted"); } }

        /// <summary>Durum çubuğu: madde güncellendi.</summary>
        public static string Verify_Updated { get { return Get("Verify_Updated"); } }

        /// <summary>Durum çubuğu: durum değişti; {0} numara, {1} yeni durum.</summary>
        public static string Verify_StatusSet { get { return Get("Verify_StatusSet"); } }

        /// <summary>Satır bulunamadı.</summary>
        public static string Verify_Missing { get { return Get("Verify_Missing"); } }

        /// <summary>Gereksinim md dosyasını açan düğme.</summary>
        public static string Verify_OpenFile { get { return Get("Verify_OpenFile"); } }

        /// <summary>Dosyayı aç ipucu.</summary>
        public static string Verify_OpenFileHint { get { return Get("Verify_OpenFileHint"); } }

        /// <summary>Durum etiketinin ipucu.</summary>
        public static string Verify_StatusHint { get { return Get("Verify_StatusHint"); } }

        /// <summary>Satır menü düğmesinin ipucu.</summary>
        public static string Verify_RowMenuHint { get { return Get("Verify_RowMenuHint"); } }

        /// <summary>Alt grup listesinin sonundaki yeni ekleme seçeneği.</summary>
        public static string Verify_NewSubGroup { get { return Get("Verify_NewSubGroup"); } }

        /// <summary>Altyapı listesinin sonundaki yeni ekleme seçeneği.</summary>
        public static string Verify_NewFacility { get { return Get("Verify_NewFacility"); } }

        /// <summary>Sorun: birim alanı.</summary>
        public static string Issue_Unit { get { return Get("Issue_Unit"); } }

        /// <summary>Sorun: birim alanının açıklaması.</summary>
        public static string Issue_UnitHint { get { return Get("Issue_UnitHint"); } }

        /// <summary>Sorun: ilgili madde alanı.</summary>
        public static string Issue_Item { get { return Get("Issue_Item"); } }

        /// <summary>Sorun: ilgili madde alanının açıklaması.</summary>
        public static string Issue_ItemHint { get { return Get("Issue_ItemHint"); } }

        /// <summary>Sorun: durum alanı.</summary>
        public static string Issue_Status { get { return Get("Issue_Status"); } }

        /// <summary>Sorun: durum alanının açıklaması.</summary>
        public static string Issue_StatusHint { get { return Get("Issue_StatusHint"); } }

        /// <summary>Sorun durumu: açık.</summary>
        public static string Issue_Open { get { return Get("Issue_Open"); } }

        /// <summary>Sorun durumu: çözüldü (notta tarihiyle).</summary>
        public static string Issue_Solved { get { return Get("Issue_Solved"); } }

        /// <summary>Kartta açık sorunun rozeti; {0} gün sayısı.</summary>
        public static string Issue_OpenDays { get { return Get("Issue_OpenDays"); } }

        /// <summary>Açık sorunun kartındaki düğme.</summary>
        public static string Issue_AddSolution { get { return Get("Issue_AddSolution"); } }

        /// <summary>Yapılacaklar sekmesinde açık sorunlar başlığı.</summary>
        public static string Issue_OpenTitle { get { return Get("Issue_OpenTitle"); } }

        /// <summary>Çözüm: çözdüğü sorun alanı.</summary>
        public static string Solution_Resolves { get { return Get("Solution_Resolves"); } }

        /// <summary>Çözüm: bir soruna bağlı olmayan seçenek.</summary>
        public static string Solution_None { get { return Get("Solution_None"); } }

        /// <summary>Çözüm: çözdüğü sorun alanının açıklaması.</summary>
        public static string Solution_Hint { get { return Get("Solution_Hint"); } }

        /// <summary>Fotoğraf görünüşü: kapak.</summary>
        public static string Photo_Cover { get { return Get("Photo_Cover"); } }

        /// <summary>Fotoğraf görünüşü: ön (_on).</summary>
        public static string Photo_Front { get { return Get("Photo_Front"); } }

        /// <summary>Fotoğraf görünüşü: arka (_arka).</summary>
        public static string Photo_Back { get { return Get("Photo_Back"); } }

        /// <summary>Fotoğraf görünüşü: yan (_yan).</summary>
        public static string Photo_Side { get { return Get("Photo_Side"); } }

        /// <summary>Fotoğraf görünüşü: üst (_ust).</summary>
        public static string Photo_Top { get { return Get("Photo_Top"); } }

        /// <summary>Fotoğraf görünüşü: montaj (_montaj).</summary>
        public static string Photo_Assembly { get { return Get("Photo_Assembly"); } }

        /// <summary>Fotoğraf görünüşü: iç (_ic).</summary>
        public static string Photo_Inside { get { return Get("Photo_Inside"); } }

        /// <summary>Fotoğraf görünüşü: etiket (_etiket).</summary>
        public static string Photo_Label { get { return Get("Photo_Label"); } }

        /// <summary>TEÜ görünümünde fotoğraf klasörünü açan düğme.</summary>
        public static string Photo_Folder { get { return Get("Photo_Folder"); } }

        /// <summary>İş penceresi (ana sayfadan): stok alanı.</summary>
        public static string Task_Stock { get { return Get("Task_Stock"); } }

        /// <summary>İş penceresi: stok alanının ipucu.</summary>
        public static string Task_StockHint { get { return Get("Task_StockHint"); } }

        /// <summary>İş penceresi (ana sayfadan): stok seçilmeden önceki alt başlık.</summary>
        public static string Task_PickStock { get { return Get("Task_PickStock"); } }

        /// <summary>Ana sayfa Yapılacaklar: + İş düğmesinin ipucu.</summary>
        public static string Task_HomeHint { get { return Get("Task_HomeHint"); } }

        /// <summary>Ortak ekleme penceresinin başlığı.</summary>
        public static string Inv_AddToolTitle { get { return Get("Inv_AddToolTitle"); } }

        /// <summary>Ekleme penceresi: kaydın bağlı olduğu yer (Genel, proje ya da stok); klasör buna göre açılır.</summary>
        public static string Inv_UsePlace { get { return Get("Inv_UsePlace"); } }

        /// <summary>Ekleme penceresi: kullanım yeri ipucu.</summary>
        public static string Inv_UsePlaceHint { get { return Get("Inv_UsePlaceHint"); } }

        /// <summary>Kullanım yeri listesinde Genel satırının açıklaması.</summary>
        public static string Inv_UsePlaceGeneral { get { return Get("Inv_UsePlaceGeneral"); } }

        /// <summary>Kullanım yeri rozeti: genel.</summary>
        public static string Inv_BadgeGeneral { get { return Get("Inv_BadgeGeneral"); } }

        /// <summary>Kullanım yeri rozeti: proje.</summary>
        public static string Inv_BadgeProject { get { return Get("Inv_BadgeProject"); } }

        /// <summary>Kullanım yeri rozeti: stok.</summary>
        public static string Inv_BadgeStock { get { return Get("Inv_BadgeStock"); } }

        /// <summary>Ekleme penceresi: not alanı.</summary>
        public static string Inv_Notes { get { return Get("Inv_Notes"); } }

        /// <summary>"+" menüsü: ortak ekleme penceresini açar.</summary>
        public static string Add_Tool { get { return Get("Add_Tool"); } }

        /// <summary>Stok sayfası, Test yardımcı araçları: ekleme penceresini açan düğme.</summary>
        public static string StockInv_AddTool { get { return Get("StockInv_AddTool"); } }

        /// <summary>Stok sayfası: Ekle düğmesinin ipucu.</summary>
        public static string StockInv_AddToolHint { get { return Get("StockInv_AddToolHint"); } }

        /// <summary>Ekleme penceresi: yeni alt tür düğmesi.</summary>
        public static string Inv_NewSubType { get { return Get("Inv_NewSubType"); } }

        /// <summary>Ekleme penceresi: yeni alt tür düğmesinin ipucu.</summary>
        public static string Inv_NewSubTypeHint { get { return Get("Inv_NewSubTypeHint"); } }

        /// <summary>Ekleme penceresi: yeni alt tür kutusunun ipucu.</summary>
        public static string Inv_NewSubTypePlaceholder { get { return Get("Inv_NewSubTypePlaceholder"); } }

        /// <summary>Ekleme penceresi: yazılan alt türü ekler.</summary>
        public static string Inv_SubTypeAdd { get { return Get("Inv_SubTypeAdd"); } }

        /// <summary>Ekleme penceresi: numara kutusunun yanındaki biçim; {0} örnek numara.</summary>
        public static string Inv_NumberFormat { get { return Get("Inv_NumberFormat"); } }

        /// <summary>Ekleme penceresi: tanım kutusunun ipucu.</summary>
        public static string Inv_NamePlaceholderTool { get { return Get("Inv_NamePlaceholderTool"); } }

        /// <summary>Kayıt sayfası: aracı kullanan stoklar kartının başlığı.</summary>
        public static string UsingStock_Header { get { return Get("UsingStock_Header"); } }

        /// <summary>Kayıt sayfası: stok seçme kutusunu açan düğme.</summary>
        public static string UsingStock_Link { get { return Get("UsingStock_Link"); } }

        /// <summary>Kayıt sayfası: Stoka bağla ipucu.</summary>
        public static string UsingStock_LinkHint { get { return Get("UsingStock_LinkHint"); } }

        /// <summary>Kullanan stoklar rozeti: aracın klasörü bu stokun içinde.</summary>
        public static string UsingStock_Owner { get { return Get("UsingStock_Owner"); } }

        /// <summary>Kullanan stoklar rozeti: stok.json ile bağlı.</summary>
        public static string UsingStock_Linked { get { return Get("UsingStock_Linked"); } }

        /// <summary>Kullanan stoklar: bağı kaldır ipucu.</summary>
        public static string UsingStock_UnlinkHint { get { return Get("UsingStock_UnlinkHint"); } }

        /// <summary>Kullanan stoklar: bağı kaldırmak için onay.</summary>
        public static string UsingStock_UnlinkConfirm { get { return Get("UsingStock_UnlinkConfirm"); } }

        /// <summary>Kullanan stoklar: boş kart.</summary>
        public static string UsingStock_None { get { return Get("UsingStock_None"); } }

        /// <summary>Ekleme penceresi: kullanım yeri arama kutusunun ipucu.</summary>
        public static string Inv_UsePlacePlaceholder { get { return Get("Inv_UsePlacePlaceholder"); } }

        /// <summary>Doğrulamalar: durum süzgecinin etiketi.</summary>
        public static string Verify_FilterStatus { get { return Get("Verify_FilterStatus"); } }

        /// <summary>Doğrulamalar: sıralama etiketi.</summary>
        public static string Verify_SortBy { get { return Get("Verify_SortBy"); } }

        /// <summary>Sıralama: tablodaki # sırası.</summary>
        public static string Verify_SortNumber { get { return Get("Verify_SortNumber"); } }

        /// <summary>Sıralama: TG no (DGÖ-2, DGÖ-10 sayı sırasıyla).</summary>
        public static string Verify_SortTg { get { return Get("Verify_SortTg"); } }

        /// <summary>Sıralama: önce Kaldı / Tekrarlanacak, sonda Geçti / Kapsam dışı.</summary>
        public static string Verify_SortStatus { get { return Get("Verify_SortStatus"); } }

        /// <summary>Sıralama: başlığa göre.</summary>
        public static string Verify_SortTitle { get { return Get("Verify_SortTitle"); } }

        /// <summary>Durum süzgeci kutusu: birden çok durum seçiliyken; {0} sayı.</summary>
        public static string Verify_FilterStatusCount { get { return Get("Verify_FilterStatusCount"); } }

        /// <summary>Doğrulamalar: görünen / toplam madde.</summary>
        public static string Verify_Shown { get { return Get("Verify_Shown"); } }

        /// <summary>Durum süzgeci: bütün işaretleri kaldırır.</summary>
        public static string Verify_FilterClear { get { return Get("Verify_FilterClear"); } }

        /// <summary>Test planı penceresi başlığı; {0} madde (TG no).</summary>
        public static string Verify_PlanTitle { get { return Get("Verify_PlanTitle"); } }

        /// <summary>Test planı penceresi: plan madde numarası.</summary>
        public static string Verify_PlanNo { get { return Get("Verify_PlanNo"); } }

        /// <summary>Test planı penceresi: plandaki açıklama.</summary>
        public static string Verify_PlanDescription { get { return Get("Verify_PlanDescription"); } }

        /// <summary>Test planı penceresi: not (jig, SN, dikkat edilecekler).</summary>
        public static string Verify_PlanNote { get { return Get("Verify_PlanNote"); } }

        /// <summary>Test planı penceresi: alt ipucu.</summary>
        public static string Verify_PlanHint { get { return Get("Verify_PlanHint"); } }

        /// <summary>Test planı kartı: Düzenle ipucu.</summary>
        public static string Verify_PlanEditHint { get { return Get("Verify_PlanEditHint"); } }

        /// <summary>Test planı kartı: plan yokken düğme.</summary>
        public static string Verify_PlanAdd { get { return Get("Verify_PlanAdd"); } }

        /// <summary>Durum çubuğu: plan kaydedildi; {0} madde.</summary>
        public static string Verify_PlanSaved { get { return Get("Verify_PlanSaved"); } }

        /// <summary>Satır menüsü: test planı penceresini açar.</summary>
        public static string Verify_PlanMenu { get { return Get("Verify_PlanMenu"); } }

        /// <summary>Açık satır: madde penceresini açar.</summary>
        public static string Verify_EditItem { get { return Get("Verify_EditItem"); } }

        /// <summary>Test planı kartı: plan yokken.</summary>
        public static string Verify_PlanNone { get { return Get("Verify_PlanNone"); } }

        /// <summary>Test raporu kartı: rapor yokken.</summary>
        public static string Verify_ReportNone { get { return Get("Verify_ReportNone"); } }

        /// <summary>Test raporu kartı: rapor yokken düğme.</summary>
        public static string Verify_ReportAdd { get { return Get("Verify_ReportAdd"); } }

        /// <summary>Test raporu kartı: düzenle ipucu.</summary>
        public static string Verify_ReportEditHint { get { return Get("Verify_ReportEditHint"); } }

        /// <summary>Test raporu kartı: sonucun yerini açar.</summary>
        public static string Verify_ResultOpen { get { return Get("Verify_ResultOpen"); } }

        /// <summary>Test raporu penceresi başlığı; {0} madde.</summary>
        public static string Verify_ReportTitle { get { return Get("Verify_ReportTitle"); } }

        /// <summary>Test sonucu: rapor / sonuç hazırlanmadı (durumu değiştirmez).</summary>
        public static string Verify_ResultNotReady { get { return Get("Verify_ResultNotReady"); } }

        /// <summary>Durum çubuğu: rapor kaydedildi; {0} madde.</summary>
        public static string Verify_ReportSaved { get { return Get("Verify_ReportSaved"); } }

        /// <summary>Durum çubuğu: sonuç klasörü / dosyası yok; {0} yol.</summary>
        public static string Verify_ResultPathMissing { get { return Get("Verify_ResultPathMissing"); } }

        /// <summary>Test raporu penceresi: rapor madde numarası.</summary>
        public static string Verify_ReportNo { get { return Get("Verify_ReportNo"); } }

        /// <summary>Test raporu penceresi: test sonucu.</summary>
        public static string Verify_ReportResult { get { return Get("Verify_ReportResult"); } }

        /// <summary>Test raporu penceresi: ölçüm klasörü ya da dosya.</summary>
        public static string Verify_ResultPath { get { return Get("Verify_ResultPath"); } }

        /// <summary>Sonucun yeri kutusu ipucu.</summary>
        public static string Verify_ResultPathPlaceholder { get { return Get("Verify_ResultPathPlaceholder"); } }

        /// <summary>Sonucun yeri: alt ipucu.</summary>
        public static string Verify_ResultPathHint { get { return Get("Verify_ResultPathHint"); } }

        /// <summary>Test raporu penceresi: alt ipucu.</summary>
        public static string Verify_ReportHint { get { return Get("Verify_ReportHint"); } }

        /// <summary>Satır menüsü: test raporu penceresini açar.</summary>
        public static string Verify_ReportMenu { get { return Get("Verify_ReportMenu"); } }

        /// <summary>Fotoğraflar: kapak yokken genel resmin altındaki ipucu; {0} stok no.</summary>
        public static string Stock_NoCoverPattern { get { return Get("Stock_NoCoverPattern"); } }

        /// <summary>Fotoğraflar: numarasız (görünmeyen) fotoğraf sayısı.</summary>
        public static string Stock_PhotosHidden { get { return Get("Stock_PhotosHidden"); } }

        /// <summary>Fotoğraflar: görünmeyenler ipucu.</summary>
        public static string Stock_PhotosHiddenHint { get { return Get("Stock_PhotosHiddenHint"); } }

        /// <summary>Plan / rapor kartı: md dosyasını açar (madde bölümü orada).</summary>
        public static string Verify_Detail { get { return Get("Verify_Detail"); } }

        /// <summary>Plan / rapor kartı: Ayrıntı ipucu.</summary>
        public static string Verify_DetailHint { get { return Get("Verify_DetailHint"); } }

        /// <summary>Kapsama uyarısı; {0} sayı, {1} TG no listesi.</summary>
        public static string Verify_CoverageNoPlan { get { return Get("Verify_CoverageNoPlan"); } }

        /// <summary>Kapsama uyarısı; {0} sayı, {1} TP no listesi.</summary>
        public static string Verify_CoverageNoReport { get { return Get("Verify_CoverageNoReport"); } }

        /// <summary>Kapsama uyarısı; {0} sayı, {1} TR no listesi.</summary>
        public static string Verify_CoverageReportNoPlan { get { return Get("Verify_CoverageReportNoPlan"); } }

        /// <summary>Plan satırı: bağlı gereksinim yok.</summary>
        public static string Verify_NoRequirement { get { return Get("Verify_NoRequirement"); } }

        /// <summary>Plan / gereksinim satırı: bağlı rapor yok.</summary>
        public static string Verify_NoReport { get { return Get("Verify_NoReport"); } }

        /// <summary>Gereksinim / rapor satırı: bağlı plan yok.</summary>
        public static string Verify_NoPlan { get { return Get("Verify_NoPlan"); } }

        /// <summary>Excel'e aktarma: Export_Button.</summary>
        public static string Export_Button { get { return Get("Export_Button"); } }

        /// <summary>Excel'e aktarma: Export_Hint.</summary>
        public static string Export_Hint { get { return Get("Export_Hint"); } }

        /// <summary>Excel'e aktarma: Export_PlanSuffix.</summary>
        public static string Export_PlanSuffix { get { return Get("Export_PlanSuffix"); } }

        /// <summary>Excel'e aktarma: Export_ReportSuffix.</summary>
        public static string Export_ReportSuffix { get { return Get("Export_ReportSuffix"); } }

        /// <summary>Excel'e aktarma: Export_RequirementTexts.</summary>
        public static string Export_RequirementTexts { get { return Get("Export_RequirementTexts"); } }

        /// <summary>Excel'e aktarma: Export_Done.</summary>
        public static string Export_Done { get { return Get("Export_Done"); } }

        /// <summary>Bağ seçimi: Link_ReqCount.</summary>
        public static string Link_ReqCount { get { return Get("Link_ReqCount"); } }

        /// <summary>Bağ seçimi: Link_ReqNone.</summary>
        public static string Link_ReqNone { get { return Get("Link_ReqNone"); } }

        /// <summary>Bağ seçimi: Link_PlanCount.</summary>
        public static string Link_PlanCount { get { return Get("Link_PlanCount"); } }

        /// <summary>Bağ seçimi: Link_PlanNone.</summary>
        public static string Link_PlanNone { get { return Get("Link_PlanNone"); } }

        /// <summary>Bağ seçimi: Link_AddReq.</summary>
        public static string Link_AddReq { get { return Get("Link_AddReq"); } }

        /// <summary>Bağ seçimi: Link_AddPlan.</summary>
        public static string Link_AddPlan { get { return Get("Link_AddPlan"); } }

        /// <summary>Bağ seçimi: Link_ReqEmptyHint.</summary>
        public static string Link_ReqEmptyHint { get { return Get("Link_ReqEmptyHint"); } }

        /// <summary>Bağ seçimi: Link_PlanEmptyHint.</summary>
        public static string Link_PlanEmptyHint { get { return Get("Link_PlanEmptyHint"); } }

        /// <summary>Bağ seçimi: Link_Remove.</summary>
        public static string Link_Remove { get { return Get("Link_Remove"); } }

        /// <summary>Bağ seçimi: Link_NothingToAdd.</summary>
        public static string Link_NothingToAdd { get { return Get("Link_NothingToAdd"); } }

        /// <summary>Plan / rapor penceresi ipucu: Verify_TpPlaceholder.</summary>
        public static string Verify_TpPlaceholder { get { return Get("Verify_TpPlaceholder"); } }

        /// <summary>Plan / rapor penceresi ipucu: Verify_TrPlaceholder.</summary>
        public static string Verify_TrPlaceholder { get { return Get("Verify_TrPlaceholder"); } }

        /// <summary>Plan / rapor penceresi ipucu: Verify_PlanDescPlaceholder.</summary>
        public static string Verify_PlanDescPlaceholder { get { return Get("Verify_PlanDescPlaceholder"); } }

        /// <summary>Plan / rapor penceresi ipucu: Verify_PlanNotePlaceholder.</summary>
        public static string Verify_PlanNotePlaceholder { get { return Get("Verify_PlanNotePlaceholder"); } }

        /// <summary>Plan / rapor penceresi ipucu: Verify_ReportDescPlaceholder.</summary>
        public static string Verify_ReportDescPlaceholder { get { return Get("Verify_ReportDescPlaceholder"); } }

        /// <summary>Plan / rapor penceresi ipucu: Verify_ReportNotePlaceholder.</summary>
        public static string Verify_ReportNotePlaceholder { get { return Get("Verify_ReportNotePlaceholder"); } }

        /// <summary>Bağ durumu: Verify_PillNoResult.</summary>
        public static string Verify_PillNoResult { get { return Get("Verify_PillNoResult"); } }

        /// <summary>Bağ durumu: Verify_CoverageReqNoResult.</summary>
        public static string Verify_CoverageReqNoResult { get { return Get("Verify_CoverageReqNoResult"); } }

        /// <summary>Bağ durumu: Verify_CoveragePlanNoResult.</summary>
        public static string Verify_CoveragePlanNoResult { get { return Get("Verify_CoveragePlanNoResult"); } }

        /// <summary>Rapor ayrıntısı: Verify_DetailPlans.</summary>
        public static string Verify_DetailPlans { get { return Get("Verify_DetailPlans"); } }

        /// <summary>Rapor ayrıntısı: Verify_ReportDetailEmpty.</summary>
        public static string Verify_ReportDetailEmpty { get { return Get("Verify_ReportDetailEmpty"); } }

        /// <summary>Rapor ayrıntısı: Verify_OpenResultFolder.</summary>
        public static string Verify_OpenResultFolder { get { return Get("Verify_OpenResultFolder"); } }

        /// <summary>Standart / aramalı kutu: Verify_TypeFunctional.</summary>
        public static string Verify_TypeFunctional { get { return Get("Verify_TypeFunctional"); } }

        /// <summary>Standart / aramalı kutu: Verify_TypeEnvironment.</summary>
        public static string Verify_TypeEnvironment { get { return Get("Verify_TypeEnvironment"); } }

        /// <summary>Standart / aramalı kutu: Verify_TypeEmc.</summary>
        public static string Verify_TypeEmc { get { return Get("Verify_TypeEmc"); } }

        /// <summary>Standart / aramalı kutu: Verify_TypeOther.</summary>
        public static string Verify_TypeOther { get { return Get("Verify_TypeOther"); } }

        /// <summary>Standart / aramalı kutu: Verify_FieldTestType.</summary>
        public static string Verify_FieldTestType { get { return Get("Verify_FieldTestType"); } }

        /// <summary>Standart / aramalı kutu: Verify_FieldStandard.</summary>
        public static string Verify_FieldStandard { get { return Get("Verify_FieldStandard"); } }

        /// <summary>Standart / aramalı kutu: Verify_FieldStandardMethod.</summary>
        public static string Verify_FieldStandardMethod { get { return Get("Verify_FieldStandardMethod"); } }

        /// <summary>Standart / aramalı kutu: Verify_FieldProcedure.</summary>
        public static string Verify_FieldProcedure { get { return Get("Verify_FieldProcedure"); } }

        /// <summary>Standart / aramalı kutu: Standard_Placeholder.</summary>
        public static string Standard_Placeholder { get { return Get("Standard_Placeholder"); } }

        /// <summary>Standart / aramalı kutu: Standard_MethodPlaceholder.</summary>
        public static string Standard_MethodPlaceholder { get { return Get("Standard_MethodPlaceholder"); } }

        /// <summary>Standart / aramalı kutu: Standard_ProcedurePlaceholder.</summary>
        public static string Standard_ProcedurePlaceholder { get { return Get("Standard_ProcedurePlaceholder"); } }

        /// <summary>Standart / aramalı kutu: Standard_FileHeader.</summary>
        public static string Standard_FileHeader { get { return Get("Standard_FileHeader"); } }

        /// <summary>Standart / aramalı kutu: Standard_Procedure.</summary>
        public static string Standard_Procedure { get { return Get("Standard_Procedure"); } }

        /// <summary>Standart / aramalı kutu: SearchPick_Placeholder.</summary>
        public static string SearchPick_Placeholder { get { return Get("SearchPick_Placeholder"); } }

        /// <summary>Standart / aramalı kutu: SearchPick_Clear.</summary>
        public static string SearchPick_Clear { get { return Get("SearchPick_Clear"); } }

        /// <summary>Standart / aramalı kutu: SearchPick_Add.</summary>
        public static string SearchPick_Add { get { return Get("SearchPick_Add"); } }

        /// <summary>Standart / aramalı kutu: Export_Standard.</summary>
        public static string Export_Standard { get { return Get("Export_Standard"); } }

        /// <summary>Excel içe aktarma: dosya seçme süzgeci.</summary>
        public static string Import_Filter { get { return Get("Import_Filter"); } }

        /// <summary>Excel içe aktarma: Import_Button.</summary>
        public static string Import_Button { get { return Get("Import_Button"); } }

        /// <summary>Excel içe aktarma: Import_Hint.</summary>
        public static string Import_Hint { get { return Get("Import_Hint"); } }

        /// <summary>Excel içe aktarma: Import_Title.</summary>
        public static string Import_Title { get { return Get("Import_Title"); } }

        /// <summary>Excel içe aktarma: Import_Confirm.</summary>
        public static string Import_Confirm { get { return Get("Import_Confirm"); } }

        /// <summary>Excel içe aktarma: Import_Summary.</summary>
        public static string Import_Summary { get { return Get("Import_Summary"); } }

        /// <summary>Excel içe aktarma: Import_Rule.</summary>
        public static string Import_Rule { get { return Get("Import_Rule"); } }

        /// <summary>Excel içe aktarma: Import_NoHeader.</summary>
        public static string Import_NoHeader { get { return Get("Import_NoHeader"); } }

        /// <summary>Excel içe aktarma: Import_Done.</summary>
        public static string Import_Done { get { return Get("Import_Done"); } }

        /// <summary>Plan ayrıntısı: gereksinimler başlığı.</summary>
        public static string Verify_DetailRequirements { get { return Get("Verify_DetailRequirements"); } }

        /// <summary>Plan ayrıntısı: raporlar başlığı.</summary>
        public static string Verify_DetailReports { get { return Get("Verify_DetailReports"); } }

        /// <summary>Plan ayrıntısı: md ayrıntısı başlığı.</summary>
        public static string Verify_DetailText { get { return Get("Verify_DetailText"); } }

        /// <summary>Plan ayrıntısı: md ayrıntısı yokken ipucu.</summary>
        public static string Verify_DetailEmpty { get { return Get("Verify_DetailEmpty"); } }

        /// <summary>Rapor tablosu: tarih sütunu.</summary>
        public static string Verify_ColDate { get { return Get("Verify_ColDate"); } }

        /// <summary>Rapor tablosu: birim (seri no) sütunu.</summary>
        public static string Verify_ColUnit { get { return Get("Verify_ColUnit"); } }

        /// <summary>Rapor penceresi: birim kutusu ipucu.</summary>
        public static string Verify_UnitPlaceholder { get { return Get("Verify_UnitPlaceholder"); } }

        /// <summary>Doğrulama: elle durumun yanında hesaplanan durum ("hesap: Geçti").</summary>
        public static string Verify_AutoStatus { get { return Get("Verify_AutoStatus"); } }

        /// <summary>Doğrulama: elle durum ipucu.</summary>
        public static string Verify_ManualStatusHint { get { return Get("Verify_ManualStatusHint"); } }

        /// <summary>Durum çubuğu: taşıma yapıldı.</summary>
        public static string Verify_Migrated { get { return Get("Verify_Migrated"); } }

        /// <summary>Doğrulama sekmesi: gereksinimler görünümü.</summary>
        public static string Verify_ViewRequirements { get { return Get("Verify_ViewRequirements"); } }

        /// <summary>Doğrulama sekmesi: gereksinimler alt yazısı.</summary>
        public static string Verify_ViewRequirementsHint { get { return Get("Verify_ViewRequirementsHint"); } }

        /// <summary>Doğrulama sekmesi: plan görünümü.</summary>
        public static string Verify_ViewPlan { get { return Get("Verify_ViewPlan"); } }

        /// <summary>Doğrulama sekmesi: plan alt yazısı.</summary>
        public static string Verify_ViewPlanHint { get { return Get("Verify_ViewPlanHint"); } }

        /// <summary>Doğrulama sekmesi: rapor görünümü.</summary>
        public static string Verify_ViewReport { get { return Get("Verify_ViewReport"); } }

        /// <summary>Doğrulama sekmesi: rapor alt yazısı.</summary>
        public static string Verify_ViewReportHint { get { return Get("Verify_ViewReportHint"); } }

        /// <summary>Gereksinimler görünümü: Rapor sütununu açar.</summary>
        public static string Verify_ShowReports { get { return Get("Verify_ShowReports"); } }

        /// <summary>Rapor görünümü: Gereksinimler sütununu açar.</summary>
        public static string Verify_ShowRequirements { get { return Get("Verify_ShowRequirements"); } }

        /// <summary>Plan / rapor tablosu: gereksinimler sütunu.</summary>
        public static string Verify_ColRequirements { get { return Get("Verify_ColRequirements"); } }

        /// <summary>Plan / rapor tablosu: açıklama sütunu.</summary>
        public static string Verify_ColDescription { get { return Get("Verify_ColDescription"); } }

        /// <summary>Rapor tablosu: sonuç sütunu.</summary>
        public static string Verify_ColResult { get { return Get("Verify_ColResult"); } }

        /// <summary>Rapor tablosu: sonucun yeri sütunu.</summary>
        public static string Verify_ColResultPath { get { return Get("Verify_ColResultPath"); } }

        /// <summary>Plan görünümü: boş.</summary>
        public static string Verify_PlanEmptyList { get { return Get("Verify_PlanEmptyList"); } }

        /// <summary>Rapor görünümü: boş.</summary>
        public static string Verify_ReportEmptyList { get { return Get("Verify_ReportEmptyList"); } }

        /// <summary>Plan maddesi penceresi başlığı (yeni).</summary>
        public static string Verify_PlanItemTitle { get { return Get("Verify_PlanItemTitle"); } }

        /// <summary>Plan maddesi penceresi başlığı; {0} TP no.</summary>
        public static string Verify_PlanItemTitleFor { get { return Get("Verify_PlanItemTitleFor"); } }

        /// <summary>Rapor maddesi penceresi başlığı (yeni).</summary>
        public static string Verify_ReportItemTitle { get { return Get("Verify_ReportItemTitle"); } }

        /// <summary>Rapor maddesi penceresi başlığı; {0} TR no.</summary>
        public static string Verify_ReportItemTitleFor { get { return Get("Verify_ReportItemTitleFor"); } }

        /// <summary>Plan sekmesi: yeni plan maddesi düğmesi.</summary>
        public static string Verify_PlanItemAdd { get { return Get("Verify_PlanItemAdd"); } }

        /// <summary>Rapor sekmesi: yeni rapor maddesi düğmesi.</summary>
        public static string Verify_ReportItemAdd { get { return Get("Verify_ReportItemAdd"); } }

        /// <summary>Plan maddesi penceresi: gereksinim seçimi.</summary>
        public static string Verify_FieldRequirements { get { return Get("Verify_FieldRequirements"); } }

        /// <summary>Rapor maddesi penceresi: plan seçimi.</summary>
        public static string Verify_FieldPlans { get { return Get("Verify_FieldPlans"); } }

        /// <summary>Çoklu seçim: seçili yok.</summary>
        public static string Verify_SelectedNone { get { return Get("Verify_SelectedNone"); } }

        /// <summary>Çoklu seçim; {0} sayı, {1} numaralar.</summary>
        public static string Verify_SelectedCount { get { return Get("Verify_SelectedCount"); } }

        /// <summary>Çoklu seçim arama kutusu.</summary>
        public static string Verify_SearchPlaceholder { get { return Get("Verify_SearchPlaceholder"); } }

        /// <summary>Çoklu seçim: tabloda bağlı ama listede olmayan numara.</summary>
        public static string Verify_LinkMissing { get { return Get("Verify_LinkMissing"); } }

        /// <summary>Plan maddesi hatası.</summary>
        public static string Verify_TpRequired { get { return Get("Verify_TpRequired"); } }

        /// <summary>Rapor maddesi hatası.</summary>
        public static string Verify_TrRequired { get { return Get("Verify_TrRequired"); } }

        /// <summary>Madde no tekrar hatası; {0} numara.</summary>
        public static string Verify_NoDuplicate { get { return Get("Verify_NoDuplicate"); } }

        /// <summary>Durum çubuğu; {0} TP no.</summary>
        public static string Verify_PlanItemSaved { get { return Get("Verify_PlanItemSaved"); } }

        /// <summary>Durum çubuğu; {0} TR no.</summary>
        public static string Verify_ReportItemSaved { get { return Get("Verify_ReportItemSaved"); } }

        /// <summary>Durum çubuğu; {0} TP no.</summary>
        public static string Verify_PlanItemDeleted { get { return Get("Verify_PlanItemDeleted"); } }

        /// <summary>Durum çubuğu; {0} TR no.</summary>
        public static string Verify_ReportItemDeleted { get { return Get("Verify_ReportItemDeleted"); } }

        /// <summary>Durum çubuğu ek; {0} sayı.</summary>
        public static string Verify_StatusSynced { get { return Get("Verify_StatusSynced"); } }

        /// <summary>Plan / rapor maddesi silme onayı başlığı.</summary>
        public static string Verify_DeleteLinkTitle { get { return Get("Verify_DeleteLinkTitle"); } }

        /// <summary>Silme onayı; {0} TP no.</summary>
        public static string Verify_DeletePlanText { get { return Get("Verify_DeletePlanText"); } }

        /// <summary>Silme onayı; {0} TR no.</summary>
        public static string Verify_DeleteReportText { get { return Get("Verify_DeleteReportText"); } }

        /// <summary>Plan maddesi penceresi alt notu.</summary>
        public static string Verify_PlanItemHint { get { return Get("Verify_PlanItemHint"); } }

        /// <summary>Rapor maddesi penceresi alt notu.</summary>
        public static string Verify_ReportItemHint { get { return Get("Verify_ReportItemHint"); } }

        /// <summary>Plan / rapor satırı: düzenle düğmesi ipucu.</summary>
        public static string Verify_EditHint { get { return Get("Verify_EditHint"); } }

        /// <summary>Bağ süzgeci: bağlı.</summary>
        public static string Verify_LinkHave { get { return Get("Verify_LinkHave"); } }

        /// <summary>Bağ süzgeci: bağsız ya da sonuçsuz.</summary>
        public static string Verify_LinkNone { get { return Get("Verify_LinkNone"); } }

        /// <summary>Bağ süzgeci grubu: test planı.</summary>
        public static string Verify_PillPlan { get { return Get("Verify_PillPlan"); } }

        /// <summary>Bağ süzgeci grubu: test raporu.</summary>
        public static string Verify_PillReport { get { return Get("Verify_PillReport"); } }

        /// <summary>Bağ süzgeci grubu: gereksinim.</summary>
        public static string Verify_PillRequirement { get { return Get("Verify_PillRequirement"); } }

        /// <summary>Bağ süzgeci grubu: sonuç.</summary>
        public static string Verify_PillResult { get { return Get("Verify_PillResult"); } }

        /// <summary>Test planı listesinde arama.</summary>
        public static string Verify_SearchPlans { get { return Get("Verify_SearchPlans"); } }

        /// <summary>Test raporu listesinde arama.</summary>
        public static string Verify_SearchReports { get { return Get("Verify_SearchReports"); } }

        /// <summary>Kapsama uyarısı; {0} sayı, {1} TG no listesi.</summary>
        public static string Verify_CoverageReqNoReport { get { return Get("Verify_CoverageReqNoReport"); } }

        /// <summary>Kapsama uyarısı; {0} sayı, {1} TP no listesi.</summary>
        public static string Verify_CoveragePlanNoReq { get { return Get("Verify_CoveragePlanNoReq"); } }

        /// <summary>Kapsama uyarısı; {0} sayı, {1} TR no listesi.</summary>
        public static string Verify_CoverageReportNoResult { get { return Get("Verify_CoverageReportNoResult"); } }

        /// <summary>Kapsama uyarısı parçasının ipucu.</summary>
        public static string Verify_CoverageHint { get { return Get("Verify_CoverageHint"); } }

        /// <summary>Bağ kutusu: birden çok seçim; {0} sayı.</summary>
        public static string Verify_LinkSelections { get { return Get("Verify_LinkSelections"); } }

        /// <summary>Araç satırı: bağ süzgeci etiketi.</summary>
        public static string Verify_LinkFilter { get { return Get("Verify_LinkFilter"); } }

        /// <summary>Test planı sıralaması: TP no.</summary>
        public static string Verify_SortTp { get { return Get("Verify_SortTp"); } }

        /// <summary>Test planı sıralaması: önce bağı eksikler.</summary>
        public static string Verify_SortLink { get { return Get("Verify_SortLink"); } }

        /// <summary>Test raporu sıralaması: TR no.</summary>
        public static string Verify_SortTr { get { return Get("Verify_SortTr"); } }

        /// <summary>Test raporu sıralaması: önce Kaldı.</summary>
        public static string Verify_SortResult { get { return Get("Verify_SortResult"); } }

        /// <summary>Gereksinimler listesinde arama.</summary>
        public static string Verify_SearchRequirements { get { return Get("Verify_SearchRequirements"); } }

        #endregion

        /// <summary>olay: kalibrasyon</summary>
        public static string Event_Calibration { get { return Get("Event_Calibration"); } }

        /// <summary>olay: tamir / bakım</summary>
        public static string Event_Maintenance { get { return Get("Event_Maintenance"); } }

        /// <summary>araç sayfası: not kartı başlığı</summary>
        public static string Inv_NoteCard { get { return Get("Inv_NoteCard"); } }

        /// <summary>araç sayfası: not kartı ipucu</summary>
        public static string Inv_NoteReadOnlyHint { get { return Get("Inv_NoteReadOnlyHint"); } }

        /// <summary>yazılım sayfası: revizyonlar kartı başlığı</summary>
        public static string Inv_Revisions { get { return Get("Inv_Revisions"); } }

        /// <summary>yazılım sayfası: revizyon yok</summary>
        public static string Inv_RevisionsEmpty { get { return Get("Inv_RevisionsEmpty"); } }

        /// <summary>yazılım: son revizyon (özellikler kartında)</summary>
        public static string Inv_RevisionField { get { return Get("Inv_RevisionField"); } }

        /// <summary>araç sayfası: fotoğraf adlandırma ipucu</summary>
        public static string Inv_PhotoRule { get { return Get("Inv_PhotoRule"); } }

        /// <summary>istatistik sekmesi</summary>
        public static string Stats_Tab { get { return Get("Stats_Tab"); } }

        /// <summary>istatistik: stoklar kartı</summary>
        public static string Stats_Stocks { get { return Get("Stats_Stocks"); } }

        /// <summary>istatistik: durumu girilmemiş stok</summary>
        public static string Stats_NoStatus { get { return Get("Stats_NoStatus"); } }

        /// <summary>istatistik: açık işler kartı</summary>
        public static string Stats_OpenWork { get { return Get("Stats_OpenWork"); } }

        /// <summary>istatistik: geciken iş</summary>
        public static string Stats_Late { get { return Get("Stats_Late"); } }

        /// <summary>istatistik: açık sorun</summary>
        public static string Stats_OpenIssues { get { return Get("Stats_OpenIssues"); } }

        /// <summary>istatistik: bekleyen talep</summary>
        public static string Stats_OpenRequests { get { return Get("Stats_OpenRequests"); } }

        /// <summary>istatistik: geçti (şartlı kabul dahil)</summary>
        public static string Stats_Passed { get { return Get("Stats_Passed"); } }

        /// <summary>istatistik: kaldı (tekrarlanacak dahil)</summary>
        public static string Stats_Failed { get { return Get("Stats_Failed"); } }

        /// <summary>istatistik: planlandı, hazırlık, yapılıyor, değerlendiriliyor</summary>
        public static string Stats_Running { get { return Get("Stats_Running"); } }

        /// <summary>istatistik: bekliyor</summary>
        public static string Stats_Pending { get { return Get("Stats_Pending"); } }

        /// <summary>istatistik: plansız gereksinim</summary>
        public static string Stats_NoPlan { get { return Get("Stats_NoPlan"); } }

        /// <summary>istatistik: raporsuz plan</summary>
        public static string Stats_NoReport { get { return Get("Stats_NoReport"); } }

        /// <summary>istatistik: ana sayfa ipucu</summary>
        public static string Stats_Hint { get { return Get("Stats_Hint"); } }

        /// <summary>Stok doğrulama özeti: "{0} gereksinim".</summary>
        public static string Stats_Requirements { get { return Get("Stats_Requirements"); } }

        /// <summary>Stok doğrulama özeti: geçme yüzdesi "%{0}".</summary>
        public static string Stats_Percent { get { return Get("Stats_Percent"); } }

        /// <summary>Stok doğrulama özeti: sayının ipucu.</summary>
        public static string Stats_SummaryHint { get { return Get("Stats_SummaryHint"); } }
        /// <summary>Doküman (25.11.2026): Editor_Documents.</summary>
        public static string Editor_Documents { get { return Get("Editor_Documents"); } }

        /// <summary>Doküman (25.11.2026): Editor_DocumentsHint.</summary>
        public static string Editor_DocumentsHint { get { return Get("Editor_DocumentsHint"); } }

        /// <summary>Doküman (25.11.2026): Editor_DocumentCode.</summary>
        public static string Editor_DocumentCode { get { return Get("Editor_DocumentCode"); } }

        /// <summary>Doküman (25.11.2026): Editor_DocumentName.</summary>
        public static string Editor_DocumentName { get { return Get("Editor_DocumentName"); } }

        /// <summary>Doküman (25.11.2026): Editor_DocumentPrefix.</summary>
        public static string Editor_DocumentPrefix { get { return Get("Editor_DocumentPrefix"); } }

        /// <summary>Doküman (25.11.2026): Editor_ErrorDocumentCode.</summary>
        public static string Editor_ErrorDocumentCode { get { return Get("Editor_ErrorDocumentCode"); } }

        /// <summary>Doküman (25.11.2026): Editor_ErrorDocumentName.</summary>
        public static string Editor_ErrorDocumentName { get { return Get("Editor_ErrorDocumentName"); } }

        /// <summary>Doküman (25.11.2026): Doc_Strip.</summary>
        public static string Doc_Strip { get { return Get("Doc_Strip"); } }

        /// <summary>Doküman (25.11.2026): Doc_NotHere.</summary>
        public static string Doc_NotHere { get { return Get("Doc_NotHere"); } }

        /// <summary>Doküman (25.11.2026): Doc_NotHereHint.</summary>
        public static string Doc_NotHereHint { get { return Get("Doc_NotHereHint"); } }

        /// <summary>Doküman (25.11.2026): Doc_Draft.</summary>
        public static string Doc_Draft { get { return Get("Doc_Draft"); } }

        /// <summary>Doküman (25.11.2026): Doc_Released.</summary>
        public static string Doc_Released { get { return Get("Doc_Released"); } }

        /// <summary>Doküman (25.11.2026): Doc_PrototypeDraft.</summary>
        public static string Doc_PrototypeDraft { get { return Get("Doc_PrototypeDraft"); } }

        /// <summary>Doküman (25.11.2026): Doc_PrototypeReleased.</summary>
        public static string Doc_PrototypeReleased { get { return Get("Doc_PrototypeReleased"); } }

        /// <summary>Doküman (25.11.2026): Doc_ChangePending.</summary>
        public static string Doc_ChangePending { get { return Get("Doc_ChangePending"); } }

        /// <summary>Doküman (25.11.2026): Doc_261NotDefined.</summary>
        public static string Doc_261NotDefined { get { return Get("Doc_261NotDefined"); } }

        /// <summary>Doküman (25.11.2026): Verify_Method261.</summary>
        public static string Verify_Method261 { get { return Get("Verify_Method261"); } }

        /// <summary>Doküman (25.11.2026): Stats_Document261.</summary>
        public static string Stats_Document261 { get { return Get("Stats_Document261"); } }

        /// <summary>Doküman (25.11.2026): Doc_ChipReleased.</summary>
        public static string Doc_ChipReleased { get { return Get("Doc_ChipReleased"); } }

        /// <summary>Doküman (25.11.2026): Doc_ChipDraft.</summary>
        public static string Doc_ChipDraft { get { return Get("Doc_ChipDraft"); } }

        /// <summary>Doküman (25.11.2026): Doc_ChipMissing.</summary>
        public static string Doc_ChipMissing { get { return Get("Doc_ChipMissing"); } }

        /// <summary>Doküman (25.11.2026): Doc_ChipPreparing.</summary>
        public static string Doc_ChipPreparing { get { return Get("Doc_ChipPreparing"); } }

        /// <summary>Doküman (25.11.2026): Editor_DocumentGroup.</summary>
        public static string Editor_DocumentGroup { get { return Get("Editor_DocumentGroup"); } }

        /// <summary>Envanter listesi (25.11.2026): kayıt · stoka bağlı · genel sayıları.</summary>
        public static string Inv_ListSummary { get { return Get("Inv_ListSummary"); } }

        /// <summary>Envanter listesi: Bağlı olduğu sütunu.</summary>
        public static string Inv_AttachedTo { get { return Get("Inv_AttachedTo"); } }

        /// <summary>Sol liste (25.11.2026): Tree_SortMenu.</summary>
        public static string Tree_SortMenu { get { return Get("Tree_SortMenu"); } }

        /// <summary>Sol liste (25.11.2026): Tree_CollapseAll.</summary>
        public static string Tree_CollapseAll { get { return Get("Tree_CollapseAll"); } }

        /// <summary>Sol liste (25.11.2026): Tree_SortHeader.</summary>
        public static string Tree_SortHeader { get { return Get("Tree_SortHeader"); } }

        /// <summary>Sol liste (25.11.2026): Tree_SortNumber.</summary>
        public static string Tree_SortNumber { get { return Get("Tree_SortNumber"); } }

        /// <summary>Sol liste (25.11.2026): Tree_SortRecent.</summary>
        public static string Tree_SortRecent { get { return Get("Tree_SortRecent"); } }

        /// <summary>Sol liste (25.11.2026): Tree_SortName.</summary>
        public static string Tree_SortName { get { return Get("Tree_SortName"); } }

        /// <summary>Sol liste (25.11.2026): Tree_TagHeader.</summary>
        public static string Tree_TagHeader { get { return Get("Tree_TagHeader"); } }

        /// <summary>Sol liste (25.11.2026): Tree_TagAll.</summary>
        public static string Tree_TagAll { get { return Get("Tree_TagAll"); } }

        /// <summary>Sol liste (25.11.2026): Tree_NoTags.</summary>
        public static string Tree_NoTags { get { return Get("Tree_NoTags"); } }

        /// <summary>Sol liste (25.11.2026): Tree_HiddenProjects.</summary>
        public static string Tree_HiddenProjects { get { return Get("Tree_HiddenProjects"); } }

        /// <summary>Sol liste (25.11.2026): Tree_TagClearHint.</summary>
        public static string Tree_TagClearHint { get { return Get("Tree_TagClearHint"); } }

        /// <summary>Genel araç (25.11.2026): Inv_UsedInProjects.</summary>
        public static string Inv_UsedInProjects { get { return Get("Inv_UsedInProjects"); } }

        /// <summary>Genel araç (25.11.2026): Inv_UsedInProjectsHint.</summary>
        public static string Inv_UsedInProjectsHint { get { return Get("Inv_UsedInProjectsHint"); } }

        /// <summary>Alt / üst stok (25.11.2026): Stock_Components.</summary>
        public static string Stock_Components { get { return Get("Stock_Components"); } }

        /// <summary>Alt / üst stok (25.11.2026): Stock_UsedIn.</summary>
        public static string Stock_UsedIn { get { return Get("Stock_UsedIn"); } }

        /// <summary>Alt / üst stok (25.11.2026): Stock_AddComponent.</summary>
        public static string Stock_AddComponent { get { return Get("Stock_AddComponent"); } }

        /// <summary>Alt / üst stok (25.11.2026): Stock_AddComponentHint.</summary>
        public static string Stock_AddComponentHint { get { return Get("Stock_AddComponentHint"); } }

        /// <summary>Alt / üst stok (25.11.2026): Stock_RemoveComponent.</summary>
        public static string Stock_RemoveComponent { get { return Get("Stock_RemoveComponent"); } }

        /// <summary>Alt / üst stok (25.11.2026): Stock_ComponentAdded.</summary>
        public static string Stock_ComponentAdded { get { return Get("Stock_ComponentAdded"); } }

        /// <summary>Alt / üst stok (25.11.2026): Stock_ComponentRemoved.</summary>
        public static string Stock_ComponentRemoved { get { return Get("Stock_ComponentRemoved"); } }

        /// <summary>Alt / üst stok (25.11.2026): Stock_ComponentCycle.</summary>
        public static string Stock_ComponentCycle { get { return Get("Stock_ComponentCycle"); } }

        /// <summary>Alt / üst stok (25.11.2026): Stock_ComponentMissing.</summary>
        public static string Stock_ComponentMissing { get { return Get("Stock_ComponentMissing"); } }

        /// <summary>@ önerisinde mail dosyası türü (25.11.2026).</summary>
        public static string Note_KindMail { get { return Get("Note_KindMail"); } }

        /// <summary>Ayarlar: kişi listesini açan düğme (25.11.2026).</summary>
        public static string Button_EditPeople { get { return Get("Button_EditPeople"); } }

        /// <summary>Sorumlular (25.11.2026): Edit_Responsibles.</summary>
        public static string Edit_Responsibles { get { return Get("Edit_Responsibles"); } }

        /// <summary>Sorumlular (25.11.2026): Edit_AddResponsible.</summary>
        public static string Edit_AddResponsible { get { return Get("Edit_AddResponsible"); } }

        /// <summary>Sorumlular (25.11.2026): Edit_RemoveResponsible.</summary>
        public static string Edit_RemoveResponsible { get { return Get("Edit_RemoveResponsible"); } }

        /// <summary>Sorumlular (25.11.2026): Placeholder_ResponsibleRole.</summary>
        public static string Placeholder_ResponsibleRole { get { return Get("Placeholder_ResponsibleRole"); } }

        /// <summary>Süzgeç kutusu etiketi (25.11.2026): Filter_SortCaption.</summary>
        public static string Filter_SortCaption { get { return Get("Filter_SortCaption"); } }

        /// <summary>Süzgeç kutusu etiketi (25.11.2026): Verify_LinkCaptionReq.</summary>
        public static string Verify_LinkCaptionReq { get { return Get("Verify_LinkCaptionReq"); } }

        /// <summary>Süzgeç kutusu etiketi (25.11.2026): Verify_LinkCaptionPlan.</summary>
        public static string Verify_LinkCaptionPlan { get { return Get("Verify_LinkCaptionPlan"); } }

        /// <summary>Süzgeç kutusu etiketi (25.11.2026): Verify_LinkCaptionReport.</summary>
        public static string Verify_LinkCaptionReport { get { return Get("Verify_LinkCaptionReport"); } }

        /// <summary>Sol liste (25.11.2026): Tree_InventoryHint.</summary>
        public static string Tree_InventoryHint { get { return Get("Tree_InventoryHint"); } }

        /// <summary>Sol liste (25.11.2026): Tree_NewTool.</summary>
        public static string Tree_NewTool { get { return Get("Tree_NewTool"); } }

        /// <summary>Ana sayfa boşken özet (25.11.2026): Home_LastEvent.</summary>
        public static string Home_LastEvent { get { return Get("Home_LastEvent"); } }

        /// <summary>Ana sayfa boşken özet (25.11.2026): Home_OpenTasks.</summary>
        public static string Home_OpenTasks { get { return Get("Home_OpenTasks"); } }

        /// <summary>Ana sayfa boşken özet (25.11.2026): Home_PendingDocuments.</summary>
        public static string Home_PendingDocuments { get { return Get("Home_PendingDocuments"); } }

        /// <summary>Ana sayfa boşken özet (25.11.2026): Home_ShowAll.</summary>
        public static string Home_ShowAll { get { return Get("Home_ShowAll"); } }

        /// <summary>Gereksinim penceresi (26.11.2026): Verify_GroupEmcOnly.</summary>
        public static string Verify_GroupEmcOnly { get { return Get("Verify_GroupEmcOnly"); } }

        /// <summary>Gereksinim penceresi (26.11.2026): Verify_FieldVerification.</summary>
        public static string Verify_FieldVerification { get { return Get("Verify_FieldVerification"); } }

        /// <summary>Gereksinim penceresi (26.11.2026): Verify_ByPlan.</summary>
        public static string Verify_ByPlan { get { return Get("Verify_ByPlan"); } }

        /// <summary>Gereksinim penceresi (26.11.2026): Verify_By261.</summary>
        public static string Verify_By261 { get { return Get("Verify_By261"); } }

        /// <summary>Gereksinim penceresi (26.11.2026): Verify_261Hint.</summary>
        public static string Verify_261Hint { get { return Get("Verify_261Hint"); } }

        /// <summary>İş raporu: İş raporu</summary>
        public static string Report_Open { get { return Get("Report_Open"); } }

        /// <summary>İş raporu: Seçilen dönemin işlerini Excel&apos;e aktarır (proje ve stoka göre süzülebilir)</summary>
        public static string Report_OpenHint { get { return Get("Report_OpenHint"); } }

        /// <summary>İş raporu: İş raporu</summary>
        public static string Report_DialogTitle { get { return Get("Report_DialogTitle"); } }

        /// <summary>İş raporu: Dönem</summary>
        public static string Report_Period { get { return Get("Report_Period"); } }

        /// <summary>İş raporu: Tarih</summary>
        public static string Report_Date { get { return Get("Report_Date"); } }

        /// <summary>İş raporu: Excel&apos;e aktar</summary>
        public static string Report_Export { get { return Get("Report_Export"); } }

        /// <summary>İş raporu: Günlük</summary>
        public static string Report_Day { get { return Get("Report_Day"); } }

        /// <summary>İş raporu: Haftalık</summary>
        public static string Report_Week { get { return Get("Report_Week"); } }

        /// <summary>İş raporu: Aylık</summary>
        public static string Report_Month { get { return Get("Report_Month"); } }

        /// <summary>İş raporu: Yıllık</summary>
        public static string Report_Year { get { return Get("Report_Year"); } }

        /// <summary>İş raporu: Tüm zaman</summary>
        public static string Report_All { get { return Get("Report_All"); } }

        /// <summary>İş raporu: Günlük iş raporu</summary>
        public static string Report_TitleDay { get { return Get("Report_TitleDay"); } }

        /// <summary>İş raporu: Haftalık iş raporu</summary>
        public static string Report_TitleWeek { get { return Get("Report_TitleWeek"); } }

        /// <summary>İş raporu: Aylık iş raporu</summary>
        public static string Report_TitleMonth { get { return Get("Report_TitleMonth"); } }

        /// <summary>İş raporu: Yıllık iş raporu</summary>
        public static string Report_TitleYear { get { return Get("Report_TitleYear"); } }

        /// <summary>İş raporu: İş raporu · tüm zaman</summary>
        public static string Report_TitleAll { get { return Get("Report_TitleAll"); } }

        /// <summary>İş raporu: (0). hafta</summary>
        public static string Report_WeekTag { get { return Get("Report_WeekTag"); } }

        /// <summary>İş raporu: Tüm projeler</summary>
        public static string Report_AllProjects { get { return Get("Report_AllProjects"); } }

        /// <summary>İş raporu: (0) kayıt</summary>
        public static string Report_Count { get { return Get("Report_Count"); } }

        /// <summary>İş raporu: İşler</summary>
        public static string Report_SheetWork { get { return Get("Report_SheetWork"); } }

        /// <summary>İş raporu: Özet</summary>
        public static string Report_SheetSummary { get { return Get("Report_SheetSummary"); } }

        /// <summary>İş raporu: Sayılar Excel süzgecine göre değişir: Proje ya da Stok sütununda süzün.</summary>
        public static string Report_FilterHint { get { return Get("Report_FilterHint"); } }

        /// <summary>İş raporu: Kayıt</summary>
        public static string Report_Records { get { return Get("Report_Records"); } }

        /// <summary>İş raporu: Yapılan işler</summary>
        public static string Report_WorkSection { get { return Get("Report_WorkSection"); } }

        /// <summary>İş raporu: Tarih</summary>
        public static string Report_ColDate { get { return Get("Report_ColDate"); } }

        /// <summary>İş raporu: Gün</summary>
        public static string Report_ColDay { get { return Get("Report_ColDay"); } }

        /// <summary>İş raporu: Proje</summary>
        public static string Report_ColProject { get { return Get("Report_ColProject"); } }

        /// <summary>İş raporu: Stok</summary>
        public static string Report_ColStock { get { return Get("Report_ColStock"); } }

        /// <summary>İş raporu: Tür</summary>
        public static string Report_ColKind { get { return Get("Report_ColKind"); } }

        /// <summary>İş raporu: Yapılan iş</summary>
        public static string Report_ColWork { get { return Get("Report_ColWork"); } }

        /// <summary>İş raporu: Durum</summary>
        public static string Report_ColStatus { get { return Get("Report_ColStatus"); } }

        /// <summary>İş raporu: Projeye ve stoka göre</summary>
        public static string Report_SummarySection { get { return Get("Report_SummarySection"); } }

        /// <summary>İş raporu: Stok adı</summary>
        public static string Report_ColStockName { get { return Get("Report_ColStockName"); } }

        /// <summary>İş raporu: Kayıt</summary>
        public static string Report_ColCount { get { return Get("Report_ColCount"); } }

        /// <summary>İş raporu: Son kayıt</summary>
        public static string Report_ColLast { get { return Get("Report_ColLast"); } }

        /// <summary>İş raporu: Türler</summary>
        public static string Report_ColKinds { get { return Get("Report_ColKinds"); } }

        /// <summary>İş raporu: Bu dönemde kayıt yok.</summary>
        public static string Report_Empty { get { return Get("Report_Empty"); } }

        /// <summary>İş raporu: Pusula zaman çizelgesinden · (0) · Durum isteğe bağlıdır (ölçüm sonucu, talep durumu, revizyon).</summary>
        public static string Report_Footer { get { return Get("Report_Footer"); } }

        /// <summary>İş raporu: Is_raporu</summary>
        public static string Report_FilePrefix { get { return Get("Report_FilePrefix"); } }

        /// <summary>İş raporu: tum</summary>
        public static string Report_FileAll { get { return Get("Report_FileAll"); } }

        /// <summary>İş raporu: İş raporu Excel&apos;e aktarıldı ((0) kayıt): (1)</summary>
        public static string Report_Done { get { return Get("Report_Done"); } }

        /// <summary>İş raporu: (0) · (1) kayıt</summary>
        public static string Report_Preview { get { return Get("Report_Preview"); } }

        /// <summary>İş raporu: Henüz kayıt yok</summary>
        public static string Report_NoData { get { return Get("Report_NoData"); } }

        /// <summary>Ana sayfa Günlük özeti: (0) kayıt · (1) proje · (2) stok.</summary>
        public static string Report_HomeSummary { get { return Get("Report_HomeSummary"); } }

        /// <summary>Süzgeç: Bu yıl.</summary>
        public static string Home_RangeYear { get { return Get("Home_RangeYear"); } }

        /// <summary>Rapor süzgeci: Tüm stoklar.</summary>
        public static string Report_AllStocks { get { return Get("Report_AllStocks"); } }

        /// <summary>Ana sayfa sekmesi: Rapor.</summary>
        public static string Home_TabReport { get { return Get("Home_TabReport"); } }

        /// <summary>İş raporu sütunu: Açıklama (kısa açıklama, Ayrıntı hariç).</summary>
        public static string Report_ColNote { get { return Get("Report_ColNote"); } }

        /// <summary>Ölçüm sonucu seçilmemiş (—).</summary>
        public static string Journal_ResultNone { get { return Get("Journal_ResultNone"); } }

        /// <summary>Tanım zorunlu.</summary>
        public static string Error_StockNameRequired { get { return Get("Error_StockNameRequired"); } }

        /// <summary>Klasörler</summary>
        public static string Field_Folders { get { return Get("Field_Folders"); } }

        /// <summary>İsteğe bağlı. Stok klasörü ve stok notu her zaman açılır; diğer klasörleri sonradan kendiniz de açabilirsiniz.</summary>
        public static string Field_FoldersHint { get { return Get("Field_FoldersHint"); } }

        /// <summary>Klasörsüz kayıtta Klasör düğmesi: klasör yok.</summary>
        public static string Status_NoToolFolder { get { return Get("Status_NoToolFolder"); } }

        /// <summary>Stok notundaki satırda stoka özel araç eki.</summary>
        public static string Used_OwnSuffix { get { return Get("Used_OwnSuffix"); } }
    }
}

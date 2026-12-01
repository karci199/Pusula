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

        #endregion

        #region Düzenleyici

        /// <summary>Kaydet düğmesi.</summary>
        public static string Editor_Save { get { return Get("Editor_Save"); } }

        #endregion

        #region Modül penceresi

        /// <summary>Modül düzenlemesini uygulayan düğme.</summary>
        public static string ModuleDialog_Apply { get { return Get("ModuleDialog_Apply"); } }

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

        /// <summary>Sol üstteki "Ana sayfa" düğmesi.</summary>
        public static string Home_Button { get { return Get("Home_Button"); } }

        /// <summary>Ana sayfa sekmesi: Günlük.</summary>
        public static string Home_TabJournal { get { return Get("Home_TabJournal"); } }

        /// <summary>Ana sayfa sekmesi: Yapılacaklar.</summary>
        public static string Home_TabTasks { get { return Get("Home_TabTasks"); } }

        /// <summary>Ana sayfa sekmesi: Kayıtlar.</summary>
        public static string Home_TabRecords { get { return Get("Home_TabRecords"); } }

        /// <summary>Günlükte seçili aralıkta olay yokken.</summary>
        public static string Home_NoEvents { get { return Get("Home_NoEvents"); } }

        /// <summary>"Bugün".</summary>
        public static string Day_Today { get { return Get("Day_Today"); } }

        /// <summary>"Dün".</summary>
        public static string Day_Yesterday { get { return Get("Day_Yesterday"); } }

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

        /// <summary>Stok sayfası: Bu aralıkta kayıt yok.</summary>
        public static string Stock_NoEvents { get { return Get("Stock_NoEvents"); } }

        /// <summary>Stok sayfası: Açık iş yok.</summary>
        public static string Stock_NoTasks { get { return Get("Stock_NoTasks"); } }

        /// <summary>Stok sayfası: Bu stoka bağlı test yardımcı aracı yok.</summary>
        public static string Stock_NoTools { get { return Get("Stock_NoTools"); } }

        /// <summary>Stok sayfası: Seri no</summary>
        public static string Stock_Serials { get { return Get("Stock_Serials"); } }

        /// <summary>Proje kartında stok sayısı; {0} sayı.</summary>
        public static string Card_Stocks { get { return Get("Card_Stocks"); } }

        /// <summary>Proje özetinin notu; {0} dosya sayısı.</summary>
        public static string Detail_General { get { return Get("Detail_General"); } }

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

        /// <summary>Sütun: dosya sayısı.</summary>
        public static string Col_Files { get { return Get("Col_Files"); } }

        /// <summary>Sütun: boyut.</summary>
        public static string Col_Size { get { return Get("Col_Size"); } }

        /// <summary>Sütun: son değişiklik.</summary>
        public static string Col_LastChange { get { return Get("Col_LastChange"); } }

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

        /// <summary>Sekme: testler; {0} koşu sayısı.</summary>
        public static string Tab_Tests { get { return Get("Tab_Tests"); } }

        /// <summary>Sekme: kalifikasyon; {0} koşu sayısı.</summary>
        public static string Tab_Qualification { get { return Get("Tab_Qualification"); } }

        /// <summary>Genel: olayların akışı (testler, notlar, Obsidian olay notları).</summary>
        public static string General_Timeline { get { return Get("General_Timeline"); } }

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

        /// <summary>Notun gövdesi boşsa.</summary>
        public static string Inv_NoteEmpty { get { return Get("Inv_NoteEmpty"); } }

        /// <summary>Notu Obsidian'da (varsayılan uygulamada) açar.</summary>
        public static string Inv_OpenNote { get { return Get("Inv_OpenNote"); } }

        /// <summary>Kaydın md notunu YAML bloğuyla oluşturur.</summary>
        public static string Inv_CreateNote { get { return Get("Inv_CreateNote"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string Inv_NoteFailed { get { return Get("Inv_NoteFailed"); } }

        #endregion

        #region Stok envanteri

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

        /// <summary>Diyalog başlığı.</summary>
        public static string QuickNote_DialogTitle { get { return Get("QuickNote_DialogTitle"); } }

        /// <summary>Durum çubuğu.</summary>
        public static string QuickNote_Added { get { return Get("QuickNote_Added"); } }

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
        public static string Journal_Heading { get { return Get("Journal_Heading"); } }

        /// <summary>Alan.</summary>
        public static string Journal_Body { get { return Get("Journal_Body"); } }

        /// <summary>Alan.</summary>
        public static string Journal_Importance { get { return Get("Journal_Importance"); } }

        /// <summary>Alan.</summary>
        public static string Journal_Tags { get { return Get("Journal_Tags"); } }

        /// <summary>Etiket ipucu.</summary>
        public static string Journal_TagsHint { get { return Get("Journal_TagsHint"); } }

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

        /// <summary>Son yapılan iş: mesaj ve saat.</summary>
        public static string LastAction_Format { get { return Get("LastAction_Format"); } }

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

        /// <summary>Özellikler kartı: hiçbir alan dolu değil</summary>
        public static string Inv_PropertiesEmpty { get { return Get("Inv_PropertiesEmpty"); } }

        /// <summary>Başlangıç sayfası: son açılan proje, stok ve kayıtlar</summary>
        public static string Home_Recent { get { return Get("Home_Recent"); } }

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

        /// <summary>Doğrulama durumu: Geçti</summary>
        public static string Verify_StatusPassed { get { return Get("Verify_StatusPassed"); } }

        /// <summary>Doğrulama durumu: Kaldı</summary>
        public static string Verify_StatusFailed { get { return Get("Verify_StatusFailed"); } }

        /// <summary>Md yazılamadığında hata; {0} ayrıntı.</summary>
        public static string Verify_WriteFailed { get { return Get("Verify_WriteFailed"); } }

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

        /// <summary>&quot;Ölçüm&quot; işlemi.</summary>
        public static string Event_Measurement { get { return Get("Event_Measurement"); } }

        /// <summary>Kayıt penceresi: ölçüm sonucu alanı.</summary>
        public static string Journal_Result { get { return Get("Journal_Result"); } }

        /// <summary>Ölçüm sonucu: bilgi amaçlı.</summary>
        public static string Journal_ResultInfo { get { return Get("Journal_ResultInfo"); } }

        /// <summary>Madde yokken sonuç açıklaması.</summary>
        public static string Journal_ResultNoItem { get { return Get("Journal_ResultNoItem"); } }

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

        /// <summary>Pencere alanı.</summary>
        public static string Journal_DateTime { get { return Get("Journal_DateTime"); } }

        /// <summary>Pencere ipucu.</summary>
        public static string Journal_DateTimeHint { get { return Get("Journal_DateTimeHint"); } }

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

        /// <summary>Tür: şartnamede yazan.</summary>
        public static string Verify_KindBasic { get { return Get("Verify_KindBasic"); } }

        /// <summary>Tür: temel için tasarımcının koyduğu.</summary>
        public static string Verify_KindDerived { get { return Get("Verify_KindDerived"); } }

        /// <summary>Doğrulama durumu: Planlandı.</summary>
        public static string Verify_StatusPlanned { get { return Get("Verify_StatusPlanned"); } }

        /// <summary>Doğrulama durumu: Yapılıyor.</summary>
        public static string Verify_StatusInProgress { get { return Get("Verify_StatusInProgress"); } }

        /// <summary>Doğrulama durumu: Tekrarlanacak.</summary>
        public static string Verify_StatusRepeat { get { return Get("Verify_StatusRepeat"); } }

        /// <summary>Doğrulama durumu: Kapsam dışı (ilerlemeye sayılmaz).</summary>
        public static string Verify_StatusNotApplicable { get { return Get("Verify_StatusNotApplicable"); } }

        /// <summary>Sorun: birim alanı.</summary>
        public static string Issue_Unit { get { return Get("Issue_Unit"); } }

        /// <summary>Sorun: birim alanının açıklaması.</summary>
        public static string Issue_UnitHint { get { return Get("Issue_UnitHint"); } }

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

        /// <summary>Durum süzgeci: bütün işaretleri kaldırır.</summary>
        public static string Verify_FilterClear { get { return Get("Verify_FilterClear"); } }

        /// <summary>Fotoğraflar: kapak yokken genel resmin altındaki ipucu; {0} stok no.</summary>
        public static string Stock_NoCoverPattern { get { return Get("Stock_NoCoverPattern"); } }

        /// <summary>Fotoğraflar: numarasız (görünmeyen) fotoğraf sayısı.</summary>
        public static string Stock_PhotosHidden { get { return Get("Stock_PhotosHidden"); } }

        /// <summary>Standart / aramalı kutu: SearchPick_Placeholder.</summary>
        public static string SearchPick_Placeholder { get { return Get("SearchPick_Placeholder"); } }

        /// <summary>Standart / aramalı kutu: SearchPick_Clear.</summary>
        public static string SearchPick_Clear { get { return Get("SearchPick_Clear"); } }

        /// <summary>Standart / aramalı kutu: SearchPick_Add.</summary>
        public static string SearchPick_Add { get { return Get("SearchPick_Add"); } }

        /// <summary>Excel içe aktarma: dosya seçme süzgeci.</summary>
        public static string Import_Filter { get { return Get("Import_Filter"); } }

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

        /// <summary>istatistik: ana sayfa ipucu</summary>
        public static string Stats_Hint { get { return Get("Stats_Hint"); } }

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

        /// <summary>Sol liste (25.11.2026): Tree_InventoryHint.</summary>
        public static string Tree_InventoryHint { get { return Get("Tree_InventoryHint"); } }

        /// <summary>Sol liste (25.11.2026): Tree_NewTool.</summary>
        public static string Tree_NewTool { get { return Get("Tree_NewTool"); } }

        /// <summary>Ana sayfa boşken özet (25.11.2026): Home_LastEvent.</summary>
        public static string Home_LastEvent { get { return Get("Home_LastEvent"); } }

        /// <summary>Ana sayfa boşken özet (25.11.2026): Home_OpenTasks.</summary>
        public static string Home_OpenTasks { get { return Get("Home_OpenTasks"); } }

        /// <summary>Ana sayfa boşken özet (25.11.2026): Home_ShowAll.</summary>
        public static string Home_ShowAll { get { return Get("Home_ShowAll"); } }

        /// <summary>İş raporu: İş raporu</summary>
        public static string Report_Open { get { return Get("Report_Open"); } }

        /// <summary>İş raporu: Seçilen dönemin işlerini Excel&apos;e aktarır (proje ve stoka göre süzülebilir)</summary>
        public static string Report_OpenHint { get { return Get("Report_OpenHint"); } }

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

        /// <summary>Raporda genel araç kayıtlarının proje adı.</summary>
        public static string Report_General { get { return Get("Report_General"); } }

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

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Pusula.Core.Inventory;
using Pusula.Core.Notes;
using Pusula.Core.Testing;
using Pusula.Core.Types;
using Pusula.Core.Tracking;
using Pusula.Core.Scanning;
using Pusula.Wpf.Properties;

namespace Pusula.Wpf.ViewModels
{
    /// <summary>
    /// Ana sayfanın alt kısmı: sekmeler (Günlük, Yapılacaklar, Kayıtlar). Günlük bütün stokların zaman çizelgesi
    /// kayıtlarını stok sayfasındaki kartlarla gösterir; Yapılacaklar ve Kayıtlar da gerçek veriden.
    /// </summary>
    public sealed partial class MainViewModel
    {
        private int homeTab;
        private List<StockTimelineCard> homeEvents = new List<StockTimelineCard>();

        /// <summary>Seçili sekme: 0 Günlük, 1 Yapılacaklar, 2 Kayıtlar, 3 İstatistik, 4 Rapor.</summary>
        public int HomeTab
        {
            get { return homeTab; }
            set
            {
                if (SetProperty(ref homeTab, value))
                {
                    OnPropertyChanged(nameof(IsHomeRecordsTab));
                    OnPropertyChanged(nameof(IsHomeRangeTab));
                    OnPropertyChanged(nameof(IsHomeJournalTab));
                    OnPropertyChanged(nameof(IsHomeReportTab));
                }
            }
        }

        /// <summary>Kayıtlar sekmesi açık mı (zaman süzgeci yerine tür süzgeci görünür).</summary>
        public bool IsHomeRecordsTab
        {
            get { return homeTab == 2; }
        }

        /// <summary>Günlük sekmesi açık mı ("İş raporu" düğmesi görünür).</summary>
        public bool IsHomeJournalTab
        {
            get { return homeTab == 0; }
        }

        /// <summary>Zaman süzgeci görünür mü (yalnız Günlük ve Yapılacaklar sekmelerinde).</summary>
        public bool IsHomeRangeTab
        {
            get { return homeTab < 2; }
        }

        /// <summary>Günlük: gün gün kartlar (seçili zaman aralığı, geriye doğru).</summary>
        public ObservableCollection<StockTimelineDay> HomeTimeline { get; } = new ObservableCollection<StockTimelineDay>();

        /// <summary>Günlük boş mu (seçili aralıkta olay yok).</summary>
        public bool IsHomeTimelineEmpty
        {
            get { return HomeTimeline.Count == 0; }
        }

        /// <summary>
        /// Günlük'ün üstünde iş raporu özeti (27.11.2026): "11 kayıt · Test 4 · Toplantı 2 · Doküman aktarımı 1"; aynı dönem
        /// "İş raporu" ile Excel'e aktarılır. Aralıkta kayıt yoksa boş.
        /// </summary>
        public string HomeJournalSummary
        {
            get
            {
                var cards = HomeTimeline.SelectMany(d => d.Cards).ToList();
                if (cards.Count == 0)
                {
                    return string.Empty;
                }

                var kinds = cards.Where(c => c.KindLabel.Length > 0).GroupBy(c => c.KindLabel, StringComparer.CurrentCultureIgnoreCase)
                    .OrderByDescending(g => g.Count()).ThenBy(g => g.Key, StringComparer.CurrentCultureIgnoreCase)
                    .Select(g => g.Key + " " + g.Count().ToString(CultureInfo.CurrentCulture));
                var projects = cards.Select(c => c.ProjectName).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                var stocks = cards.Select(c => c.StockNo).Where(s => s.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                var head = string.Format(CultureInfo.CurrentCulture, Resources.Report_HomeSummary, cards.Count, projects, stocks);
                return string.Join("  ·  ", new[] { head }.Concat(kinds));
            }
        }
        // Seçili aralığın başlangıcı (geçmiş için): bugün, bu haftanın pazartesisi, ayın biri; Hepsi'de yok.
        private DateTime? RangeStart()
        {
            var today = DateTime.Today;
            switch (homeRange)
            {
                case "today":
                    return today;
                case "week":
                    var fromMonday = ((int)today.DayOfWeek + 6) % 7;
                    return today.AddDays(-fromMonday);
                case "month":
                    return new DateTime(today.Year, today.Month, 1);
                case "year":
                    return new DateTime(today.Year, 1, 1);
                default:
                    return null;
            }
        }

        private void FilterHomeTimeline()
        {
            var start = RangeStart();
            HomeTimeline.Clear();
            foreach (var day in GroupDays(homeEvents.Where(c => !start.HasValue || c.When.Date >= start.Value).OrderByDescending(c => c.When)))
            {
                HomeTimeline.Add(day);
            }

            OnPropertyChanged(nameof(IsHomeTimelineEmpty));
            OnPropertyChanged(nameof(HomeJournalSummary));
            BuildHomeEmptySummary();
            RefreshReport();
        }

        /// <summary>Günlük boşken son olay: "Son olay 12.11.2026 · AB-7000-0003 · Kalibrasyon"; hiç olay yoksa boş.</summary>
        public string HomeLastEventText { get; private set; } = string.Empty;

        /// <summary>Günlük boşken özet kartlar: geciken iş, açık iş (25.11.2026, genel düzen).</summary>
        public ObservableCollection<StatLine> HomeEmptyCards { get; } = new ObservableCollection<StatLine>();

        /// <summary>Günlük boşken son açılanlar (en çok üç).</summary>
        public ObservableCollection<TreeNodeViewModel> HomeEmptyRecent { get; } = new ObservableCollection<TreeNodeViewModel>();

        /// <summary>Son açılan var mı.</summary>
        public bool HasHomeEmptyRecent
        {
            get { return HomeEmptyRecent.Count > 0; }
        }

        // Seçili aralıkta olay yoksa: son olay, sayılar ve son açılanlar (yalnız boşken hesaplanır).
        private void BuildHomeEmptySummary()
        {
            HomeEmptyCards.Clear();
            HomeEmptyRecent.Clear();
            HomeLastEventText = string.Empty;
            if (HomeTimeline.Count == 0)
            {
                var last = homeEvents.OrderByDescending(c => c.When).FirstOrDefault();
                if (last != null)
                {
                    HomeLastEventText = string.Format(CultureInfo.CurrentCulture, Resources.Home_LastEvent, last.When.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), last.Source, last.Title);
                }

                var late = allHomeTasks.Count(t => t.IsLate);
                HomeEmptyCards.Add(new StatLine(Resources.Stats_Late, late, late > 0 ? StatusTone.Failed : string.Empty, () => HomeTab = 1));
                HomeEmptyCards.Add(new StatLine(Resources.Home_OpenTasks, allHomeTasks.Count, string.Empty, () => HomeTab = 1));
                foreach (var node in RecentNodes.Take(3))
                {
                    HomeEmptyRecent.Add(node);
                }
            }

            OnPropertyChanged(nameof(HomeLastEventText));
            OnPropertyChanged(nameof(HasHomeEmptyRecent));
        }

        // Kapsamdaki zaman çizelgesi kayıtları: stokların ana notundaki Günlük ve olay notları, araçların ve projelerin
        // Günlük'ü. Stoka özel araçta kart o stokun altındadır; proje ve genel araçta stok boştur.
        private static List<StockTimelineCard> ReadHomeEvents(IList<TreeNodeViewModel> projects, IList<InventoryItem> tools, bool withGeneral)
        {
            var cards = new List<StockTimelineCard>();
            var readNotes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var scoped = projects.Select(p => new { Node = p, Color = string.IsNullOrEmpty(p.ProjectColor) ? ProjectColors.Palette[2] : p.ProjectColor }).ToList();

            foreach (var tool in tools)
            {
                var project = scoped.FirstOrDefault(p => IsInside(tool.Folder, p.Node.Path));
                if (tool.Level == InventoryLevel.General ? !withGeneral : project == null)
                {
                    continue;
                }

                var note = InventoryService.NoteOf(tool.Folder, tool.Record.Number);
                if (note.Length == 0 || !readNotes.Add(note))
                {
                    continue;
                }

                var stock = tool.Level == InventoryLevel.Stock ? project!.Node.Children.FirstOrDefault(c => c.Kind == FolderKind.Stock && IsInside(tool.Folder, c.Path)) : null;
                cards.AddRange(Journal.Read(note).Select(n => new StockTimelineCard(new TimelineItem(n))
                {
                    ProjectColor = project?.Color ?? ProjectColors.Palette[2],
                    Source = stock == null ? tool.Record.Number : stock.Title + " · " + tool.Record.Number,
                    SourcePath = tool.Folder,
                    ProjectName = project?.Node.Title ?? Resources.Report_General,
                    StockNo = stock?.Title ?? string.Empty,
                    StockName = stock?.Subtitle ?? string.Empty,
                    ToolNumber = tool.Record.Number,
                }));
            }

            foreach (var project in scoped)
            {
                var projectNote = NoteFile.Find(project.Node.Path, System.IO.Path.GetFileName(project.Node.Path));
                if (projectNote.Length > 0 && readNotes.Add(projectNote))
                {
                    cards.AddRange(Journal.Read(projectNote).Select(n => new StockTimelineCard(new TimelineItem(n))
                    {
                        ProjectColor = project.Color,
                        Source = project.Node.Title,
                        SourcePath = project.Node.Path,
                        ProjectName = project.Node.Title,
                    }));
                }

                foreach (var stock in project.Node.Children.Where(c => c.Kind == FolderKind.Stock))
                {
                    var notes = Journal.Read(NoteFile.Find(stock.Path, System.IO.Path.GetFileName(stock.Path)));
                    notes.AddRange(Pusula.Core.Notes.EventNote.ReadAll(stock.Path));
                    cards.AddRange(notes.Select(n => new StockTimelineCard(new TimelineItem(n)) { ProjectColor = project.Color, Source = stock.Title, SourcePath = stock.Path, ProjectName = project.Node.Title, StockNo = stock.Title, StockName = stock.Subtitle }));
                }
            }

            return cards;
        }

        private static bool IsInside(string path, string folder)
        {
            return path.StartsWith(folder.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase);
        }
    }
}

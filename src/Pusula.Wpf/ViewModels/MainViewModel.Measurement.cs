using System;
using System.Collections.Generic;
using System.Linq;
using Pusula.Core.Notes;
using Pusula.Wpf.Properties;

namespace Pusula.Wpf.ViewModels
{
    /// <summary>
    /// Kayıt penceresinde ölçüm alanları: işlem "Ölçüm" (ya da "Test bitti") seçilince <b>Sonuç</b> açılır; isteğe bağlı
    /// (— · Geçti · Kaldı · Bilgi), yalnız bilgi olarak Günlük'e yazılır. Doğrulama maddesi bağı 30.11.2026'da kalktı;
    /// eski kayıttaki madde bilgisi düzenlemede korunur ama gösterilmez.
    /// </summary>
    public sealed partial class MainViewModel
    {
        private string journalItem = string.Empty;
        private string journalResult = string.Empty;

        /// <summary>Ölçüm alanları görünür mü (yapıldı kaydı ve işlem ölçüm türünden).</summary>
        public bool IsJournalMeasurement
        {
            get { return JournalDone && IsMeasurementKind(journalKind); }
        }

        /// <summary>Seçili sonuç (Geçti, Kaldı, Bilgi ya da boş).</summary>
        public string JournalResult
        {
            get
            {
                return journalResult;
            }

            set
            {
                if (SetProperty(ref journalResult, value ?? string.Empty))
                {
                    OnMeasurementChanged();
                }
            }
        }

        /// <summary>Sonuç hapları: — (yok) · Geçti · Kaldı · Bilgi; hepsi isteğe bağlı.</summary>
        public IList<ChoiceOption> JournalResultChoices
        {
            get
            {
                var names = new[] { string.Empty, Resources.Result_Passed, Resources.Result_Failed, Resources.Journal_ResultInfo };
                return names.Select(n => new ChoiceOption(n, n.Length == 0 ? Resources.Journal_ResultNone : n,
                    string.Equals(n, journalResult, StringComparison.CurrentCultureIgnoreCase), o => JournalResult = o.Key)).ToList();
            }
        }

        /// <summary>Sonucun altındaki açıklama.</summary>
        public string JournalResultHint
        {
            get { return Resources.Journal_ResultNoItem; }
        }

        /// <summary>İşlem ölçüm türünden mi (Ölçüm ya da Test bitti).</summary>
        public static bool IsMeasurementKind(string kind)
        {
            var key = Journal.KindKey(kind ?? string.Empty);
            return key.Length > 0 && (key == Journal.KindKey(Resources.Event_Measurement) || key == Journal.KindKey(Resources.Event_TestEnd));
        }

        // Pencere açılınca (ya da düzenlemede) ölçüm alanları kurulur.
        private void ResetJournalMeasurement(string folder, EventNote? note)
        {
            journalItem = note?.Item ?? string.Empty;
            journalResult = note?.Result ?? string.Empty;
            OnMeasurementChanged();
            ResetJournalFiles(note);
        }

        // Kayıt yazılmadan önce sonuç kayda işlenir (eski kayıttaki madde bilgisi kaybolmasın diye korunur).
        private bool PrepareJournalMeasurement(JournalEntry entry)
        {
            if (!IsJournalMeasurement)
            {
                return true;
            }

            entry.Item = journalItem;
            entry.Result = journalResult.Trim();
            return true;
        }

        private void OnMeasurementChanged()
        {
            OnPropertyChanged(nameof(IsJournalMeasurement));
            OnPropertyChanged(nameof(JournalResult));
            OnPropertyChanged(nameof(JournalResultChoices));
            OnPropertyChanged(nameof(JournalResultHint));
            OnPropertyChanged(nameof(JournalPrimaryText));
            OnPropertyChanged(nameof(JournalFolderText));
        }
    }
}

using System;
using Pusula.Wpf.Mvvm;

namespace Pusula.Wpf.ViewModels
{
    /// <summary>Seçmeli düğme (süzgeç ya da tür seçimi): metin ve işaret.</summary>
    public sealed class ChoiceOption : ViewModelBase
    {
        private readonly Action<ChoiceOption> changed;
        private bool isChecked;
        private string text;

        /// <summary>Seçeneği kurar; işaretlenince <paramref name="changed"/> çağrılır.</summary>
        public ChoiceOption(string key, string text, bool isChecked, Action<ChoiceOption> changed)
        {
            Key = key;
            this.text = text;
            this.isChecked = isChecked;
            this.changed = changed;
        }

        /// <summary>Anahtar ("Hepsi" için boş).</summary>
        public string Key { get; }

        /// <summary>Yanındaki sayı rozeti; yoksa boş.</summary>
        public string Badge { get; set; } = string.Empty;

        /// <summary>Renk sırası (-1 nokta yok).</summary>
        public int Tone { get; set; } = -1;

        /// <summary>Görünen metin.</summary>
        public string Text
        {
            get { return text; }
            set { SetProperty(ref text, value); }
        }

        /// <summary>Seçili mi.</summary>
        public bool IsChecked
        {
            get
            {
                return isChecked;
            }

            set
            {
                if (SetProperty(ref isChecked, value) && value)
                {
                    changed(this);
                }
            }
        }
    }
}

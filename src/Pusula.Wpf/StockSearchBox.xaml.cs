using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DesignKit.Controls;
using Pusula.Wpf.ViewModels;

namespace Pusula.Wpf
{
    /// <summary>
    /// Aramalı stok seçimi: yazılan metin numara, ad ya da projenin herhangi bir yerinde aranır (Türkçe harf duyarsız).
    /// Tıklama ya da Enter (vurgulanan, yoksa ilk eşleşen) seçer; Esc listeyi kapatır.
    /// </summary>
    public partial class StockSearchBox : UserControl
    {
        /// <summary>Seçenekler (<see cref="LevelOption"/>).</summary>
        public static readonly DependencyProperty ItemsSourceProperty =
            DependencyProperty.Register(nameof(ItemsSource), typeof(IEnumerable), typeof(StockSearchBox), new PropertyMetadata(null));

        /// <summary>Seçilen seçenek (iki yönlü).</summary>
        public static readonly DependencyProperty SelectedOptionProperty =
            DependencyProperty.Register(nameof(SelectedOption), typeof(LevelOption), typeof(StockSearchBox),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>Kutuyu kurar.</summary>
        public StockSearchBox()
        {
            InitializeComponent();
            TextBoxHelper.SetPlaceholderText(Search, Properties.Resources.SearchPick_Placeholder);
        }

        /// <summary>Seçenekler.</summary>
        public IEnumerable? ItemsSource
        {
            get { return (IEnumerable?)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        /// <summary>Seçilen seçenek.</summary>
        public LevelOption? SelectedOption
        {
            get { return (LevelOption?)GetValue(SelectedOptionProperty); }
            set { SetValue(SelectedOptionProperty, value); }
        }

        /// <summary>Arama metni (test için).</summary>
        public string SearchText
        {
            get { return Search.Text; }
            set { Search.Text = value ?? string.Empty; }
        }

        /// <summary>Listede görünen seçenekler (test için).</summary>
        public IList<LevelOption> ShownItems
        {
            get { return (List.ItemsSource as IEnumerable<LevelOption> ?? Enumerable.Empty<LevelOption>()).ToList(); }
        }

        /// <summary>Boş aramayla açar ve yazı alanına odaklanır.</summary>
        public void Open()
        {
            Search.Text = string.Empty;
            Filter();
            Keyboard.Focus(Search);
            DropPopup.IsOpen = true;
        }

        /// <summary>Enter'ın yaptığını yapar: vurgulananı, yoksa ilk eşleşeni seçer.</summary>
        public void PickFirst()
        {
            Choose(List.SelectedItem as LevelOption ?? ShownItems.FirstOrDefault());
        }

        private void Filter()
        {
            var text = Search.Text.Trim();
            List.ItemsSource = (ItemsSource ?? Enumerable.Empty<object>()).OfType<LevelOption>().Where(o => text.Length == 0 || o.Matches(text)).ToList();
        }

        private void Choose(LevelOption? option)
        {
            if (option == null)
            {
                return;
            }

            DropPopup.IsOpen = false;
            SelectedOption = option;
            Search.Text = string.Empty;
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            Filter();
            if (Search.IsKeyboardFocused && Search.Text.Length > 0)
            {
                DropPopup.IsOpen = true;
            }
        }

        private void Search_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Down || e.Key == Key.Up)
            {
                DropPopup.IsOpen = true;
                List.SelectedIndex = Math.Max(0, Math.Min(List.Items.Count - 1, List.SelectedIndex + (e.Key == Key.Down ? 1 : -1)));
                if (List.SelectedItem != null)
                {
                    List.ScrollIntoView(List.SelectedItem);
                }

                e.Handled = true;
            }
            else if (e.Key == Key.Enter && DropPopup.IsOpen)
            {
                PickFirst();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape && DropPopup.IsOpen)
            {
                DropPopup.IsOpen = false;
                e.Handled = true;
            }
        }

        private void List_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ItemsControl.ContainerFromElement(List, e.OriginalSource as DependencyObject) is ListBoxItem item)
            {
                Choose(item.DataContext as LevelOption);
            }
        }
    }
}

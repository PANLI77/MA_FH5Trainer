using System;
using System.Windows;
using System.Windows.Controls;

namespace MA_FH5Trainer.Views.SubPages
{
    public partial class Settings : Page
    {
        public Settings()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LanguageComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string language = selectedItem.Tag.ToString();
                SwitchLanguage(language);
                SaveSettings(language);
            }
        }

        private void SwitchLanguage(string language)
        {
            ResourceDictionary dict = new ResourceDictionary();
            switch (language)
            {
                case "Chinese":
                    dict.Source = new Uri("..\\Resources\\Translations\\Chinese.xaml", UriKind.Relative);
                    break;
                default:
                    dict.Source = new Uri("..\\Resources\\Translations\\English.xaml", UriKind.Relative);
                    break;
            }
            Application.Current.Resources.MergedDictionaries.Add(dict);
        }

        private void LoadSettings()
        {
            string language = MA_FH5Trainer.Properties.Settings.Default.Language;
            foreach (ComboBoxItem item in LanguageComboBox.Items)
            {
                if (item.Tag.ToString() == language)
                {
                    item.IsSelected = true;
                    break;
                }
            }
        }

        private void SaveSettings(string language)
        {
            MA_FH5Trainer.Properties.Settings.Default.Language = language;
            MA_FH5Trainer.Properties.Settings.Default.Save();
        }
    }
}

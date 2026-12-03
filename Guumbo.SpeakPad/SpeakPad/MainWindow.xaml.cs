using Guumbo.Controls;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Guumbo.SpeakPad
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool start = true;
        public MainWindowModel Model { get; set; } = null;

        public MainWindow()
        {
            InitializeComponent();

            InitializeModel();

            if (Clipboard.ContainsText())
            {
                Model.TextToSpeak = Clipboard.GetText();
                txtSpokenText.Text = Clipboard.GetText();
            }
            mnuFileOpen.FileName = Properties.Settings.Default.FileName;
            cmbVoices.BindItem += CmbVoices_BindItem;
            cmbVoices.CheckableItemsSource = Model.Voices;
            //cmbCultures.BindItem += CmbCultures_BindItem;
            //cmbCultures.CheckableItemsSource = Model.Cultures;
            RefreshSettings();
        }

        private void RefreshSettings()
        {
            string voice = SpeakPad.Properties.Settings.Default.Voice;
            MenuItem mnuSelected = cmbVoices.Items
                .OfType<MenuItemCheckable>()
                .Where(m => (m.Item as InstalledVoice)?.VoiceInfo.Name == voice)
                .FirstOrDefault();
            if(mnuSelected!=null)
                mnuSelected.IsChecked = true;
        }

        private void CmbCultures_BindItem(MenuItemCheckList.BindingItemArguments args)
        {
            CultureInfo culture = args.MenuItem.Item as CultureInfo;
            if (culture != null)
                args.MenuItem.Header = culture.Name;
        }

        private void CmbVoices_BindItem(MenuItemCheckList.BindingItemArguments args)
        {
            InstalledVoice voice= args.MenuItem.Item as InstalledVoice;
            if (voice != null)
                args.MenuItem.Header = voice.VoiceInfo.Name;
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            if (Clipboard.ContainsText())
            {
                MnuSpeak_Click(null, null);
            }
        }

        private void Speaker_StateChanged(object sender, StateChangedEventArgs e)
        {
            Dispatcher.Invoke(() => {
                Status.Text = Model.Speaker.State + "";
            });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            //Properties.Settings.Default.Culture = cmbCultures.Text;
            //Properties.Settings.Default.Voice = cmbVoices.Text;
            //Properties.Settings.Default.FileName = mnuFileOpen.FileName;
            Properties.Settings.Default.Save();
        }


        #region Speaker
        private void Speaker_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            mnuSpeakStart.IsEnabled = true;
            Progress.Value = Progress.Maximum;
            Model.Cancel();
            start = true;
        }

        private void Speaker_SpeakProgress(object sender, SpeakProgressEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                Progress.Maximum = Model.TextToSpeak.Length;
                Progress.Value = e.CharacterPosition;
                txtSpokenText.Select(e.CharacterPosition, e.CharacterCount);
                Status.Update(txtSpokenText.SelectedText);
            });
        }
        #endregion

        #region Methods
        void InitializeModel(bool newModel = true)
        {
            if (newModel || Model==null)
                Model = new MainWindowModel(mnuSpeakStart,mnuSpeakPause,txtSpokenText);
            Model.Speaker.SpeakCompleted += Speaker_SpeakCompleted;
            Model.Speaker.SpeakProgress += Speaker_SpeakProgress;
            Model.Speaker.StateChanged += Speaker_StateChanged;
            this.DataContext = Model;
        }
        #endregion

        #region MenuEvents
        private void MnuSpeak_Click(object sender, RoutedEventArgs e)
        {
            if (start == true)
            {
                InitializeModel(false);
                DataContext = Model;
                Model.Speak(txtSpokenText.Text);
                txtSpokenText.Focus();
                start = false;
            }
            else
            {
                Model.Resume();
            }
        }

        private void MnuSpeakPause_Click(object sender, RoutedEventArgs e)
        {
            Model.Pause();
            start = false;
        }

        private void MnuFileOpen_FileOK(object sender, CancelEventArgs e)
        {
            Model.Cancel();
            string textToSpeak = mnuFileOpen.File.ReadAllText();
            txtSpokenText.Text = textToSpeak;
        }

        private void BtnShrink_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Normal;
            if (txtSpokenText.Visibility == Visibility.Visible)
            {
                this.Height = 100;
                this.Width = 400;
                txtSpokenText.Visibility = Visibility.Collapsed;

                imgDown.Visibility = Visibility.Visible;
                imgUp.Visibility = Visibility.Collapsed;
                this.WindowStyle = WindowStyle.None;
            }
            else
            {
                this.Height = 400;
                this.Width = 800;
                txtSpokenText.Visibility = Visibility.Visible;

                imgDown.Visibility = Visibility.Collapsed;
                imgUp.Visibility = Visibility.Visible;
                this.WindowStyle = WindowStyle.ThreeDBorderWindow;
            }
        }

        private void CmbVoices_SelectedItemChanged(object sender, CancelEventArgs e)
        {
            MenuItemCheckList mnu = sender as MenuItemCheckList;
            InstalledVoice voice = (mnu?.SelectedItem as InstalledVoice);
            if (voice == null)
                return;
            Model.SelectedVoice = voice.VoiceInfo.Name;
            SpeakPad.Properties.Settings.Default.Voice = Model.SelectedVoice;
            SpeakPad.Properties.Settings.Default.Save();
        }

        private void sliRate_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Model.Speaker.Rate = (int)sliRate.Value;
        }

        private void sliAge_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            VoiceAge selectedAge=(VoiceAge)comboBox.SelectedItem;
            Model.Speaker.SelectVoiceByHints(VoiceGender.Female, selectedAge);
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem menuSel = e.OriginalSource as MenuItem;
            if (menuSel == null)
                return;
            VoiceAge sel = (VoiceAge)menuSel.Header;
            Model.Speaker.SelectVoiceByHints(VoiceGender.Female, sel);
            Model.Speaker.Voice.AdditionalInfo["Age"] = sel.ToString();
        }

        private void mnuStop_Click(object sender, RoutedEventArgs e)
        {
            Model.Cancel();
            start = true;
        }
        #endregion
    }
}

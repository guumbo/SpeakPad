using Guumbo.Generics;
using Guumbo.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Guumbo.SpeakPad
{
    public class MainWindowModel: IOnPropertyChanged
    {
        public Control RunControl { get; set; }
        public Control PauseControl { get; set; }
        public TextBox SpeakerText { get; set; }
        #region IOnPropertyChanged
        PropBag IOnPropertyChanged.Props { get; set; } = new PropBag();
        public event PropertyChangedEventHandler PropertyChanged;
        protected IOnPropertyChanged iop
        {
            get=>(this as IOnPropertyChanged);
        }
        #endregion

        #region Fields
        public SpeechSynthesizer Speaker { get; } = new SpeechSynthesizer();
        public Prompt SpeakingText = null;
        private List<InstalledVoice> _allVoices;
        public static Dictionary<bool, Brush> EnabledColor = new Dictionary<bool, Brush>
        {
            {true,Brushes.Black },
            {false,Brushes.LightGray },
        };
        #endregion

        #region Properties ReadOnly
        public bool Ready { get => Speaker.State == SynthesizerState.Ready; }
        public bool Speaking { get => Speaker.State == SynthesizerState.Speaking; }
        public bool Paused { get => Speaker.State == SynthesizerState.Paused; }
        #endregion

        #region Properties
        public string FileName
        {
            get => Properties.Settings.Default.FileName;
            set => Properties.Settings.Default.FileName=value;
        }

        public List<CultureInfo> Cultures
        {
            get => this.GetProperty().As<List<CultureInfo>>();
            set=>this.SetPropertyChanged(value);
        }

        public List<InstalledVoice> Voices
        {
            get => this.GetProperty().As<List<InstalledVoice>>();

            set => this.SetPropertyChanged(value);
        }

        public string TextToSpeak
        {
            get => this.GetProperty().As<string>();
            set => this.SetPropertyChanged(value);
        }
        public string SelectedVoice
        {
            get => iop.GetProperty().As<string>();
            set
            {
                iop.SetPropertyChanged(value);
                if (value!=null)
                    Speaker.SelectVoice(value);
            }
        }
        public string SelectedCulture
        {
            get
            {
                return iop.GetProperty().As<string>();
            }
            set
            {
                iop.SetPropertyChanged(value);

                Voices = _allVoices
                    .Where(v => v.VoiceInfo.Culture.Name == value)
                    .ToList();
                SelectedVoice = null;
            }
        }
        #endregion

        public MainWindowModel(Control RunControl, Control PauseControl,TextBox SpeakerText)
        {
            this.RunControl = RunControl;
            this.PauseControl = PauseControl;
            this.SpeakerText = SpeakerText;

            _allVoices = Speaker.GetInstalledVoices().ToList();
            Voices = _allVoices.ToList();

            Cultures = CultureInfo
                .GetCultures(CultureTypes.AllCultures)
                .OrderBy(c => c.NativeName)
                .Where(c => (c != null && !c.In(CultureInfo.InvariantCulture))
                        && _allVoices.Any(v => v.VoiceInfo.Culture.Equals(c)))
                .ToList();
        }

        event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
        {
            add=>this.PropertyChanged += value;
            remove=>this.PropertyChanged -= value;
        }

        #region Methods
        public void Speak(string textToSpeak)
        {
            TextToSpeak = textToSpeak;
            SpeakingText = null;
            if (Speaker.State == SynthesizerState.Paused && SpeakerText.SelectionStart>0)
                Speaker.Resume();
            else
            {
                Cancel();
                SpeakingText = Speaker.SpeakAsync(TextToSpeak);
            }
            ToggleControls(false);
        }

        public void Cancel()
        {
            if(SpeakingText!=null)
                Speaker.SpeakAsyncCancel(SpeakingText);
            ToggleControls(true);
            SpeakerText?.Select(0, 0);

        }

        void ToggleControls(bool start)
        {
            RunControl.Visibility = CustomControlsExtensions.Visibility[start];
            PauseControl.Visibility = CustomControlsExtensions.Visibility[!start];
        } 

        public void Resume()
        {
            Speaker.Resume();
            ToggleControls(false);
        }

        public void Pause()
        {
            Speaker.Pause();
            ToggleControls(true);
        }

        public void SelectVoice(string name)
        {
            Speaker.SelectVoice(name);
            Cancel();
        }
        #endregion
    }
}

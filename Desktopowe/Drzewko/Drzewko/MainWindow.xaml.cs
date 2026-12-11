using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Drzewko
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SolidColorBrush[] availableColors = new SolidColorBrush[]
        {
            Brushes.Red,
            Brushes.LightGreen,
            Brushes.Aqua,
            Brushes.Yellow
        };
        private List<Lamp> lamps = new List<Lamp>();
        private readonly DispatcherTimer timer;
        private readonly DispatcherTimer rudolfTimer;
        private LightsMode lightsMode;


        private bool isEven = false;
        private int waveIndex = 0;
        private double energyConsumption = 0;
        private int turnedOnCount = 0;
        private double energyPerLampSecond = 0.0001;

        public MainWindow()
        {
            InitializeComponent();
            LoadLights();
            timer = new DispatcherTimer()
            {
                Interval = TimeSpan.FromMilliseconds(sliderTime.Value),
            };
            timer.Tick += Timer_Tick;
            timer.Start();

            rudolfTimer = new DispatcherTimer()
            {
                Interval = TimeSpan.FromMilliseconds(500),
            };
            rudolfTimer.Tick += RudolfTimer_Tick;
            SwitchModeStable();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            switch (lightsMode)
            {
                case LightsMode.Staly:
                    break;
                case LightsMode.Fala:
                    HandleModeWave();
                    break;
                case LightsMode.Parzyste:
                    HandleModeEvenOdd();
                    break;
                case LightsMode.Rudolf:
                    HandleModeRudolf();
                    break;
                case LightsMode.Stroboskop:
                    HandleModeStroboskop();
                    break;
                default:
                    break;
            }
            CountTurnedOn();
            CountEnergy();
        }

        private void RudolfTimer_Tick(object? sender, EventArgs e)
        {
            lamps[lamps.Count - 1].SetColor(Brushes.Red);
            lamps[lamps.Count - 1].Toggle();
        }

        private void SwitchModeStable()
        {
            foreach (var lamp in lamps)
            {
                lamp.Toggle(true);
            }
        }

        private void HandleModeWave()
        {
            lamps[(waveIndex - 2 + lamps.Count) % lamps.Count].Toggle(false);
            lamps[waveIndex].Toggle(true);
            waveIndex++;
            if(waveIndex >= lamps.Count)
            {
                waveIndex = 0;
            }
        }
        private void HandleModeEvenOdd()
        {
            isEven = !isEven;
            for (int i = 0; i < lamps.Count; i++)
            {
                if (i % 2 == 0)
                {
                    lamps[i].Toggle(isEven);
                }
                else
                {
                    lamps[i].Toggle(!isEven);
                }
            }
        }
        private void HandleModeRudolf()
        {
            Random random = new Random();
            for (int i = 0; i < lamps.Count - 1; i++)
            {
                lamps[i].SetColor(availableColors[random.Next(availableColors.Length)]);
            }
        }

        private void HandleModeStroboskop()
        {
            foreach (var lamp in lamps)
            {
                lamp.Toggle(isEven);
            }
            isEven = !isEven;
        }

        private void LoadLights()
        {
            lamps.Clear();
            Random rd = new Random();
            foreach (UIElement el in canvasLights.Children)
            {
                if (el is Ellipse elipsa)
                {
                    lamps.Add(new Lamp(elipsa, availableColors[rd.Next(availableColors.Length)]));
                }
            }
            lamps.Sort((a, b) => Canvas.GetTop(b.Ellipse).CompareTo(Canvas.GetTop(a.Ellipse)));
        }

        private void btnStartStop_Click(object sender, RoutedEventArgs e)
        {
            if(timer.IsEnabled)
                timer.Stop();
            else if (cbMode.SelectedIndex != 0)
                timer.Start();
        }

        private void cbMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(timer == null) return;
            CountTurnedOn();
            switch (cbMode.SelectedIndex)
            {
                case 0:
                    lightsMode = LightsMode.Staly;
                    SwitchModeStable();
                    break;
                case 1:
                    lightsMode = LightsMode.Fala;
                    waveIndex = 0;
                    foreach(var lamp in lamps)
                    {
                        lamp.Toggle(false);
                    }
                    break;
                case 2:
                    lightsMode= LightsMode.Parzyste;
                    break;
                case 3:
                    lightsMode = LightsMode.Rudolf;
                    SwitchModeStable();
                    lamps[lamps.Count - 1].SetColor(Brushes.Red);
                    rudolfTimer.Start();
                    break;
                case 4:
                    lightsMode = LightsMode.Stroboskop;
                    foreach (var lamp in lamps)
                    {
                        lamp.Toggle(false);
                    }
                    break;
                default:
                    lightsMode = LightsMode.Staly;
                    SwitchModeStable();
                    break;

                
            }
            if (cbMode.SelectedIndex != 3)
            {
                rudolfTimer.Stop();
            }
        }

        private void sliderTime_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (txtTime != null)
                txtTime.Content = $"{(int)sliderTime.Value} ms";
        }

        private void sliderTime_DragCompleted(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
        {
            if (timer != null)
                timer.Interval = TimeSpan.FromMilliseconds(sliderTime.Value);
        }

        private void CountTurnedOn()
        {
            int count = 0;
            foreach (var lamp in lamps)
            {
                if (lamp.IsOn && !lamp.IsBroken) count++;
            }
            turnedOnCount = count;
            txtStatus.Text = $"Zapalone lampki: {count}/{lamps.Count}";
        }

        private void CountEnergy()
        {
            energyConsumption += turnedOnCount * energyPerLampSecond * timer.Interval.TotalSeconds;
            txtEnergy.Text = $"Zużycie energii: {energyConsumption:F4} Wh";
        }

        public enum LightsMode : byte
        {
            Staly,
            Fala,
            Parzyste,
            Rudolf,
            Stroboskop
        }

        public class Lamp
        {
            public Ellipse Ellipse { get; set; }
            public SolidColorBrush Color { get; set; }
            public bool IsOn { get; set; }
            public bool IsBroken { get; set; }

            public Lamp(Ellipse ellipse, SolidColorBrush color)
            {
                Ellipse = ellipse;
                Color = color;
                SetColor(color);
                IsOn = false;
                IsBroken = false;
                Ellipse.MouseLeftButtonDown += (s, e) => ToggleBroken();
            }

            public void Toggle(bool isOn)
            {
                IsOn = isOn;
                if (IsBroken) return;
                Ellipse.Fill = IsOn ? Color : Brushes.DarkGray;
                if(Ellipse.Effect is DropShadowEffect effect)
                {
                    effect.Color = IsOn ? Color.Color : Colors.DarkGray;
                    effect.Opacity = IsOn ? 1 : 0;
                }
            }
            public void Toggle()
            {
                Toggle(!IsOn);
            }

            public void SetColor(SolidColorBrush color)
            {
                Color = color;
                if (IsOn && !IsBroken)
                {
                    Ellipse.Fill = Color;
                    if (Ellipse.Effect is DropShadowEffect effect)
                    {
                        effect.Color = Color.Color;
                        effect.Opacity = 1;
                    }
                }
            }

            public void ToggleBroken()
            {
                IsBroken = !IsBroken;
                if (IsBroken)
                {
                    Ellipse.Fill = Brushes.Black;
                    if (Ellipse.Effect is DropShadowEffect effect)
                    {
                        effect.Color = Colors.Black;
                        effect.Opacity = 0;
                    }
                }
                else
                {
                    Ellipse.Fill = IsOn ? Color : Brushes.DarkGray;
                    if (Ellipse.Effect is DropShadowEffect effect)
                    {
                        effect.Color = IsOn ? Color.Color : Colors.DarkGray;
                        effect.Opacity = IsOn ? 1 : 0;
                    }
                }
            }
        }
    }
}
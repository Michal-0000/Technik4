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
        private List<Ellipse> lights = new List<Ellipse>();
        private readonly DispatcherTimer timer;
        private LightsMode lightsMode;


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
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void SetLightColor(Ellipse el, SolidColorBrush brush)
        {
            el.Fill = brush;
            if (el.Effect is DropShadowEffect shadow)
            {
                if(brush == Brushes.Black)
                {
                    shadow.BlurRadius = 0;
                }
                else
                {
                    shadow.BlurRadius = 10;
                }
                    shadow.Color = brush.Color;
            }
        }

        private void LoadLights()
        {
            lights.Clear();
            foreach (UIElement el in canvasLights.Children)
            {
                if (el is Ellipse elipsa)
                {
                    lights.Add(elipsa);
                }
            }
            lights.Sort((a, b) => Canvas.GetTop(a).CompareTo(Canvas.GetTop(b)));
        }

        private void btnStartStop_Click(object sender, RoutedEventArgs e)
        {
            if(timer.IsEnabled)
                timer.Stop();
            else
                timer.Start();
        }

        private void cbMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (cbMode.SelectedIndex)
            {
                case 0:
                    lightsMode = LightsMode.Staly; break;
                case 1:
                    lightsMode = LightsMode.Fala; break;
                case 2:
                    lightsMode= LightsMode.Parzyste; break;
                case 3:
                    lightsMode = LightsMode.Rudolf; break;
                default:
                    lightsMode = LightsMode.Staly; break;
            }
        }

        private void sliderTime_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (timer == null) return;
            timer.Interval = TimeSpan.FromMilliseconds(sliderTime.Value);
            txtTime.Content = $"{(int)sliderTime.Value} ms";
        }

        public enum LightsMode : byte
        {
            Staly,
            Fala,
            Parzyste,
            Rudolf
        }
    }
}
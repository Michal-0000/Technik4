using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace REGONY
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CheckNipButton_Click(object sender, RoutedEventArgs e)
        {
            string nip = NipTextBox.Text.Trim();
            if(ValidateNIP(nip))
                txtNipResult.Text = "NIP jest poprawny.";
            else
                txtNipResult.Text = "NIP jest niepoprawny.";
        }

        private void CheckRegonButton_Click(object sender, RoutedEventArgs e)
        {
            string regon = RegonTextBox.Text.Trim();
            if(ValidateREGON(regon))
                txtRegonResult.Text = "REGON jest poprawny.";
            else
                txtRegonResult.Text = "REGON jest niepoprawny.";
        }

        private bool ValidateNIP(string nip)
        {
            if (nip.Length != 10) return false;
            int[] weights = { 6, 5, 7, 2, 3, 4, 5, 6, 7 };
            int sum = 0;
            for (int i = 0; i < weights.Length; i++)
            {
                sum += weights[i] * (nip[i] - '0');
            }
            int controlDigit = sum % 11;
            if (controlDigit == 10) controlDigit = 0;
            return controlDigit == (nip[9] - '0');
        }

        private bool ValidateREGON(string regon)
        {
            if (regon.Length != 9 && regon.Length != 14) return false;
            int[] weights = regon.Length == 9 ? new int[] { 8, 9, 2, 3, 4, 5, 6, 7 } : new int[] { 2, 3, 4, 5, 6, 7, 8, 9, 2, 3, 4, 5, 6 };
            int sum = 0;
            for (int i = 0; i < weights.Length; i++)
            {
                sum += weights[i] * (regon[i] - '0');
            }
            int controlDigit = sum % 11;
            if (controlDigit == 10) controlDigit = 0;
            return controlDigit == (regon[regon.Length - 1] - '0');
        }

        private void NumberValidation(object sender, TextCompositionEventArgs e)
        {
            e.Handled = Regex.IsMatch(e.Text, "[^0-9]");
        }
    }
}
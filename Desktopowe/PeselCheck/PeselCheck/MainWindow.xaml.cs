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

namespace PeselCheck
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static readonly int[] checkSumWeights = { 1, 3, 7, 9, 1, 3, 7, 9, 1, 3 };
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, RoutedEventArgs e)
        {
            string text = txtPesel.Text;
            if (string.IsNullOrEmpty(text) || !Regex.IsMatch(text, @"^[0-9]{11}$"))
                return;

            int[] numbers = new int[11];
            for (int i = 0; i < 11; i++)
            {
                numbers[i] = int.Parse(text[i].ToString());
            }
            int year, month, day;

            int a = numbers[2];
            if (a < 2)
                year = 1900;
            else if (a < 4)
                year = 2000;
            else if (a < 6)
                year = 2100;
            else
                year = 2200;
            year += numbers[0] * 10 + numbers[1];
            month = numbers[2] % 2 * 10 + numbers[3];
            day = numbers[4] * 10 + numbers[5];
            bool isWoman = numbers[9] % 2 == 0;

            int checkSum = 0;
            for (int i = 0; i < 10; i++)
            {
                checkSum += numbers[i] * checkSumWeights[i];
            }
            int expectedCheckNumber = checkSum % 10 == 0 ? 0 : 10 - (checkSum % 10);
            string isCorrect;
            if (numbers[10] != expectedCheckNumber)
            {
                isCorrect = "Nieprawidłowy";
                txtResult.Text = $"{isCorrect}\n";
            }
            else
            {
                isCorrect = "Prawidłowy";
                string sex = isWoman ? "K" : "M";
                txtResult.Text = $"{isCorrect}\n{day}-{month}-{year}\n{sex}";
            }
        }
    }
}
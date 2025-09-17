using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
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

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {      
            try
            {
                var dollarInt = Math.Round(float.Parse(input1.Text.Remove(input1.Text.Length - 1)) * 1.18, 2);
                result1.Text = dollarInt.ToString() + "$";
            }
            catch (Exception ex) {
                result1.Text = "Error, enter digits separated with '.' or ',' ";


            }
        }

        private void input1_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(input1.Text) && char.IsDigit(input1.Text[input1.Text.Length - 1]))
            {
                input1.Text += "€";
            }
        }

        private void input1_GotFocus(object sender, RoutedEventArgs e)
        {
            input1.Clear();
        }
    }
}
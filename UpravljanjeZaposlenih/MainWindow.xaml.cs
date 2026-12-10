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

namespace UpravljanjeZaposlenih
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<zaposleni> ZaposleneOsebe = new List<zaposleni>();
        public MainWindow()
        {
            InitializeComponent();
            cbxZaposleni.SelectedIndex = 0;
        }

        private void txtIme_GotFocus(object sender, RoutedEventArgs e)
        {
            txtIme.Clear();
        }

        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            string ime = txtIme.Text;

            if(!string.IsNullOrWhiteSpace(ime))
            {
                zaposleni Zaposleni;
                
                if(cbxZaposleni.SelectedIndex == 0) // Programer
                {
                    Zaposleni = new Programer(ime);
                }
                else // Manager
                {
                    Zaposleni = new Maneger(ime);
                }

                ZaposleneOsebe.Add(Zaposleni);
                lbZaposleni.Items.Add(Zaposleni.PridobiInformacije());
            }
            else
            {
                MessageBox.Show("Prosim vnesite ime zaposlenega.", "Napaka", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

    }
}
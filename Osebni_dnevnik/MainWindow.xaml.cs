using System.Collections.ObjectModel;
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

namespace Osebni_dnevnik
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<DnevniskiZapis> DnevniskiZapisi { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            DnevniskiZapisi = new ObservableCollection<DnevniskiZapis>();
            lvDnevnik.ItemsSource = DnevniskiZapisi;
        }

        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNaslov.Text) && !string.IsNullOrWhiteSpace(txtVsebina.Text))
            {
                DnevniskiZapisi.Add(new DnevniskiZapis
                {
                    Datum = DateTime.Now.ToString("dd.MM.yyyy"),
                    Naslov = txtNaslov.Text,
                    Vsebina = txtVsebina.Text
                });

                txtNaslov.Clear();
                txtVsebina.Clear();

            }
            else
            {
                MessageBox.Show("Prosim vnesite naslov in vsebino zapisa.", "Napaka", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
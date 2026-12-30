using System.Security.Cryptography.X509Certificates;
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

namespace KuljuWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<ValmisTyo> tyot = new List<ValmisTyo>();
        public MainWindow()
        {
            InitializeComponent();
            PaivamaaraKentta.SelectedDate = DateTime.Today;
        }

        private void LaskeNappi_Click(object sender, RoutedEventArgs e)
        {
            int? arvioitu = Metodi.LueKokonaisluku(ArvioituAikaKentta.Text);
            int? toteutunut = Metodi.LueKokonaisluku(ToteutunutAikaKentta.Text);


            ValmisTyo uusiTyo = new ValmisTyo();
            uusiTyo.Paivamaara = PaivamaaraKentta.SelectedDate ?? DateTime.Today;
            uusiTyo.TyonNimi = TyonNimikentta.Text;
            uusiTyo.RekisteriNro = RekisteriKentta.Text;
            uusiTyo.Kuljettaja = KuljettajaKentta.Text;
            uusiTyo.SaatuRaha = Metodi.LueDesimaali(VelotettuKentta.Text);
            uusiTyo.Arvioitu = arvioitu;
            uusiTyo.Toteutunut = toteutunut;
            uusiTyo.Kilometrit = Metodi.LueDesimaali(AjetutKilometritKentta.Text);
            uusiTyo.Polttoaine = Metodi.LueDesimaali(PolttoaineenKuluKentta.Text);
            uusiTyo.Polttoainehinta = Metodi.LueDesimaali(PolttoaineHintaKentta.Text);
            uusiTyo.MuutKulut = Metodi.LueDesimaali(MuutKulutKentta.Text);
            uusiTyo.Muistiinpanot = MuistiinpanotKentta.Text;
            tyot.Add(uusiTyo);
            Tyolista.Items.Add(uusiTyo.TyonNimi);

            TulosTeksti.Text = "";
        }
           
        

        private void Tyolista_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            int valinta = Tyolista.SelectedIndex;
            ValmisTyo ValittuTyo = tyot[valinta];
            new Window1(ValittuTyo).Show();
        }

        private void Tyonakyma_Click(object sender, RoutedEventArgs e)
        {
            Tyopaneeli.Visibility = Visibility.Visible;
            Kalenteripaneeli.Visibility = Visibility.Hidden;
        }

        private void Kalenteri_Click(object sender, RoutedEventArgs e)
        {
            Kalenteripaneeli.Visibility = Visibility.Visible;
            Tyopaneeli.Visibility = Visibility.Hidden;
        }

        private void KalenteriTyoValitsin(object sender, SelectionChangedEventArgs e)
        {
            KalenteriSivu.Items.Clear();
            DateTime? valittuPaiva = Isokalenteri.SelectedDate;
            foreach(ValmisTyo kaleTyo in tyot)
            {
                if(kaleTyo.Paivamaara == valittuPaiva && kaleTyo.OnkoKalenterissa == true)
                {
                    KalenteriSivu.Items.Add(kaleTyo);
                }
            }
        }

        private void KalenteriSivu_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ValmisTyo kalenteriValinta = KalenteriSivu.SelectedItem as ValmisTyo;
            new Window2(kalenteriValinta).Show();
        }
    }
}



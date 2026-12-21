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
        }

        private void LaskeNappi_Click(object sender, RoutedEventArgs e)
        {

            if (int.TryParse(ArvioituAikaKentta.Text, out int arvioitu) && int.TryParse(ToteutunutAikaKentta.Text, out int toteutunut))
            {
                ValmisTyo uusiTyo = new ValmisTyo();
                uusiTyo.TyonNimi = TyonNimikentta.Text;
                uusiTyo.RekisteriNro = RekisteriKentta.Text;
                uusiTyo.Kuljettaja = KuljettajaKentta.Text;
                uusiTyo.Arvioitu = arvioitu;
                uusiTyo.Toteutunut = toteutunut;
                if(decimal.TryParse(AjetutKilometritKentta.Text, out decimal km))
                {
                    uusiTyo.Kilometrit = km;
                }
                else
                {
                    uusiTyo.Kilometrit = null;
                }
                if(decimal.TryParse(PolttoaineenKuluKentta.Text, out decimal Polttokulu))
                {
                    uusiTyo.Polttoaine = Polttokulu;
                }
                else
                {
                    uusiTyo.Polttoaine = null;
                }
                if (decimal.TryParse(PolttoaineHintaKentta.Text, out decimal Polttohinta))
                {
                    uusiTyo.Polttoainehinta = Polttohinta;
                }
                else
                {
                    uusiTyo.Polttoainehinta = null;
                }
                if (decimal.TryParse(MuutKulutKentta.Text, out decimal Muutkulut))
                {
                    uusiTyo.MuutKulut = Muutkulut;
                }
                else
                {
                    uusiTyo.MuutKulut = null;
                }
                uusiTyo.Muistiinpanot = MuistiinpanotKentta.Text;
                tyot.Add(uusiTyo);
                Tyolista.Items.Add(uusiTyo.TyonNimi);


                //aika laskenta ehdot
                if (toteutunut > arvioitu)
                {
                    int suurempiMutu = toteutunut - arvioitu;
                    TulosTeksti.Text = $"Aikaero, negatiivinen {suurempiMutu} minuuttia";

                }

                if (toteutunut < arvioitu)
                {
                    int pienempiMutu = arvioitu - toteutunut;
                    TulosTeksti.Text = $"Aikaero, positiivinen {pienempiMutu} minuuttia";
                }

                if (toteutunut == arvioitu)
                {
                    TulosTeksti.Text = "Tavoite toteutui";
                }
            }
            else
            {
                TulosTeksti.Text = "Syötä teksti numeroina";
            }
        }

        private void Tyolista_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            int valinta = Tyolista.SelectedIndex;
            ValmisTyo ValittuTyo = tyot[valinta];
            new Window1(ValittuTyo).Show();
        }
    }
}



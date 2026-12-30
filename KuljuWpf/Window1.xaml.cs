using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace KuljuWpf
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {

        private void MuokkausLukitus(bool lukittu)
        {
            PaivamaaraKentta2.IsEnabled = !lukittu;
            TyoKentta2.IsReadOnly = lukittu;
            Rekisterikentta2.IsReadOnly = lukittu;
            VelotettuKentta2.IsReadOnly = lukittu;
            Kuljettajakentta2.IsReadOnly = lukittu;
            ArvioituAikaKentta2.IsReadOnly = lukittu;
            ToteutunutAikaKentta2.IsReadOnly = lukittu;
            AjetutKilometritKentta2.IsReadOnly = lukittu;
            PolttoaineenKuluKentta2.IsReadOnly = lukittu;
            PolttoaineHintaKentta2.IsReadOnly = lukittu;
            MuutKulutKentta2.IsReadOnly = lukittu;
            MuistiinpanotKentta2.IsReadOnly = lukittu;
        }


        private ValmisTyo muokattavaTyo;
        public Window1(ValmisTyo tyo)
        {
            InitializeComponent();
            muokattavaTyo = tyo;
            PaivamaaraKentta2.SelectedDate = tyo.Paivamaara;
            TyoKentta2.Text = tyo.TyonNimi;
            Rekisterikentta2.Text = tyo.RekisteriNro;
            VelotettuKentta2.Text = $"{tyo.SaatuRaha}";
            Kuljettajakentta2.Text = tyo.Kuljettaja;
            ArvioituAikaKentta2.Text = $"{tyo.Arvioitu}";
            ToteutunutAikaKentta2.Text = $"{tyo.Toteutunut}";
            AjetutKilometritKentta2.Text = $"{tyo.Kilometrit}";
            PolttoaineenKuluKentta2.Text = $"{tyo.Polttoaine}";
            PolttoaineHintaKentta2.Text = $"{tyo.Polttoainehinta}";
            MuutKulutKentta2.Text = $"{tyo.MuutKulut}";
            MuistiinpanotKentta2.Text = $"{tyo.Muistiinpanot}";

            MuokkausLukitus(true);
        }

        private void MuokkaaNappi_Click(object sender, RoutedEventArgs e)
        {
            MuokkausLukitus(false);
        }

        private void TallennaNappi_Click(object sender, RoutedEventArgs e)
        {
            muokattavaTyo.Paivamaara = PaivamaaraKentta2.SelectedDate ?? muokattavaTyo.Paivamaara;
            muokattavaTyo.TyonNimi = TyoKentta2.Text;
            muokattavaTyo.RekisteriNro = Rekisterikentta2.Text;
            muokattavaTyo.Kuljettaja = Kuljettajakentta2.Text;
            muokattavaTyo.SaatuRaha = Metodi.LueDesimaali(VelotettuKentta2.Text);
            if(int.TryParse(ArvioituAikaKentta2.Text, out int uusiArvioitu))
            {
                muokattavaTyo.Arvioitu = uusiArvioitu;
            }
            if(int.TryParse(ToteutunutAikaKentta2.Text, out int uusiToteutunut))
            {
                muokattavaTyo.Toteutunut = uusiToteutunut;
            }
            muokattavaTyo.Kilometrit = Metodi.LueDesimaali(AjetutKilometritKentta2.Text);
            muokattavaTyo.Polttoaine = Metodi.LueDesimaali(PolttoaineenKuluKentta2.Text);
            muokattavaTyo.Polttoainehinta = Metodi.LueDesimaali(PolttoaineHintaKentta2.Text);
            muokattavaTyo.MuutKulut = Metodi.LueDesimaali(MuutKulutKentta2.Text);

            muokattavaTyo.Muistiinpanot = MuistiinpanotKentta2.Text;
            {
                MuokkausLukitus(true);
            }

        }

        private void SiirtoNappi_Click(object sender, RoutedEventArgs e)
        {
            if(muokattavaTyo.Toteutunut == null)
            {
                MessageBox.Show("Merkkaa toteutunut aika jatkaaksesi");
            }
            else
            {
                muokattavaTyo.OnkoKalenterissa = true;
            }
        }
    }
}

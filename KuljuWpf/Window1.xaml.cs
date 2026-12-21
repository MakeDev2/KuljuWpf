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
        private ValmisTyo muokattavaTyo;
        public Window1(ValmisTyo tyo)
        {
            InitializeComponent();
            muokattavaTyo = tyo;
            TyoKentta2.Text = tyo.TyonNimi;
            Rekisterikentta2.Text = tyo.RekisteriNro;
            Kuljettajakentta2.Text = tyo.Kuljettaja;
            ArvioituAikaKentta2.Text = $"{tyo.Arvioitu}";
            ToteutunutAikaKentta2.Text = $"{tyo.Toteutunut}";
            AjetutKilometritKentta2.Text = $"{tyo.Kilometrit}";
            PolttoaineenKuluKentta2.Text = $"{tyo.Polttoaine}";
            PolttoaineHintaKentta2.Text = $"{tyo.Polttoainehinta}";
            MuutKulutKentta2.Text = $"{tyo.MuutKulut}";
            MuistiinpanotKentta2.Text = $"{tyo.Muistiinpanot}";

        }

        private void MuokkaaNappi_Click(object sender, RoutedEventArgs e)
        {
            TyoKentta2.IsReadOnly = false;
            Rekisterikentta2.IsReadOnly = false;
            Kuljettajakentta2.IsReadOnly = false;
            ArvioituAikaKentta2.IsReadOnly = false;
            ToteutunutAikaKentta2.IsReadOnly = false;
            AjetutKilometritKentta2.IsReadOnly = false;
            PolttoaineenKuluKentta2.IsReadOnly = false;
            PolttoaineHintaKentta2.IsReadOnly = false;
            MuutKulutKentta2.IsReadOnly = false;
        }

        private void TallennaNappi_Click(object sender, RoutedEventArgs e)
        {
            muokattavaTyo.TyonNimi = TyoKentta2.Text;
            muokattavaTyo.RekisteriNro = Rekisterikentta2.Text;
            muokattavaTyo.Kuljettaja = Kuljettajakentta2.Text;
            if(int.TryParse(ArvioituAikaKentta2.Text, out int uusiArvioitu))
            {
                muokattavaTyo.Arvioitu = uusiArvioitu;
            }
            if(int.TryParse(ToteutunutAikaKentta2.Text, out int uusiToteutunut))
            {
                muokattavaTyo.Toteutunut = uusiToteutunut;
            }
            if(decimal.TryParse(AjetutKilometritKentta2.Text, out decimal uudetKilometrit))
            {
                muokattavaTyo.Kilometrit = uudetKilometrit; 
            }
            else
            {
                muokattavaTyo.Kilometrit = null;
            }
            if(decimal.TryParse(PolttoaineenKuluKentta2.Text, out decimal uusiPolttoaine))
            {
                muokattavaTyo.Polttoaine = uusiPolttoaine;
            }
            else
            {
                muokattavaTyo.Polttoaine = null;
            }
            if(decimal.TryParse(PolttoaineHintaKentta2.Text, out decimal uusiPolttoainehinta))
            {
                muokattavaTyo.Polttoainehinta = uusiPolttoainehinta;
            }
            else
            {
                muokattavaTyo.Polttoainehinta = null;
            }
            if (decimal.TryParse(MuutKulutKentta2.Text, out decimal uusiMuutKulut))
            {
                muokattavaTyo.MuutKulut = uusiMuutKulut;
            }
            else
            {
                muokattavaTyo.MuutKulut = null;
            }

        }
    }
}

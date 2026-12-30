using System;
using System.Collections.Generic;
using System.Configuration;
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
    /// Interaction logic for Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        private void MuokkausLukitus(bool lukittu)
        {
            PaivamaaraKentta3.IsEnabled = lukittu;
            TyonNimikentta3.IsReadOnly = lukittu;
            RekisteriKentta3.IsReadOnly = lukittu;
            KuljettajaKentta3.IsReadOnly = lukittu;
            VelotettuKentta3.IsReadOnly = lukittu;
            ArvioituAikaKentta3.IsReadOnly = lukittu;
            ToteutunutAikaKentta3.IsReadOnly = lukittu;
            AjetutKilometritKentta3.IsReadOnly = lukittu;
            PolttoaineenKuluKentta3.IsReadOnly = lukittu;
            PolttoaineHintaKentta3.IsReadOnly = lukittu;
            MuutKulutKentta3.IsReadOnly = lukittu;
            MuistiinpanotKentta3.IsReadOnly = lukittu;
        }
        public Window2(ValmisTyo tyo)
        {
            InitializeComponent();
            PaivamaaraKentta3.SelectedDate = tyo.Paivamaara;
            PaivamaaraKentta3.IsEnabled = false;
            TyonNimikentta3.Text = tyo.TyonNimi;
            RekisteriKentta3.Text = tyo.RekisteriNro;
            KuljettajaKentta3.Text = tyo.Kuljettaja;
            VelotettuKentta3.Text = $"{tyo.SaatuRaha}";
            ArvioituAikaKentta3.Text = $"{tyo.Arvioitu}";
            ToteutunutAikaKentta3.Text = $"{tyo.Toteutunut}";
            AjetutKilometritKentta3.Text = $"{tyo.Kilometrit}";
            PolttoaineenKuluKentta3.Text = $"{tyo.Polttoaine}";
            PolttoaineHintaKentta3.Text = $"{tyo.Polttoainehinta}";
            MuutKulutKentta3.Text = $"{tyo.MuutKulut}";
            MuistiinpanotKentta3.Text = $"{tyo.Muistiinpanot}";

            MuokkausLukitus(true);

            VeloitettuSumma4.Text = $"{tyo.SaatuRaha}€";
            Polttoaine4.Text = $"{tyo.PolttoaineKustannus()}€";
            MuutKulut4.Text = $"{tyo.MuutKulut}€";
            KulutYhteen4.Text = $"{tyo.Kokonaiskulut()}€";
            Voitto4.Text = $"{tyo.Voitto()}€";
        }
    }
}

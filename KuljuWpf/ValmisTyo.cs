using System;
using System.Collections.Generic;
using System.Text;

namespace KuljuWpf
{
    public class ValmisTyo
    {
        public string TyonNimi { get; set; } = "";
        public string RekisteriNro { get; set; } = "";
        public string Kuljettaja { get; set; } = "";

        public decimal? SaatuRaha { get; set; } 
        public int? Arvioitu { get; set; }
        public int? Toteutunut { get; set; }
        public decimal? Kilometrit { get; set; }
        public decimal? Polttoaine { get; set; }
        public decimal? Polttoainehinta { get; set; }
        public decimal? MuutKulut { get; set; }

        public string? Muistiinpanot { get; set; } = "";
        public DateTime Paivamaara { get; set; } = DateTime.Today;

        public bool OnkoKalenterissa { get; set; } 

        public decimal PolttoaineKustannus()
        {
            return (Polttoaine ?? 0) * (Polttoainehinta ?? 0);
        }

        public decimal Kokonaiskulut()
        {
            return (PolttoaineKustannus()) + (MuutKulut ?? 0);
        }

        public decimal Voitto()
        {
            return (SaatuRaha ?? 0) - (Kokonaiskulut());
        }
        public override string ToString()
        {
            return $"{TyonNimi}";
        }
    }
}


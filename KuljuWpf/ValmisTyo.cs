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
        public int? Arvioitu { get; set; }
        public int? Toteutunut { get; set; }
        public decimal? Kilometrit { get; set; }
        public decimal? Polttoaine { get; set; }
        public decimal? Polttoainehinta { get; set; }
        public decimal? MuutKulut { get; set; }

        public string? Muistiinpanot { get; set; } = "";
        public DateTime Paivamaara { get; set; } = DateTime.Today;


    }
}


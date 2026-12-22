using System;
using System.Collections.Generic;
using System.Text;

using System.Globalization;
namespace KuljuWpf
{

    public static class Metodi
    {
        public static decimal? LueDesimaali(string teksti)
        {
            string siistitty = teksti.Replace(',', '.').Trim();

            if (decimal.TryParse(siistitty, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal luku))
            {
                return luku;
            }
            return null;
        }
        public static int? LueKokonaisluku(string teksti)
        {
            if (int.TryParse(teksti.Trim(), out int luku))
            {
                return luku;
            }
            return null;
        }
    }
}

                
        
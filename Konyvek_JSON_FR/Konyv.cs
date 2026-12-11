using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konyvek_JSON_FR
{
    public class Konyv
    {
        public Konyv(string cim, string[] szerzok, object kiado, int oldalszam, string[] kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }

        private string cim { get; set; }
        private string[] szerzok { get; set; }
        private object kiado { get; set; }
        private int oldalszam { get; set; }
        private string[] kategoriak { get; set; }
        private int ar { get; set; }
        private bool elkeszult { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konyvek_JSON_FR
{
    public class Konyv
    {
        public Konyv() { }

        public Konyv(string cim, string[] szerzok, Kiado kiado, int oldalszam, string[] kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }

        public string cim { get; set; }
        public string[] szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public string[] kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }
    }
}

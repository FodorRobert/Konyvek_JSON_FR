using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konyvek_JSON_FR
{
    public class Kiado
    {
        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }

        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }
    }
}

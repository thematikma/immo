using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TS.Lib.ImmoApp
{
    [Serializable()]
    public class Immo : DomainObject
    {
        public string Art { get; set; } // Haus, Wohung oder Office
        public double Flaeche { get; set; } // In 0.00 m²
        public double Provision { get; set; } // In 0.00%
        public double Preis { get; set; } // In €
        public int Zimmer { get; set; } // = Anz. Zimmer, außer KüBa
        public int Stockwerk { get; set; } // 0 = EG
    }
}

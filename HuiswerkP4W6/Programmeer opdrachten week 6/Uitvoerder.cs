using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programmeer_opdrachten_week_6
{
    public class Uitvoerder
    {
        public string VluchtNr { get; }
        public Maatschappij Maatschappij { get; }

        public Uitvoerder(string vluchtNr, Maatschappij maatschappij)
        {
            VluchtNr = vluchtNr;
            Maatschappij = maatschappij;
        }
    }
}

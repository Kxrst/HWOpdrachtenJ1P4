using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programmeer_opdrachten_week_6
{
    public class Vlucht
    {
        public Vliegtuig Vliegtuig { get; }
        public Bestemming Van { get; }
        public Bestemming Naar { get; }
        public DateTime Vertrek { get; }
        public string Status { get; }
        public List<Uitvoerder> Uitvoerders { get; }

        public Vlucht(Vliegtuig vliegtuig, Bestemming van, Bestemming naar, DateTime vertrek, string status, List<Uitvoerder> uitvoerders)
        {
            Vliegtuig = vliegtuig;
            Van = van;
            Naar = naar;
            Vertrek = vertrek;
            Status = status;
            Uitvoerders = uitvoerders;
        }
    }
}

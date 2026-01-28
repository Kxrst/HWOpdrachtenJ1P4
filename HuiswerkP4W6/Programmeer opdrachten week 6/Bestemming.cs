using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programmeer_opdrachten_week_6
{
    public class Bestemming
    {
        public string Naam { get; }
        public string Land { get; }

        public Bestemming(string naam, string land)
        {
            Naam = naam;
            Land = land;
        }
    }
}

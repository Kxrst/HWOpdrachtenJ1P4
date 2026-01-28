using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programmeer_opdrachten_week_6
{
    public class Maatschappij
    {
        public string Naam { get; }
        public string Code { get; }

        public Maatschappij(string naam, string code)
        {
            Naam = naam;
            Code = code;
        }
    }
}

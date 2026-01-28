using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programmeer_opdrachten_week_6
{
    public class Vliegtuig
    {
        public string Model { get; set; }
        public string CallSign { get; set; }
        public string VluchtNr { get; set; }

        public Vliegtuig(string model, string callSign, string vluchtNr)
        {
            Model = model;
            CallSign = callSign;
            VluchtNr = vluchtNr;
        }
    }
}

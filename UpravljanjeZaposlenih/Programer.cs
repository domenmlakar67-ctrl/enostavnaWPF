using System;
using System.Collections.Generic;
using System.Text;

namespace UpravljanjeZaposlenih
{
    public class Programer : zaposleni
    {
        public Programer(string name) : base(name)
        {
        }

        public override string PridobiInformacije()
        {
            return $"Programer: {Ime}";
        }
    }
}

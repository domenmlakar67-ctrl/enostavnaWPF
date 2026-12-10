using System;
using System.Collections.Generic;
using System.Text;

namespace UpravljanjeZaposlenih
{
    public abstract class zaposleni
    {
        public string Ime { get; set; }

        public zaposleni(string ime)
        {
            Ime = ime;
        }

        public abstract string PridobiInformacije();

    }
}

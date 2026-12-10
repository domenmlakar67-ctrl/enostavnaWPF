using System;
using System.Collections.Generic;
using System.Text;

namespace UpravljanjeZaposlenih
{
    public class Maneger : zaposleni
    {
        public Maneger(string name) : base(name)
        { }  
        

        public override string PridobiInformacije()
        {
            return $"Manager: {Ime}";
        }
    }
}

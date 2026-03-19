using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbTestGenerator.Models
{
    internal class Ember
    {

 
        private string nev;
        private DateTime szuletesiIdo;
        private string email;
        private int magassag;
        private int testsuly;
        private bool nem;


        public string Nev { get => nev; set => nev = value; }
        public DateTime SzuletesiIdo { get => szuletesiIdo; set => szuletesiIdo = value; }
        public string Email { get => email; set => email = value; }
        public int Magassag { get => magassag; set => magassag = value; }
        public int Testsuly { get => testsuly; set => testsuly = value; }
        public bool Nem { get => nem; set => nem = value; }

        public Ember(string nev, DateTime szuletesiIdo, string email, int magassag, int testsuly, bool nem)
        {
           
            Nev = nev;
            SzuletesiIdo = szuletesiIdo;
            Email = email;
            Magassag = magassag;
            Testsuly = testsuly;
            Nem = nem;
        }
    }
}

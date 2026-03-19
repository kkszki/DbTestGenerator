using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DbTestGenerator.Models
{
    internal class Nev
    {
        public string NevGeneralo()
        {
           

            string[] keresztnevek_nyers = File.ReadAllLines("keresztnevek.txt");


            string[] vezeteknevek_nyers = File.ReadAllLines("csaladnevek.txt");


            Random rnd = new Random();
            bool ferfi = true;
            int veletlenSzamKeresztnev = rnd.Next(0, keresztnevek_nyers.Length);
            int veletlenSzamVezeteknev = rnd.Next(0, vezeteknevek_nyers.Length);

            if (veletlenSzamKeresztnev > 108)
            {
                ferfi = false;
            }
            string nev = $"{vezeteknevek_nyers[veletlenSzamVezeteknev].Split('\t')[1]} {keresztnevek_nyers[veletlenSzamKeresztnev].Split('\t')[1]}";
          
            int veletlen_meg_egy_nev = rnd.Next(1, 101);
            if (veletlen_meg_egy_nev <= 2)
            {
                nev += " ";


                if (ferfi)
                {
                    int veletlen_masodik_nev = rnd.Next(0, 109);
                    while (veletlenSzamKeresztnev == veletlen_masodik_nev)
                    {
                        veletlen_masodik_nev = rnd.Next(0, 109);
                     
                    }


                    nev += keresztnevek_nyers[veletlen_masodik_nev].Split('\t')[1];
                   
                }
                else
                {
                    int veletlen_masodik_nev = rnd.Next(109, keresztnevek_nyers.Length);
                    while (veletlenSzamKeresztnev == veletlen_masodik_nev)
                    {
                        veletlen_masodik_nev = rnd.Next(109, keresztnevek_nyers.Length);
                    }
                    nev += keresztnevek_nyers[veletlen_masodik_nev].Split('\t')[1];
                    
                }
            }
            return nev;
        }
    }
}

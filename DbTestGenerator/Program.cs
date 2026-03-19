using DbTestGenerator.Models;
using System;
using System.IO;
using MySql.Data.MySqlClient;
namespace DbTestGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
    
            for (int i = 0; i < 10; i++)
            {
               Ember ember= Peldanyosito();
            

                // Kapcsolat string XAMPP MySQL szerverhez
                string connectionString = "Server=localhost;Database=emberadatok;User=root;Password=;";

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                      
                        string query = @"INSERT INTO emberek (Nev, SzuletesiIdo, Email, Magassag, Testsuly, Ferfi)
                                 VALUES (@Nev, @SzuletesiIdo, @Email, @Magassag, @Testsuly, @Ferfi)";

                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            // Paraméterek hozzáadása az Ember objektumból
                            command.Parameters.AddWithValue("@Nev", ember.Nev);
                            command.Parameters.AddWithValue("@SzuletesiIdo", ember.SzuletesiIdo);
                            command.Parameters.AddWithValue("@Email", ember.Email);
                            command.Parameters.AddWithValue("@Magassag", ember.Magassag);
                            command.Parameters.AddWithValue("@Testsuly", ember.Testsuly);
                            command.Parameters.AddWithValue("@Ferfi", ember.Nem);

                            // Végrehajtás
                            int rowsAffected = command.ExecuteNonQuery();
                           
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Hiba történt: " + ex.Message);
                    }
                }
            }
        }

    


        static Ember Peldanyosito()
        {
            string[] email_vege = { "gmail.com", "email.hu", "mail.com" };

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
            string emailhez = $"{vezeteknevek_nyers[veletlenSzamVezeteknev].Split('\t')[1].ToLower()}{keresztnevek_nyers[veletlenSzamKeresztnev].Split('\t')[1].ToLower()}";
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
                        Console.WriteLine("fur");
                    }

                                        nev += keresztnevek_nyers[veletlen_masodik_nev].Split('\t')[1];
                    emailhez += keresztnevek_nyers[veletlen_masodik_nev].Split('\t')[1].ToLower();
                }
                else
                {
                    int veletlen_masodik_nev = rnd.Next(109, keresztnevek_nyers.Length);
                    while (veletlenSzamKeresztnev == veletlen_masodik_nev)
                    {
                        veletlen_masodik_nev = rnd.Next(109, keresztnevek_nyers.Length);
                    }
                    nev += keresztnevek_nyers[veletlen_masodik_nev].Split('\t')[1];
                    emailhez += keresztnevek_nyers[veletlen_masodik_nev].Split('\t')[1].ToLower();
                }
            }
            Console.WriteLine(nev);

            DateTime startDate = new DateTime(1920, 1, 1);
            DateTime endDate = new DateTime(2020, 12, 31);


            // Kiszámítjuk a két dátum közötti napok számát
            int range = (endDate - startDate).Days;

            // Véletlenszerűen kiválasztunk egy napot ebben a tartományban
            int randomDays = rnd.Next(0, range + 1);

            // Hozzáadjuk ezt a napot az kezdő dátumhoz
            DateTime randomDate = startDate.AddDays(randomDays);

            Console.WriteLine(randomDate.ToString("yyyy.MM.dd"));


            DateTime today = DateTime.Today;
            int age = today.Year - randomDate.Year;

            if (randomDate > today.AddYears(-age))
            {
                age--;
            }
            int tomeg = 0;
            int mag = 0;
            if (age > 10)
            {
                tomeg = rnd.Next(25, 61);
                mag = rnd.Next(100, 171);

            }
            else if (age <= 10 && age >= 5)
            {
                tomeg = rnd.Next(40, 111);
                mag = rnd.Next(140, 201);
            }

            emailhez += $"@{email_vege[rnd.Next(0, 3)]}";

            Console.WriteLine(emailhez);



            Ember user = new Ember(nev, randomDate, emailhez, mag, tomeg, ferfi);
            return user;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using KooliProjekt.Application.Authentication;

namespace KooliProjekt.Application.Data
{
    public static class SeedData
    {
        public static void Generate(ApplicationDbContext context)
        {
            if (context.Users.Any())
            {
                return;
            }

            SeedUsers(context);
            SeedCars(context);
            SeedOperationTypes(context);
            SeedOperations(context);
        }

        private static void SeedUsers(ApplicationDbContext context)
        {
            var names = new[]
            {
                "Mart Tamm", "Kadri Saar", "Jaan Sepp", "Liis Mägi", "Andres Kask", "Triin Rebane",
                "Priit Ilves", "Kristiina Kukk", "Margus Pärn", "Kertu Lepik", "Tõnis Koppel", "Maarja Oja",
                "Rasmus Kivi", "Helen Luik", "Siim Raudsepp", "Anu Kõiv", "Urmas Lill", "Eveli Vaher",
                "Ott Kallas", "Piret Mets", "Indrek Toom", "Merili Paju", "Raivo Jõgi", "Kätlin Kuusk",
                "Taavi Roos", "Grete Org", "Marek Puusepp", "Sirje Sild", "Kalle Laur", "Hanna Aavik",
                "Rein Uibo", "Jane Põder", "Erik Väli", "Laura Ots", "Tarmo Kukk", "Elina Must"
            };

            // Kaks teadaolevat kasutajat testimiseks:
            // admin / Admin123!  (administraator)
            // mart.tamm / Parool123  (tavaline töötaja)
            context.Users.Add(new User
            {
                FirstName = "Andreas",
                LastName = "Aru",
                UserName = "admin",
                PasswordHash = PasswordHelper.Hash("Admin123!"),
                IsAdmin = true
            });

            // Sama räsi kõigile töötajatele, et algandmete genereerimine kiirem oleks
            var employeePassword = PasswordHelper.Hash("Parool123");

            foreach (var name in names)
            {
                var parts = name.Split(' ');
                context.Users.Add(new User
                {
                    FirstName = parts[0],
                    LastName = parts[1],
                    UserName = (parts[0] + "." + parts[1]).ToLower()
                        .Replace("õ", "o").Replace("ä", "a").Replace("ö", "o").Replace("ü", "u"),
                    PasswordHash = employeePassword,
                    IsAdmin = false
                });
            }

            context.SaveChanges();
        }

        private static void SeedCars(ApplicationDbContext context)
        {
            var models = new[]
            {
                ("Toyota", "Corolla"), ("Toyota", "RAV4"), ("Toyota", "Yaris"), ("Toyota", "Proace"),
                ("Škoda", "Octavia"), ("Škoda", "Superb"), ("Škoda", "Fabia"), ("Škoda", "Kodiaq"),
                ("Volkswagen", "Golf"), ("Volkswagen", "Passat"), ("Volkswagen", "Transporter"), ("Volkswagen", "Caddy"),
                ("Ford", "Focus"), ("Ford", "Transit"), ("Ford", "Kuga"), ("Renault", "Kangoo"),
                ("Renault", "Clio"), ("Kia", "Ceed"), ("Kia", "Sportage"), ("Hyundai", "i30"),
                ("Hyundai", "Tucson"), ("Volvo", "V60"), ("Volvo", "XC60"), ("BMW", "320d"),
                ("Audi", "A4"), ("Mercedes-Benz", "Sprinter"), ("Mercedes-Benz", "Vito"), ("Opel", "Astra"),
                ("Peugeot", "308"), ("Peugeot", "Partner"), ("Citroën", "Berlingo"), ("Nissan", "Qashqai"),
                ("Mazda", "CX-5"), ("Tesla", "Model 3"), ("Dacia", "Duster"), ("Honda", "Civic")
            };

            var letters = "ABCDEFGHJKLMNPRSTUVZ";
            var random = new Random(2026);

            for (var i = 0; i < models.Length; i++)
            {
                var number = (100 + i * 23).ToString("000");
                var suffix = new string(Enumerable.Range(0, 3)
                    .Select(_ => letters[random.Next(letters.Length)])
                    .ToArray());

                context.Cars.Add(new Car
                {
                    Manufacturer = models[i].Item1,
                    Model = models[i].Item2,
                    RegistrationNo = number + suffix
                });
            }

            context.SaveChanges();
        }

        private static void SeedOperationTypes(ApplicationDbContext context)
        {
            var types = new[]
            {
                "Korraline hooldus", "Õlivahetus", "Rehvivahetus", "Rehvide hoiustamine", "Välispesu",
                "Sisepuhastus", "Täispesu", "Auto teisaldamine", "Puksiir", "Remont",
                "Pidurite remont", "Piduriklotside vahetus", "Summuti remont", "Kere remont", "Värvimine",
                "Klaasi vahetus", "Tuuleklaasi parandus", "Aku vahetus", "Kliimahooldus", "Rattajoondus",
                "Diagnostika", "Tehnoülevaatus", "Elektririkke remont", "Tulede vahetus", "Kojamehe harjade vahetus",
                "Jahutusvedeliku vahetus", "Käigukasti hooldus", "Siduri vahetus", "Hammasrihma vahetus",
                "Kütusefiltri vahetus", "Õhufiltri vahetus", "Salongifiltri vahetus", "Ülevaatus enne renti",
                "Kahjustuste fikseerimine", "Kindlustusjuhtumi menetlus", "Tankimine"
            };

            foreach (var type in types)
            {
                context.OperationTypes.Add(new OperationType { Name = type });
            }

            context.SaveChanges();
        }

        private static void SeedOperations(ApplicationDbContext context)
        {
            var random = new Random(42);
            var carIds = context.Cars.Select(c => c.Id).ToList();
            var typeIds = context.OperationTypes.Select(t => t.Id).ToList();
            var userIds = context.Users.Select(u => u.Id).ToList();

            for (var i = 0; i < 150; i++)
            {
                var date = DateTime.Today.AddDays(random.Next(-200, 30));

                // Minevikus olevad on enamasti valmis, tulevikus olevad ootel
                OperationStatus status;
                if (date > DateTime.Today)
                {
                    status = OperationStatus.Waiting;
                }
                else if (date > DateTime.Today.AddDays(-7))
                {
                    status = (OperationStatus)random.Next(0, 3);
                }
                else
                {
                    status = OperationStatus.Done;
                }

                decimal? cost = null;
                if (random.Next(0, 4) != 0)
                {
                    cost = Math.Round((decimal)(random.NextDouble() * 600 + 15), 2);
                }

                context.Operations.Add(new Operation
                {
                    Date = date,
                    Status = status,
                    Cost = cost,
                    CarId = carIds[random.Next(carIds.Count)],
                    OperationTypeId = typeIds[random.Next(typeIds.Count)],
                    UserId = userIds[random.Next(userIds.Count)]
                });
            }

            context.SaveChanges();
        }
    }
}

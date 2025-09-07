using EFQuiz.Contexts;
using EFQuiz.Models;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

namespace EFQuiz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Member
            //create
            using moviedbcontext context = new moviedbcontext();
            var member = new Member
            {
                Name = "Soher",
                Address = "nasr city"
            };
            Console.WriteLine(context.Entry<Member>(member).State);
            context.Members.Add(member);
            context.SaveChanges();
            Console.WriteLine(context.Entry<Member>(member).State);

           // read
            var members = context.Members.ToList();
            foreach (var mem in members)
            {
                Console.WriteLine($"{mem.MemberId} {mem.Name} {mem.Address}");
            }


            //update 
            var Soher = context.Members.FirstOrDefault(s => s.MemberId == 1);
            Soher.Address = "Nasr city cairo";
            context.SaveChanges();


            //Delete
            var cairo = context.Members.FirstOrDefault(s => s.Address == "Cairo");
            context.Members.Remove(cairo);
            context.SaveChanges();
            #endregion

            #region Movie
            //create
            var movie = new Movie
            {
                Title = "Inception",
                Rating = 5
            };
            Console.WriteLine(context.Entry<Movie>(movie).State);
            context.Movies.Add(movie);
            Console.WriteLine(context.Entry<Movie>(movie).State);

            //read
            var movies = context.Movies.ToList();
            foreach (var mov in movies)
            {
                Console.WriteLine($"{mov.MovieId} {mov.Title} {mov.Rating}");
            }

            //update
            var inception = context.Movies.FirstOrDefault(m => m.MovieId == 1);
            inception.Rating = 4;
            context.SaveChanges();

            //Delete
            var rating5 = context.Movies.FirstOrDefault(m => m.Rating == 5);
            context.Movies.Remove(rating5);
            context.SaveChanges();

            #endregion

            #region Rent
            //create
            var rent = new Rent
            {
                charge = 20,
                MemberID = 1,
                RentedDate = DateTime.Now,
            };
            context.Rents.Add(rent);
            Console.WriteLine(context.Entry<Rent>(rent).State);
            context.SaveChanges();
            Console.WriteLine(context.Entry<Rent>(rent).State);

            //read
            var rents = context.Rents.ToList();
            foreach (var ren in rents)
            {
                Console.WriteLine($"{ren.RentID} {ren.RentedDate} {ren.charge} {ren.MemberID} {ren.CopyID}");
            }

            //update
            var rent1 = context.Rents.FirstOrDefault(r => r.RentID == 1);
            rent1.charge = 25;
            context.SaveChanges();

            //Delete
            var charge20 = context.Rents.FirstOrDefault(r => r.charge == 20);
            context.Rents.Remove(charge20);
            context.SaveChanges();




            #endregion

            #region Supplier
            //create 
            var supplier = new Supplier
            {
                SupplierName = "Best Supplies",
                SupplierAddress = "123 Main St"
            };
            context.Suppliers.Add(supplier);
            Console.WriteLine(context.Entry<Supplier>(supplier).State);
            context.SaveChanges();
            Console.WriteLine(context.Entry<Supplier>(supplier).State);

            //read
            var suppliers = context.Suppliers.ToList();
            foreach (var sup in suppliers)
            {
                Console.WriteLine($"{sup.SupplierId} {sup.SupplierName} {sup.SupplierAddress}");
            }

            //update
            var bestSupplies = context.Suppliers.FirstOrDefault(s => s.SupplierId == 1);
            bestSupplies.SupplierAddress = "456 Elm St";
            context.SaveChanges();

            //Delete
            var mainSt = context.Suppliers.FirstOrDefault(s => s.SupplierAddress == "123 Main St");
            context.Suppliers.Remove(mainSt);
            context.SaveChanges();



            #endregion

            #region TapeDVD
            //create
            var tapeDVD = new TapeDVD
            {
                MovieID = 1,
                SupplierID = 1,
                PurchasedDate = DateTime.Now,
                PurchasedPrice = 100m
            };
            context.Copies.Add(tapeDVD);
            Console.WriteLine(context.Entry<TapeDVD>(tapeDVD).State);
            context.SaveChanges();
            Console.WriteLine(context.Entry<TapeDVD>(tapeDVD).State);

            //read
            var tapes = context.Copies.ToList();
            foreach (var tape in tapes)
            {
                Console.WriteLine($"{tape.CopyID} {tape.MovieID} {tape.SupplierID} {tape.PurchasedDate} {tape.PurchasedPrice}");
            }

            //update
            var tape1 = context.Copies.FirstOrDefault(t => t.CopyID == 1);
            tape1.PurchasedPrice = 120m;
            context.SaveChanges();

            //Delete
            var price100 = context.Copies.FirstOrDefault(t => t.PurchasedPrice == 100m);
            context.Copies.Remove(price100);
            context.SaveChanges();


            #endregion


        }



    }
}
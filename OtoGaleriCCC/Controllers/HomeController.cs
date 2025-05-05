using OtoGaleriCCC.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace OtoGaleriCCC.Controllers
{
    public class HomeController : Controller
    {
        AutoGalleryEntities2 db = new AutoGalleryEntities2();
        private readonly AutoGalleryEntities2 _context; // _context alanını tanımladık
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string username, string password, Users model)
        {
            var loginUser = db.Users.SqlQuery("SELECT * FROM Users WHERE Username = @name AND Password = @password",
            new SqlParameter("@name", username),
            new SqlParameter("@password", password)
            ).FirstOrDefault();

            if (ModelState.IsValid && loginUser != null)//&& model.Id == 1
            {
                // Kullanıcı doğrulama işlemleri
                // Eğer kullanıcı doğrulandıysa
                ViewBag.ShowNavbarLinks = true;
                return RedirectToAction("Page");
            }

            // Hatalı giriş durumu
            ViewBag.ShowNavbarLinks = false;
            return View("Login");
        }
        public ActionResult Page()
        {
            return View();
        }
        public ActionResult Logout()
        {
            // Oturum ve kimlik doğrulama bilgilerini temizle
            FormsAuthentication.SignOut();
            
            // Tüm session verilerini temizle
            Session.Clear();
            Session.Abandon();

            // Response header'larını ayarla (önbelleği temizle)
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            Response.Cache.SetNoStore();

            // Authentication cookie'sini temizle
            HttpCookie cookie = new HttpCookie(FormsAuthentication.FormsCookieName, "");
            cookie.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(cookie);

            // Session cookie'sini temizle
            HttpCookie sessionCookie = new HttpCookie("ASP.NET_SessionId", "");
            sessionCookie.Expires = DateTime.Now.AddYears(-1);
            Response.Cookies.Add(sessionCookie);

            // Login sayfasına yönlendir
            return RedirectToAction("Login", "Home");
        }

        public ActionResult Cars()
        {
            var cars = db.Cars.ToList();
            //var cars = db.Cars.SqlQuery("Select * from Cars where Id = @id", new SqlParameter("@id", id)).FirstOrDefault();
            ViewBag.Cars = cars;
            return View();
        }



        //Araç sil 
        [HttpGet]
        public ActionResult DeleteCar(int id)
        {
            var car = db.Cars.Find(id);
            if (car == null)
            {
                return HttpNotFound();
            }

            return View(car); // Onay sayfasına aracın bilgilerini gönder
        }

        [HttpPost, ActionName("DeleteCar")]
        public ActionResult DeleteConfirmed(int id)
        {
            var car = db.Cars.Find(id);
            if (car == null)
            {
                return HttpNotFound();
            }

            db.Cars.Remove(car);
            db.SaveChanges();
            return RedirectToAction("Cars");
        }
        //Alıcıyı sil
        [HttpGet]
        public ActionResult DeletePerson(int id)
        {
            var person = db.People.Find(id);
            if (person == null)
            {
                return HttpNotFound();
            }

            return View(person); // Onay sayfasına aracın bilgilerini gönder
        }
        [HttpPost, ActionName("DeletePerson")]
        public ActionResult DeleteConfirmed2(int id)
        {
            var people = db.People.Find(id);
            if (people == null)
            {
                return HttpNotFound();
            }

            db.People.Remove(people);
            db.SaveChanges();
            return RedirectToAction("Buyers");
        }

        //Düzenleme
        public ActionResult EditCar(int id)
        {
            var car = db.Cars.SqlQuery("SELECT * FROM Cars WHERE Id = @id", new SqlParameter("@id", id)).FirstOrDefault();

            if (car == null)
            {
                return HttpNotFound();
            }

            return View(car);
        }

        [HttpPost]
        public ActionResult EditCar(int id, string brand, string model, string plate, int year, int? engineCapacity, string color, decimal price, bool? isSold, bool? isBrandNew)
        {
            var car = db.Cars.SqlQuery("SELECT * FROM Cars WHERE Id = @id", new SqlParameter("@id", id)).FirstOrDefault();

            if (car == null)
            {
                return HttpNotFound();
            }

            // Update car properties
            car.Brand = brand;
            car.Model = model;
            car.Plate = plate;
            car.Year = year;
            car.EngineCapacity = engineCapacity ?? car.EngineCapacity; // If null, keep existing value
            car.Color = color;
            car.Price = price;

            // Handle IsSold and SoldDate
            if (isSold.HasValue && isSold.Value && (!car.IsSold.HasValue || !car.IsSold.Value))
            {
                car.IsSold = true;
                car.SoldDate = DateTime.Now; // Set SoldDate to current date only if it's being sold now
            }
            else if (isSold.HasValue && !isSold.Value)
            {
                car.IsSold = false;
                car.SoldDate = null; // Reset SoldDate if not sold
            }

            // Handle IsBrandNew
            car.IsBrandNew = isSold == true ? false : (isBrandNew ?? car.IsBrandNew);

            db.Database.ExecuteSqlCommand(
                "UPDATE Cars SET Brand = @brand, Model = @model, Plate = @plate, Year = @year, EngineCapacity = @engineCapacity, Color = @color, Price = @price, IsSold = @isSold, IsBrandNew = @isBrandNew, SoldDate = @soldDate WHERE Id = @id",
                new SqlParameter("@brand", car.Brand),
                new SqlParameter("@model", car.Model),
                new SqlParameter("@plate", car.Plate),
                new SqlParameter("@year", car.Year),
                new SqlParameter("@engineCapacity", (object)car.EngineCapacity ?? DBNull.Value),
                new SqlParameter("@color", car.Color),
                new SqlParameter("@price", car.Price),
                new SqlParameter("@isSold", car.IsSold),
                new SqlParameter("@isBrandNew", car.IsBrandNew),
                new SqlParameter("@soldDate", (object)car.SoldDate ?? DBNull.Value),
                new SqlParameter("@id", car.Id)
            );

            return RedirectToAction("Cars");
        }

        public ActionResult AddCar()
        {
            return View();
        }

        // POST: AddCar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCar(string brand, string model, string plate, int year, int engineCapacity, string color, decimal price, bool isSold, bool isBrandNew, int SellerId, int BuyerId)
        {
            if (ModelState.IsValid)
            {
                // Ham SQL sorgusu
                string query = "INSERT INTO Cars (Brand, Model, Plate, Year, EngineCapacity, Color, Price, IsSold, IsBrandNew, AcceptDate, SoldDate, SellerId, BuyerId) " +
                               "VALUES (@Brand, @Model, @Plate, @Year, @EngineCapacity, @Color, @Price, @IsSold, @IsBrandNew, @AcceptDate, @SoldDate, @SellerId, @BuyerId)";

                SqlParameter[] parameters = {
                    new SqlParameter("@Brand", brand),
                    new SqlParameter("@Model", model),
                    new SqlParameter("@Plate", plate),
                    new SqlParameter("@Year", year),
                    new SqlParameter("@EngineCapacity", engineCapacity),
                    new SqlParameter("@Color", color),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@IsSold", isSold),
                    new SqlParameter("@IsBrandNew", isBrandNew),
                    new SqlParameter("@AcceptDate", DateTime.Now),  // Araç kabul tarihi
                    new SqlParameter("@SoldDate", (object)DBNull.Value), // İlk başta null olacak, satıldığında güncellenecek
                    new SqlParameter("@SellerId" , SellerId),
                    new SqlParameter("@BuyerId", BuyerId)
                };

                // Veritabanına ekle
                db.Database.ExecuteSqlCommand(query, parameters);

                return RedirectToAction("Cars");
            }

            return View();
        }

        public ActionResult AddPeople()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddPeople(string FirstName, string LastName, string Phone, string Gender, int Age, int StateId)
        {
            if (ModelState.IsValid)
            {
                string query = "INSERT INTO People (FirstName, LastName, Phone, Gender, Age, StateId) " +
                               "VALUES (@FirstName, @LastName, @Phone, @Gender, @Age, @StateId)";

                SqlParameter[] parameters = {
            new SqlParameter("@FirstName", FirstName),
            new SqlParameter("@LastName", LastName),
            new SqlParameter("@Phone", Phone),
            new SqlParameter("@Gender", Gender),
            new SqlParameter("@Age", Age),
            new SqlParameter("@StateId", StateId)
        };

                // Veritabanına ekle
                db.Database.ExecuteSqlCommand(query, parameters);

                return RedirectToAction("Buyers"); // Alıcılar sayfasına yönlendir
            }

            return View();
        }



        public ActionResult Buyers()
        {
            //var people = db.People.ToList(); // People tablosundan verileri al
            var buyer = db.People.SqlQuery("SELECT * FROM People WHERE StateId = 1");
            ViewBag.People = buyer; // ViewBag.People'a atama yap
            return View();
        }
        public ActionResult Sellers()
        {
            //var people2 = db.People.ToList(); // People tablosundan verileri al
            var seller = db.People.SqlQuery("SELECT * FROM People WHERE StateId = 2");
            ViewBag.People = seller; // ViewBag.People'a atama yap
            return View();
        }

        // Kişi Düzenleme
        public ActionResult EditPerson(int id)
        {
            var person = db.People.SqlQuery("SELECT * FROM People WHERE Id = @id", new SqlParameter("@id", id)).FirstOrDefault();

            if (person == null)
            {
                return HttpNotFound();
            }

            return View(person);
        }

        [HttpPost]
        public ActionResult EditPerson(int id, string FirstName, string LastName, string Phone, string Gender, int Age, int StateId)
        {
            var person = db.People.SqlQuery("SELECT * FROM People WHERE Id = @id", new SqlParameter("@id", id)).FirstOrDefault();

            if (person == null)
            {
                return HttpNotFound();
            }

            // Kişi bilgilerini güncelle
            db.Database.ExecuteSqlCommand(
                "UPDATE People SET FirstName = @FirstName, LastName = @LastName, Phone = @Phone, Gender = @Gender, Age = @Age, StateId = @StateId WHERE Id = @id",
                new SqlParameter("@FirstName", FirstName),
                new SqlParameter("@LastName", LastName),
                new SqlParameter("@Phone", Phone),
                new SqlParameter("@Gender", Gender),
                new SqlParameter("@Age", Age),
                new SqlParameter("@StateId", StateId),
                new SqlParameter("@id", id)
            );

            // Kişinin tipine göre yönlendirme yap
            if (StateId == 1) // Alıcı
                return RedirectToAction("Buyers");
            else // Satıcı
                return RedirectToAction("Sellers");
        }

        // Alış İşlemi
        public ActionResult Purchase()
        {
            // Henüz satılmamış arabaların listesi
            var availableCars = db.Cars.SqlQuery("SELECT * FROM Cars WHERE IsSold = 0").ToList();

            // Alıcıların listesi
            var buyers = db.People.SqlQuery("SELECT * FROM People WHERE StateId = 1").ToList();

            // Arabaları satın almak için kullanılacak SelectList
            ViewBag.Cars = new SelectList(availableCars, "Id", "Plate");

            ViewBag.Buyers = new SelectList(buyers, "Id", "FirstName");

            return View();
            //return RedirectToAction("SaleSuccess");
        }

        [HttpPost]
        public ActionResult Purchase(int? carId, int? buyerId, decimal? salePrice)
        {
            if (carId == null || buyerId == null || salePrice == null)
            {
                return RedirectToAction("SaleSuccess");
            }

            // Arabayı bul
            var car = db.Cars.Find(carId);
            if (car == null)
            {
                return RedirectToAction("SaleSuccess");
            }

            // Alıcıyı bul
            var buyer = db.People.Find(buyerId);
            if (buyer == null)
            {
                return RedirectToAction("SaleSuccess");
            }

            // Arabanın bilgilerini güncelle
            car.IsSold = true;
            car.SoldDate = DateTime.Now;
            car.BuyerId = buyerId;
            car.Price = salePrice;

            // İşlemi kaydet
            var transaction = new Transactions
            {
                CarId = carId.Value,
                SellerId = car.SellerId ?? 0,
                BuyerId = buyerId.Value,
                SaleDate = DateTime.Now,
                SalePrice = salePrice.Value
            };

            db.Transactions.Add(transaction);
            db.SaveChanges();

            return RedirectToAction("SaleSuccess");
        }



        public ActionResult Sale()
        {
            // Henüz satılmamış arabaların listesi
            var unsoldCars = db.Cars.SqlQuery("SELECT * FROM Cars WHERE IsSold = 0").ToList();

            // Satıcıların listesi
            var sellers = db.People.SqlQuery("SELECT * FROM People WHERE StateId = 2").ToList();

            // Arabaları satmak için kullanılacak SelectList
            ViewBag.Cars = new SelectList(unsoldCars, "Id", "CarID");

            ViewBag.Sellers = new SelectList(sellers, "Id", "FirstName");

            return View();
        }

        // POST: Sale
        [HttpPost]
        public ActionResult Sale(int? carId, int? sellerId, decimal? salePrice)
        {
            if (carId == null || sellerId == null || salePrice == null)
            {
                return RedirectToAction("SaleSuccess");
            }

            // Arabayı bul
            var car = db.Cars.SqlQuery("SELECT * FROM Cars WHERE Id = @p0", carId).FirstOrDefault();
            if (car == null)
            {
                return RedirectToAction("SaleSuccess");
            }

            // Satıcıyı bul
            var seller = db.People.SqlQuery("SELECT * FROM People WHERE Id = @p0", sellerId).FirstOrDefault();
            if (seller == null)
            {
                return RedirectToAction("SaleSuccess");
            }

            // Arabanın satıcı bilgisini güncelle
            var sql = "UPDATE Cars SET SellerId = @p0, Price = @p1, AcceptDate = @p2, IsSold = 1 WHERE Id = @p3";
            db.Database.ExecuteSqlCommand(sql, sellerId, salePrice, DateTime.Now, carId);

            // Başarı sayfasına yönlendir
            return RedirectToAction("SaleSuccess");
        }

        // GET: SaleSuccess
        public ActionResult SaleSuccess()
        {
            return View();
        }



    }
}
using System;
using System.Linq;
using Bc.Models;
using Bc.Repository;
using bc.Persistance;

namespace gamestore.test
{
    public class Program
    {
        //private static BcRepository _repo = new BcRepository();
        private static int _testRentalID = -1;
        private static Rental? _testRental;

        // TestProgram
        static void Main(string[] args)
        {
            //_initContext();
            scaffoldTestRental();
            //TestUpdate();
            //TestDelete();

        }
        private static void _initContext()
        {
            using var dbctx = new GameContext();
            dbctx.Database.EnsureCreated();

        }

        public static void TestUpdate()
        {

            _testRental!.ReturnDate = DateTime.Now.AddDays(10);
            _testRental.LateFee = 2.50m;
            Assert.IsTrue(_repo.Update(_testRental));

        }
        public static void TestDelete()
        {
            Assert.IsTrue(_repo.Delete(_testRentalID));
        }
        private static void scaffoldTestRental()
        {
            _testRental = _repo.Read(4, out _);
            if (_testRental == null)
            {
                //FK Var for gamecontext
                using var dbctx = new GameContext();


                if (!dbctx.Customers.Any())
                {
                    dbctx.Customers.Add(new Customer
                    {
                        CustomerName = "Test Customer",
                        PhoneNumber = "123-456-7890",
                        Email = "email.test@example.com"
                    });
                }

                if (!dbctx.Staff.Any())
                {
                    dbctx.Staff.Add(new Staff
                    {
                        StaffName = "Test Staff"
                    });
                }


                if (!dbctx.PaymentMethods.Any())
                {
                    dbctx.PaymentMethods.Add(new PaymentMethod
                    {
                        MethodName = "Test PaymentMethod"
                    });
                }

                if (!dbctx.Titles.Any())
                {
                    dbctx.Titles.Add(new Title
                    {
                        TitleName = "Test Title Legend"
                    });
                }

                if (!dbctx.Platforms.Any())
                {
                    dbctx.Platforms.Add(new Platform
                    {
                        PlatformName = "Test Platform"
                    });
                }

                dbctx.SaveChanges();


                if (!dbctx.GameStocks.Any())
                {
                    var title = dbctx.Titles.First();
                    var platform = dbctx.Platforms.First();
                    dbctx.GameStocks.Add(new GameStock
                    {
                        TitleID = title.TitleID,
                        PlatformID = platform.PlatformID
                    });
                    dbctx.SaveChanges();
                }

                //Ids to bypass FK constraints
                int customerId = dbctx.Customers.First().CustomerID;
                int staffId = dbctx.Staff.First().StaffID;
                int gameStockId = dbctx.GameStocks.First().GameStockID;
                int paymentMethodId = dbctx.PaymentMethods.First().PaymentMethodID;


                var newRental = new Rental
                {
                    CustomerID = customerId,
                    StaffID = staffId,
                    GameStockID = gameStockId,
                    PaymentMethodID = paymentMethodId,
                    RentalDate = DateTime.Today,
                    DueDate = DateTime.Today.AddDays(7),
                    ReturnDate = null,
                    TotalCost = 5.00m,
                    LateFee = 0.00m
                };

                bool createResult;
                _testRentalID = _repo.Create(newRental, out createResult);

                if (!createResult)
                {
                    Console.WriteLine("Failed");
                }
                else if (_testRentalID > 0)
                {
                    _testRental = _repo.Read(_testRentalID, out _);
                    Console.WriteLine($"Created test rental with ID {_testRentalID}");
                }
            }
            else
            {
                _testRentalID = _testRental.RentalID;
            }
        }
    }
}
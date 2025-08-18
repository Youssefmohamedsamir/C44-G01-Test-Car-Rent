using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Project.Classes
{
    internal class CarRentalApp
    {
        private User _currentUser;
        private RentService _rentService;
        private List<User> alluser;

        public CarRentalApp()
        {
            alluser = new List<User>();
            _rentService = new RentService();

        }
        public void Run()
        {
            Console.WriteLine("Welcome to the Car Rental App!");
            bool ContinueApp ;

            do
            {
                //Select Role()
                if (_currentUser is Buyer)
                {
                    Buyer buyer = (Buyer)_currentUser;
                    HandleBuyerOperation(buyer);
                }
                else if(_currentUser is Seller)
                {
                    Seller seller = (Seller)_currentUser;
                    HandleSellerOperation(seller);
                }

                ContinueApp = Helper.GetYesNoPompt("do you want to Continue y/n");

            }
            while (ContinueApp);
            Console.WriteLine("Thanks");
            
        }


        public void SelectRole()
        {
            int choice;
            do
            {
                Console.WriteLine("Enter Your Role");
                Console.WriteLine("1- Seller");
                Console.WriteLine("2- Buyer");
                Console.WriteLine("Select 1 OR 2");

            }
            while (! int.TryParse(Console.ReadLine() , out choice) || choice < 1 || choice > 2);


            string name = Helper.GetValidStringInput("Enter Your Name");
            string email = Helper.GetValidEmailInput("Enter Your Email");
            decimal InitialBalance = Helper.GetValidDecimalInput("Enter Your Initial Balance");

            try
            {



                switch (choice)
                {
                    case 1:
                        _currentUser = new Buyer(name, email, InitialBalance);
                        break;
                    case 2:
                        _currentUser = new Seller(name, email, InitialBalance);
                        break;

                }

                alluser.Add(_currentUser);
                _currentUser.DisplayRole();
                _currentUser.DisplayBalance();
                Console.WriteLine();




            }
            catch(Exception ex)
            {
                Console.WriteLine($"error {ex.Message}");
                SelectRole();
            }
        }


        private void HandleBuyerOperation(Buyer buyer)
        {
            int choice;
            do
            {
                Console.WriteLine("Menue Buyer");
                Console.WriteLine("1 view available car");
                Console.WriteLine("2 Rent Car");
                Console.WriteLine("3 view Renting history");
                Console.WriteLine("4 add funds to your account");
                Console.WriteLine("5 Chech Account Balance");
                Console.WriteLine("6 Main Menues");
                Console.WriteLine("Select From 1 to 6");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    switch (choice)
                    {

                        case 1:
                            viewAvailableCar();
                            break;

                        case 2:
                            RentCar(buyer);
                            break;

                        case 3:
                            ViewRentalHistory(buyer);
                            break;
                        case 4:
                            AddFundsToBuyer(buyer);
                            break;
                        case 5:
                            buyer.DisplayBalance(); 
                            break;
                        case 6:
                            return;
                        default:
                            Console.WriteLine("Invalid Choice 1 to 6");
                            break;

                    }
                }
                else
                {
                    Console.WriteLine("Invalid Input");
                }

            } while (true);
           
        }

        private void HandleSellerOperation(Seller seller)
        {
            int choice;

            do
            {
                Console.WriteLine("Seller Minue");
                Console.WriteLine("1 Add Car");
                Console.WriteLine("2 view My Car");
                Console.WriteLine("3 Check Account Balance");
                Console.WriteLine("4 Main menue");

                if (int.TryParse(Console.ReadLine() , out choice))
                {
                    switch (choice)
                    {
                        case 1:
                            AddCar(seller);
                            break;
                        case 2:
                            ViewSellerCars(seller);
                            break;
                        case 3:
                            seller.DisplayBalance();
                            break;
                        case 4:
                            return;
                        default:
                            Console.WriteLine("Invalid choice enter From 1 to 4");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Coice Please Enter a number");
                }
            }while (true);
        }


        private void AddFundsToBuyer(Buyer buyer)
        {
            decimal amount = Helper.GetValidDecimalInput("Enter Amount");
            buyer.Addfunds(amount);
        }

        private void viewAvailableCar()
        {
            List<Vechicle> AvailableCars = _rentService.GetAvailableVechicles();
            Console.WriteLine("available Cars : ");
            if (AvailableCars.Count == 0)
            {
                Console.WriteLine("No Cars Available");
                return;
            }
            for (int i = 0; i < AvailableCars.Count; i++)
            {
                Console.WriteLine(AvailableCars[i].GetVicleInfo());  
            }
        }

        private void RentCar(Buyer buyer)
        {
            viewAvailableCar();

            List<Vechicle> availablecars = _rentService.GetAvailableVechicles();
            if (availablecars.Count == 0) return;

            int CarId;

            Vechicle SelectedCar = null;

            do
            {
                Console.WriteLine("Enter Car Id :");

                if (int.TryParse(Console.ReadLine() , out CarId))
                {
                    for (int  i = 0; i < availablecars.Count; i++)
                    {
                        if (availablecars[i].Id == CarId)
                        {
                            SelectedCar = availablecars[i];
                            break;
                        }
                    }
                    if (SelectedCar == null)
                    {
                        Console.WriteLine("Car Not Found");
                    }
                }
                else
                {
                    Console.WriteLine("Enter A valid Car Id");
                }
            }
            while (SelectedCar == null);


            int days = Helper.GetValidintInput("Enter Dayes Number", 1);

            decimal TotalCost = SelectedCar.GetDailyRatingPrice(days);

            Console.WriteLine("Rental Cosct ");
            Console.WriteLine($"Total Cost = {TotalCost} {SelectedCar.DailyRentingPrice}./dayes = {days} ");
            Console.WriteLine($"Your current Balance = {buyer.AccountPrice}");

            if (! buyer.HasSufficientAmount(TotalCost))
            {
                Console.WriteLine($"not enough funds You Need {TotalCost - buyer.AccountPrice}");
                if (Helper.GetYesNoPompt("Do you Want Add Funds"))
                {
                    AddFundsToBuyer(buyer);
                }
                return;
            }

            if (Helper.GetYesNoPompt($"Confirm ? {SelectedCar.Brand} {SelectedCar.Model} For {days}"))
            {
                if (_rentService.RentVechicle(buyer , SelectedCar , days , alluser))
                {
                    Console.WriteLine("rent done Successfully");
                    RentalRecord record = buyer.RentalHistory[buyer.RentalHistory.Count - 1];
                    Console.WriteLine("rental result ======");
                    Console.WriteLine($"total cost = {TotalCost}");
                    Console.WriteLine($"your reBaining balance = {buyer.AccountPrice}");

                }
                else
                {
                    Console.WriteLine("Rent Failed");
                }
            }
            else
            {
                Console.WriteLine("Rent Cancelled ");
            }
        }


        private void ViewRentalHistory(Buyer buyer)
        {
            Console.WriteLine("Your Rental History ");
            if (buyer.RentalHistory.Count == 0)
            {
                Console.WriteLine("No Rental History");
            }
            for (int i = 0; i < buyer.RentalHistory.Count; i++)
            {
                Console.WriteLine($"Rental Number {i + 1}");
                Console.WriteLine(buyer.RentalHistory[i].ToString());
            }
        }

        private void ViewSellerCars(Seller seller)
        {
            Console.WriteLine("Your Cars");
            if (seller.OwendVechicle.Count == 0)
            {
                Console.WriteLine("You Have No Cars");
            }
            for (int i = 0; i <seller.OwendVechicle.Count ; i++)
            {
                Console.WriteLine(seller.OwendVechicle[i].GetVicleInfo());
                
            }
        }

        private void AddCar(Seller seller)
        {
            int id;
            do
            {
                id = Helper.GetValidintInput("Enter Car id");
                if (_rentService.GetVechicle(id) != null)
                {
                    Console.WriteLine("This ID already Exist");
                    id = -1;
                }
            } while (id == -1);
            string Brand = Helper.GetValidStringInput("Enter Car Brand");
            string Model = Helper.GetValidStringInput("Enter Car Model");
            decimal price = Helper.GetValidDecimalInput("Enter the Price");
            decimal DailyRentingprice = Helper.GetValidDecimalInput("Enter the DailyRentingPrice");

            Car newCar = new Car(id, Model, Brand, seller.UserId, price, DailyRentingprice);
            seller.AddVechicle(newCar);
            _rentService.addVechicle(newCar);

            Console.WriteLine("Car Added Successfully");
        }


    }
}

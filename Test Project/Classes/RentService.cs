using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_Project.interfaces;

namespace Test_Project.Classes
{
    internal class RentService : IRentService
    {
        private List<Vechicle> _vechicle;


        public RentService()
        {
            _vechicle = new List<Vechicle>();
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            _vechicle.Add(new Car(1 , "2005" , "bmw" , 50 , 100000 , 70));
            _vechicle.Add(new Car(1, "2025", "byd", 30, 800000, 50));
            _vechicle.Add(new Car(1, "2023", "Toyota", 10, 700000, 30));
        }


        public void addVechicle(Vechicle vechicle)
        {
            _vechicle.Add(vechicle);
        }

        public List<Vechicle> GetAvailableVechicles()
        {
            List<Vechicle> Available = new List<Vechicle>();

            for (int i = 0; i < _vechicle.Count; i++)
            {
                if (_vechicle[i].IsAvailable)
                {
                    Available.Add(_vechicle[i]);
                }
            }
            return Available;
        }

        public Vechicle GetVechicle(int vehicle)
        {
            for (int i = 0; i < _vechicle.Count; i++)
            {
                if (_vechicle[i].Id == vehicle)
                {
                    return _vechicle[i];
                }

            }
            return null;
        }

        public bool RentVechicle(Buyer buyer, Vechicle vechicle,int dayes ,  List<User> AllUsers)
        {
            if (vechicle.IsAvailable) return false;

            decimal TotalCost = vechicle.GetDailyRatingPrice(dayes);
            if (buyer.HasSufficientAmount(TotalCost))
            {
                Console.WriteLine($"Not Suffestion Amount Requird{TotalCost} And Your Account => {buyer.AccountPrice}");
                return false;
            }

            string Description = $"Renting {vechicle.Brand} {vechicle.Model}  For {dayes} Days";

            if (buyer.ProccessPayment(TotalCost, Description)) return false; 
            if (vechicle.OwnerId > 0)
            {
                Seller vechicleOwner = FindSellerById(vechicle.OwnerId,  AllUsers);
                if (vechicleOwner != null) {
                    vechicleOwner.ProccessPayment(TotalCost, Description);
                }
                else
                {
                    Console.WriteLine("Vechicle Owner Not Found");
                    return false;
                }
            }
            RentalRecord rentalRecord = new RentalRecord(vechicle, dayes, TotalCost);
            buyer.RentalHistory.Add(rentalRecord);
            vechicle.IsAvailable = false;
            return true;
        }


        private Seller FindSellerById(int id , List<User> AllUser)
        {
            for (int i = 0; i < AllUser.Count; i++)
            {
                if (AllUser[i] is Seller && AllUser[i].UserId == id)
                {
                    return (Seller)AllUser[i];
                }
            }
            return null;
        }

        public bool RentVechicle(Buyer buyer, Vechicle vechicle, LinkedList<User> AllUsers)
        {
            throw new NotImplementedException();
        }
    }
}

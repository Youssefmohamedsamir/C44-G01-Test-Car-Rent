using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Project.Classes
{
    public class Seller : User

    {
        public List<Vechicle> OwendVechicle { get; set; } 

        public Seller(string name, string email, decimal accountPrice = 0) : base(name, email, accountPrice)
        {
            OwendVechicle = new List<Vechicle>();
        }

        public override void DisplayRole()
        {
            Console.WriteLine($"Seller {Name} {Email} Ballance => {AccountPrice}");
        }

        public override bool ProccessPayment(decimal amount, string Description)
        {
            AccountPrice += amount;
            Console.WriteLine($"You Recieved Amount {amount} From {Description}");
            Console.WriteLine($"Your New Balance = {AccountPrice}");
            return true;
        }

        public void AddVechicle(Vechicle vehicle)
        {
            vehicle.OwnerId = UserId;
            OwendVechicle.Add(vehicle);
        }

        public Vechicle FinedVeicleById(int Vechicle)
        {
            for (int i = 0; i < OwendVechicle.Count; i++)
            {
                if (OwendVechicle[i].Id == Vechicle)return OwendVechicle[i];
            }
            return null;
        }

    }
}

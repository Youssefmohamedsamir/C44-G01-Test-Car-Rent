using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Project.Classes
{
    internal class Buyer : User
    {

        public List<RentalRecord> RentalHistory { get; set; }
        public Buyer(string name, string email, decimal accountPrice = 0) : base(name, email, accountPrice)
        {
            RentalHistory = new List<RentalRecord>();
        }

        public override void DisplayRole()
        {
            Console.WriteLine($"Buyer {Name} {Email} {AccountPrice}");
        }

        public override bool ProccessPayment(decimal amount, string Description)
        {
            if (HasSufficientAmount(amount))
            {
                AccountPrice -= amount;
                Console.WriteLine("Payment Done");
                Console.WriteLine($"Total Balance Is {AccountPrice}");
                return true;
                
            }
            else
            {
                Console.WriteLine($"Required {amount} and Total Price is{AccountPrice}");
                return false;
            }
        }
    }
}

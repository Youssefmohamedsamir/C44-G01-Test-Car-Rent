using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Project.Classes
{
    public abstract class User
    {
        private string name { get; set; }

        private string email { get; set; }
        private decimal accountPrice { get; set; }

        private static int _NaxtUserId = 1; 

        public int UserId { get; private set; }

        public string Name
        {
            get
            {
                return this.name;
            }
            set
            {
                if (String.IsNullOrEmpty(value)) throw new ArgumentException("Name Can not Be null");
                this.name = value;
            }

        }

      public string Email
        {
            get
            {
                return this.email;
            }
            set
            {
                if (String.IsNullOrEmpty(value)) throw new ArgumentException("Email Cant Be Null");
                this.email = email;
            }
        }

        public decimal AccountPrice
        {
            get
            {
                return this.accountPrice;
            }
            set
            {
                if (accountPrice < 0)
                {
                    throw new ArgumentException("Account Price Can not Be Less Than 0");
                }
                else
                {
                    accountPrice = value;
                }
                
            }
        }


        protected User(string name , string email , decimal accountPrice = 0)
        {
            this.name = name;
            this.email = email;
            this.accountPrice = accountPrice;
            UserId = _NaxtUserId;

        }

        public abstract void DisplayRole();

        public abstract bool ProccessPayment(decimal amount, string Description);

        public bool HasSufficientAmount(decimal amount)
        {     
            return this.accountPrice > amount;
        }

        public void Addfunds(decimal amount)
        {
            if (amount > 0)
            {
                accountPrice += amount;
                Console.WriteLine($"{amount} Added To Your Balance , Your new Balance is {AccountPrice}");
            }
        }

        public void DisplayBalance()
        {
            Console.WriteLine($"Account Balance is {AccountPrice}");
        }

    }
}

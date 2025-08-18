using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Project.Classes
{
    public class RentalRecord
    {
        private Vechicle vechicle;
        private int dayes;
        private decimal totalCost;

        public Vechicle RentedVechicle { get; set; }

        public DateTime RentalDate { get; set; }

        public int days { get; set; }

        public decimal TotalPrice { get; set; }



        public RentalRecord(Vechicle rentedVechicle, DateTime rentalDate, int days, decimal totalPrice)
        {
            RentedVechicle = rentedVechicle;
            RentalDate = DateTime.Now;
            this.days = days;
            TotalPrice = totalPrice;
        }

        public RentalRecord(Vechicle vechicle, int dayes, decimal totalCost)
        {
            this.vechicle = vechicle;
            this.dayes = dayes;
            this.totalCost = totalCost;
        }

        public override string ToString()
        {
            return $"Rented Vechicle: {RentedVechicle.Brand} {RentedVechicle.Model}, Rental Date: {RentalDate}, Days: {days}, Total Price: {TotalPrice}";
        }





    }
}

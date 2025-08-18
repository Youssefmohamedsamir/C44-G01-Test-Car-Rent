using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Project.Classes
{
    internal class Car : Vechicle
    {
        public Car(int id, string? model, string? brand, int ownerId, decimal price, decimal dailyRentingPrice) : base(id, model, brand, ownerId, price, dailyRentingPrice)
        {
        }
        //بيضرب عدد الايام *سعر اليوم
        public override decimal GetDailyRatingPrice(int dayes)
        {
            return dayes * DailyRentingPrice;
        }

        override public string GetVicleInfo()
        {
            return base.GetVicleInfo() + " This is a car.";
        }



    }
}

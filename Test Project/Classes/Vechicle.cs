using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Project.Classes
{
    public abstract class Vechicle
    {
      

        public int Id { get; set; }
        public string? Model { get; set; }

        public string? Brand { get; set; }

        public bool IsAvailable { get; set; }

        public int OwnerId { get; set; }

        public decimal Price { get; set; }

        public decimal DailyRentingPrice { get; set; }

        //اااقدر اعمل منه constructorعلشان ال Constructor chaning 
        protected Vechicle(int id, string? model, string? brand, int ownerId, decimal price, decimal dailyRentingPrice)
        {
            Id = id;
            Model = model;
            Brand = brand;
            IsAvailable = true;
            OwnerId = ownerId;
            Price = price;
            DailyRentingPrice = dailyRentingPrice;
        }



        public virtual string GetVicleInfo()
        {
            return $"Id: {Id}, Model: {Model}, Brand: {Brand}, IsAvailable: {IsAvailable}, OwnerId: {OwnerId}, Price: {Price}, DailyRentingPrice: {DailyRentingPrice}";
        }

        //علشان لكل مركبه حسبه معينه
        public abstract decimal GetDailyRatingPrice(int dayes);

       


    }
}

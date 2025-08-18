using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_Project.Classes;

namespace Test_Project.interfaces
{
    internal interface IRentService
    {
        bool RentVechicle(Buyer buyer, Vechicle vechicle, LinkedList <User> AllUsers);

        List<Vechicle> GetAvailableVechicles();

        void addVechicle(Vechicle vechicle);

        Vechicle GetVechicle(int vehicle);

    }
}

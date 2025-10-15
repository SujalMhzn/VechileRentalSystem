using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VechileRentalSystem
{
    public class Vechile
    {
        public int Id { get; set; }
        public string Types { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public bool IsUnderService { get; set; }
        public bool IsRented { get; set; }

        public Vechile(int id, string type, string brand, string model)
        {
            Id = id;
            Types = type;
            Brand = brand;
            Model = model;
            IsRented = false;
            IsUnderService = false;
        }




    }
}

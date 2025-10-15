using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VechileRentalSystem
{
    public class RentalServices
    {
        private List<Vechile> vechiles;
        

        public RentalServices(List<Vechile> vechiles)
        {
            this.vechiles = vechiles;
            
        }

        public void RentVechile(int id)
        {
            var vechile = vechiles.FirstOrDefault(v => v.Id == id && !v.IsRented && !v.IsUnderService);
            if (vechile != null)
            {
                vechile.IsRented = true;
                Console.WriteLine($"Vechile,{vechile.Types}{vechile.Brand},{vechile.Model} has been rented Successfully...");
               
            }
            else
            {
                Console.WriteLine("vehicle is not avaiable for rent...");
                
            }
         
        }

        public void ReturnVechile(int id)
        {
            var vechile = vechiles.FirstOrDefault(v => v.Id == id && v.IsRented);
            if (vechile != null)
            {
                vechile.IsRented = false;
                Console.WriteLine($"{vechile.Types},{vechile.Brand},{vechile.Model}, is Returned Successfully..");
               
            }
            else
            {
                Console.WriteLine("Invalid vechile ID or Vechile Not Found");

            }
           
           
        }

        public void showAvailableVechiles()
        {
            Console.WriteLine("Available Vechiles:");
            foreach (var v in vechiles.Where(v => !v.IsRented && !v.IsUnderService))
            {
                Console.WriteLine($"ID: {v.Id}, Type: {v.Types}, Brand: {v.Brand}, Model: {v.Model}");

            }

        }


    }
}

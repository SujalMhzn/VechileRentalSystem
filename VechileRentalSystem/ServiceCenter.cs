using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VechileRentalSystem
{
    public class ServiceCenter
    {
        private List<Vechile> vechiles;
        
        public ServiceCenter(List<Vechile> vechiles)
        {
            this.vechiles = vechiles;
            
        }

        public void SendForService(int id)
        {

            var vechile = vechiles.FirstOrDefault(v => v.Id == id && !v.IsUnderService);
            if(vechile != null)
            {
           
                vechile.IsUnderService = true;
                Console.WriteLine($"Vechile {vechile.Brand} {vechile.Model} is sent for service.");
                
            }
            else
            {
                Console.WriteLine("Vechile not found.");
            }

        }
        public void CompleteService(int id)
        {
            var vechile = vechiles.FirstOrDefault(v => v.Id == id && v.IsUnderService);

            if (vechile != null)
            {
                vechile.IsUnderService = false;
                Console.WriteLine($"Vechile{vechile.Types} {vechile.Brand} {vechile.Model} service is completed.");
               
            }
            else
            {
                Console.WriteLine("Vechile not found.");
            }
        }

       
        public void ShowVechilesUnderService()
        {
            Console.WriteLine("\nVehicles Under Servicing:");
            foreach (var v in vechiles.Where(v => v.IsUnderService))
            {
                Console.WriteLine($"ID: {v.Id} | {v.Types} - {v.Brand} {v.Model}");
            }
        }

    }
}

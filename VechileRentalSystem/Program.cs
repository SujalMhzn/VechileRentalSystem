namespace VechileRentalSystem;
class Program
{
       static void Main(string[] args)
    {

        List<Vechile> vechiles = new List<Vechile>
        {
            
            new Vechile(1, "Car", "Toyota", "Camry"),
            new Vechile(2, "Car", "Honda", "Civic"),
            new Vechile(3, "Bike", "Yamaha", "YZF-R3"),
            new Vechile(4, "Bike", "Kawasaki", "Ninja 400"),
            new Vechile(5, "Truck", "Ford", "F-150"),
            new Vechile(6, "Bike", "BAJAZ", "NS 400")
        };

        RentalServices rentalServices = new RentalServices(vechiles);
        ServiceCenter serviceCenter = new ServiceCenter(vechiles);

        Console.WriteLine("Welcome to the Vehicle Rental System!");
        while (true)
        {
            Console.WriteLine("serviceCenter");
            Console.WriteLine("MENU:");
            Console.WriteLine("1. Show Availabe Vechiles");
            Console.WriteLine("2. Rent a Vehicle");
            Console.WriteLine("3.Return a Vehicle");
            Console.WriteLine("4.Send Vehicle for service:");
            Console.WriteLine("5.Complete Vehicle service:");
            Console.WriteLine("6.Show Vehicles under service:");
            Console.WriteLine("7.Exit");

            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    rentalServices.showAvailableVechiles();
                    break;

                case "2":
                    Console.Write("Enter Vehicle ID to rent: ");
                    rentalServices.RentVechile(Convert.ToInt32(Console.ReadLine()));
                    break;

                case "3":
                    Console.Write("Enter Vehicle ID to return: ");
                    int returnId = int.Parse(Console.ReadLine());
                    rentalServices.ReturnVechile(returnId);
                    break;

                case "4":
                    Console.Write("Enter Vehicle ID to send for service: ");
                    int serviceId = int.Parse(Console.ReadLine());
                    serviceCenter.SendForService(serviceId);
                    break;


                case "5":
                     Console.Write("Enter Vehicle ID to complete service: ");
                    int completeServiceId = int.Parse(Console.ReadLine());
                    serviceCenter.CompleteService(completeServiceId);
                    break;

                case "6":
                    serviceCenter.ShowVechilesUnderService();
                    break;



                case "7":
                    Console.WriteLine("Exiting the system. Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }

    }
}
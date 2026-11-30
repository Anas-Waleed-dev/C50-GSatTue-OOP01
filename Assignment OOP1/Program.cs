using System.Numerics;

namespace Assignment_OOP1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Practical Question 1
            //1. Create a DeliveryAddress struct with: 
            //• City of type string.
            //• Street of type string.
            //• BuildingNumber of type int.
            //• A constructor that initializes all fields. 
            //• A GetFullAddress() method that returns the complete address as one string.
            //Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
            //the original did not change. 
            //DeliveryAddress d1 = new DeliveryAddress("Tanta", "AlBaher Street", 12);

            //DeliveryAddress d2 = d1;
            //d2.BuildingNumber = 20;
            //d2.City = "Cairo";
            //d2.Street = "Makram";
            //Console.WriteLine(d1.GetFullAddress());
            //Console.WriteLine(d2.GetFullAddress());
            #endregion
            #region  Practical Question 2
            ////Practial Question 2
            //DeliveryAddress address = new DeliveryAddress("Cair ", "Tahrir", 15);


            //Shipment shipment = new Shipment("Ship", "Phone", 50, 100, address);


            //shipment.PrintShipment();




            #endregion
            #region Practial Question 3
            DeliveryCanter center = new DeliveryCanter();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Enter data for Shipment " + (i + 1));

                Console.Write("Enter Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Enter Description: ");
                string description = Console.ReadLine();

                Console.Write("Enter Weight: ");
               
               bool weight1 = double.TryParse(Console.ReadLine(), out double weight);
                Console.Write("Enter Delivery Fee: ");
                
                bool delivery = decimal.TryParse(Console.ReadLine(), out decimal deliveryFee);
                Console.Write("Enter City: ");
                string city = Console.ReadLine();

                Console.Write("Enter Street: ");
                string street = Console.ReadLine();

                Console.Write("Enter Building Number: ");

                bool build = int.TryParse(Console.ReadLine(), out int buildingNumber);
            #endregion
            }
        }
    }
}

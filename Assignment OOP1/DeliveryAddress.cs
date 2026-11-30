using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Assignment_OOP1
{
    //Question 1

    public struct DeliveryAddress
    {
        //public string City;
        //public string Street;
        // Delivery Address is a Struct value type when is copied into anther variable each copy is independent

        //Question 2
        public string City { get; set; }
        public  string Street { get; set; }
        public int BuildingNumber { get; set; }
        public DeliveryAddress(string city , string Street, int BuildingNumber)
        {
         this.City = city;
         this.Street = Street;
         this.BuildingNumber = BuildingNumber;    
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street} , {City}";
        }

    }
}

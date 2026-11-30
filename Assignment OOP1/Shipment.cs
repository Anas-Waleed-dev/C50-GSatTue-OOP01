using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP1
{
    public struct Shipment
    {
        //Question 2
        //public string Description;
        //public double Weight;
        //public decimal DeliveryFree;
        // a) Identify at least three problems with this design from an encapsulation perspective. 
        /* 1.All Variable is public  so they can be accessed and modify directly from out of struct
         * 2.The data is not protected because is all public 
         * 3.not improves Maintainability.
         * 4.Validation can be added out of the methods
         */
        // b) How can private fields and public properties improve this design? 
        /* 1.Private fields protect the internal data from direct access.
         * 2.properties can perform the same work from editing and printing and protection.
         * 
         */
        //practial Question 2
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public double Weight
        {
            get { return weight; }

            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }

            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }
        public Shipment(string trackingCode)
        {

            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking Code is required.");
            trackingCode = trackingCode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;

        }
        public Shipment(string trackingCode,
                        string description, double weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking Code is required.");

            trackingCode = trackingCode;

           

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

            Destination = destination;

        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine($"Weight: {weight}  KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }
}

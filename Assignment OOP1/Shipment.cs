using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP1
{
    public struct Shipment
    {
        public string Description;
        public double Weight;
        public decimal DeliveryFree;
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
    }
}

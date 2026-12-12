
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment3_oop
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
                else
                    throw new ArgumentException("ExtraFee must be greater than or equal to 0");
            }
        }
        #region Q1

       
        //Q1 
        // Override EstimatedCost
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }

        }

        // Override PrintShipment
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }

        #endregion
        #region Q2
        // Constructor
        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, weight)
        {
            Description = description;
            DeliveryFee = deliveryFee;
            Destination = destination;
            ExtraFee = extraFee;
        }
        #endregion

        





    }
}

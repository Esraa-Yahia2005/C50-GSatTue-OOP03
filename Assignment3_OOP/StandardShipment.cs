
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment3_oop
{
    internal class StandardShipment : Shipment
    {
        #region Q2
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination) : base(trackingCode, weight)
        {
            Description = description;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        #endregion


        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

    }
}

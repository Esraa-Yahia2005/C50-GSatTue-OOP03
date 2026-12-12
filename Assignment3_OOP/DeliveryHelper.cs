using Assignment3_oop;
using System;

namespace Assignment3_OOP
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment is StandardShipment)
                Console.WriteLine("Standard Shipment Printed Successfully.");

            else if (shipment is ExpressShipment)
                Console.WriteLine("Express Shipment Printed Successfully.");

            else if (shipment is InternationalShipment)
                Console.WriteLine("International Shipment Printed Successfully.");
        }
    }
}
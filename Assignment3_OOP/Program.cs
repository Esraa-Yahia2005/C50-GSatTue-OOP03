using Assignment3_oop;
using System.Numerics;
using System.Text;
using System.Xml.Linq;

namespace Assignment3_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            // Q1 Overloading, Overriding, and Binding
            //a) What is the difference between Method Overloading and Method Overriding?
            //Overloading: Same method name but different parameters in the same class.
            //Overriding: A child class changes the implementation of a method inherited from the parent class using override.


            //b) What is the difference between Static Binding and Dynamic Binding?
            //Static Binding: Method call is decided at compile time.
            //Dynamic Binding: Method call is decided at runtime.


            //Q2 Sealed Classes and Methods
            //a) What is the purpose of the sealed keyword when applied to a class?
            //It prevents other classes from inheriting from it.


            //b) What is the difference between a sealed class and a sealed method?
            //Sealed Class: Cannot be inherited.
            //Sealed Method: Cannot be overridden in further derived classes.


            //c) Can a sealed method be overridden? Why?
            //No, because the sealed keyword prevents further overriding of the method.
            #endregion


            #region Part 02

            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            DeliveryCenter center = new DeliveryCenter();
            center.Driver = driver;

            DeliveryAddress address1 = new DeliveryAddress("Tanta", "Main Street", 10);
            DeliveryAddress address2 = new DeliveryAddress("Cairo", "Nasr City", 20);
            DeliveryAddress address3 = new DeliveryAddress("Germany", "Berlin", 30);

            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, address1);

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, address2, 30);

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, address3, "Germany", 100);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            Console.WriteLine($"Driver : {driver.FullName}");
            Console.WriteLine("------------------------------------------");

            center.PrintAllShipments();

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");

            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");

            Console.WriteLine($"Original Weight : {standard.Weight} KG");

            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");

            express.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {express.Weight} KG");

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");

            Shipment[] shipments =
            {
                standard,
                express,
                international
            };

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
            }

            Console.WriteLine("==========================================");

            #endregion
        }
    }
}
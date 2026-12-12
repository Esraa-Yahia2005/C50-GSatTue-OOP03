
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment3_oop
{
    public class Shipment
    {
        public string TrackingCode
        {
            get; set;
        }
        public string Description
        {
            get; set;
        }
        public decimal Weight
        {
            get; set;
        }
        public decimal DeliveryFee { get; set; }
        public DeliveryAddress Destination { get; set; }

        public Shipment()
        {
        }
        public Shipment(string trackingCode)
        {
            this.TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, decimal weight)
        {
            this.TrackingCode = trackingCode;
            this.Weight = weight;

        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        #region Q1

        
        public virtual decimal EstimatedCost
        {
            get { return Weight * 10; }
        }

        

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }


        //overloading Weight
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            Weight = newWeight;
            DeliveryFee = extraPackingWeight;
        }

        #endregion
    }
}

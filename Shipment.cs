using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6
{
    internal class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        #region Property

        public string TrackingCode
        {
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;

            }
            get { return trackingCode; }

        }
        public string Description
        {
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;

            }
            get { return description; }

        }
        public decimal Weight
        {
            set { if (value > 0) weight = value; }
            get { return weight; }
        }
        public decimal DeliveryFee
        {
            private set
            {
                if (value > 0) deliveryFee = value;

            }
            get
            {
                return deliveryFee;
            }
        }
        public DeliveryAddress Destination
        {
            set { destination = value; }
            get { return destination; }

        }
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (weight * 5); }
        } 
        #endregion

        #region Constructor Overloading
        public Shipment(string TrackingCode)
        {
            trackingCode = TrackingCode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            destination = new DeliveryAddress();
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            this.destination = destination;
        }

        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine($"TrackingCode. : {trackingCode}");
            Console.WriteLine($"Description : {description}");
            Console.WriteLine($"Weight : {weight}");
            Console.WriteLine($"DeliveryFee : {deliveryFee}");
            Console.WriteLine($"Destination : {destination.GetFullAddress()}");//*
            Console.WriteLine($"Estimated Cost : {EstimatedCost}");

        }

        #endregion
    }
}

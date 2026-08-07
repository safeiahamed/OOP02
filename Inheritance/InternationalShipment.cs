using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6.Inheritance
{
    internal class InternationalShipment:Shipment
    {

        #region Properties
        private string destinationCountry;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }

            }
        }

        private decimal customsFee;

        public decimal CustomsFee
        {
            get { return customsFee; }
            set 
            {
                if(value >= 0)
                {
                    customsFee = value;
                }
                
            }
        }

        public decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }


        #endregion

        #region Contructor
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,string DestinationCountry, decimal CustomsFee)
           : base(trackingCode, description, weight, deliveryFee, destination)
        {
            destinationCountry = DestinationCountry;
            customsFee= CustomsFee;

        } 
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6.Inheritance
{
    internal class ExpressShipment : Shipment
    {

		#region Property
		private decimal extraFee;

		public decimal ExtraFee
		{
			get { return extraFee; }
			set
			{
				if (value >= 0)
				{
					extraFee = value;
				}
			}
		}
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5)+ExtraFee; }
        }


        #endregion

        #region Constructor
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,decimal extrafee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
			extraFee = extrafee;

        }
        #endregion


    }
}

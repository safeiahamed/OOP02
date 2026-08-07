using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_6
{
    internal class DeliveryCenter
    {
        #region property
        private string centerName;

        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }

        #endregion

        #region Indexer
        private Shipment[] shipments = new Shipment[20];
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }
        #endregion

        #region Methods
        public bool AddShipment(Shipment sh)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = sh;
                    return true;
                }
            }

            return false;
        } 

        public bool RemoveShipment(string TrackingCode)
        {
            for(int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == TrackingCode)
                {
                    shipments[i] = null;
                    return true;

                }
               
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                }
                
            }
        }

        #endregion


    }
}

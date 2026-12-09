using OOP_Session02.OOP_Session02;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class DeliveryCenter
    {


        #region Fields

        private shipment[] ShipmentsField = new shipment[20];

        #endregion

        #region Properties

        public string CenterName { get; set; }

        #endregion

        #region Indexers

        public shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < ShipmentsField.Length)
                    return ShipmentsField[index];

                return null;
            }

            set
            {
                if (index >= 0 && index < ShipmentsField.Length)
                    ShipmentsField[index] = value;
            }
        }

        public shipment this[string trackingCode]
        {
            get
            {
                foreach (shipment item in ShipmentsField)
                {
                    if (item != null &&
                        item.TrackingCode == trackingCode)
                    {
                        return item;
                    }
                }

                return null;
            }
        }

        #endregion

        #region Methods

        public bool AddShipment(shipment newShipment)
        {
            if (newShipment == null)
                return false;

            for (int i = 0; i < ShipmentsField.Length; i++)
            {
                if (ShipmentsField[i] == null)
                {
                    ShipmentsField[i] = newShipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < ShipmentsField.Length; i++)
            {
                if (ShipmentsField[i] != null &&
                    ShipmentsField[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < ShipmentsField.Length - 1; j++)
                    {
                        ShipmentsField[j] = ShipmentsField[j + 1];
                    }

                    ShipmentsField[ShipmentsField.Length - 1] = null;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            bool found = false;

            foreach (shipment item in ShipmentsField)
            {
                if (item != null)
                {
                    item.PrintShipment();
                    Console.WriteLine("----------------------");
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("No shipments found.");
        }

        #endregion
    }

      

}

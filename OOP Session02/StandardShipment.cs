using OOP_Session02.OOP_Session02;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class StandardShipment : shipment
    {
        #region Constructor

        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
        }

        #endregion
    }

}








using OOP_Session02.OOP_Session02;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class InternationalShipment : shipment
    {
        #region Fields

        private string DestinationCountryField = "Unknown";
        private decimal CustomsFeeField;

        #endregion

        #region Properties

        public string DestinationCountry
        {
            get { return DestinationCountryField; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    DestinationCountryField = value;
            }
        }

        public decimal CustomsFee
        {
            get { return CustomsFeeField; }
            set
            {
                if (value >= 0)
                    CustomsFeeField = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + CustomsFee;
            }
        }

        #endregion

        #region Constructor

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }

        #endregion
    }


}

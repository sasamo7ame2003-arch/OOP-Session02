using OOP_Session02.OOP_Session02;

namespace OOP_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question1
            //a) What is the difference between a class and a struct?

            //Class Struct

            //    Reference Type                          Value Type

            // copies the reference copies the value

            // stored in the heap
            //                                         stored in the struct
            //  Can be  null                           Cannot be null  nullable
            // Support inheritance not support inheritance

            ////b) Why are classes more suitable than structs for large applications?


            //Because the class supported inheritance ,flexibility and polymorphism
            #endregion

            #region Question2
            // a) Which class is the parent class?

            //  Shipment

            //// b) Which class is the child class?

            //   ExpressShipment

            ////  c) What members are inherited by ExpressShipment?

            //   TrackingCode


            ////  d) Why is inheritance better than duplicating the same code in multiple classes?


            // Because inheritance allows code reuse and avoids duplicating the same code in multiple classes.

            #endregion

            #region Question3



            DeliveryCenter center = new DeliveryCenter();

            center.CenterName = ReadRequiredText("Enter Center Name: ");

            Console.WriteLine("\n Standard Shipment ");

            ReadCommonShipmentData(
                out string code1,
                out string desc1,
                out decimal weight1,
                out decimal fee1,
                out DeliveryAddress address1);

            StandardShipment standard = new StandardShipment(
                code1, desc1, weight1, fee1, address1);

            Console.WriteLine("\nExpress Shipment");

            ReadCommonShipmentData(
                out string code2,
                out string desc2,
                out decimal weight2,
                out decimal fee2,
                out DeliveryAddress address2);

            decimal extraFee = ReadNonNegativeDecimal("Enter Extra Fee: ");

            ExpressShipment express = new ExpressShipment(
                code2, desc2, weight2, fee2, address2, extraFee);

            Console.WriteLine("\nInternational Shipment ");

            ReadCommonShipmentData(
                out string code3,
                out string desc3,
                out decimal weight3,
                out decimal fee3,
                out DeliveryAddress address3);

            string country = ReadRequiredText("Enter Destination Country: ");

            decimal customsFee = ReadNonNegativeDecimal("Enter Customs Fee: ");

            InternationalShipment international =
                new InternationalShipment(
                    code3,
                    desc3,
                    weight3,
                    fee3,
                    address3,
                    country,
                    customsFee);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("\n All Shipments ");

            center.PrintAllShipments();

            Console.Write("\nEnter Tracking Code to Search: ");

            string searchCode = ReadRequiredText("");

            shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");

            string removeCode = ReadRequiredText("");

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
                Console.WriteLine("Shipment removed successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\n Remaining Shipments ");

            center.PrintAllShipments();
        }

        static void ReadCommonShipmentData(
            out string trackingCode,
            out string description,
            out decimal weight,
            out decimal deliveryFee,
            out DeliveryAddress destination)
        {
            trackingCode = ReadRequiredText("Enter Tracking Code: ");

            description = ReadRequiredText("Enter Description: ");

            weight = ReadPositiveDecimal("Enter Weight: ");

            deliveryFee = ReadPositiveDecimal("Enter Delivery Fee: ");

            Console.WriteLine("\nEnter Destination Address:");

            string city = ReadRequiredText("Enter City: ");

            string street = ReadRequiredText("Enter Street: ");

            int buildingNumber;

            while (true)
            {
                Console.Write("Enter Building Number: ");

                if (int.TryParse(Console.ReadLine(), out buildingNumber))
                    break;

                Console.WriteLine("Invalid Building Number.");
            }

            destination = new DeliveryAddress(
                city, street, buildingNumber);
        }

        static string ReadRequiredText(string message)
        {
            string value;

            do
            {
                Console.Write(message);

                value = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Value cannot be empty.");

            } while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        static decimal ReadPositiveDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Value must be greater than 0.");
            }
        }

        static decimal ReadNonNegativeDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Value must be 0 or greater.");
            }
        }



            #endregion


    }

    

}

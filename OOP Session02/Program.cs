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

            Shipment

          // b) Which class is the child class?

             ExpressShipment

          //  c) What members are inherited by ExpressShipment?

             TrackingCode


          //  d) Why is inheritance better than duplicating the same code in multiple classes?


           Because inheritance allows code reuse and avoids duplicating the same code in multiple classes.

            #endregion


        }

    }

}

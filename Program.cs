using Assignment_6.Inheritance;

namespace Assignment_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //a) What is the difference between a class and a struct?
            /*
             * class                                                                     struct
             * -reference Type                                                           -Value Type
             * _Data Stored in Heap ,reference in the stack                              -Data Stored in the stack
             * Inheritance allowed                                                       -Inheritance Does not allowed
             * -Parameterless Constructor Deleted once User Defined Constructor Created  -Parameterless Constructor Always Exist
             * -Used for Complex Projects                                                -Used for small and simple Projects
             */

            //b)Why are classes more suitable than structs for large applications?
            //Because they keep their data in heap[avoid a cost of copying a larg amount of data] , allow inheritance[allow code reuse]
            #endregion

            #region Q2
            //a) Which class is the parent class?
            //Ans-> Shipment

            //b) Which class is the child class?
            //Ans-> ExpressShipment

            //c) What members are inherited by ExpressShipment?
            //Ans-> Trackingcode Property

            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //Ans-> it is Better Beacause it reduce Duplicated code and allow code maintain ,and code reuse

            #endregion

            #region Q3

            DeliveryCenter D1= new DeliveryCenter();
            Console.WriteLine("Entre Delivery Center Name :");
            D1.CenterName =Console.ReadLine();


            Console.WriteLine();
            Console.WriteLine("============================================");
            Console.WriteLine($"Delivery Center : {D1.CenterName}");
            Console.WriteLine("============================================");


            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();
            Console.Write("Description: ");
            string description = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal deliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city = Console.ReadLine();
            Console.Write("Street: ");
            string street = Console.ReadLine();
            Console.Write("Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
            StandardShipment standard = new StandardShipment(trackingCode,description,weight,deliveryFee,address);

            D1.AddShipment(standard);
            Console.WriteLine("Shipment Added Successfully");

            Console.Write("Tracking Code: ");
            string trackingCode2 = Console.ReadLine();
            Console.Write("Description: ");
            string description2 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal deliveryFee2 = decimal.Parse(Console.ReadLine());
            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            ExpressShipment express = new ExpressShipment(trackingCode2,description2,weight2,deliveryFee2,address, extraFee);

            D1.AddShipment(express);
            Console.WriteLine("Shipment Added Successfully");

            Console.Write("Tracking Code: ");
            string trackingCode3 = Console.ReadLine();
            Console.Write("Description: ");
            string description3 = Console.ReadLine();
            Console.Write("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal deliveryFee3 = decimal.Parse(Console.ReadLine());
            Console.Write("Destination Country: ");
            string destinationCountry3 = Console.ReadLine();
            Console.Write("Customs Fee: ");
            decimal customsFee3 = decimal.Parse(Console.ReadLine());

            InternationalShipment international = new InternationalShipment( trackingCode3,description3, weight3,deliveryFee3,address,destinationCountry3,customsFee3);

            D1.AddShipment(international);
            Console.WriteLine("Shipment Added Successfully");

            D1.PrintAllShipments();
            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment sh = D1[searchCode];

            if (sh != null)
            {
                Console.WriteLine("Shipment Found:");
                sh.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found");
            }
            Console.Write("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (D1.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully");
            }
            else
            {
                Console.WriteLine("Shipment Not Found");
            }

            Console.WriteLine("Remaining Shipments");
            D1.PrintAllShipments();





            #endregion
        }
    }
}

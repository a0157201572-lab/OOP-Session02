namespace OOP_Assignment_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1

            #region Question 1
            // a) What is the difference between a class and a struct?

            //1-A class is a reference type.
            //2- A struct is a value type.
            //3- Classes support inheritance, but structs do not support class inheritance.
            //4- Classes are stored as reference objects, while structs are value types
            //---------------------------------------------------------------------------------------
            //b) Why are classes more suitable than structs for large applications?

            //Classes are more suitable for large applications because they support inheritance, polymorphism, and reference sharing. They also make code easier to organize, reuse, and maintain.


            #endregion

            #region Question 2

            // a) Which class is the parent class?
            // Shipment

            //b) Which class is the child class?
            // ExpressShipment

            // c) What members are inherited by ExpressShipment?
            //TrackingCode

            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //Inheritance allows code reusability, reduces code duplication, and makes the program easier to maintain.

            #endregion


            #endregion

            #region part 2 Q5

            //{
            //    Smart_Delivery.DeliveryCenter center =
            //        new Smart_Delivery.DeliveryCenter();

            //    Console.Write("Enter Center Name: ");
            //    center.CenterName = Console.ReadLine();

            //    for (int i = 0; i < 3; i++)
            //    {
            //        Console.WriteLine("\nEnter Shipment " + (i + 1) + " Data");

            //        Console.Write("Tracking Code: ");
            //        string code = Console.ReadLine();

            //        Console.Write("Description: ");
            //        string description = Console.ReadLine();

            //        Console.Write("Weight: ");
            //        double weight = Convert.ToDouble(Console.ReadLine());

            //        Console.Write("Delivery Fee: ");
            //        decimal fee = Convert.ToDecimal(Console.ReadLine());

            //        Console.Write("City: ");
            //        string city = Console.ReadLine();

            //        Console.Write("Street: ");
            //        string street = Console.ReadLine();

            //        Console.Write("Building Number: ");
            //        int building = Convert.ToInt32(Console.ReadLine());

            //        Smart_Delivery.DeliveryAddress address =
            //            new Smart_Delivery.DeliveryAddress(city, street, building);

            //        Smart_Delivery.Shipment shipment;

            //        if (i == 0)
            //        {
            //            shipment = new Smart_Delivery.StandardShipment(
            //                code, description, weight, fee, address);
            //        }
            //        else if (i == 1)
            //        {
            //            Console.Write("Extra Fee: ");
            //            decimal extraFee = Convert.ToDecimal(Console.ReadLine());

            //            shipment = new Smart_Delivery.ExpressShipment(
            //                code, description, weight, fee, address, extraFee);
            //        }
            //        else
            //        {
            //            Console.Write("Destination Country: ");
            //            string country = Console.ReadLine();

            //            Console.Write("Customs Fee: ");
            //            decimal customsFee = Convert.ToDecimal(Console.ReadLine());

            //            shipment = new Smart_Delivery.InternationalShipment(
            //                code, description, weight, fee, address,
            //                country, customsFee);
            //        }

            //        if (center.AddShipment(shipment))
            //            Console.WriteLine("Shipment added successfully.");
            //        else
            //            Console.WriteLine("Delivery Center is full.");
            //    }

            //    Console.WriteLine("\n--- All Shipments ---");
            //    center.PrintAllShipments();

            //    Console.Write("\nEnter a tracking code to search: ");
            //    string searchCode = Console.ReadLine();

            //    Smart_Delivery.Shipment found = center[searchCode];

            //    if (found.TrackingCode != null)
            //    {
            //        Console.WriteLine("Shipment found:");
            //        found.PrintShipment();
            //    }
            //    else
            //    {
            //        Console.WriteLine("Shipment not found.");
            //    }

            //    Console.Write("\nEnter tracking code to remove: ");
            //    string removeCode = Console.ReadLine();

            //    if (center.RemoveShipment(removeCode))
            //        Console.WriteLine("Shipment removed successfully.");
            //    else
            //        Console.WriteLine("Shipment not found.");

            //    Console.WriteLine("\n--- Remaining Shipments ---");
            //    center.PrintAllShipments();
            //}




            {
                Smart_Delivery.DeliveryCenter center =
                    new Smart_Delivery.DeliveryCenter();

                Console.Write("Enter Center Name: ");
                center.CenterName = Console.ReadLine();

                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("\nEnter Shipment " + (i + 1) + " Data");

                    Console.Write("Tracking Code: ");
                    string code = Console.ReadLine();

                    Console.Write("Description: ");
                    string description = Console.ReadLine();

                    Console.Write("Weight: ");
                    double weight = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Delivery Fee: ");
                    decimal fee = Convert.ToDecimal(Console.ReadLine());

                    Console.Write("City: ");
                    string city = Console.ReadLine();

                    Console.Write("Street: ");
                    string street = Console.ReadLine();

                    Console.Write("Building Number: ");
                    int building = Convert.ToInt32(Console.ReadLine());

                    Smart_Delivery.DeliveryAddress address =
                        new Smart_Delivery.DeliveryAddress(city, street, building);

                    Smart_Delivery.Shipment shipment;

                    if (i == 0)
                    {
                        shipment = new Smart_Delivery.StandardShipment(
                            code, description, weight, fee, address);
                    }
                    else if (i == 1)
                    {
                        Console.Write("Extra Fee: ");
                        decimal extraFee = Convert.ToDecimal(Console.ReadLine());

                        shipment = new Smart_Delivery.ExpressShipment(
                            code, description, weight, fee, address, extraFee);
                    }
                    else
                    {
                        Console.Write("Destination Country: ");
                        string country = Console.ReadLine();

                        Console.Write("Customs Fee: ");
                        decimal customsFee = Convert.ToDecimal(Console.ReadLine());

                        shipment = new Smart_Delivery.InternationalShipment(
                            code, description, weight, fee, address,
                            country, customsFee);
                    }

                    if (center.AddShipment(shipment))
                        Console.WriteLine("Shipment added successfully.");
                    else
                        Console.WriteLine("Delivery Center is full.");
                }

                Console.WriteLine("\n--- All Shipments ---");
                center.PrintAllShipments();

                Console.Write("\nEnter a tracking code to search: ");
                string searchCode = Console.ReadLine();

                Smart_Delivery.Shipment found = center[searchCode];

                if (found.TrackingCode != null)
                {
                    Console.WriteLine("Shipment found:");
                    found.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                Console.Write("\nEnter tracking code to remove: ");
                string removeCode = Console.ReadLine();

                if (center.RemoveShipment(removeCode))
                    Console.WriteLine("Shipment removed successfully.");
                else
                    Console.WriteLine("Shipment not found.");

                Console.WriteLine("\n--- Remaining Shipments ---");
                center.PrintAllShipments();
            }







            #endregion
        }
    }
}

namespace OOP_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1_Theoretical Questions 
            // struct vs class
            // 1- strct is a value type is refer to stack memory and not change the value of the original variable when we pass it to a method
            // 2- class is a reference type is refer to heap memory and change the value of the original variable when we pass it to a method.

            #endregion
            #region Q2
            // a)  Identify at least three problems with this design from an encapsulation perspective.

            // - Public fields expose internal state: Direct access to Description, Weight, and DeliveryFee bypasses encapsulation.
            // - No validation or business logic: The class allows any value to be assigned to its fields without any checks or constraints.
            // - No mutability control: External code can freely overwrite any field without restrictions.
            //b) How can private fields and public properties improve this design? 

            // - Encapsulation: By making fields private and exposing them through public properties, you can control how the internal state is accessed and modified.

            #endregion
            #region Smart Delivery Management System 
            #region 1-Create a DeliveryAddress struct
            DeliveryAddress d1 = new DeliveryAddress("Cairo", "Tahrir", 10);
            DeliveryAddress d2 = d1;
            d2.city = "Alex";
            d2.street = "El Montazah";
            d2.buildingNumber = 20;
            Console.WriteLine($"Original: {d1.GetFullAddress()}");
            Console.WriteLine($"Copied:   {d2.GetFullAddress()}");

            #endregion
            #region excution of the program
            DeliveryCenter dc = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Shipment " + (i + 1));

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string desc = Console.ReadLine();

                Console.Write("Weight: ");
                double w = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Postal Code: ");
                int zip = int.Parse(Console.ReadLine());

                DeliveryAddress addr = new DeliveryAddress(city, street, zip);
                Shipment sh = new Shipment(code, desc, w, fee, addr);
                dc.AddShipment(sh);
            }

            Console.WriteLine("\nShipments List:");
            for (int i = 0; i < 3; i++)
            {
                dc[i].printShipmentDetails();
                Console.WriteLine("----------------");
            }

            Console.Write("\nSearch Tracking Code: ");
            string targetCode = Console.ReadLine();

            Shipment result = dc[targetCode];
            if (!string.IsNullOrWhiteSpace(result.TrackingCode))
            {
                result.printShipmentDetails();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }

            Console.WriteLine("\nStruct Copy Test:");
            DeliveryAddress a1 = new DeliveryAddress("Banha", "El-Galaa", 13511);
            DeliveryAddress a2 = a1;
            a2.city = "Cairo";

            Console.WriteLine("a1 City: " + a1.city);
            Console.WriteLine("a2 City: " + a2.city);

            #endregion
            #endregion




        }
    }
}

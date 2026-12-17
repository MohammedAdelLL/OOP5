namespace OOP5
{
    internal class Program
    {
        public static void ProcessPayment(PaymentMethod method, decimal amount)
        {
            if (method == null)
            {
                Console.WriteLine("Invalid payment method.");
                return;
            }

            bool success = method.Charge(amount);
            Console.WriteLine($"{method.GetType().Name} | Charge {amount}: {(success ? "Success" : "Failed")} | Remaining Balance: {method.Balance}");
        }

        static void Main(string[] args)
        {

            #region Theoretical Questions

            /*
             Q1 — Object Copying

              a) What happens when you assign one object variable to another object variable? Both variables hold the exact same reference (memory address) pointing to the same object on the heap. No data is duplicated—only the reference is copied.
              
              b) Does assigning one object to another create a new object? Explain. No. Assigning one reference-type variable to another (e.g., shipment2 = shipment1;) only copies the reference, not the object itself. Both shipment1 and shipment2 point to the same object in memory, so any modification made through one variable is visible through the other.
              
              c) What is the difference between copying an object and copying its reference?
              
              Copying a reference: Creates another variable pointing to the same existing object in memory (two references, one object).
              Copying an object: Allocates a new object in memory and duplicates the data from the original object into it (two separate objects).

             Q2 — Shallow Copy vs Deep Copy

              a) What is a Shallow Copy? A Shallow Copy creates a new object and copies all field values bit-by-bit (e.g., via MemberwiseClone()): value-type fields are copied by value, while reference-type fields have only their references copied.
              
              b) What is a Deep Copy? A Deep Copy creates a new object and also creates new, independent copies of all referenced objects inside it, so the original object and the copy share no mutable references.
              
              c) What happens to reference-type members when a Shallow Copy is created? Their references are copied as-is, meaning both the original object and the shallow copy point to the same inner reference-type object(s) in memory. Modifying a mutable reference-type member through one affects the other.
              
              d) What happens to reference-type members when a Deep Copy is created? New instances are created for the reference-type members, so the copied object and the original object each own independent nested objects.
              
              e) Give one situation where Deep Copy would be safer than Shallow Copy. When a Shipment contains a mutable reference-type DeliveryAddress object and you want to clone a shipment and change the cloned shipment's destination city (e.g., from Cairo to Giza) without accidentally altering the original shipment's address.
             
            Q3 — Static Members

              a) What is a static field, and how is it different from an instance field? A static field belongs to the class itself and has only a single shared copy in memory across all instances of that class. An instance field belongs to each individual object, so every object has its own separate copy.
             
              b) What is a static method? Can a static method directly access instance members? A static method belongs to the class rather than an object and is called using the class name (e.g., Shipment.GetTotalShipmentsCreated()). No, a static method cannot directly access instance members because it does not have a this reference to any specific instance (it must receive or create an object reference to access instance members).
             
              c) What is a static constructor, and when is it executed? A static constructor (static ClassName()) is a parameterless constructor used to initialize static data or perform one-time class-level setup. It is executed automatically by the CLR once per type, right before the first instance is created or any static member of the class is accessed, and it cannot be called manually.
             
              d) What is a static class? Can you create an object from a static class? A static class is a class declared with the static keyword that can only contain static members, cannot be inherited, and cannot inherit from other classes (except object). No, you cannot instantiate (create an object using new from) a static class.
             
            Q4 — Extension Methods

              a) What is an Extension Method? An Extension Method is a static method that enables you to "add" new methods to an existing type (class, struct, or interface) without modifying the original type's source code, recompiling it, or creating a derived type.
              
              b) What keyword must be used in the first parameter of an extension method? The this keyword (e.g., public static string GetSummary(this Shipment shipment)).
              
              c) Where must an extension method be declared? Inside a non-generic, top-level static class (and the method itself must be static).
              
              d) Can an extension method access private members of the class it extends? No. An extension method is still an external static method, so it can only access public members (or internal members if it is in the same assembly), never private members.

            Q5 — Partial Classes and Partial Methods

              a) What is a Partial Class? A Partial Class is a class whose definition is split across two or more source files using the partial keyword. At compile time, the C# compiler merges all parts into a single class.
              
              b) Why would a developer split one class into multiple files?
              
              To organize large classes by separating distinct responsibilities across files (e.g., Shipment.cs for core logic and Shipment.Tracking.cs for tracking logic).
              To allow multiple developers to work on different parts of the same class simultaneously without merge conflicts.
              To separate auto-generated code (such as UI designers or source generators) from hand-written code.
              
              c) What is a Partial Method? A Partial Method is a method declared with the partial keyword in one part of a partial class and optionally implemented in another part of the same partial class.
              
              d) What happens if a declared partial method has no implementation? For a standard void partial method without an access modifier, if no implementation is provided, the compiler completely removes both the method declaration and every call to it at compile time, resulting in no compile error and zero runtime overhead. (Note: in modern C#, if a partial method has an explicit access modifier like public or a non-void return type, an implementation is required.)
             */

            #endregion

            #region  Practical 
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80m, "Cairo", "Nasr City", 15);
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60m, "Giza", "Dokki", 22, 30m);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120m, "Alexandria", "Smouha", 5, "Germany", 100m);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Console.WriteLine();

            Shipment assignedShipment = standard;
            Console.WriteLine($"Original Shipment : {standard.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(standard, assignedShipment)}");

            Shipment copiedShipment = standard.CopyShipment();
            Console.WriteLine($"Copied Shipment   : {copiedShipment.TrackingCode}");
            Console.WriteLine($"Same Object (CopyShipment) : {ReferenceEquals(standard, copiedShipment)}");
            Console.WriteLine();

            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine();

            Shipment shallowCopy = standard.ShallowCopy();
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(standard, shallowCopy)}");
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallowCopy.Destination)}");
            Console.WriteLine();

            standard.Destination.City = "Cairo";

            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine();

            Shipment deepCopy = standard.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, deepCopy.Destination)}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();

            standard.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();

            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            Console.WriteLine();

            standard.UpdateTrackingStatus("Delivered");
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine();

            DeliveryCenter center = new DeliveryCenter("Delivery Center");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();
            center.PrintTrackingStatuses();

            DeliveryReport report = new DeliveryReport();
            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("Insurance");
            Console.WriteLine();
            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);

            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("ITrackable[] Polymorphism:");
            ITrackable[] trackableItems = { standard, express, international };
            foreach (ITrackable item in trackableItems)
            {
                report.PrintShipment(item);
            }

            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("IInsurable[] Polymorphism:");
            IInsurable[] insurableItems = { standard, express, international };
            foreach (IInsurable item in insurableItems)
            {
                report.PrintInsurance(item);
            }

            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
            #endregion

        }
    }
}

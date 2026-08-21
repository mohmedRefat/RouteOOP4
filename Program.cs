using RouteOOP3.Classes;
using RouteOOP3.Interfaces;
using RouteOOP3.Structs;


/*
    Q1
    Abstraction

    A
    Abstraction :hide complex implemention and shows only important info to the user 



    B
     because it help us to hide unessarcy details and focus only on important behavior on object , also makescode easier and maintainable

*/


/*
    Q2
    Abstract Classes vs Interfaces

     A
    Abstract Class : can contain fields, properties, methods, constructors and abstract method 
    A class can inherit from only one abstract class

    Interface : mainly defines a contract that the class must follow class can implement mulitple interfaces


    B
    when u need to enforce different classes to have the same behavior but not using inheritance



    C
    No, a class cann ot inherit from multiple abstract classes c# support only single class inheritance

    Yes, a class can implement multiple interfaces.



*/


class Program
{
    static void Main(string[] args)
    {
        // Create Delivery Center

        DeliveryCenter deliveryCenter =
            new DeliveryCenter();


        // Create Standard Shipment

        DeliveryAddress standardAddress =
            new DeliveryAddress(
                "Street One",
                "Damitte",
                10
            );


        StandardShipment standardShipment =
            new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                standardAddress
            );


        // Create Express Shipment

        DeliveryAddress expressAddress =
            new DeliveryAddress(
                "Street Two",
                "Cairo",
                20
            );


        ExpressShipment expressShipment =
            new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                expressAddress,
                30
            );


        // Create International Shipment

        DeliveryAddress internationalAddress =
            new DeliveryAddress(
                "Street Three",
                "Cairo",
                30
            );


        InternationalShipment internationalShipment =
            new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                internationalAddress,
                "Germany",
                100
            );


        // Add Shipments

        deliveryCenter.AddShipment(
            standardShipment
        );

        deliveryCenter.AddShipment(
            expressShipment
        );

        deliveryCenter.AddShipment(
            internationalShipment
        );


        // Print All Shipments

        Console.WriteLine("Delivery Center");
        Console.WriteLine("*************************");

        deliveryCenter.PrintAllShipments();


        // Print Tracking Status

        Console.WriteLine("Tracking Status");
        Console.WriteLine("*************************");

        deliveryCenter.PrintTrackingStatuses();


        // Print Insurance

        Console.WriteLine("Insurance");
        Console.WriteLine("*************************");


        // IInsurable array

        IInsurable[] insurableShipments =
        {
            standardShipment,
            expressShipment,
            internationalShipment
        };


        for (int i = 0;
             i < insurableShipments.Length;
             i++)
        {
            DeliveryReport.PrintInsurance(
                insurableShipments[i]
            );
        }


        // ITrackable array   interface poly

        Console.WriteLine("ITrackable Array");
        Console.WriteLine("*************************");


        ITrackable[] trackableShipments =
        {
            standardShipment,
            expressShipment,
            internationalShipment
        };


        for (int i = 0;
             i < trackableShipments.Length;
             i++)
        {
            DeliveryReport.PrintShipment(
                trackableShipments[i]
            );
        }


        Console.WriteLine(
            "Interface Polymorphism Demonstrated Successfully."
        );
    }
}
using System;
﻿// ============================================================================
// RIDE-SHARING SYSTEM - Demonstrating OOP Concepts in C#
// ============================================================================
// This code demonstrates:
// - Inheritance (IS-A relationships)
// - Composition (HAS-A relationships)
// - Abstract classes
// - Properties and encapsulation
// - Composition over inheritance principle
// ============================================================================


// Create riders
Rider rider = new("Rayhanul", "017XXXXXXXX", "rayhanul@example.com", "Dhaka", "4.5", "Toyota Prius", "XYZ-1234");
// Create passengers
Passenger passenger = new("John","018XXXXXXXX", "john@example.com", "Chittagong", "4.7", "O+");

Payment payment = new(rider, passenger, 25.50, "Credit Card");
Payment payment1 = new(rider, passenger, 15.75, "Mobile Payment");

PaymentManager paymentManager = new();
paymentManager.ProcessPayment(payment);
paymentManager.ProcessPayment(payment1);

rider.DisplayInfo();
passenger.DisplayInfo();


// Domain classes: Rider, Passenger, Payment
abstract class Person
{

    public Person(String name, string phoneNumber, string email, string currentLocation, string rating)
    {
        this.Name = name;
        Id = generateUniqueId();
        this.PhoneNumber = phoneNumber;
        this.Email = email;
        this.CurrentLocation = currentLocation;
        this.Rating = rating;
    }

    // Access modifiers, data types, methods
    public string Name {get; protected set;}
    public int Id {get; init;} // immutable after initialization
    public string PhoneNumber {get; set;}
    public string Email {get; set;}
    public string CurrentLocation {get; set;}
    public string Rating {get; set;}

    // Method to generate unique ID
    private int generateUniqueId()
    {
        Random random = new Random();
        return random.Next(1000, 9999); // Generates a random ID between 1000 and 9999
    }
}

class Rider : Person
{
    // Constructor
    public Rider(string name, string phoneNumber, string email, string currentLocation, string rating, string vehicleDetails, string licensePlate)  : base(name, phoneNumber, email, currentLocation, rating)
    {
        VehicleDetails = vehicleDetails;
        LicensePlate = licensePlate;
    }

    public string VehicleDetails { get; set;}
    public string LicensePlate { get; set;}

    public void DisplayInfo()
    {
        Console.WriteLine("Rider Name: " + this.Name + " Rider Id: " + this.Id + " Rider Phone: " + this.PhoneNumber +
" Rider Email: " + this.Email + " Rider Location: " + this.CurrentLocation + " Rider Rating: " + this.Rating);

    }
}

class Passenger : Person
{

    // Constructor
    public Passenger(string name, string phoneNumber, string email, string currentLocation, string rating, string bloodGroup)
        : base(name, phoneNumber, email, currentLocation, rating)
    {
        this.bloodGroup = bloodGroup;
    }
    public string bloodGroup { get; set;}


    // Method
    public void DisplayInfo()
    {
        Console.WriteLine("\nPassenger Name: " + this.Name + " Passenger Id: " + this.Id + " Passenger Phone: " + this.PhoneNumber +
" Passenger Email: " + this.Email + " Passenger Location: " + this.CurrentLocation + " Passenger Rating: " + this.Rating);
 
    }
}

class Payment
{
    public Payment(Rider rider, Passenger passenger, double amount, string paymentMethod)
    {
        this.Rider = rider;
        this.Passenger = passenger;
        this.Amount = amount;
        this.PaymentMethod = paymentMethod;
    }

    // Properties - demonstrating composition

    public Rider Rider { get; set; } // Has-a rider
    public int  RiderId { get; set; }
    public Passenger Passenger { get; set; } // Has-a passenger
    public int PassengerId { get; set; }
    public double Amount { get; set; }
    public string PaymentMethod { get; set; }
    

    // Method 
    public void DisplayPaymentInfo()
    {
        Console.WriteLine("\nPayment Info: Rider " + this.Rider.Name + " (ID: " + this.Rider.Id + ") paid Passenger " + this.Passenger.Name + " (ID: " + this.Passenger.Id + ") an amount of $" + this.Amount + " via " + this.PaymentMethod);
    }

}

// Helper class to manage payments
// Demonstrates: No composition, no inheritance - just helper methods
class PaymentManager // no composition, no inheritance
{
    public void ProcessPayment(Payment payment)  // Method injection
    {
        // Mobile Payment processing logic
        // Creadit Card processing logic
        Console.WriteLine("\nProcessing payment of $" + payment.Amount + " from Rider " + payment.Rider.Name + " to Passenger " + payment.Passenger.Name + " via " + payment.PaymentMethod);
        // Here you can add more complex logic like interacting with a payment gateway
    }

    public void validatePayment(Payment payment)
    {
        // Logic to validate payment
        Console.WriteLine("\nValidating payment of $" + payment.Amount + " from Rider " + payment.Rider.Name + " to Passenger " + payment.Passenger.Name);
        // Here you can add more complex logic like checking account balances, fraud detection, etc.
    }
}






//--- Example to prove inheritance does't work always ---
// Compoisition over Inheritance
class Human
{
    string Name;
}

class Teacher : Human
{
    public LateSchoolManger lateSchoolManger = new LateSchoolManger();

    public void StayLateInSchool()
    {
        lateSchoolManger.StayLateInSchool();
    }
    string Subject;
}
class Student : Human
{
    string Roll;
}

class BlackStudent : Student
{
    public LateSchoolManger lateSchoolManger = new LateSchoolManger();

    public void StayLateInSchool()
    {
        lateSchoolManger.StayLateInSchool();
    }
}

class WhiteStudent : Student{}

// Helper Class 

class LateSchoolManger
{
    public void StayLateInSchool(){}
}
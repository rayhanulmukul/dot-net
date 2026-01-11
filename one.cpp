using System;
using System.Collections.Generic;

// ============================================
// S - SINGLE RESPONSIBILITY PRINCIPLE (SRP)
// ============================================
// "A class should have only ONE reason to change"
// Each class should do ONE thing well

// ❌ BAD - Multiple responsibilities
class BadUser
{
    public string Name { get; set; }
    public string Email { get; set; }
    
    // Responsibility 1: User data
    public void SetUserData(string name, string email)
    {
        Name = name;
        Email = email;
    }
    
    // Responsibility 2: Database operations ❌
    public void SaveToDatabase()
    {
        Console.WriteLine("Saving to database...");
    }
    
    // Responsibility 3: Email operations ❌
    public void SendEmail()
    {
        Console.WriteLine("Sending email...");
    }
    
    // TOO MANY RESPONSIBILITIES! Hard to maintain!
}

// ✅ GOOD - Single responsibility per class
class User
{
    public string Name { get; set; }
    public string Email { get; set; }
}

class UserRepository
{
    public void Save(User user)
    {
        Console.WriteLine($"✅ Saving {user.Name} to database");
    }
}

class EmailService
{
    public void SendWelcomeEmail(User user)
    {
        Console.WriteLine($"✅ Sending welcome email to {user.Email}");
    }
}


// ============================================
// O - OPEN/CLOSED PRINCIPLE (OCP)
// ============================================
// "Open for extension, closed for modification"
// Add new features WITHOUT changing existing code

// ❌ BAD - Need to modify class for each new shape
class BadAreaCalculator
{
    public double CalculateArea(object shape)
    {
        if (shape is Circle)
        {
            Circle circle = (Circle)shape;
            return 3.14 * circle.Radius * circle.Radius;
        }
        else if (shape is Rectangle)
        {
            Rectangle rect = (Rectangle)shape;
            return rect.Width * rect.Height;
        }
        // Need to modify this method for each new shape! ❌
        
        return 0;
    }
}

// ✅ GOOD - Open for extension, closed for modification
abstract class Shape
{
    public abstract double CalculateArea();
}

class Circle : Shape
{
    public double Radius { get; set; }
    
    public override double CalculateArea()
    {
        return 3.14 * Radius * Radius;
    }
}

class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }
    
    public override double CalculateArea()
    {
        return Width * Height;
    }
}

class Triangle : Shape  // ✅ Added NEW shape without changing existing code!
{
    public double Base { get; set; }
    public double Height { get; set; }
    
    public override double CalculateArea()
    {
        return 0.5 * Base * Height;
    }
}

class AreaCalculator
{
    public double Calculate(Shape shape)
    {
        return shape.CalculateArea();  // No modification needed for new shapes!
    }
}


// ============================================
// L - LISKOV SUBSTITUTION PRINCIPLE (LSP)
// ============================================
// "Derived classes must be substitutable for their base classes"
// Child classes should work anywhere parent class works

// ❌ BAD - Bird can't fly, breaks substitution
class Bird
{
    public virtual void Fly()
    {
        Console.WriteLine("Flying...");
    }
}

class Penguin : Bird
{
    public override void Fly()
    {
        throw new Exception("Penguins can't fly!"); // ❌ Breaks LSP!
    }
}

// ✅ GOOD - Proper hierarchy
abstract class BirdBase
{
    public abstract void Move();
}

class FlyingBird : BirdBase
{
    public override void Move()
    {
        Console.WriteLine("✅ Flying through the air");
    }
}

class Sparrow : FlyingBird { }

class SwimmingBird : BirdBase
{
    public override void Move()
    {
        Console.WriteLine("✅ Swimming in water");
    }
}

class PenguinGood : SwimmingBird { }

// Now all birds can be substituted for BirdBase without breaking!


// ============================================
// I - INTERFACE SEGREGATION PRINCIPLE (ISP)
// ============================================
// "Don't force classes to implement methods they don't use"
// Many specific interfaces > One general interface

// ❌ BAD - Fat interface forces unnecessary implementation
interface IBadWorker
{
    void Work();
    void Eat();
    void Sleep();
}

class Human : IBadWorker
{
    public void Work() { Console.WriteLine("Working..."); }
    public void Eat() { Console.WriteLine("Eating..."); }
    public void Sleep() { Console.WriteLine("Sleeping..."); }
}

class Robot : IBadWorker
{
    public void Work() { Console.WriteLine("Working..."); }
    public void Eat() { }      // ❌ Robot doesn't eat!
    public void Sleep() { }    // ❌ Robot doesn't sleep!
}

// ✅ GOOD - Segregated interfaces
interface IWorkable
{
    void Work();
}

interface IEatable
{
    void Eat();
}

interface ISleepable
{
    void Sleep();
}

class HumanWorker : IWorkable, IEatable, ISleepable
{
    public void Work() { Console.WriteLine("✅ Human working"); }
    public void Eat() { Console.WriteLine("✅ Human eating"); }
    public void Sleep() { Console.WriteLine("✅ Human sleeping"); }
}

class RobotWorker : IWorkable  // ✅ Only implements what it needs!
{
    public void Work() { Console.WriteLine("✅ Robot working 24/7"); }
}


// ============================================
// D - DEPENDENCY INVERSION PRINCIPLE (DIP)
// ============================================
// "Depend on abstractions, not on concrete classes"
// High-level modules shouldn't depend on low-level modules

// ❌ BAD - Direct dependency on concrete class
class MySQLDatabase
{
    public void Save(string data)
    {
        Console.WriteLine("Saving to MySQL: " + data);
    }
}

class BadUserService
{
    private MySQLDatabase database = new MySQLDatabase();  // ❌ Tight coupling!
    
    public void SaveUser(string name)
    {
        database.Save(name);
        // Hard to test, hard to change database type
    }
}

// ✅ GOOD - Depend on abstraction
interface IDatabase
{
    void Save(string data);
}

class MySQLDatabaseGood : IDatabase
{
    public void Save(string data)
    {
        Console.WriteLine("✅ Saving to MySQL: " + data);
    }
}

class MongoDatabase : IDatabase
{
    public void Save(string data)
    {
        Console.WriteLine("✅ Saving to MongoDB: " + data);
    }
}

class UserService
{
    private IDatabase database;  // ✅ Depends on abstraction!
    
    public UserService(IDatabase db)  // Dependency injection
    {
        database = db;
    }
    
    public void SaveUser(string name)
    {
        database.Save(name);
        // Easy to test, easy to switch databases!
    }
}
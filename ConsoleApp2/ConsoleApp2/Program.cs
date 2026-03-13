//Assignemnt 1


//Part 1
// Q1: Explain with code example how class and struct behave differently
// using System;

// class PersonClass
// {
//     public string Name;
// }

// struct PersonStruct
// {
//     public string Name;
// }

// class Program
// {
//     static void Main()
//     {
//         // Class example
//         PersonClass p1 = new PersonClass();
//         p1.Name = "Alice";

//         PersonClass p2 = p1;
//         p2.Name = "Bob";

//         Console.WriteLine(p1.Name); // Output: Bob

//         // Struct example
//         PersonStruct s1 = new PersonStruct();
//         s1.Name = "Alice";

//         PersonStruct s2 = s1;
//         s2.Name = "Bob";

//         Console.WriteLine(s1.Name); // Output: Alice
//     }
// }


//Q2: Explain the difference between public and private access modifiers with an example
// public is accessible from anywhere
// private is accessible only inside the same class

// class BankAccount
// {
//     public string Owner;
//     private double Balance;

//     public void Deposit(double amount)
//     {
//         Balance += amount;
//     }

//     public void ShowBalance()
//     {
//         Console.WriteLine(Balance);
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         BankAccount account = new BankAccount();
//         account.Owner = "John";
//         account.Deposit(1000);

//         // account.Balance = 500; ❌ Not allowed (private)

//         account.ShowBalance();
//     }
// }

//Q3: Describe the steps to create and use a class library in Visual Studio
// Steps to create a class library
// 	1.	Open Visual Studio.
// 	2.	Click Create a new project.
// 	3.	Select Class Library (.NET).
// 	4.	Enter the project name.
// 	5.	Click Create.
// 	6.	Write your reusable classes inside the library.

// Using the class library
// 	1.	Right-click your Console Application project.
// 	2.	Select Add → Project Reference.
// 	3.	Choose the Class Library project.
// 	4.	Import the namespace.

// Q4: What is a class library? Why do we use class libraries?
// A Class Library is a collection of reusable classes, methods, and components compiled into a DLL file that can be used by multiple applications.
// we use class libraries for code reusability, Better Organization, Easier Maintenance, and Team Collaboration



//Part 2
// public enum TicketType
// {
//     Standard,
//     VIP,
//     IMAX
// }
// public struct Seat
// {
//     public char Row;
//     public int Number;

//     public Seat(char row, int number)
//     {
//         Row = row;
//         Number = number;
//     }
// }


// public class Ticket
// {
//     public string MovieName;
//     public TicketType Type;
//     public Seat Seat;

//     private double Price;

//     public Ticket(string movieName, TicketType type, Seat seat, double price)
//     {
//         MovieName = movieName;
//         Type = type;
//         Seat = seat;
//         Price = price;
//     }

//     public Ticket(string movieName)
//         : this(movieName, TicketType.Standard, new Seat('A', 1), 50)
//     {
//     }

//     public double CalcTotal(double taxPercent)
//     {
//         return Price + (Price * taxPercent / 100);
//     }

//     public void ApplyDiscount(ref double discountAmount)
//     {
//         if (discountAmount > 0 && discountAmount <= Price)
//         {
//             Price -= discountAmount;
//             discountAmount = 0;
//         }
//     }

//     public void PrintTicket()
//     {
//         Console.WriteLine("Movie : " + MovieName);
//         Console.WriteLine("Type : " + Type);
//         Console.WriteLine("Seat : " + Seat.Row + Seat.Number);
//         Console.WriteLine("Price : " + Price.ToString("F2"));
//     }
// }


// class Program
// {
//     static void Main()
//     {
//         Console.Write("Enter Movie Name: ");
//         string movie = Console.ReadLine();

//         Console.Write("Enter Ticket Type (0 = Standard, 1 = VIP , 2 = IMAX ): ");
//         int typeInput = int.Parse(Console.ReadLine());

//         Console.Write("Enter Seat Row (A, B, C...): ");
//         char row = char.Parse(Console.ReadLine());

//         Console.Write("Enter Seat Number: ");
//         int number = int.Parse(Console.ReadLine());

//         Console.Write("Enter Price: ");
//         double price = double.Parse(Console.ReadLine());

//         Console.Write("Enter Discount Amount: ");
//         double discount = double.Parse(Console.ReadLine());

//         TicketType type = (TicketType)typeInput;
//         Seat seat = new Seat(row, number);

//         Ticket ticket = new Ticket(movie, type, seat, price);

//         Console.WriteLine("\n===== Ticket Info =====");
//         ticket.PrintTicket();

//         double total = ticket.CalcTotal(14);
//         Console.WriteLine("Total (14% tax) : " + total.ToString("F2"));

//         Console.WriteLine("\n==== After Discount ====");

//         Console.WriteLine("Discount Before : " + discount.ToString("F2"));

//         ticket.ApplyDiscount(ref discount);

//         Console.WriteLine("Discount After : " + discount.ToString("F2"));

//         ticket.PrintTicket();

//         total = ticket.CalcTotal(14);
//         Console.WriteLine("Total (14% tax) : " + total.ToString("F2"));
//     }
// }






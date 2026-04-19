using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter your name:");
            string name = Console.ReadLine();

            Console.WriteLine("Your name is: " + name);
            Console.WriteLine("--------------------------");

            
            int age = 24;               
            double price = 15.99;        
            char grade = 'A';        
            bool isLoggedIn = true;     
            string address = "Amman"; 
            float temperature = 25.5f;     

            // diaplay data  
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Price: " + price);
            Console.WriteLine("Grade: " + grade);
            Console.WriteLine("Is Logged In: " + isLoggedIn);
            Console.WriteLine("Address: " + address);
            Console.WriteLine("Temperature: " + temperature); 


        }
    }
}

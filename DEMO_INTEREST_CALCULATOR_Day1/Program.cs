using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Speech.Synthesis;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;

namespace DEMO_INTEREST_CALCULATOR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("HERE THE GOAL IS TO WORK WITH NUMERIC TYPES AND MATH FORMULAE");
            //Console.WriteLine("Enter the Priciple Amount");
            //double principle = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter Rate of Interest");
            //double rate = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter The time in Years");
            //double time = Convert.ToDouble(Console.ReadLine());
            //double interest = (principle * rate * time) / 100;
            //Console.WriteLine($"rate of interest = {interest}");


            // Text to Speach converter
            SpeechSynthesizer synthesizer = new SpeechSynthesizer();
            Console.WriteLine("Write string you want for speech");
            string text = Console.ReadLine();
            synthesizer.Speak(text);
            //changing the voice pace of speechsynthesizer
            
      
            Person p1 = new Person();// Creating an instanse of a Person
            p1.name = "Parth";
        }
        public class Person
        {
            public string name;
        }
    }
}

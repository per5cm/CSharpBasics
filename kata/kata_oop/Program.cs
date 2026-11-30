using System;
using kata_oop.Library;

namespace kata_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            Parcel a = new Parcel("1", 20, "builder street");

            
            
            a.Reroute("Hogwarts Str.");
            
            Console.WriteLine(a.Describe());
        }
    }
}
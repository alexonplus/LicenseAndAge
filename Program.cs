namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How old are you?"); 

            int age = int.Parse(Console.ReadLine()!); // asking age 

            Console.WriteLine("Do you have a driver's license?");

           string   driverslic = Console.ReadLine()!;    //asking  yes or no

            if (driverslic =="yes" && age > 18) // && its must to be both true.

                Console.WriteLine("You can drive a car");

            else
                Console.WriteLine("No you can't drive a car"); 
        }
    }
}

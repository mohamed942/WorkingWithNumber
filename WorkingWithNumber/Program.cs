using System.Numerics;
namespace WorkingWithNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Working with large integers:");
            Console.WriteLine("-----------------------------------");
            ulong big = ulong.MaxValue;
            Console.WriteLine($"{big,40:N0}");

            BigInteger bigger = BigInteger.Parse("123456789012345678901234567890");
            Console.WriteLine($"{bigger,40:N0}");

            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Working with complex numbers:");

            var c1 = new Complex(real: 4, imaginary: 5);
            var c2 = new Complex(real: 5, imaginary: 5);
            var c3 = c1+c2;

            // output using default ToString implementation
            Console.WriteLine($"{c1} added to {c2} is {c3}");
            // output using custom format
            Console.WriteLine("{0} + {1}i added to {2} + {3}i is {4} + {5}i",
             c1.Real, c1.Imaginary,
             c2.Real, c2.Imaginary,
             c3.Real, c3.Imaginary);

            Console.WriteLine("-----------------------------------");

            Console.WriteLine("Working with Rondom numbers:");
            Random r = Random.Shared;

            var x1 = r.Next(1, 7);
            var x2 = r.NextDouble();

            byte[] arryOfBytes = new byte[256];
            r.NextBytes(arryOfBytes);
            
            Console.ReadKey();

        }
    }
}

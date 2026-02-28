using System; 
using MathLibrary; 
 
namespace MathLibraryDemo 
{ 
    class Program 
    { 
        static void Main(string[] args) 
        { 
            Console.WriteLine("=== Демонстрация MathLibrary ==="); 
            Console.WriteLine(); 
            Console.WriteLine("1. Возведение в степень:"); 
            Console.WriteLine("   2^3 = " + MathOperations.Power(2, 3)); 
            Console.WriteLine("   5^2 = " + MathOperations.Power(5, 2)); 
            Console.WriteLine(); 
            Console.WriteLine("2. Факториал:"); 
            Console.WriteLine("   5! = " + MathOperations.Factorial(5)); 
            Console.WriteLine("   7! = " + MathOperations.Factorial(7)); 
            Console.WriteLine(); 
            Console.WriteLine("3. Решение квадратных уравнений:"); 
            double[] roots1 = MathOperations.SolveQuadratic(1, -3, 2); 
            Console.WriteLine("   x^2 - 3x + 2 = 0: [" + string.Join(", ", roots1) + "]"); 
            double[] roots2 = MathOperations.SolveQuadratic(1, 2, 1); 
            Console.WriteLine("   x^2 + 2x + 1 = 0: [" + string.Join(", ", roots2) + "]"); 
            double[] roots3 = MathOperations.SolveQuadratic(1, 0, 1); 
            Console.WriteLine("   x^2 + 1 = 0: [" + string.Join(", ", roots3) + "]"); 
            Console.WriteLine(); 
            Console.WriteLine("Нажмите любую клавишу для выхода..."); 
            Console.ReadKey(); 
        } 
    } 
} 

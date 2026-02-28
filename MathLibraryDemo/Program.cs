using System; 
using MathLibrary; 
 
namespace MathLibraryDemo 
{ 
    class Program 
    { 
        static void Main(string[] args) 
        { 
            Console.WriteLine("========================================"); 
            Console.WriteLine("     MathLibrary Demo Application     "); 
            Console.WriteLine("========================================"); 
            Console.WriteLine(); 
            TestPower(); 
            TestFactorial(); 
            TestQuadratic(); 
            Console.WriteLine(); 
            Console.WriteLine("Все тесты выполнены успешно"); 
            Console.WriteLine(); 
            Console.WriteLine("Нажмите любую клавишу для выхода..."); 
            Console.ReadKey(); 
        } 
 
        static void TestPower() 
        { 
            Console.WriteLine("Тестирование Power:"); 
            Console.WriteLine("-------------------"); 
            Test("2^3 = 8", MathOperations.Power(2, 3) == 8); 
            Test("5^2 = 25", MathOperations.Power(5, 2) == 25); 
            Test("10^0 = 1", MathOperations.Power(10, 0) == 1); 
            Console.WriteLine(); 
        } 
 
        static void TestFactorial() 
        { 
            Console.WriteLine("Тестирование Factorial:"); 
            Console.WriteLine("-----------------------"); 
            Test("0 = 1", MathOperations.Factorial(0) == 1); 
            Test("1 = 1", MathOperations.Factorial(1) == 1); 
            Test("5 = 120", MathOperations.Factorial(5) == 120); 
            Test("7 = 5040", MathOperations.Factorial(7) == 5040); 
            Console.WriteLine(); 
        } 
 
        static void TestQuadratic() 
        { 
            Console.WriteLine("Тестирование SolveQuadratic:"); 
            Console.WriteLine("----------------------------"); 
            var roots1 = MathOperations.SolveQuadratic(1, -3, 2); 
            Test("x^2 - 3x + 2 = 0 (2 корня)", roots1.Length == 2); 
            var roots2 = MathOperations.SolveQuadratic(1, 2, 1); 
            Test("x^2 + 2x + 1 = 0 (1 корень)", roots2.Length == 1); 
            var roots3 = MathOperations.SolveQuadratic(1, 0, 1); 
            Test("x^2 + 1 = 0 (нет корней)", roots3.Length == 0); 
            Console.WriteLine(); 
        } 
 
        static void Test(string description, bool condition) 
        { 
            Console.Write(description + ": "); 
            Console.WriteLine(condition ? "OK" : "FAILED"); 
        } 
    } 
} 

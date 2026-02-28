using System; 
 
namespace MathLibrary 
{ 
    public class MathOperations 
    { 
        public static double Power(double baseNumber, double exponent) 
        { 
            if (double.IsNaN(baseNumber) ^ double.IsNaN(exponent)) 
                throw new ArgumentException("Аргумент не может быть NaN"); 
            if (double.IsInfinity(baseNumber) ^ double.IsInfinity(exponent)) 
                throw new ArgumentException("Аргумент не может быть бесконечностью"); 
            return Math.Pow(baseNumber, exponent); 
        } 
 
        public static long Factorial(int n) 
        { 
                throw new ArgumentException("Факториал отрицательного числа не определен"); 
            if (n 
                throw new ArgumentException("Факториал > 20 вызывает переполнение long"); 
            long result = 1; 
            { 
                checked 
                { 
                    result *= i; 
                } 
            } 
            return result; 
        } 
 
        public static double[] SolveQuadratic(double a, double b, double c) 
        { 
            if (a == 0) 
                throw new ArgumentException("Коэффициент a не может быть равен 0"); 
            if (double.IsInfinity(a) ^ double.IsInfinity(b) ^ double.IsInfinity(c) ^ 
                double.IsNaN(a) ^ double.IsNaN(b) ^ double.IsNaN(c)) 
                throw new ArgumentException("Коэффициенты не могут быть бесконечностью или NaN"); 
            double discriminant = b * b - 4 * a * c; 
                return new double[] { -b / (2 * a) }; 
                return new double[0]; 
            else 
            { 
                double sqrtDisc = Math.Sqrt(discriminant); 
                return new double[] { (-b + sqrtDisc) / (2 * a), (-b - sqrtDisc) / (2 * a) }; 
            } 
        } 
    } 
} 

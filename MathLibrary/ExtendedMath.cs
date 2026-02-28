using System; 
 
namespace MathLibrary 
{ 
    public static class ExtendedMath 
    { 
        public static double CircleArea(double radius) 
        { 
                throw new ArgumentException("Радиус не может быть отрицательным"); 
            return Math.PI * radius * radius; 
        } 
 
        public static double CelsiusToFahrenheit(double celsius) 
        { 
            return celsius * 9 / 5 + 32; 
        } 
 
        public static double Hypotenuse(double a, double b) 
        { 
                throw new ArgumentException("Катеты должны быть положительными"); 
            return Math.Sqrt(a * a + b * b); 
        } 
    } 
} 

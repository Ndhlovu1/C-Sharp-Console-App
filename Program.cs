using System.Drawing;
using Pastel;
using System;

//Console.WriteLine("The result is: ".Pastel(Color.Green));


public class Program
{


    public static double DivideNumbers(int numerator, int denominator)
    {
        
        if (denominator == 0)
        {
            Console.WriteLine("Error: Division by zero attempted.".Pastel(Color.Red));
            return -double.NaN; // Indicate an error
        }

        int result = numerator / denominator;
        return result;
    }

    //Average of an array Calculation
    public static double CalculateAverage(int[] numbers)
    {

        if (numbers.Length == 0)
        {
            Console.WriteLine("Error: Cannot calculate average of an empty array.".Pastel(Color.Red));
            return -double.NaN; // Indicate an error
        }

        int sum = 0;
        for (int i=0; i<numbers.Length; i++)
        {
            sum += numbers[i];
        }

        return sum / numbers.Length;
    }

    //method to calculate the final price after a discount
    public static double ApplyDiscount(double price, double discountPercentage)
    {
        double discountAmount = price * (discountPercentage / 100);
        double finalPrice = price - discountAmount;
        return finalPrice;
    }

    public static int FindMax(int[] numbers)
    {
        int max= int.MinValue;

        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];     
                Console.WriteLine($"New max found: {max}".Pastel(Color.Green));           
            }
        }

        return max;

    }

    public static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!".Pastel(Color.Cyan));
        double result = DivideNumbers(10, 0);
        Console.WriteLine($"The result is: {result}".Pastel(Color.Green));
        
        Console.WriteLine("\nCalculating average...".Pastel(Color.Yellow));
        int[] numbers = {10,12,12,13,15}; //Emmpty array to test edge case
        double ave = CalculateAverage(numbers);
        Console.WriteLine($"The average is: {ave}".Pastel(Color.Magenta));

        Console.WriteLine("\nApplying discount...".Pastel(Color.Blue));
        double finalPrice = ApplyDiscount(1000, 15);
        Console.WriteLine($"The final price after discount is: {finalPrice}".Pastel(Color.Green));

        Console.WriteLine("\nFinding maximum...".Pastel(Color.Orange));
        int[] myNumbers = { -5, -10, -3, -8, -2 };
        Console.WriteLine($"The maximum number is: {FindMax(myNumbers)}".Pastel(Color.Purple));




    }
}
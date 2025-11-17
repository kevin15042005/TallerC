using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BadCalc_VeryBad
{
    public static class Operations
    {
        private const double EPSILON = 1e-7;
        private static double convertToDouble(string value)
        {
            double res = 0;
            try
            {
                res = Convert.ToDouble(value.Replace('.', ','));
            }
            catch
            {
                res = 0;
                Console.WriteLine("Enter a whole number or decimal number!");
            }
            return res;
        }
        public static double AddTwoNumbers(string valueA, string valueB)
        {
            return convertToDouble(valueA) + convertToDouble(valueB);
        }
        public static double SubtractTwoNumbers(string valueA, string valueB)
        {
            return convertToDouble(valueA) - convertToDouble(valueB);
        }
        public static double MultiplyTwoNumbers(string valueA, string valueB)
        {
            return convertToDouble(valueA) * convertToDouble(valueB);
        }
        public static double DivideTwoNumbers(string valueA, string valueB)
        {
            double value1 = convertToDouble(valueA);
            double value2 = convertToDouble(valueB);
            double divisor = Math.Abs(value2) < EPSILON ? EPSILON : value2;
            return value1 / divisor;
        }
        public static double Pow(string valueA, string valueB)
        {
            double value1 = convertToDouble(valueA);
            double value2 = convertToDouble(valueB);
            double value3 = 1;
            int iterator = (int)value2;
            while (iterator > 0) { value3 *= value1; iterator--; }
            return value3;
        }
        public static double Module(string valueA, string valueB)
        {
            return convertToDouble(valueA) % convertToDouble(valueB);
        }
        public static double TrySqrt(string value)
        {
            double value1 = convertToDouble(value);
            double value2 = value1;
            int iterator = 0;
            while (Math.Abs(value1 * value1 - value2) > 0.0001 && iterator < 100000)
            {
                value1 = (value1 + value2 / value1) / 2.0;
                iterator++;
            }
            return value1;
        }
        public static string operationToString(string operation)
        {
            switch (operation)
            {
                case "1":
                    return "+";
                case "2":
                    return "-";
                case "3":
                    return "*";
                case "4":
                    return "/";
                case "5":
                    return "^";
                case "6":
                    return "%";
                case "7":
                    return "√";
                default:
                    return "?";
            }
        }
    }
}

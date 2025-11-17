using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using static Calculator.Calculater;

namespace Calculator
{
    internal class Calculater
    {
        public double Calculate(double firstNumber, double secondNumber, string operatorString)
        {
            switch (operatorString)
            {
                case "+": return firstNumber + secondNumber;
                case "-": return firstNumber - secondNumber;
                case "×": return firstNumber * secondNumber;
                case "÷":
                    if (secondNumber == 0)
                    {
                        throw new DivideByZeroException();
                    }

                    return firstNumber / secondNumber;

                case "^": return Pow(firstNumber, secondNumber);
                case "mod": return Mod(firstNumber, secondNumber);

                default: throw new ArgumentException($"{operatorString} не верно указанное значение");
            }
        }

        public double CalculatePercent(double firstNumber, double secondNumber, string lastOperator)
        {
            switch (lastOperator)
            {
                case "+": return firstNumber + (firstNumber * (secondNumber / 100));
                case "-": return firstNumber - (firstNumber * (secondNumber / 100));
                case "×": return firstNumber * (secondNumber / 100);
                case "÷": return firstNumber / (secondNumber / 100);
                default: return firstNumber * (secondNumber / 100); 
            }
        }

        public double OneDivideOfNumber (double number) => 1 / number;
        public double PowNumber (double number) => Math.Pow(number, 2);
        public double SqrtNumber (double number) => Math.Sqrt(number);

        #region Trigonometry
        public double Sin(double number) => Math.Sin((number) * Math.PI/180);
        public double Cos(double number) => Math.Cos((number) * Math.PI / 180);
        public double Tan(double number) => Math.Tan((number) * Math.PI / 180);

        public double Asin(double number) => Math.Asin((number) * Math.PI / 180);
        public double Acos(double number) => Math.Acos((number) * Math.PI / 180);
        public double Atan(double number) => Math.Atan((number) * Math.PI / 180);

        public double Sec(double number)
        {
            double cosValue = Cos((number) * Math.PI / 180);
            if (cosValue == 0)
            {
                throw new DivideByZeroException("Cannot calculate secant of a value where cosine is zero.");
            }
            return 1 / cosValue;
        }

        public double Csc(double number)
        {
            double sinValue = Sin((number) * Math.PI / 180);
            if (sinValue == 0)
            {
                throw new DivideByZeroException("Cannot calculate cosecant of a value where sine is zero.");
            }
            return 1 / sinValue;
        }

        public double Cot(double number)
        {
            double tanValue = Tan((number) * Math.PI / 180);
            if (tanValue == 0)
            {
                throw new DivideByZeroException("Cannot calculate cotangent of a value where tangent is zero.");
            }
            return 1 / tanValue;
        }

        public double Acsc(double number)
        {
            if (number < -1 && number > 1)
            {
                throw new ArgumentException("Invalid input. Arcosecant is defined for values less than or equal to -1 and greater than or equal to 1.");
            }
            return Math.Asin(1 / number);
        }

        public double Asec(double number)
        {
            if (number < -1 && number > 1)
            {
                throw new ArgumentException("Invalid input. Arcsecant is defined for values less than or equal to -1 and greater than or equal to 1.");
            }
            return Math.Acos(1 / number);
        }

        public double Acot(double number) => Math.Atan(1 / number);
        #endregion
        public double Log(double number) => Math.Log10(number); 
        public double Ln(double number) => Math.Log(number); 
        public double Exp(double number) => Math.Exp(number);
        public double Pow(double number, double power) => Math.Pow(number, power);
        public double Sqrt(double number) => Math.Sqrt(number);
        public double Square(double number) => number * number;
        public double Reciprocal(double number) => 1 / number;
        public double Abs(double number) => Math.Abs(number);
        public double Mod(double number, double modulus) => number % modulus;
        public double Factorial(double number)
        {
            if (number < 0) throw new ArgumentException("Число было меньше 0");
            if (number == 0) return 1;
            double result = 1;
            for (int i = 1; i <= number; i++)
            {
                result *= i;
            }
            return result;
        }

        public double Dms (double number)
        {
            double temp;
            double degrees = Math.Truncate(number);
            temp = (number - degrees) * 60;
            double minutes = Math.Truncate(temp);
            double seconds = Math.Round((temp - minutes) * 60);
            return Convert.ToDouble($"{degrees},{minutes}{seconds}");
        }
        public double TenPower(double number) => Math.Pow(10, number);
        public double Floor(double number) => Math.Floor(number);
        public double Ceil(double number) => Math.Ceiling(number);
        public double Rand()
        {
            Random random = new Random();
            return random.NextDouble();
        }
        public double Pi => Math.PI;
        public double E => Math.E;


    }
}

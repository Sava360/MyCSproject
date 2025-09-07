using System;

namespace Lab_1
{
    class Program
    {
         static void Main()
        {
            try
            {
                // Задание 1
                Console.WriteLine("---------- Задание 1 ----------");
                int x1 = GetIntegerInput("Введите x: ");
                
                double f = CalculateF(x1);
                double g = CalculateG(x1);
                Console.WriteLine($"f = {f:F6}      g = {g:F6}");
                
                // Задание 2
                Console.WriteLine("---------- Задание 2 ----------");
                double x2 = GetPositiveDoubleInput("Введите положительное вещественное число: ");
                
                int d = GetFirstFractionDigit(x2);
                Console.WriteLine($"Число: {x2}");
                Console.WriteLine($"Первая цифра дробной части: {d}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("\nПрограмма завершена. Нажмите любую клавишу...");
                Console.ReadKey();
            }
        }
        
        // Новые вспомогательные методы для ввода
        static int GetIntegerInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                    return result;
                Console.WriteLine("Ошибка! Введите целое число.");
            }
        }
        
        static double GetPositiveDoubleInput(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double result))
                {
                    if (result >= 0)
                        return result;
                    Console.WriteLine("Ошибка! Число должно быть положительным.");
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите число.");
                }
            }
        }

        //Вспомоательные фуекции для задания 1
        static double CalculateF(int x)
        {
            try
            {
                // f = 1 - x^7 + sin(x) - ln|1 + x|
                double x7 = Math.Pow(x, 7);
                double sinX = Math.Sin(x);
                double absValue = Math.Abs(1 + x);

                if (absValue <= 0)
                    throw new ArgumentException("Логарифм не определен для неположительных чисел");

                double logValue = Math.Log(absValue);

                return 1 - x7 + sinX - logValue;
            }
            catch (OverflowException)
            {
                throw new ArgumentException("Переполнение при вычислении x⁷");
            }
        }

        static double CalculateG(int x)
        {
            try
            {
                // g = 3x - sqrt(3.7x) + e^(x+5)
                if (3.7 * x < 0)
                    throw new ArgumentException("Корень из отрицательного числа не определен");

                double sqrtValue = Math.Sqrt(3.7 * x);
                double expValue = Math.Exp(x + 5);

                return 3 * x - sqrtValue + expValue;
            }
            catch (OverflowException)
            {
                throw new ArgumentException("Переполнение при вычислении экспоненты");
            }
        }
        
        //Вспомоательные фуекции для задания 1
         static int GetFirstFractionDigit(double x)
{
    // Преобразуем число в строку с использованием инвариантной культуры
    string numberStr = x.ToString(System.Globalization.CultureInfo.InvariantCulture);
    
    // Ищем точку или запятую (зависит от культурных настроек)
    int decimalIndex = numberStr.IndexOf('.');
    if (decimalIndex == -1)
        decimalIndex = numberStr.IndexOf(',');
    
    // Если разделителя нет или он в конце строки - дробной части нет
    if (decimalIndex == -1 || decimalIndex == numberStr.Length - 1)
        return 0;
    
    // Возвращаем первую цифру после разделителя
    char firstDigitChar = numberStr[decimalIndex + 1];
    return int.Parse(firstDigitChar.ToString());
}
    }
}
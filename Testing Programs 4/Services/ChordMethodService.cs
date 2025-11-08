using System;
using ChordMethodTesting.Models;

namespace ChordMethodTesting.Services
{
    public interface IChordMethodService
    {
        (double result, int iterations, string error) Solve(
            double a, double b, double epsilon, int maxIterations = 100);
    }

    // Эталонная реализация (без ошибок)
    public class ReferenceChordMethodService : IChordMethodService
    {
        private double Function(double x)
        {
            return x * x - Math.Sin(5 * x); // x² - sin(5x) = 0
        }

        public (double result, int iterations, string error) Solve(
            double a, double b, double epsilon, int maxIterations = 100)
        {
            double fa = Function(a);
            double fb = Function(b);

            // Проверка наличия корня на отрезке
            if (fa * fb >= 0)
            {
                return (0, 0, $"Функция должна иметь разные знаки на концах отрезка. f({a}) = {fa:F6}, f({b}) = {fb:F6}");
            }

            double x0 = a;
            double x1 = b;
            int iterations = 0;

            while (iterations < maxIterations)
            {
                fa = Function(x0);
                fb = Function(x1);
                
                // Проверка деления на ноль
                if (Math.Abs(fa - fb) < 1e-15)
                {
                    return (0, iterations, "Деление на ноль при вычислении");
                }

                // Формула метода хорд
                double x2 = x1 - fb * (x1 - x0) / (fb - fa);
                double fx2 = Function(x2);

                // Проверка сходимости
                if (Math.Abs(fx2) < epsilon)
                {
                    return (x2, iterations + 1, "");
                }

                // Обновление границ
                if (Function(x0) * fx2 < 0)
                {
                    x1 = x2;
                }
                else
                {
                    x0 = x2;
                }

                iterations++;
            }

            return (0, iterations, $"Превышено максимальное количество итераций ({maxIterations})");
        }
    }

    // Реализация с ошибками (для тестирования)
    public class ActualChordMethodService : IChordMethodService
    {
        private double Function(double x)
        {
            return x * x - Math.Sin(5 * x);
        }

        public (double result, int iterations, string error) Solve(
            double a, double b, double epsilon, int maxIterations = 100)
        {
            double fa = Function(a);
            double fb = Function(b);

            // ОШИБКА 1: Неправильная проверка - только строгое неравенство
            if (fa * fb > 0) // Должно быть >= 0
            {
                return (0, 0, $"Нет корня на отрезке [f({a})={fa:F6}, f({b})={fb:F6}]");
            }

            double x0 = a;
            double x1 = b;
            int iterations = 0;
            double lastX = 0;

            while (iterations < maxIterations)
            {
                fa = Function(x0);
                fb = Function(x1);
            
                // ОШИБКА 2: Нет проверки деления на ноль - может привести к NaN
                double x2 = x1 - fb * (x1 - x0) / (fb - fa);
            
                // ОШИБКА 3: Используем старую точку для проверки сходимости
                double fx2 = Function(iterations == 0 ? x2 : lastX); // ОШИБКА!
            
                // ОШИБКА 4: Ослабленная проверка сходимости
                if (Math.Abs(fx2) < epsilon * 100) // Должно быть < epsilon
                {
                    return (x2, iterations + 1, "");
                }

                // ОШИБКА 5: Неправильное обновление границ
                if (fa * fx2 >= 0) // Должно быть < 0
                {
                    x0 = x2;
                }
                else
                {
                    x1 = x2;
                }

                lastX = x2;
                iterations++;
            }

            return (0, iterations, $"Достигнут лимит итераций ({maxIterations})");
        }
    }
}
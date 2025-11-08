using System;
using System.Collections.Generic;
using ChordMethodTesting.Models;

namespace ChordMethodTesting.Services
{
    public interface ITestDataGenerator
    {
        List<TestData> GenerateTestCases(TestParameters parameters);
    }
    
    public class NormalDistributionTestGenerator : ITestDataGenerator
    {
        private readonly Random _random = new Random();

        public List<TestData> GenerateTestCases(TestParameters parameters)
        {
            var testCases = new List<TestData>();

            for (int i = 0; i < parameters.TestCaseCount; i++)
            {
                TestData testCase;

                switch (i % 3) // Уменьшили до 3 типов, так как граничные случаи вынесены
                {
                    case 0:
                        testCase = GenerateValidTestCase(parameters);
                        break;
                    case 1:
                        testCase = GenerateInvalidTestCase(parameters);
                        break;
                    default:
                        testCase = GenerateSpecialTestCase(parameters);
                        break;
                }

                testCases.Add(testCase);
            }

            return testCases;
        }
        
        private TestData GenerateValidTestCase(TestParameters parameters)
        {
            double a = GenerateInRange(0.5, 0.6);
            double b = GenerateInRange(0.5, 0.6);

            if (a > b) (a, b) = (b, a);

            double fa = Function(a);
            double fb = Function(b);

            int attempts = 0;
            while (fa * fb >= 0 && attempts < 50)
            {
                if (Math.Abs(fa) < Math.Abs(fb))
                {
                    a = Math.Max(0.4, a - 0.01);
                }
                else
                {
                    b = Math.Min(0.7, b + 0.01);
                }
                fa = Function(a);
                fb = Function(b);
                attempts++;
            }

            return new TestData
            {
                A = Math.Round(a, 6),
                B = Math.Round(b, 6),
                Epsilon = parameters.Epsilon,
                MaxIterations = parameters.MaxIterations
            };
        }

        private TestData GenerateInvalidTestCase(TestParameters parameters)
        {
            double a, b;

            if (_random.NextDouble() > 0.5)
            {
                a = 0.7;
                b = 0.8;
            }
            else
            {
                a = 0.3;
                b = 0.4;
            }

            if (_random.NextDouble() > 0.7)
            {
                if (a < b) (a, b) = (b, a);
            }

            return new TestData
            {
                A = Math.Round(a, 6),
                B = Math.Round(b, 6),
                Epsilon = parameters.Epsilon,
                MaxIterations = parameters.MaxIterations
            };
        }

        private TestData GenerateSpecialTestCase(TestParameters parameters)
        {
            double a = GenerateInRange(0.5, 0.6);
            double b = GenerateInRange(0.5, 0.6);
            if (a > b) (a, b) = (b, a);

            double epsilon = parameters.Epsilon;
            if (_random.NextDouble() > 0.5)
            {
                epsilon = 1e-8;
            }
            else
            {
                epsilon = 1e-4;
            }

            return new TestData
            {
                A = Math.Round(a, 6),
                B = Math.Round(b, 6),
                Epsilon = epsilon,
                MaxIterations = parameters.MaxIterations
            };
        }

        private double Function(double x)
        {
            return x * x - Math.Sin(5 * x);
        }

        private double GenerateInRange(double min, double max)
        {
            return min + _random.NextDouble() * (max - min);
        }
    }

    // НОВЫЙ КЛАСС для систематического тестирования граничных значений
    public class BoundaryValueTestGenerator : ITestDataGenerator
    {
        public List<TestData> GenerateTestCases(TestParameters parameters)
        {
            var testCases = new List<TestData>();
            
            // Основные граничные значения для отрезка [a, b] согласно правилам:
            // min-1, min, min+1, max-1, max, max+1
            double[] boundaryValues = { 
                0.4999,  // min-1 (нижняя граница - 1)
                0.5,     // min (нижняя граница)
                0.5001,  // min+1 (нижняя граница + 1)
                0.5999,  // max-1 (верхняя граница - 1)
                0.6,     // max (верхняя граница)
                0.6001   // max+1 (верхняя граница + 1)
            };
            
            // Граничные значения для точности ε
            double[] epsilonValues = { 
                1e-12,   // очень высокая точность
                1e-8,    // высокая точность  
                1e-6,    // стандартная точность
                1e-3,    // низкая точность
                1e-1     // очень низкая точность
            };
            
            // Граничные значения для максимального числа итераций
            int[] iterationValues = { 
                1,       // минимальное количество
                10,      // малое количество
                50,      // среднее количество
                100,     // стандартное количество
                1000     // большое количество
            };

            // Систематическое тестирование границ отрезка
            for (int i = 0; i < boundaryValues.Length - 1; i++)
            {
                for (int j = i + 1; j < boundaryValues.Length; j++)
                {
                    double a = boundaryValues[i];
                    double b = boundaryValues[j];
                    
                    // Пропускаем случаи где a >= b
                    if (a >= b) continue;
                    
                    // Проверяем, что есть корень на отрезке
                    if (HasRootOnInterval(a, b))
                    {
                        testCases.Add(new TestData
                        {
                            A = a,
                            B = b,
                            Epsilon = parameters.Epsilon,
                            MaxIterations = parameters.MaxIterations
                        });
                    }
                }
            }

            // Тестирование граничных значений точности
            foreach (double epsilon in epsilonValues)
            {
                testCases.Add(new TestData
                {
                    A = 0.55,
                    B = 0.57,
                    Epsilon = epsilon,
                    MaxIterations = parameters.MaxIterations
                });
            }

            // Тестирование граничных значений итераций
            foreach (int maxIter in iterationValues)
            {
                testCases.Add(new TestData
                {
                    A = 0.55,
                    B = 0.57,
                    Epsilon = parameters.Epsilon,
                    MaxIterations = maxIter
                });
            }

            // Специфические граничные случаи для метода хорд
            testCases.AddRange(GenerateChordSpecificBoundaryCases(parameters));

            return testCases;
        }

        private List<TestData> GenerateChordSpecificBoundaryCases(TestParameters parameters)
        {
            return new List<TestData>
            {
                // Случай, когда производная близка к нулю
                new TestData { A = 0.52, B = 0.53, Epsilon = parameters.Epsilon, MaxIterations = parameters.MaxIterations },
                
                // Случай почти вертикальной хорды
                new TestData { A = 0.563, B = 0.6, Epsilon = parameters.Epsilon, MaxIterations = parameters.MaxIterations },
                
                // Случай, когда корень точно на границе
                new TestData { A = 0.563, B = 0.57, Epsilon = parameters.Epsilon, MaxIterations = parameters.MaxIterations },
                
                // Случай медленной сходимости
                new TestData { A = 0.51, B = 0.52, Epsilon = parameters.Epsilon, MaxIterations = parameters.MaxIterations },
                
                // Случай быстрой сходимости
                new TestData { A = 0.56, B = 0.57, Epsilon = parameters.Epsilon, MaxIterations = parameters.MaxIterations },
                
                // Минимально возможный отрезок с корнем
                new TestData { A = 0.5635, B = 0.5636, Epsilon = parameters.Epsilon, MaxIterations = parameters.MaxIterations }
            };
        }

        private bool HasRootOnInterval(double a, double b)
        {
            double fa = Function(a);
            double fb = Function(b);
            return fa * fb < 0;
        }

        private double Function(double x)
        {
            return x * x - Math.Sin(5 * x);
        }
    }

    // КОМБИНИРОВАННЫЙ генератор для использования в основном приложении
    public class CompositeTestGenerator : ITestDataGenerator
    {
        public List<TestData> GenerateTestCases(TestParameters parameters)
        {
            var testCases = new List<TestData>();
            
            // 50% тестов - граничные значения
            var boundaryGenerator = new BoundaryValueTestGenerator();
            var boundaryTests = boundaryGenerator.GenerateTestCases(parameters);
            testCases.AddRange(boundaryTests);
            
            // 50% тестов - случайные значения
            var randomGenerator = new NormalDistributionTestGenerator();
            var randomTests = randomGenerator.GenerateTestCases(
                new TestParameters { 
                    TestCaseCount = parameters.TestCaseCount / 2,
                    Epsilon = parameters.Epsilon,
                    MaxIterations = parameters.MaxIterations
                });
            testCases.AddRange(randomTests);

            return testCases;
        }
    }
}
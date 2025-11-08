using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ChordMethodTesting.Models;
using ChordMethodTesting.Services;
using System.Collections.Generic;
using System.Linq;

namespace ChordMethodTesting.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ReferenceChordMethodService _referenceService;
        private readonly ActualChordMethodService _actualService;
        private readonly ITestDataGenerator _testGenerator;

        public IndexModel()
        {
            _referenceService = new ReferenceChordMethodService();
            _actualService = new ActualChordMethodService();
            _testGenerator = new CompositeTestGenerator();
        }

        [BindProperty]
        public TestParameters Parameters { get; set; } = new TestParameters();

        public List<TestResult> TestResults { get; set; } = new List<TestResult>();
        public TestSummary Summary { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPostGenerateTests()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var testCases = _testGenerator.GenerateTestCases(Parameters);
            TestResults = new List<TestResult>();

            int passedTests = 0;

            for (int i = 0; i < testCases.Count; i++)
            {
                var testCase = testCases[i];
                
                var referenceResult = _referenceService.Solve(
                    testCase.A, testCase.B, testCase.Epsilon, testCase.MaxIterations);
                
                var actualResult = _actualService.Solve(
                    testCase.A, testCase.B, testCase.Epsilon, testCase.MaxIterations);

                bool isPassed = false;
                string errorMessage = "";

                if (!string.IsNullOrEmpty(referenceResult.error) && !string.IsNullOrEmpty(actualResult.error))
                {
                    isPassed = true;
                }
                else if (string.IsNullOrEmpty(referenceResult.error) && string.IsNullOrEmpty(actualResult.error))
                {
                    double difference = Math.Abs(referenceResult.result - actualResult.result);
                    isPassed = difference < testCase.Epsilon * 10;
                    
                    if (!isPassed)
                    {
                        errorMessage = $"Разница результатов: {difference:E6}";
                    }
                }
                else
                {
                    isPassed = false;
                    errorMessage = $"Расхождение: эталон - {referenceResult.error ?? "успех"}, фактическая - {actualResult.error ?? "успех"}";
                }

                // ДОПОЛНИТЕЛЬНАЯ ПРОВЕРКА ГРАНИЧНЫХ УСЛОВИЙ
                var boundaryErrors = BoundaryTestValidator.ValidateBoundaryConditions(
                    new TestResult
                    {
                        A = testCase.A,
                        B = testCase.B,
                        Epsilon = testCase.Epsilon,
                        ActualResult = actualResult.result,
                        ReferenceResult = referenceResult.result,
                        ActualError = actualResult.error,
                        ReferenceError = referenceResult.error
                    });

                if (boundaryErrors.Any())
                {
                    isPassed = false;
                    errorMessage += $" | Граничные ошибки: {string.Join(", ", boundaryErrors)}";
                }

                if (isPassed) passedTests++;

                TestResults.Add(new TestResult
                {
                    TestCaseId = i + 1,
                    A = testCase.A,
                    B = testCase.B,
                    Epsilon = testCase.Epsilon,
                    ReferenceResult = referenceResult.result,
                    ActualResult = actualResult.result,
                    IsPassed = isPassed,
                    ErrorMessage = errorMessage,
                    ReferenceError = referenceResult.error,
                    ActualError = actualResult.error
                });
            }

            Summary = new TestSummary
            {
                TotalTests = testCases.Count,
                PassedTests = passedTests,
                FailedTests = testCases.Count - passedTests,
                SuccessRate = (double)passedTests / testCases.Count * 100
            };

            return Page();
        }
    }

    // КЛАСС ДЛЯ ПРОВЕРКИ ГРАНИЧНЫХ УСЛОВИЙ
    public static class BoundaryTestValidator
    {
        public static List<string> ValidateBoundaryConditions(TestResult result)
        {
            var errors = new List<string>();

            // Проверка граничных значений отрезка
            if (result.A >= result.B)
            {
                errors.Add("Нарушение граничного условия: a >= b");
            }

            // Проверка граничного значения точности
            if (result.Epsilon <= 0)
            {
                errors.Add("Нарушение граничного условия: ε <= 0");
            }

            // Проверка граничного значения итераций
            if (result.ActualResult != 0 && string.IsNullOrEmpty(result.ActualError))
            {
                var referenceResult = result.ReferenceResult;
                var actualResult = result.ActualResult;
                
                if (Math.Abs(referenceResult - actualResult) > result.Epsilon * 100)
                {
                    errors.Add("Значительное расхождение на граничном значении");
                }
            }

            // Проверка особых граничных случаев
            if (Math.Abs(result.A - 0.5) < 1e-10 || Math.Abs(result.B - 0.6) < 1e-10)
            {
                // Тест на самой границе отрезка - требует особого внимания
                if (!string.IsNullOrEmpty(result.ActualError) && string.IsNullOrEmpty(result.ReferenceError))
                {
                    errors.Add("Ошибка на граничном значении отрезка");
                }
            }

            return errors;
        }
    }
}
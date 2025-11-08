using System;
using System.Collections.Generic;

namespace ChordMethodTesting.Models
{
    public class TestParameters
    {
        public int TestCaseCount { get; set; } = 10;
        public double Epsilon { get; set; } = 1e-6;
        public int MaxIterations { get; set; } = 100;
    }

    public class TestData
    {
        public double A { get; set; }
        public double B { get; set; }
        public double Epsilon { get; set; }
        public int MaxIterations { get; set; }
    }
    
    public class TestResult
    {
        public int TestCaseId { get; set; }
        public double A { get; set; }
        public double B { get; set; }
        public double Epsilon { get; set; }
        public double ReferenceResult { get; set; }
        public double ActualResult { get; set; }
        public bool IsPassed { get; set; }
        public string ErrorMessage { get; set; }
        public string ReferenceError { get; set; }
        public string ActualError { get; set; }
    }

    public class TestSummary
    {
        public int TotalTests { get; set; }
        public int PassedTests { get; set; }
        public int FailedTests { get; set; }
        public double SuccessRate { get; set; }
    }
}
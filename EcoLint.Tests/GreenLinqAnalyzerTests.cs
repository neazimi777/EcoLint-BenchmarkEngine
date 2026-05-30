using EcoLint.Analyzer;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using VerifyCS = EcoLint.Tests.CSharpAnalyzerVerifier<EcoLint.Analyzer.GreenLinqAnalyzer>;

namespace EcoLint.Tests
{
    [TestClass]
    public sealed class GreenLinqAnalyzerTests
    {
        [TestMethod]
        public async Task EmptyCode_NoDiagnostic()
        {
            await VerifyCS.VerifyAnalyzerAsync("");
        }

        [TestMethod]
        public async Task ForeachLoop_NoDiagnostic()
        {
            var testCode = @"
                using System;
                using System.Collections.Generic;

                class TestClass
                {
                    void Method()
                    {
                        var list = new List<int> { 1, 2, 3 };
                        long sum = 0;
                        foreach(var item in list)
                        {
                            if (item > 1)
                            {
                                sum += item;
                            }
                        }
                    }
                }";

            await VerifyCS.VerifyAnalyzerAsync(testCode);
        }

        [TestMethod]
        public async Task LinqWhere_TriggersDiagnostic()
        {
            var testCode = @"
                using System;
                using System.Collections.Generic;
                using System.Linq;

                class TestClass {
                    void Method() {
                        var list = new List<int> { 1, 2, 3 };
                        var result = list.{|#0:Where|}(x => x > 1).ToList(); 
                    }
                }";

            var expected = new DiagnosticResult(GreenLinqAnalyzer.DiagnosticId, DiagnosticSeverity.Warning)
                .WithLocation(0)
                .WithArguments("Where"); 

            await VerifyCS.VerifyAnalyzerAsync(testCode, expected);
        }

        [TestMethod]
        public async Task LinqWhereAndSumPipeline_TriggersDiagnosticWithFullPatternText()
        {
            var testCode = @"
                using System;
                using System.Collections.Generic;
                using System.Linq;

                class TestClass {
                    void Method() {
                        var list = new List<int> { 1, 2, 3 };
                        var result = list.Where(x => x % 2 == 0).{|#0:Sum|}(x => (long)x); 
                    }
                }";

            var expected = new DiagnosticResult(GreenLinqAnalyzer.DiagnosticId, DiagnosticSeverity.Warning)
                .WithLocation(0)
                .WithArguments("Where().Sum()"); 

            await VerifyCS.VerifyAnalyzerAsync(testCode, expected);
        }

        [TestMethod]
        public async Task CustomWhereMethod_NoDiagnostic()
        {
            var testCode = @"
                using System;
                using System.Collections.Generic;

                public class MyRepository
                {
                    public IEnumerable<int> Where(Func<int, bool> predicate) 
                    { 
                        return new List<int>(); 
                    }
                }

                class TestClass
                {
                    void Method()
                    {
                        var repo = new MyRepository();
                        var result = repo.Where(x => x > 10);
                    }
                }";

            await VerifyCS.VerifyAnalyzerAsync(testCode);
        }
    }
}
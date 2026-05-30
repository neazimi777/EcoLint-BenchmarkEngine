using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using System.Collections.Immutable;

namespace EcoLint.Analyzer
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public class GreenLinqAnalyzer : DiagnosticAnalyzer
    {
        public const string DiagnosticId = "ECO001";

        private static readonly string Title = "High Energy Consumption Pattern Detected";
        private static readonly string MessageFormat = "EcoLint: Using declarative LINQ pipeline '{0}' consumes ~34.9% more energy than an imperative loop.";
        private static readonly string Description = "Based on EcoLint physical telemetry benchmarks, declarative queries introduce heap allocations and virtual invocation overheads that bottleneck data-intensive environments.";
        private static readonly string Category = "GreenPerformance";

        private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
            DiagnosticId,
            Title,
            MessageFormat,
            Category,
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description: Description);

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();

            context.RegisterSyntaxNodeAction(AnalyzeNode, SyntaxKind.InvocationExpression);
        }

        private void AnalyzeNode(SyntaxNodeAnalysisContext context)
        {
            var invocationExpr = (InvocationExpressionSyntax)context.Node;

            if (!(invocationExpr.Expression is MemberAccessExpressionSyntax memberAccessExpr))
                return;

            string methodName = memberAccessExpr.Name.Identifier.ValueText;

            if (methodName != "Where" && methodName != "Sum")
                return;

            var methodSymbol = context.SemanticModel.GetSymbolInfo(invocationExpr).Symbol as IMethodSymbol;
            if (methodSymbol == null || methodSymbol.ContainingType == null)
                return;

            string fullTypeName = methodSymbol.ContainingType.ToDisplayString();
            if (fullTypeName != "System.Linq.Enumerable")
                return;

            string detectedPattern = methodName;

            if (methodName == "Sum")
            {
                if (memberAccessExpr.Expression is InvocationExpressionSyntax innerInvocation &&
                    innerInvocation.Expression is MemberAccessExpressionSyntax innerMemberAccess)
                {
                    var innerSymbol = context.SemanticModel.GetSymbolInfo(innerInvocation).Symbol as IMethodSymbol;
                    if (innerSymbol != null && innerSymbol.ContainingType?.ToDisplayString() == "System.Linq.Enumerable"
                                            && innerMemberAccess.Name.Identifier.ValueText == "Where")
                    {
                        detectedPattern = "Where().Sum()";
                    }


                }
            }

            var diagnostic = Diagnostic.Create(Rule, invocationExpr.GetLocation(), detectedPattern);
            context.ReportDiagnostic(diagnostic);
        }
    }
}
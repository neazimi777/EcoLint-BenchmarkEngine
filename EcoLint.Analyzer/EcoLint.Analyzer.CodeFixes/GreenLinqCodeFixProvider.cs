using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

namespace EcoLint.Analyzer
{
    [ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(GreenLinqCodeFixProvider)), Shared]
    public class GreenLinqCodeFixProvider : CodeFixProvider
    {
        public sealed override ImmutableArray<string> FixableDiagnosticIds =>
            ImmutableArray.Create(GreenLinqAnalyzer.DiagnosticId);

        public sealed override FixAllProvider GetFixAllProvider() =>
            WellKnownFixAllProviders.BatchFixer;

        public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
        {
            var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

            var diagnostic = context.Diagnostics[0];
            var diagnosticSpan = diagnostic.Location.SourceSpan;

            var syntaxNode = root?.FindNode(diagnosticSpan);
            if (syntaxNode == null) return;

            context.RegisterCodeFix(
                CodeAction.Create(
                    title: "Document Energy Impact (Save ~34.9% Energy via Loop Refactoring)",
                    createChangedDocument: c => AddGreenCommentAsync(context.Document, syntaxNode, c),
                    equivalenceKey: "GreenRefactor"),
                diagnostic);
        }

        private async Task<Document> AddGreenCommentAsync(Document document, SyntaxNode node, CancellationToken cancellationToken)
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            if (root == null) return document;

            var commentText = "/* 🌱 GREEN TIP: Refactoring this declarative LINQ pipeline into an imperative loop yields a statistically significant ~34.9% reduction in energy consumption. */";

            var leadingTrivia = node.GetLeadingTrivia()
                .Add(SyntaxFactory.EndOfLine("\n"))
                .Add(SyntaxFactory.Comment(commentText))
                .Add(SyntaxFactory.EndOfLine("\n"));

            var statement = node.FirstAncestorOrSelf<StatementSyntax>();

            if (statement != null)
            {
                var newStatement = statement.WithLeadingTrivia(leadingTrivia);
                var newRoot = root.ReplaceNode(statement, newStatement);
                return document.WithSyntaxRoot(newRoot);
            }

            return document;
        }
    }
}
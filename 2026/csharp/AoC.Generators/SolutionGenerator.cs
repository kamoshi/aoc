using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace AoC.Generators;

[Generator]
public sealed class SolutionGenerator : IIncrementalGenerator
{
    private const string AttributeName = "AoC.SolutionAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // Find all classes annotated with [Solution].
        var solutions = context.SyntaxProvider.ForAttributeWithMetadataName(
            AttributeName,
            predicate: static (node, _) => node is ClassDeclarationSyntax,
            transform: static (ctx, _) => (INamedTypeSymbol)ctx.TargetSymbol
        ).Collect();

        context.RegisterSourceOutput(solutions, Generate);
    }

    private static void Generate(
        SourceProductionContext context,
        System.Collections.Immutable.ImmutableArray<INamedTypeSymbol> solutions)
    {
        var wrappers = new StringBuilder();
        var factory = new StringBuilder();

        wrappers.AppendLine("namespace AoC.Generated;");

        factory.AppendLine("""
            namespace AoC.Generated;

            public sealed class SolutionFactory
            {
                public global::AoC.ISolution Create(int day)
                {
                    var text = System.IO.File.ReadAllText($"../.input/{day:D2}");

                    return day switch
                    {
            """);

        foreach (var solution in solutions)
        {
            var attribute = solution.GetAttributes()
                .FirstOrDefault(a =>
                    a.AttributeClass?.ToDisplayString() == AttributeName);

            if (attribute?.ConstructorArguments.FirstOrDefault().Value is not int day)
                continue;

            var typeName = solution.ToDisplayString(
                SymbolDisplayFormat.FullyQualifiedFormat);

            var wrapperName = GetWrapperName(solution);

            wrappers.AppendLine($$"""
                public sealed class {{wrapperName}} : global::AoC.ISolution
                {
                    private readonly {{typeName}} _instance;

                    public int Day => {{day}};

                    public {{wrapperName}}(string text)
                    {
                        _instance = new {{typeName}}(text);
                    }

                    public string SolveA()
                        => $"A: {_instance.SolveA()}";

                    public string SolveB()
                        => $"B: {_instance.SolveB()}";
                }
                """);

            factory.AppendLine(
                $"            {day} => new {wrapperName}(text),");
        }

        factory.AppendLine("""
                        _ => throw new System.ArgumentException(
                            $"Solution for day {day} not found.")
                    };
                }
            }
            """);

        context.AddSource(
            "SolutionWrappers.g.cs",
            SourceText.From(wrappers.ToString(), Encoding.UTF8));

        context.AddSource(
            "SolutionFactory.g.cs",
            SourceText.From(factory.ToString(), Encoding.UTF8));
    }

    private static string GetWrapperName(INamedTypeSymbol symbol)
    {
        var name = symbol.ToDisplayString(
            SymbolDisplayFormat.FullyQualifiedFormat);

        return "Solution_" + string.Concat(
            name.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
    }
}

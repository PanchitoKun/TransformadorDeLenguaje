using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

public class Analizador
{
    public AST Analizar(string codigo)
    {
        var arbol = new AST();

        var tree = CSharpSyntaxTree.ParseText(codigo);
        var root = tree.GetRoot();

        var variables = root.DescendantNodes()
            .OfType<VariableDeclarationSyntax>();

        foreach (var v in variables)
        {
            foreach (var variable in v.Variables)
            {
                arbol.Variables.Add(new Variable
                {
                    Nombre = variable.Identifier.Text,
                    Tipo = v.Type.ToString(),
                    Valor = variable.Initializer?.Value.ToString()
                });
            }
        }

        return arbol;
    }
}

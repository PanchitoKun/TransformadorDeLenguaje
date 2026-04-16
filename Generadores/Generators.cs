using System.Text;

public class GeneradorPython : IGenerador
{
    public string Generar(AST arbol)
    {
        var sb = new StringBuilder();
        foreach (var variable in arbol.Variables)
        {
            sb.AppendLine($"{variable.Nombre} = {variable.Valor}");
        }
        return sb.ToString();
    }
}
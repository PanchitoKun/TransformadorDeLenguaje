using System;
using System.Collections.Generic;
using System.Text;


public class AST
{
    public List<Variable> Variables = new List<Variable>();
}

public class Variable
{
    public string Nombre;
    public string Tipo;
    public string Valor;
}
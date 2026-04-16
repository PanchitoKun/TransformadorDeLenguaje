using System;
using System.Collections.Generic;
using System.Text;

namespace TransformadorDeLenguaje.Generadores
{
    internal interface IGenerador
    {
        string Generar(AST arbol);
    }
}

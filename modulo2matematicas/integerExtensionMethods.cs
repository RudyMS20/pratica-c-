using System.Numerics;
using System.Runtime.CompilerServices;

Console.WriteLine(10.elevadoAla(3));
Console.WriteLine(3.elevadoAla(9));
Console.WriteLine(60.doble());
Console.Read();

public static class integerExtensionMethods
{
    public static double elevadoAla(this int valor, int exponente)
    {
        return Math.Pow(valor, exponente);
    }

    public static double doble(this int valor)
    {
        return valor*2;
    }
}

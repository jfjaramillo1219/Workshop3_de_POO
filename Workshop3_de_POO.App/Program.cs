using System;
using Workshop3_de_POO.Backend.exercise31;
using Workshop3_de_POO.Backend.exercise34;

Console.WriteLine("========================================");
Console.WriteLine("       TALLER 3 - MATRICES EN C#        ");
Console.WriteLine("========================================\n");

// ==========================================
//        EJERCICIO 31: TRIANGULAR
// ==========================================
Console.WriteLine(">>> EJERCICIO 31: TRIANGULAR INFERIOR <<<");
try
{
    Console.Write("Ingrese orden de la matriz: ");
    int n31 = int.Parse(Console.ReadLine()!);

    // Instanciamos el objeto (POO)
    var lowerTriangular = new LowerTriangularMatrix(n31);

    Console.WriteLine("\nMATRIZ COMPLETA");
    Console.Write(lowerTriangular.GetFullMatrixString());

    Console.WriteLine("TRIANGULAR INFERIOR");
    Console.Write(lowerTriangular.GetLowerTriangularString());
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error en Ejercicio 31: {ex.Message}");
    Console.ResetColor();
}

Console.WriteLine("\n----------------------------------------\n");

// ==========================================
//        EJERCICIO 34: RELOJ DE ARENA
// ==========================================
Console.WriteLine(">>> EJERCICIO 34: RELOJ DE ARENA <<<");
try
{
    Console.Write("Ingrese orden de la matriz (N debe ser impar): ");
    int n34 = int.Parse(Console.ReadLine()!);

    // Instanciamos el objeto (POO)
    var hourglass = new HourglassMatrix(n34);

    Console.WriteLine("\nMATRIZ COMPLETA");
    Console.Write(hourglass.GetFullMatrixString());

    Console.WriteLine("RELOJ DE ARENA");
    Console.Write(hourglass.GetHourglassString());
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error en Ejercicio 34: {ex.Message}");
    Console.ResetColor();
}

Console.WriteLine("\nPresione cualquier tecla para salir...");
Console.ReadKey();
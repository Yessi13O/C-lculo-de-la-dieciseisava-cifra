using CalculadorPi;

namespace SeriesApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SERIES ALTERNADAS\n");

            // π 
            Console.WriteLine("Serie: π/4 = 1 - 1/3 + 1/5 - 1/7 + ...");
            decimal pi = CalculadorPi.CalculadorPi.Calcular();
            Console.WriteLine($"π calculado : {pi:F17}");
            Console.WriteLine($"π referencia: 3.14159265358979323");
            Console.WriteLine($"Cifra 16    : {CalculadorPi.CalculadorPi.Cifra16()}\n");

            //Constante de Euler
            Console.WriteLine("Serie: γ = Σ (-1)^(k+1) · [1/k - ln(1+1/k)]");
            decimal gamma = ConstanteEuler.Calcular();
            Console.WriteLine($"γ calculado : {gamma:F16}");
            Console.WriteLine($"γ referencia: 0.57721566490153286");
            Console.WriteLine($"Cifra 16    : {ConstanteEuler.Cifra16()}\n");

            Console.Write("Presiona Enter para salir...");
            Console.ReadLine();
        }
    }
}
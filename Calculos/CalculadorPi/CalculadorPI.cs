namespace CalculadorPi
{
    // Serie alternada de Machin:
    // π/4 = 4·arctan(1/5) - arctan(1/239)
    // arctan(x) = x - x³/3 + x⁵/5 - ...  (serie alternada)
    public class CalculadorPi
    {
        private static decimal Arctan(decimal x, decimal tolerancia)
        {
            decimal suma = 0m;
            decimal potencia = x;
            decimal signo = 1m;
            int n = 1;
            decimal termino;

            do
            {
                termino = signo * potencia / n;
                suma += termino;
                potencia *= x * x;
                signo = -signo;
                n += 2;
            }
            while (Math.Abs(termino) > tolerancia);

            return suma;
        }

        public static decimal Calcular(decimal tolerancia = 1e-15m)
        {
            return 4m * (4m * Arctan(1m / 5m, tolerancia)
                           - Arctan(1m / 239m, tolerancia));
        }

        public static char Cifra16()
        {
            string s = Calcular().ToString("F17");
            return s[16];
        }
    }
}

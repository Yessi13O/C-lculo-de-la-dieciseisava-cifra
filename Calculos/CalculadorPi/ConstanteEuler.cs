namespace CalculadorPi
{
    public class ConstanteEuler
    {
        public static decimal Calcular()
        {
            decimal suma = 0m;
            int n = 100000000;

            for (int k = 1; k <= n; k++)
            {
                suma += 1m / k;
            }

            decimal ln = (decimal)Math.Log(n);

            return suma - ln;
        }

        public static char Cifra16()
        {
            string s = Calcular().ToString("F17");
            return s[16];
        }
    }
}

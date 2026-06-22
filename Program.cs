using System;
using System.Globalization;

namespace InteresCompuesto
{
    /// <summary>
    /// Programa que calcula el Monto Total Acumulado de una inversión aplicando
    /// Interés Compuesto Anual, mediante una función estrictamente recursiva
    /// (sin uso de bucles for / while para el cálculo).
    ///
    /// Modelo matemático:
    ///   Caso base:      C(0) = m
    ///   Caso recursivo: C(n) = C(n-1) * (1 + i),  para n > 0,  i = X/100
    /// </summary>
    internal class Program
    {
        private static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("=================================================");
            Console.WriteLine(" MODULO DE CAPITALIZACION RECURSIVA");
            Console.WriteLine(" Calculo de Interes Compuesto Anual");
            Console.WriteLine("=================================================\n");

            double capitalInicial = LeerDecimalPositivo("Ingrese el capital inicial (m): $");
            double tasaInteres = LeerTasaPorcentaje("Ingrese la tasa de interes anual (X) en %: ");
            int anios = LeerEnteroNoNegativo("Ingrese el tiempo de la inversion en anios (n): ");

            double montoFinal = CalcularMontoAcumulado(capitalInicial, tasaInteres, anios);

            Console.WriteLine("\n-------------------------------------------------");
            Console.WriteLine(" RESULTADO");
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine($" Capital inicial (m):            $ {capitalInicial:F2}");
            Console.WriteLine($" Tasa de interes anual (X):        {tasaInteres:F2} %");
            Console.WriteLine($" Tiempo de inversion (n):          {anios} anio(s)");
            Console.WriteLine($" Monto acumulado C({anios}):           $ {montoFinal:F2}");
            Console.WriteLine($" Interes generado:                $ {(montoFinal - capitalInicial):F2}");
            Console.WriteLine("-------------------------------------------------\n");

            Console.WriteLine(" Detalle año por año:");
            MostrarDetalleAnioPorAnio(capitalInicial, tasaInteres, anios);

            Console.WriteLine("\nPresione una tecla para salir...");
            if (!Console.IsInputRedirected) Console.ReadKey();
        }

        /// <summary>
        /// Calcula recursivamente el monto total acumulado de una inversion en el anio n.
        /// Caso base:      C(0) = m
        /// Caso recursivo: C(n) = C(n-1) * (1 + i)
        /// </summary>
        /// <param name="capitalInicial">Capital inicial depositado (m).</param>
        /// <param name="tasaInteres">Tasa de interes anual en porcentaje (X).</param>
        /// <param name="n">Anio para el cual se calcula el monto (debe ser >= 0).</param>
        /// <returns>Monto total acumulado en el anio n.</returns>
        /// <exception cref="ArgumentException">Si n es negativo.</exception>
        public static double CalcularMontoAcumulado(double capitalInicial, double tasaInteres, int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("El numero de anios (n) no puede ser negativo.");
            }

            // Caso base: C(0) = m
            if (n == 0)
            {
                return capitalInicial;
            }

            // Tasa de interes expresada como factor decimal: i = X / 100
            double i = tasaInteres / 100.0;

            // Caso recursivo: C(n) = C(n-1) * (1 + i)
            return CalcularMontoAcumulado(capitalInicial, tasaInteres, n - 1) * (1 + i);
        }

        /// <summary>
        /// Imprime el monto acumulado para cada año entre 0 y n,
        /// reutilizando la misma función recursiva para fines didácticos.
        /// </summary>
        private static void MostrarDetalleAnioPorAnio(double capitalInicial, double tasaInteres, int n)
        {
            for (int anio = 0; anio <= n; anio++)
            {
                double monto = CalcularMontoAcumulado(capitalInicial, tasaInteres, anio);
                string etiqueta = anio == 0 ? "(Caso Base)" : "";
                Console.WriteLine($"   Año {anio,2}: $ {monto,12:F2}  {etiqueta}");
            }
        }

        private static double LeerDecimalPositivo(string mensaje)
        {
            double valor;
            while (true)
            {
                Console.Write(mensaje);
                string? entrada = Console.ReadLine();
                if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out valor) && valor > 0)
                {
                    return valor;
                }
                Console.WriteLine("  -> Entrada invalida. Debe ingresar un numero positivo.\n");
            }
        }

        private static double LeerTasaPorcentaje(string mensaje)
        {
            double valor;
            while (true)
            {
                Console.Write(mensaje);
                string? entrada = Console.ReadLine();
                if (double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out valor) && valor >= 0)
                {
                    return valor;
                }
                Console.WriteLine("  -> Entrada invalida. La tasa debe ser un numero mayor o igual a 0.\n");
            }
        }

        /// <summary>
        /// Solicita un entero al usuario y valida que no sea negativo
        /// (no se permiten periodos de inversion negativos).
        /// </summary>
        private static int LeerEnteroNoNegativo(string mensaje)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                string? entrada = Console.ReadLine();
                if (int.TryParse(entrada, out valor) && valor >= 0)
                {
                    return valor;
                }
                Console.WriteLine("  -> Entrada invalida. El tiempo debe ser un entero mayor o igual a 0.\n");
            }
        }
    }
}

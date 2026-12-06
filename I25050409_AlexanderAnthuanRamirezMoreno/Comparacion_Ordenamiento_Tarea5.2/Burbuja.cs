using System.Collections.Generic;



public class Burbuja
{
    public static long Ordenar(List<DatosCuenta> cuentas)
    {
        long comparaciones = 0;
        int n = cuentas.Count;

        for (int i = 0; i < n - 1; i++)
        {
            bool intercambio = false;

            for (int j = 0; j < n - i - 1; j++)
            {
                comparaciones++;

                if (cuentas[j].DineroGuardado >
                    cuentas[j + 1].DineroGuardado)
                {
                    DatosCuenta temporal = cuentas[j];

                    cuentas[j] = cuentas[j + 1];

                    cuentas[j + 1] = temporal;

                    intercambio = true;
                }
            }

            if (!intercambio)
                break;
        }

        return comparaciones;
    }
}

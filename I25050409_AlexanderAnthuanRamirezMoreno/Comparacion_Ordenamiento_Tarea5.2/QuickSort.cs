using System.Collections.Generic;

public class QuickSort
{
    private static long comparaciones;

    public static long Ordenar(List<DatosCuenta> cuentas)
    {
        comparaciones = 0;

        if (cuentas.Count > 1)
        {
            OrdenarRecursivo(cuentas, 0, cuentas.Count - 1);
        }

        return comparaciones;
    }

    private static void OrdenarRecursivo(
        List<DatosCuenta> cuentas, int inicio, int fin)
    {
        if (inicio < fin)
        {
            int posicionPivote = Particionar(cuentas, inicio, fin);

            OrdenarRecursivo(
                cuentas, inicio, posicionPivote - 1);

            OrdenarRecursivo(
                cuentas, posicionPivote + 1, fin);
        }
    }

    private static int Particionar(
        List<DatosCuenta> cuentas, int inicio, int fin)
    {
        decimal pivote = cuentas[fin].DineroGuardado;

        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            comparaciones++;

            if (cuentas[j].DineroGuardado <= pivote)
            {
                i++;

                DatosCuenta temporal = cuentas[i];
                cuentas[i] = cuentas[j];
                cuentas[j] = temporal;
            }
        }

        DatosCuenta auxiliar = cuentas[i + 1];

        cuentas[i + 1] = cuentas[fin];

        cuentas[fin] = auxiliar;

        return i + 1;
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    static List<DatosCuenta> cuentas = new List<DatosCuenta>
    {
        //aqui le pedi a la IA que me diera 100 cuentas para ya tener declaradas
        new DatosCuenta("Carlos", new DateTime(2026, 1, 15), 2500),
        new DatosCuenta("Ana", new DateTime(2026, 2, 10), 4500),
        new DatosCuenta("Pedro", new DateTime(2026, 3, 5), 1200),
        new DatosCuenta("Maria", new DateTime(2026, 4, 20), 8000),
        new DatosCuenta("Luis", new DateTime(2026, 1, 25), 3200),
        new DatosCuenta("Sofia", new DateTime(2026, 2, 14), 6700),
        new DatosCuenta("Diego", new DateTime(2026, 3, 18), 1500),
        new DatosCuenta("Laura", new DateTime(2026, 4, 2), 9200),
        new DatosCuenta("Jorge", new DateTime(2026, 1, 8), 5400),
        new DatosCuenta("Elena", new DateTime(2026, 2, 22), 2800),
        new DatosCuenta("Miguel", new DateTime(2026, 3, 11), 7100),
        new DatosCuenta("Valeria", new DateTime(2026, 4, 15), 1900),
        new DatosCuenta("Andres", new DateTime(2026, 1, 19), 8500),
        new DatosCuenta("Camila", new DateTime(2026, 2, 5), 3600),
        new DatosCuenta("Ricardo", new DateTime(2026, 3, 27), 4300),
        new DatosCuenta("Fernanda", new DateTime(2026, 4, 9), 9800),
        new DatosCuenta("Daniel", new DateTime(2026, 1, 30), 1100),
        new DatosCuenta("Gabriela", new DateTime(2026, 2, 17), 6200),
        new DatosCuenta("Roberto", new DateTime(2026, 3, 8), 7500),
        new DatosCuenta("Patricia", new DateTime(2026, 4, 25), 2200),
        new DatosCuenta("Alejandro", new DateTime(2026, 1, 12), 8900),
        new DatosCuenta("Valentina", new DateTime(2026, 2, 28), 4100),
        new DatosCuenta("Fernando", new DateTime(2026, 3, 15), 5700),
        new DatosCuenta("Daniela", new DateTime(2026, 4, 5), 1300),
        new DatosCuenta("Eduardo", new DateTime(2026, 1, 22), 9600),
        new DatosCuenta("Natalia", new DateTime(2026, 2, 12), 3100),
        new DatosCuenta("Oscar", new DateTime(2026, 3, 21), 6800),
        new DatosCuenta("Andrea", new DateTime(2026, 4, 18), 2400),
        new DatosCuenta("Francisco", new DateTime(2026, 1, 5), 7800),
        new DatosCuenta("Paola", new DateTime(2026, 2, 19), 5200),
        new DatosCuenta("Hector", new DateTime(2026, 3, 2), 1700),
        new DatosCuenta("Monica", new DateTime(2026, 4, 12), 8300),
        new DatosCuenta("Raul", new DateTime(2026, 1, 17), 3900),
        new DatosCuenta("Isabel", new DateTime(2026, 2, 25), 6500),
        new DatosCuenta("Arturo", new DateTime(2026, 3, 13), 2900),
        new DatosCuenta("Claudia", new DateTime(2026, 4, 22), 9400),
        new DatosCuenta("Emilio", new DateTime(2026, 1, 28), 2100),
        new DatosCuenta("Rosa", new DateTime(2026, 2, 8), 5900),
        new DatosCuenta("Manuel", new DateTime(2026, 3, 24), 7400),
        new DatosCuenta("Lucia", new DateTime(2026, 4, 7), 1600),
        new DatosCuenta("Adrian", new DateTime(2026, 1, 10), 8800),
        new DatosCuenta("Veronica", new DateTime(2026, 2, 15), 3400),
        new DatosCuenta("Sergio", new DateTime(2026, 3, 19), 4700),
        new DatosCuenta("Diana", new DateTime(2026, 4, 28), 1000),
        new DatosCuenta("Ivan", new DateTime(2026, 1, 3), 6900),
        new DatosCuenta("Beatriz", new DateTime(2026, 2, 21), 2700),
        new DatosCuenta("Alberto", new DateTime(2026, 3, 9), 8100),
        new DatosCuenta("Julia", new DateTime(2026, 4, 16), 4900),
        new DatosCuenta("Ramon", new DateTime(2026, 1, 26), 1400),
        new DatosCuenta("Teresa", new DateTime(2026, 2, 3), 7600),
        new DatosCuenta("Alonso", new DateTime(2026, 5, 2), 6300),
        new DatosCuenta("Regina", new DateTime(2026, 5, 5), 1800),
        new DatosCuenta("Mateo", new DateTime(2026, 5, 8), 8700),
        new DatosCuenta("Renata", new DateTime(2026, 5, 11), 3400),
        new DatosCuenta("Emmanuel", new DateTime(2026, 5, 14), 5600),
        new DatosCuenta("Ximena", new DateTime(2026, 5, 17), 9200),
        new DatosCuenta("Santiago", new DateTime(2026, 5, 20), 2100),
        new DatosCuenta("Natalia", new DateTime(2026, 5, 23), 7400),
        new DatosCuenta("Gael", new DateTime(2026, 5, 26), 4600),
        new DatosCuenta("Mariana", new DateTime(2026, 5, 29), 1300),
        new DatosCuenta("Sebastian", new DateTime(2026, 6, 1), 8100),
        new DatosCuenta("Abril", new DateTime(2026, 6, 4), 2900),
        new DatosCuenta("Leonardo", new DateTime(2026, 6, 7), 6700),
        new DatosCuenta("Aitana", new DateTime(2026, 6, 10), 3900),
        new DatosCuenta("Rodrigo", new DateTime(2026, 6, 13), 9500),
        new DatosCuenta("Victoria", new DateTime(2026, 6, 16), 1600),
        new DatosCuenta("Maximiliano", new DateTime(2026, 6, 19), 5200),
        new DatosCuenta("Julieta", new DateTime(2026, 6, 22), 7800),
        new DatosCuenta("Bruno", new DateTime(2026, 6, 25), 2500),
        new DatosCuenta("Alessandra", new DateTime(2026, 6, 28), 8900),
        new DatosCuenta("Dylan", new DateTime(2026, 7, 1), 4100),
        new DatosCuenta("Antonella", new DateTime(2026, 7, 4), 1000),
        new DatosCuenta("Thiago", new DateTime(2026, 7, 7), 7200),
        new DatosCuenta("Romina", new DateTime(2026, 7, 10), 3100),
        new DatosCuenta("Iker", new DateTime(2026, 7, 13), 9800),
        new DatosCuenta("Mia", new DateTime(2026, 7, 16), 4400),
        new DatosCuenta("Joaquin", new DateTime(2026, 7, 19), 1500),
        new DatosCuenta("Danna", new DateTime(2026, 7, 22), 8500),
        new DatosCuenta("Alexis", new DateTime(2026, 7, 25), 2700),
        new DatosCuenta("Miranda", new DateTime(2026, 7, 28), 6100),
        new DatosCuenta("Cristian", new DateTime(2026, 8, 1), 3600),
        new DatosCuenta("Zoe", new DateTime(2026, 8, 4), 9300),
        new DatosCuenta("Esteban", new DateTime(2026, 8, 7), 1900),
        new DatosCuenta("Lia", new DateTime(2026, 8, 10), 7600),
        new DatosCuenta("Pablo", new DateTime(2026, 8, 13), 4800),
        new DatosCuenta("Carolina", new DateTime(2026, 8, 16), 1100),
        new DatosCuenta("Nicolas", new DateTime(2026, 8, 19), 8300),
        new DatosCuenta("Melissa", new DateTime(2026, 8, 22), 2200),
        new DatosCuenta("Damian", new DateTime(2026, 8, 25), 5900),
        new DatosCuenta("Kiara", new DateTime(2026, 8, 28), 3000),
        new DatosCuenta("Felipe", new DateTime(2026, 9, 1), 9700),
        new DatosCuenta("Ariadna", new DateTime(2026, 9, 4), 1400),
        new DatosCuenta("Ian", new DateTime(2026, 9, 7), 6900),
        new DatosCuenta("Celeste", new DateTime(2026, 9, 10), 4200),
        new DatosCuenta("Erick", new DateTime(2026, 9, 13), 9000),          
        new DatosCuenta("Alma", new DateTime(2026, 9, 16), 2300),
        new DatosCuenta("Mauricio", new DateTime(2026, 9, 19), 6400),
        new DatosCuenta("Samara", new DateTime(2026, 9, 22), 1700),
        new DatosCuenta("Axel", new DateTime(2026, 9, 25), 7900),
        new DatosCuenta("Bianca", new DateTime(2026, 9, 28), 3300),
        new DatosCuenta("Lorenzo", new DateTime(2026, 9, 30), 5500),

    };

    static List<DatosCuenta> ultimaListaOrdenada = new List<DatosCuenta>();
    static string ultimoAlgoritmo = "";
    static string ultimoTipoPrueba = "";

    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("///////////////////////////////////////");
            Console.WriteLine("       SISTEMA DE ORDENAMIENTO");
            Console.WriteLine(" ///////////////////////////////////////");
            Console.WriteLine("1. Ordenamiento Burbuja");
            Console.WriteLine("2. Ordenamiento QuickSort");
            Console.WriteLine("3. Mostrar cuentas originales");
            Console.WriteLine("4. Salir");
            Console.WriteLine(" ///////////////////////////////////////");
            Console.Write("Seleccione una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
                opcion = 0;

            switch (opcion)
            {
                case 1:
                    MenuAlgoritmo("Burbuja");
                    break;

                case 2:
                    MenuAlgoritmo("QuickSort");
                    break;

                case 3:
                    Console.Clear();
                    MostrarCuentas(cuentas, "LISTA DE CUENTAS ORIGINALES");
                    Pausar();
                    break;

                case 4:
                    Console.WriteLine("\nSaliendo del programa...");
                    break;

                default:
                    Console.WriteLine("\nOpcion no valida.");
                    Pausar();
                    break;
            }

        } while (opcion != 4);
    }

    static void MenuAlgoritmo(string algoritmo)
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine(" ///////////////////////////////////////");
            Console.WriteLine("       ORDENAMIENTO " + algoritmo.ToUpper());
            Console.WriteLine(" ///////////////////////////////////////");
            Console.WriteLine("1. Prueba aleatoria");
            Console.WriteLine("2. Prueba ascendente");
            Console.WriteLine("3. Prueba descendente");
            Console.WriteLine("4. Mostrar ultima lista ordenada");
            Console.WriteLine("5. Regresar");
            Console.WriteLine(" ///////////////////////////////////////");
            Console.Write("Seleccione una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
                opcion = 0;

            switch (opcion)
            {
                case 1:
                    EjecutarPrueba(algoritmo, 1);
                    break;

                case 2:
                    EjecutarPrueba(algoritmo, 2);
                    break;

                case 3:
                    EjecutarPrueba(algoritmo, 3);
                    break;

                case 4:
                    Console.Clear();
                    MostrarUltimaLista();
                    Pausar();
                    break;

                case 5:
                    break;

                default:
                    Console.WriteLine("\nOpcion no valida.");
                    Pausar();
                    break;
            }

        } while (opcion != 5);
    }

    static void EjecutarPrueba(string algoritmo, int tipoPrueba)
    {
        string nombrePrueba = "";

        switch (tipoPrueba)
        {
            case 1:
                nombrePrueba = "Aleatoria";
                break;

            case 2:
                nombrePrueba = "Ascendente";
                break;

            case 3:
                nombrePrueba = "Descendente";
                break;
        }

        List<DatosCuenta> copia = PrepararDatos(tipoPrueba);

        long comparaciones = 0;
        Stopwatch reloj = new Stopwatch();

        reloj.Start();

        if (algoritmo == "Burbuja")
        {
            comparaciones = Burbuja.Ordenar(copia);
        }
        else if (algoritmo == "QuickSort")
        {
            comparaciones = QuickSort.Ordenar(copia);
        }

        reloj.Stop();


        // de mayor a menor.
        if (tipoPrueba == 3)
        {
            copia.Reverse();
        }

        bool ordenCorrecto = VerificarOrden(copia, tipoPrueba);

        ultimaListaOrdenada = new List<DatosCuenta>(copia);
        ultimoAlgoritmo = algoritmo;
        ultimoTipoPrueba = nombrePrueba;

        Console.Clear();
        Console.WriteLine(" ///////////////////////////////////////");
        Console.WriteLine("          RESULTADOS");
        Console.WriteLine(" ///////////////////////////////////////");
        Console.WriteLine("Algoritmo: " + algoritmo);
        Console.WriteLine("Tipo de prueba: " + nombrePrueba);
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("Comparaciones: " + comparaciones);
        Console.WriteLine("Tiempo: " + reloj.Elapsed.TotalMilliseconds.ToString("F4") + " ms");
        Console.WriteLine("Cantidad de cuentas: " + copia.Count);
        Console.WriteLine("----------------------------------------");

        if (ordenCorrecto)
        {
            Console.WriteLine("Resultado: Ordenamiento correcto.");
        }
        else
        {
            Console.WriteLine("Resultado: Error en el ordenamiento.");
        }

        Console.WriteLine(" ///////////////////////////////////////");
        Console.WriteLine("Utilice la opcion 4 para ver la lista.");
        Pausar();
    }

    static List<DatosCuenta> PrepararDatos(int tipoPrueba)
    {
        List<DatosCuenta> copia = new List<DatosCuenta>(cuentas);

        if (tipoPrueba == 1)
        {
            Random aleatorio = new Random(2026);

            for (int i = copia.Count - 1; i > 0; i--)
            {
                int j = aleatorio.Next(i + 1);

                DatosCuenta temporal = copia[i];
                copia[i] = copia[j];
                copia[j] = temporal;
            }
        }
        else if (tipoPrueba == 2)
        {
            copia.Sort((a, b) =>
                a.DineroGuardado.CompareTo(b.DineroGuardado));
        }
        else if (tipoPrueba == 3)
        {
            copia.Sort((a, b) =>
                b.DineroGuardado.CompareTo(a.DineroGuardado));
        }

        return copia;
    }

    static bool VerificarOrden(List<DatosCuenta> lista, int tipoPrueba)
    {
        for (int i = 0; i < lista.Count - 1; i++)
        {
            if (tipoPrueba == 3)
            {
                if (lista[i].DineroGuardado <
                    lista[i + 1].DineroGuardado)
                {
                    return false;
                }
            }
            else
            {
                if (lista[i].DineroGuardado >
                    lista[i + 1].DineroGuardado)
                {
                    return false;
                }
            }
        }

        return true;
    }

    static void MostrarUltimaLista()
    {
        Console.WriteLine(" ///////////////////////////////////////");
        Console.WriteLine("       ULTIMA LISTA ORDENADA");
        Console.WriteLine(" ///////////////////////////////////////");

        if (ultimaListaOrdenada.Count == 0)
        {
            Console.WriteLine("Todavia no se ha realizado ninguna prueba.");
            return;
        }

        Console.WriteLine("Algoritmo utilizado: " + ultimoAlgoritmo);
        Console.WriteLine("Tipo de prueba: " + ultimoTipoPrueba);
        Console.WriteLine();

        if (ultimoTipoPrueba == "Descendente")
        {
            MostrarCuentas(ultimaListaOrdenada, "LISTA ORDENADA DE MAYOR A MENOR");
        }
        else
        {
            MostrarCuentas(ultimaListaOrdenada, "LISTA ORDENADA DE MENOR A MAYOR");
        }
    }

    static void MostrarCuentas(List<DatosCuenta> lista, string titulo)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("       " + titulo);
        Console.WriteLine("========================================");
        Console.WriteLine("-----------------------------------------------");
        Console.WriteLine("{0,-15} {1,-20} {2,-12}",
            "NOMBRE", "FECHA", "DINERO");
        Console.WriteLine("-----------------------------------------------");

        foreach (DatosCuenta cuenta in lista)
        {
            Console.WriteLine("{0,-15} {1,-20} {2,-12}",
                cuenta.Nombre,
                cuenta.Fecha.ToString("dd/MM/yyyy"),
                cuenta.DineroGuardado.ToString("C2"));
        }

        Console.WriteLine("-----------------------------------------------");
        Console.WriteLine("Total de cuentas: " + lista.Count);
    }

    static void Pausar()
    {
        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();
    }
}


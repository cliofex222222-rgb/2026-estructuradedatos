using System;

public class DatosCuenta
{
    public string Nombre { get; set; }
    public DateTime Fecha { get; set; }
    public decimal DineroGuardado { get; set; }

    public DatosCuenta(string nombre, DateTime fecha, decimal dineroGuardado)
    {
        Nombre = nombre;
        Fecha = fecha;
        DineroGuardado = dineroGuardado;
    }
}

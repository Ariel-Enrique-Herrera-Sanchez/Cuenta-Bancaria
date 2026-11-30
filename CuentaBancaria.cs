namespace Libre;

public class CuentaBancaria
{
    // Atributos
    private string DNI ;
    private string titular;
    private double saldo ;
    private bool EstaActiva;

    //Constructor
    public CuentaBancaria(string DNI, string titular, double saldoInicial)
    {
        DNI = DNI;
        titular = titular;

        saldo = saldo;
        EstaActiva = true;
    }

    // Método para ingresar dinero
    public void Ingresar(double cantidad)
    {
        if (!EstaActiva)
        {
            Console.WriteLine(" Error: La cuenta está bloqueada.");
            return;
        }
        if (cantidad <= 0)
        {
            Console.WriteLine(" Error: No puedes ingresar una cantidad negativa o cero.");
            return;
        }

        saldo += cantidad;
        Console.WriteLine($"Ingresados {cantidad}€. Nuevo saldo: {saldo}€");
    }

    // Método para retirar dinero
    public void Retirar(double cantidad)
    {
        if (!EstaActiva)
        {
            Console.WriteLine("  La cuenta está bloqueada.");
            return;
        }
        if (cantidad <= 0)
        {
            Console.WriteLine( No puedes retirar una cantidad negativa o cero.");
            return;
        }
        if (cantidad > saldo)
        {
            Console.WriteLine("  Error: Saldo insuficiente.");
            return;
        }

        saldo -= cantidad;
        Console.WriteLine($"Retirados {cantidad}€. Nuevo saldo: {saldo}€");
    }

    // Métodos para cambiar estado
    public void Bloquear()
    {
        EstaActiva = false;
    }

    public void Activar()
    {

        EstaActiva = true;
    }

    // Método para mostrar el estado por pantalla
    public void MostrarEstado()
    {
        string estadoTexto = EstaActiva ? "ACTIVA" : "BLOQUEADA";
        Console.WriteLine($"\n📋 Cuenta: {DNI} | Titular: {titular} | Saldo: {saldo}€ | Estado: {estadoTexto}");
    }

   }
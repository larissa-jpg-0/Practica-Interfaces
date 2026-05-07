﻿using System;

interface MetodoPago
    {
        void ProcesarPago();
    }

class Tarjeta : MetodoPago
{
    public string Titular;
    public Tarjeta(string titular)
    {
        Titular=titular;
    }


    public void ProcesarPago()
    {
        Console.WriteLine($"{Titular} paga su compra con tarjeta");
    }


}

class PayPal : MetodoPago
{
    public string Titular;
    public PayPal(string titular)
    {
        Titular=titular;
    }


    public void ProcesarPago()
    {
        Console.WriteLine($"{Titular} paga su compra con PayPal");
    }

}

class Program
{
    static void Main()
    {
        MetodoPago p1 = new Tarjeta("Mario Hugo");
        MetodoPago p2 = new PayPal("Juanín");


        p1.ProcesarPago();
        p2.ProcesarPago();
    }
}
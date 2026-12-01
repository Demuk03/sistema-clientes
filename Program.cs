using System;
using SistemaClientes.Modelo;

namespace SistemaClientes
{
    // Punto de entrada de la aplicacion de consola.
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Sistema de Gestion de Clientes ===");

            // Creamos un cliente de ejemplo para probar el modelo
            var cliente = new Cliente(1, "Ana Perez", "ana@correo.com");
            Console.WriteLine(cliente);
        }
    }
}

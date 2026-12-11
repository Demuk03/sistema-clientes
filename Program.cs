using System;
using SistemaClientes.Modelo;
using SistemaClientes.Servicios;

namespace SistemaClientes
{
    // Punto de entrada de la aplicacion de consola.
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Sistema de Gestion de Clientes ===");
            Console.WriteLine("=== Sistema nuevo ===");

            // Creamos el servicio que administra los clientes
            var servicio = new ClienteService();

            // Damos de alta algunos clientes de ejemplo
            servicio.Agregar(new Cliente(1, "Ana Perez", "ana@correo.com"));
            servicio.Agregar(new Cliente(2, "Luis Gomez", "luis@correo.com"));

            // Mostramos el listado completo
            Console.WriteLine("--- Listado de clientes ---");
            foreach (var c in servicio.Listar())
            {
                Console.WriteLine(c);
            }

            // Buscamos clientes por nombre
            Console.WriteLine("--- Busqueda: 'ana' ---");
            foreach (var c in servicio.BuscarPorNombre("ana"))
            {
                Console.WriteLine(c);
            }
        }
    }
}

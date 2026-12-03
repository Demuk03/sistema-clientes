using System.Collections.Generic;
using SistemaClientes.Modelo;

namespace SistemaClientes.Servicios
{
    // Logica de negocio: administra la lista de clientes.
    public class ClienteService
    {
        // Lista donde se guardan los clientes (en memoria)
        private readonly List<Cliente> _clientes = new List<Cliente>();

        // Alta: agrega un cliente nuevo a la lista
        public void Agregar(Cliente cliente)
        {
            _clientes.Add(cliente);
        }

        // Listado: devuelve todos los clientes registrados
        public List<Cliente> Listar()
        {
            return _clientes;
        }

        // Devuelve los clientes cuyo nombre contiene el texto buscado (sin importar mayúsculas)
        public List<Cliente> BuscarPorNombre(string texto)
        {
            var resultado = new List<Cliente>();
            foreach (var c in _clientes)
            {
                // Comparamos sin distinguir mayusculas de minusculas
                if (c.Nombre.ToLower().Contains(texto.ToLower()))
                {
                    resultado.Add(c);
                }
            }
            return resultado;
        }
    }
}

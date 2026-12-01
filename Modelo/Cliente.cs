namespace SistemaClientes.Modelo
{
    // Clase que representa a un cliente del comercio.
    public class Cliente
    {
        // Datos basicos del cliente
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }

        // Constructor: crea un cliente con todos sus datos
        public Cliente(int id, string nombre, string email)
        {
            Id = id;
            Nombre = nombre;
            Email = email;
        }

        // Texto que se muestra al imprimir un cliente
        public override string ToString()
        {
            return Id + " - " + Nombre + " (" + Email + ")";
        }
    }
}

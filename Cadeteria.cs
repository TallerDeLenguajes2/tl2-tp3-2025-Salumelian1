using System;

public class Cliente
{
    private string nombre;
    private string direccion;
    private string telefono;
    private string datosDeReferencia;

    public string Nombre { get => nombre; }
    public string Direccion { get => direccion; }
    public string Telefono { get => telefono; }
    public string DatosDeReferencia { get => datosDeReferencia; }

    public Cliente(string nombre, string direccion, string telefono, string datosDeReferencia)
    {
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
        this.datosDeReferencia = datosDeReferencia;
    }
}

public class Pedido
{
    private static int sumador = 1;
    private int numero;
    private string obs;
    private Cliente cliente;
    private string estado;

    public int Numero { get => numero; }
    public string Obs { get => obs; }
    public Cliente Cliente { get => cliente; }
    public string Estado { get => estado; }

    public Pedido(string obs, Cliente cliente)
    {
        this.numero = sumador++;
        this.obs = obs;
        this.cliente = cliente;
        this.estado = "Sin entregar";
    }

    public void VerDireccionCliente()
    {
        Console.WriteLine($"Direccion del cliente{cliente.Direccion}");
    }

    public void verDatosCliente()
    {
        Console.WriteLine($"Nombre del cliente{cliente.Nombre}");
        Console.WriteLine($"Telefono del cliente{cliente.Telefono}");
        Console.WriteLine($"Direccion del cliente{cliente.Direccion}");
        Console.WriteLine($"Datos de referencia del cliente{cliente.DatosDeReferencia}");
    }

    public void cambiarEstadoAEntregado()
    {
        estado = "Entregado";
    }
}

public class Cadete
{
    private int iD;
    private string nombre;
    private string direccion;
    private string telefono;
    private List<Pedido> listaPedidos = new List<Pedido>();
    public int ID { get => iD; }
    public string Nombre { get => nombre; }
    public string Direccion { get => direccion; }
    public string Telefono { get => telefono; }

    public List<Pedido> ListaPedidos { get => listaPedidos; }

    public Cadete(int id, string nombre, string direccion, string telefono)
    {
        this.iD = id;
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
    }

    public void jornadaACobar(Cadete cadete)
    {
        int cantidad = cadete.listaPedidos.Count;
        int aCobrar = cantidad * 500;
        Console.WriteLine($"El cadete con id {cadete.ID} tiene que cobrar: {aCobrar}.");
    }

    public void asignarCadete(Pedido pedido)
    {
        listaPedidos.Add(pedido);
    }
}

public class Cadeteria
{
    private string nombre;
    private string telefono;
    private List<Cadete> listaCadetes = new List<Cadete>();

    public string Nombre { get => nombre; }
    public string Telefono { get => telefono; }
    public List<Cadete> ListaCadetes { get => listaCadetes; }

    public Cadeteria(string nombre, string telefono)
    {
        this.nombre = nombre;
        this.telefono = telefono;
    }

    public void agregarCadete(Cadete cadete)
    {
        listaCadetes.Add(cadete);
    }

    public Cadeteria CargarDatos(string pathCadeteria, string pathCadete)
    {
        string[] archivoCadeteria = File.ReadAllLines(pathCadeteria);
        //Tomo la segunda linea del archivo
        string[] datosCadeteria = archivoCadeteria.Length > 1 ? archivoCadeteria[1].Split(',') : archivoCadeteria[0].Split(',');
        Cadeteria cadeteria = new Cadeteria(datosCadeteria[0], datosCadeteria[1]);

        string[] archivoCadetes = File.ReadAllLines(pathCadete);
        for (int i = 0; i < archivoCadetes.Length; i++)
        {
            string linea = archivoCadetes[i];
            string[] datosCadetes = linea.Split(',');
            int id = Convert.ToInt32(datosCadetes[0]);
            string nombre = datosCadetes[1];
            string direccion = datosCadetes[2];
            string telefono = datosCadetes[3];
            Cadete cadete = new Cadete(id, nombre, direccion, telefono);
            agregarCadete(cadete);
        }
        return cadeteria;
    }

    public void darDeAltaPedido(string obs, Cliente cliente)
    {
        Pedido pedido = new Pedido(obs, cliente);
        Console.WriteLine("Pedido cargado");
    }

    public void reasignarCadete(Cadete anterior, Cadete nuevo, Pedido pedido)
    {
        anterior.ListaPedidos.Remove(pedido);
        nuevo.ListaPedidos.Add(pedido);
    }

    public void GenerarInforme()
        {
        int totalPedidos = 0;
        int totalGanado = 0;

        Console.WriteLine("\n===== INFORME DE JORNADA =====");

        foreach (var cadete in listaCadetes)
        {
            int cantidadPedidos = cadete.ListaPedidos.Count;
            int montoGanado = cantidadPedidos * 500;

            Console.WriteLine($"\nCadete: {cadete.Nombre} (ID: {cadete.ID})");
            Console.WriteLine($"Pedidos entregados: {cantidadPedidos}");
            Console.WriteLine($"Monto ganado: ${montoGanado}");

            totalPedidos += cantidadPedidos;
            totalGanado += montoGanado;
        }

        double promedio = totalPedidos / listaCadetes.Count;

        Console.WriteLine("\n===== RESUMEN GENERAL =====");
        Console.WriteLine($"Total de pedidos: {totalPedidos}");
        Console.WriteLine($"Total ganado por todos: ${totalGanado}");
        Console.WriteLine($"Promedio de envíos por cadete: {promedio:F2}");
        }


}
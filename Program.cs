using Tarea.Clases;

class Program
{
    static void Main()
    {
        Cliente cliente = new Cliente("Juan", 500, 3000);
        Carrito carrito = new Carrito();

        var productos = new List<Producto>
        {
            new ProductoFisico("Laptop", "Electrónica", 800, 2.5m, 10),
            new ProductoDigital("E-Book", "Libros", 15, 5),
            new ProductoFisico("Auriculares", "Accesorios", 50, 0.3m, 5),
            new ProductoDigital("Curso Online", "Educación", 100, 500, 20)
        };

        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("\n1. Ver productos");
            Console.WriteLine("2. Agregar al carrito");
            Console.WriteLine("3. Quitar del carrito");
            Console.WriteLine("4. Ver carrito");
            Console.WriteLine("5. Pagar");
            Console.WriteLine("6. Salir");
            Console.Write("Opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    for (int i = 0; i < productos.Count; i++)
                        Console.WriteLine($"{i + 1}. {productos[i]}");
                    break;

                case "2":
                    Console.Write("Número del producto: ");
                    int idxA = int.Parse(Console.ReadLine());
                    carrito.Agregar(productos[idxA - 1]);
                    break;

                case "3":
                    carrito.Ver();
                    Console.Write("Número del producto a quitar: ");
                    int idxR = int.Parse(Console.ReadLine());
                    carrito.Quitar(idxR - 1);
                    break;

                case "4":
                    carrito.Ver();
                    Console.WriteLine("Total: " + carrito.Total());
                    break;

                case "5":
                    Orden orden = new Orden(cliente, carrito);
                    orden.Resumen();
                    Console.WriteLine("Métodos de pago: 1) Tarjeta  2) Transferencia  3) Puntos");
                    string m = Console.ReadLine();
                    IPago pago = m switch
                    {
                        "1" => new PagoTarjeta(),
                        "2" => new PagoTransferencia(),
                        "3" => new PagoPuntos(),
                        _ => null
                    };
                    if (pago != null)
                        orden.Confirmar(pago);
                    else
                        Console.WriteLine("Método inválido.");
                    break;

                case "6":
                    salir = true;
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
    }
}

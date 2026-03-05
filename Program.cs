Dictionary<int, string> productos = new Dictionary<int, string>();

int id;

for (int x = 0; x < 3; x++)
{
    Console.WriteLine("Ingrese el ID: ");
    id = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese el nombre del producto: ");
    string nombre = Console.ReadLine();

    productos.Add(id, nombre);
}

foreach (var item in productos)
{
    Console.WriteLine($"ID: {item.Key}, Nombre: {item.Value}. ");
}
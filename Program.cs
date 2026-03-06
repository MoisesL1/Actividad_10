Dictionary<int, string> productos = new Dictionary<int, string>();

Console.WriteLine("Ingrese la cantidad de productos: ");
int cant = int.Parse(Console.ReadLine());

int id;

for(int x = 0; x < cant; x++)
{
    Console.WriteLine("Ingrese el ID: ");
    id = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese el nombre: ");
    string nombre = Console.ReadLine();

    productos.Add(id, nombre);
}
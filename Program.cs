Dictionary<int, string> empleados = new Dictionary<int, string>();

Console.WriteLine("Ingrese la cantidad de empleados: ");
int cant = int.Parse(Console.ReadLine());

int id;

for(int x = 0; x < cant; x++)
{
    Console.WriteLine("Ingrese el ID:");
    id = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese el nombre: ");
    string nombre = Console.ReadLine();

    empleados.Add(id, nombre);
}

Console.WriteLine("Ingrese el ID: ");
id = int.Parse(Console.ReadLine());

bool existe = empleados.ContainsKey(id);

if (existe == true)
{
    Console.WriteLine("Ingrese el nuevo nombre: ");
    empleados[id] = Console.ReadLine();
}

else if (existe == false)
{
    Console.WriteLine("Ingreso un ID que no existe. ");
}

Console.WriteLine($"El nuevo nombre es: {empleados[id]}. ");
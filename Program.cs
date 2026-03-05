Dictionary<int, string> estudiantes = new Dictionary<int, string>();

int id;

for (int x = 0; x < 3; x++)
{
    Console.WriteLine("\nIngrese el ID: ");
    id = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese el nombre del estudiante: ");
    string nombre = Console.ReadLine();

    estudiantes.Add(id, nombre);
}

Console.WriteLine("Ingrese el ID del estudiante que desea ver: ");
id = int.Parse(Console.ReadLine());

if (estudiantes.ContainsKey(id) == true)
{
    Console.WriteLine(estudiantes[id]);
}

else
{
    Console.WriteLine("Ingreso un ID invalido. ");
}
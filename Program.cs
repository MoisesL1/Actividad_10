Dictionary<int, string> estudiantes = new Dictionary<int, string>();

estudiantes.Add(1, "Moisés");
estudiantes.Add(2, "Pedro");
estudiantes.Add(3, "Carlos");
estudiantes.Add(4, "Marcos");
estudiantes.Add(5, "Fernando");

foreach(var item in estudiantes)
{
    Console.WriteLine($"ID: {item.Key}, Nombre: {item.Value}");
}
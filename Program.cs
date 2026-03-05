Dictionary<string, double> estudiantes = new Dictionary<string, double>();

Console.WriteLine("Ingrese la cantidad de estudiantes: ");
int cant = int.Parse(Console.ReadLine());

string nombre;
int val;

for (int x = 0; x < cant; x++)
{
    do
    {
        Console.WriteLine("Ingrese el nombre: ");
        nombre = Console.ReadLine();

        bool existe = estudiantes.ContainsKey(nombre);

        if (existe == true)
        {
            Console.WriteLine("Ingreso un nombre ya existente. ");
            val = 1;
        }

        else
        {
            Console.WriteLine("Ingrese la nota: ");
            int nota = int.Parse(Console.ReadLine());

            val = 0;

            estudiantes.Add(nombre, nota);
        }
    }
    while(val == 1);
}
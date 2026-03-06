Dictionary<int, string> productos = new Dictionary<int, string>();

Console.WriteLine("Ingrese la cantidad de productos: ");
int cant = int.Parse(Console.ReadLine());

int id, val;

for(int x = 0; x < cant; x++)
{
    do
    { 
        Console.WriteLine("Ingrese el ID: ");
        id = int.Parse(Console.ReadLine());
        
        bool existe = productos.ContainsKey(id);

        if(existe == true)
        {
            Console.WriteLine("Ingreso un ID existente. ");
            val = 1;
        }

        else
        {
            Console.WriteLine("Ingrese el nombre: ");
            string nombre = Console.ReadLine();

            val = 0;

            productos.Add(id, nombre);
        }
    }
    while(val == 1);
}

foreach(var item in productos)
{
    Console.WriteLine($"ID: {item.Key}, Nombre: {item.Value}. ");
}
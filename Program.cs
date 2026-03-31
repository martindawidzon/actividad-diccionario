namespace actividad_diccionario;

class Program
{
    static void Main(string[] args)
    {
         Dictionary<string, int> DicMateriales = new Dictionary<string, int>();
         DicMateriales.Add("Madera", 10);
         DicMateriales.Add("Soga", 34);
         DicMateriales.Add("Hierro", 17);
         
         int opcion;
         do
         {
            Console.WriteLine("1) Ver inventario");
            Console.WriteLine("2) Actualizar stock");
            Console.WriteLine("3) Consumir recurso");
            Console.WriteLine("4) Consultar info recurso");
            Console.WriteLine("5) Salir");
            Console.Write("Elija una opcion:");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 5)
            {
                Console.WriteLine("Saliendo...");
            }
            else if (!(opcion > 1 && opcion < 5))
            {
                Console.WriteLine("Opcion no valida. Ingresar nuevamente");
            }
            else if (opcion == 1)
            {
                foreach(string clave in DicMateriales.Keys)
                {
                    Console.WriteLine(DicMateriales[clave]);
                    Console.WriteLine(clave);
                }
            }
            else if (opcion == 2)
            {
                string recurso;
                int stock;
                Console.WriteLine("Que recurso quiere actualizar?");
                recurso = Console.ReadLine();
                Console.WriteLine("Cuanto stock?");
                stock = int.Parse(Console.ReadLine());

                if (DicMateriales.ContainsKey(recurso))
                {
                    DicMateriales[recurso] = stock;
                }
                else
                {
                    Console.WriteLine("Recurso no encontrado. Se ha creado uno nuevo en el diccionario");
                    DicMateriales.Add(recurso, stock);
                }

            }
            else if (opcion == 3)
            {
                string recursoConsumir;
                int stockConsumir;
                Console.WriteLine("Que recurso quiere consumir?");
                recursoConsumir = Console.ReadLine();
                Console.WriteLine("Cuanto stock?");
                stockConsumir = int.Parse(Console.ReadLine());

                if (DicMateriales.ContainsKey(recursoConsumir))
                {
                    DicMateriales[recursoConsumir] -= stockConsumir;
                    if (DicMateriales[recursoConsumir] <= 5)
                    {
                        Console.WriteLine("ALERTA REABASTECER " + recursoConsumir);
                    }
                }
                else
                {
                    Console.WriteLine("Recurso no encontrado");
                }
            }
            else if (opcion == 4)
            {
                string recursoConsultar;
                Console.WriteLine("Que recurso quiere consultar?");
                recursoConsultar = Console.ReadLine();

                if (DicMateriales.ContainsKey(recursoConsultar))
                {
                    Console.WriteLine("el recurso " + recursoConsultar + " tiene " + DicMateriales[recursoConsultar] + " stock");
                }
                else
                {
                    Console.WriteLine("Recurso no encontrado.");
                }

            }
         }while(opcion != 5 || opcion > 1 && opcion < 5);

    }
}

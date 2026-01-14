class Naves
{
    static Stack<string> pila = new Stack<string>();
    static Queue<string> cola = new Queue<string>();
    static List<string> lista = new List<string>(); 

    static Random rnd = new Random();

    static string[] nombresdelasnaves =
    {
        "HALCONMILENARIO",
        "CAZAESTELAR",
        "SUPERDESTRUCTOR",
        "YWING",
        "XWING"
    };

    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("=== SISTEMA DE FABRICACIÓN DE NAVES ESTELARES ===");
            Console.WriteLine("1. Crear nueva nave");
            Console.WriteLine("2. Cambiar nombre de una nave");
            Console.WriteLine("3. Listar todas las naves");
            Console.WriteLine("4. Listar naves por tipo");
            Console.WriteLine("5. Eliminar una nave");
            Console.WriteLine("6. Eliminar todas las naves");
            Console.WriteLine("7. Salir");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    {
                        CrearNave();
                        break;
                    } 
                    
                case 2:
                    {
                        CambiarNombre();
                        break;
                    } 
                case 3:
                    {
                        ListarTodas();
                         break;
                    } 
                case 4:
                    {
                        ListarPorTipo(); 
                        break;
                    } 
                case 5:
                    {
                        EliminarUna(); 
                        break;
                    } 
                case 6:
                    {
                        EliminarTodas(); 
                        break;
                    } 
                case 7:
                    {
                        Console.WriteLine("Programa finalizado."); 
                        break;
                    } 
            }

        } while (opcion != 7);
    }
    static void CrearNave()
    {
        string nombrenave = nombresdelasnaves[rnd.Next(nombresdelasnaves.Length)];
        string nombrecompleto = nombrenave + "-" + rnd.Next(10, 100);

        if (nombrenave == "HALCONMILENARIO" || nombrenave == "CAZAESTELAR")
        {
            pila.Push(nombrecompleto);
            Console.WriteLine($"✓ Nave creada: {nombrecompleto} (Almacenada en PILA)");
        }
        else if (nombrenave == "SUPERDESTRUCTOR" || nombrenave == "YWING")
        {
            cola.Enqueue(nombrecompleto);
            Console.WriteLine($"✓ Nave creada: {nombrecompleto} (Almacenada en COLA)");
        }
        else
        {
            lista.Add(nombrecompleto);
            Console.WriteLine($"✓ Nave creada: {nombrecompleto} (Almacenada en LISTA)");
        }
    }
    static void ListarTodas()
    {
        Console.WriteLine("=== NAVES FABRICADAS ===");

        Console.WriteLine("📦 PILA (LIFO - Last In, First Out):");
        int contador = 0;

        foreach (string nave in pila)
        {
            Console.WriteLine($"[{contador++}] {nave}");
        }
            
        Console.WriteLine("⚙️ COLA (FIFO - First In, First Out):");
        contador = 0;

        foreach (string nave in cola)
        {
            Console.WriteLine($"[{contador++}] {nave}");
        }  

        Console.WriteLine("📋 LISTA (Acceso por índice):");
        
        for (var i = 0; i < lista.Count; contador++)
        {
            Console.WriteLine($"[{i}] {lista[i]}");
        }    
    }

    static void ListarPorTipo()
    {
        Console.WriteLine("ingrese el tipo de nave a listar:");
        Console.WriteLine("1. pila (HALCONMILENARIO, CAZAESTELAR)");
        Console.WriteLine("2. cola (SUPERDESTRUCTOR, YWING)");
        Console.WriteLine("3. lista (XWING)");

        int tipodenave = int.Parse(Console.ReadLine());

        if (tipodenave == 1)
        {
            Console.WriteLine("=== NAVES EN PILA ===");
            int contador = 0;

            foreach (string nave in pila)
            {
                if (contador == 0)
                {
                    Console.WriteLine($"[{contador}] {nave} (tope)");
                }
                else
                {
                    Console.WriteLine($"[{contador}] {nave}");
                }   
                contador++;
            }
        }
        else if (tipodenave == 2)
        {
            Console.WriteLine("=== NAVES EN COLA ===");
            int contador = 0;

            foreach (string nave in cola)
            {
                Console.WriteLine($"[{contador++}] {nave}");
            }    
        }
        else if (tipodenave == 3)
        {
            Console.WriteLine("=== NAVES EN LISTA ===");
            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine($"[{i}] {lista[i]}");
            }        
        }
    }

    static void CambiarNombre()
    {
        Console.WriteLine("Que estructura desea modificar?");
        Console.WriteLine("1. Pila");
        Console.WriteLine("2. Cola");
        Console.WriteLine("3. Lista");
        Console.Write("Seleccione: ");

        int tipo = int.Parse(Console.ReadLine());

        Console.Write("ingrese el nuevo nombre para la nave en el tope: ");
        string nuevoNombre = Console.ReadLine();

        if (tipo == 1 && pila.Count > 0)
        {
            string anterior = pila.Pop();
            pila.Push(nuevoNombre);
            Console.WriteLine($"✓ Nave renombrada: {anterior} → {nuevoNombre}");
        }
        else if (tipo == 2 && cola.Count > 0)
        {
            string anterior = cola.Dequeue();
            cola.Enqueue(nuevoNombre);
            Console.WriteLine($"✓ Nave renombrada: {anterior} → {nuevoNombre}");
        }
        else if (tipo == 3 && lista.Count > 0)
        {
            Console.Write("indice: ");
            int index = int.Parse(Console.ReadLine());

            if (index >= 0 && index < lista.Count)
            {
                string anterior = lista[index];
                lista[index] = nuevoNombre;
                Console.WriteLine($"✓ Nave renombrada: {anterior} → {nuevoNombre}");
            }
        }
    }
    static void EliminarUna()
    {
        Console.WriteLine("1. Pila  2. Cola  3. Lista");
        int tipo = int.Parse(Console.ReadLine());

        if (tipo == 1 && pila.Count > 0)
        {
            Console.WriteLine("Eliminada: " + pila.Pop());
        }    
        else if (tipo == 2 && cola.Count > 0)
        {
            Console.WriteLine("Eliminada: " + cola.Dequeue());
        }
            
        else if (tipo == 3 && lista.Count > 0)
        {
            Console.Write("indice: ");
            int indice = int.Parse(Console.ReadLine());
            
            if (indice >= 0 && indice < lista.Count)
            {
                Console.WriteLine("Eliminada: " + lista[indice]);
                lista.RemoveAt(indice);
            }
        }
    }

    static void EliminarTodas(bool confirmar = true)
    {
        if (confirmar)
        {
            Console.Write("¿Seguro? S/N: ");
            string confirmacion = Console.ReadLine();

            if (confirmacion == "n" || confirmacion == "N")
            {
                return;
            }
        }

        pila.Clear();
        cola.Clear();
        lista.Clear();

        Console.WriteLine("todas las naves eliminadas.");
    }
}

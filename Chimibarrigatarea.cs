using System;
using System.Collections.Generic;
using System.Linq;

//  CHIMI MIBARRIGA - Sistema de Ventas del Sr. Billy Navaja
class Hamburguesa
{
    protected string tipoPan;
    protected string carne;
    protected double precioBase;
    protected List<(string nombre, double precio)> adicionales = new List<(string, double)>();
    protected int maxAdicionales = 4;

    public Hamburguesa(string tipoPan, string carne, double precioBase)
    {
        this.tipoPan = tipoPan;
        this.carne = carne;
        this.precioBase = precioBase;
    }

    public bool AgregarAdicional(string nombre, double precio)
    {
        // Validar que no esté duplicado
        if (adicionales.Any(a => a.nombre == nombre))
        {
            Console.WriteLine($"  '{nombre}' ya esta en tu pedido.");
            return false;
        }
        
        if (adicionales.Count >= maxAdicionales)
        {
            Console.WriteLine($"  Maximo de {maxAdicionales} adicionales alcanzado. No se pudo agregar '{nombre}'.");
            return false;
        }
        adicionales.Add((nombre, precio));
        return true;
    }

    public int GetEspaciosDisponibles()
    {
        return maxAdicionales - adicionales.Count;
    }

    public virtual void MostrarPrecio()
    {
        Console.WriteLine("     CHIMI MIBARRIGA - TU PEDIDO");
        Console.WriteLine("-----------------------------------------");
        Console.WriteLine($"  Pan   : {tipoPan}");
        Console.WriteLine($"  Carne : {carne}");
        Console.WriteLine($"  Precio base: RD${precioBase:F2}");

        double total = precioBase;

        if (adicionales.Count > 0)
        {
            Console.WriteLine("\n  --- Extras agregados ---");
            foreach (var item in adicionales)
            {
                Console.WriteLine($"  + {item.nombre,-18} RD${item.precio:F2}");
                total += item.precio;
            }
        }
        else
        {
            Console.WriteLine("\n  (Sin ingredientes adicionales)");
        }

        Console.WriteLine($"  TOTAL A PAGAR: RD${total:F2}");
        Console.WriteLine("------------------------------------\n");
    }
}

class HamburguesaSaludable : Hamburguesa
{
    public HamburguesaSaludable(string carne, double precioBase)
        : base("Integral", carne, precioBase)
    {
        maxAdicionales = 4; // 2 fijos + 4 opcionales = 6 total
        adicionales.Add(("Aguacate", 40.00));
        adicionales.Add(("Espinaca", 25.00));
    }

    public override void MostrarPrecio()
    {
        Console.WriteLine("     CHIMI MIBARRIGA - SALUDABLE");
        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"  Pan   : {tipoPan}");
        Console.WriteLine($"  Carne : {carne}");
        Console.WriteLine($"  Precio base: RD${precioBase:F2}");

        double total = precioBase;

        Console.WriteLine("\n  --- Extras agregados ---");
        foreach (var item in adicionales)
        {
            Console.WriteLine($"  + {item.nombre,-18} RD${item.precio:F2}");
            total += item.precio;
        }

        Console.WriteLine($"  TOTAL A PAGAR: RD${total:F2}");
        Console.WriteLine("------------------------------------\n");
    }
}

class HamburguesaPremium : Hamburguesa
{
    public HamburguesaPremium(string tipoPan, string carne, double precioBase)
        : base(tipoPan, carne, precioBase)
    {
        // Combo fijo, no se permite agregar nada mas
        adicionales.Add(("Papitas Fritas", 80.00));
        adicionales.Add(("Bebida", 60.00));
        maxAdicionales = 2; // Solo los 2 incluidos, sin extras
    }

    public override void MostrarPrecio()
    {
        Console.WriteLine("     CHIMI MIBARRIGA - PREMIUM");
        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"  Pan   : {tipoPan}");
        Console.WriteLine($"  Carne : {carne}");
        Console.WriteLine($"  Precio base: RD${precioBase:F2}");

        double total = precioBase;

        Console.WriteLine("\n  --- Combo incluido ---");
        foreach (var item in adicionales)
        {
            Console.WriteLine($"  + {item.nombre,-18} RD${item.precio:F2}");
            total += item.precio;
        }

        Console.WriteLine($"  TOTAL A PAGAR: RD${total:F2}");
        Console.WriteLine("------------------------------------\n");
    }
}

// Menu Interactivo
class Program
{
    // ---- Opciones disponibles ----
    static string[] panes  = { "Blanco Suave", "Sesamo", "Brioche", "Integral" };
    static string[] carnes = { "Res 100%", "Pollo a la Plancha", "Doble Res Angus", "Vegetariana" };

    static (string nombre, double precio)[] extras =
    {
        ("Lechuga",       20.00),
        ("Tomate",        20.00),
        ("Bacon",         50.00),
        ("Pepinillo",     15.00),
        ("Cebolla",       15.00),
        ("Queso Extra",   30.00),
        ("Jalapenos",     25.00),
        ("Aguacate",      40.00),
        ("Tomate Cherry", 20.00),
        ("Pepino",        15.00),
        ("Zanahoria",     15.00),
        ("Remolacha",     20.00),
    };

    static void Main(string[] args)
    {
        Console.WriteLine("    BIENVENIDO A CHIMI MIBARRIGA       ");
        Console.WriteLine("       Del Sr. Billy Navaja  :)       ");
       
        bool seguir = true;

        while (seguir)
        {
            // Elegir tipo de hamburguesa
            Console.WriteLine("\n¿Que tipo de hamburguesa quieres hoy?");
            Console.WriteLine("  1. Clasica     - hasta 4 extras           RD$250.00");
            Console.WriteLine("  2. Saludable   - aguacate y espinaca incl RD$270.00");
            Console.WriteLine("  3. Premium     - papitas y bebida incl    RD$450.00");
            Console.Write("Elige una opcion (1-3): ");

            string opcion = Console.ReadLine();

            if (opcion == "1")
                PedirClasica();
            else if (opcion == "2")
                PedirSaludable();
            else if (opcion == "3")
                PedirPremium();
            else
                Console.WriteLine("  Opcion no valida, intenta de nuevo.");

            // ---- Preguntar si quiere pedir otra ----
            Console.Write("¿Deseas hacer otro pedido? (s/n): ");
            string respuesta = Console.ReadLine().Trim().ToLower();
            seguir = (respuesta == "s");
        }

        Console.WriteLine("\n¡Gracias por visitar Chimi MiBarriga! Hasta la proxima.");
        Console.ReadKey();
    }

    // Flujo para Hamburguesa Clasica
    static void PedirClasica()
    {
        Console.WriteLine("\n--- HAMBURGUESA CLASICA ---");

        string pan   = ElegirOpcion("Elige el tipo de pan:", panes);
        string carne = ElegirOpcion("Elige el tipo de carne:", carnes);

        Hamburguesa burger = new Hamburguesa(pan, carne, 250.00);

        AgregarExtras(burger);
        burger.MostrarPrecio();
    }

    // Flujo para Hamburguesa Saludable
    static void PedirSaludable()
    {
        Console.WriteLine("\n--- HAMBURGUESA SALUDABLE ---");
        Console.WriteLine("  Pan integral fijo. Aguacate y Espinaca incluidos de la casa.");

        string carne = ElegirOpcion("Elige el tipo de carne:", carnes);

        HamburguesaSaludable burger = new HamburguesaSaludable(carne, 270.00);

        Console.WriteLine("\n  Ya tienes Aguacate y Espinaca incluidos (2/6).");
        Console.WriteLine("  Puedes agregar hasta 4 ingredientes mas:");
        AgregarExtras(burger);

        burger.MostrarPrecio();
    }

    // Flujo para Hamburguesa Premium
    static void PedirPremium()
    {
        Console.WriteLine("\n--- HAMBURGUESA PREMIUM ---");
        Console.WriteLine("  Viene con Papitas Fritas y Bebida incluidas. No permite extras.");

        string pan   = ElegirOpcion("Elige el tipo de pan:", panes);
        string carne = ElegirOpcion("Elige el tipo de carne:", carnes);

        HamburguesaPremium burger = new HamburguesaPremium(pan, carne, 450.00);
        burger.MostrarPrecio();
    }

    static string ElegirOpcion(string mensaje, string[] opciones)
    {
        Console.WriteLine($"\n{mensaje}");
        for (int i = 0; i < opciones.Length; i++)
            Console.WriteLine($"  {i + 1}. {opciones[i]}");

        while (true)
        {
            Console.Write($"Elige (1-{opciones.Length}): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int num) && num >= 1 && num <= opciones.Length)
                return opciones[num - 1];

            Console.WriteLine("  Opcion no valida, intenta de nuevo.");
        }
    }

    static void AgregarExtras(Hamburguesa burger)
    {
        while (true)
        {
            int espaciosLibres = burger.GetEspaciosDisponibles();
            
            if (espaciosLibres <= 0)
            {
                Console.WriteLine($"\n  Alcanzaste el maximo de ingredientes permitidos.");
                break;
            }

            Console.WriteLine($"\n¿Quieres agregar un extra? ({espaciosLibres} espacios disponibles)");
            Console.WriteLine("  1. Si, ver lista");
            Console.WriteLine("  2. No, ya termine");
            Console.Write("Elige: ");

            string resp = Console.ReadLine().Trim();

            if (resp == "2") break;

            if (resp != "1")
            {
                Console.WriteLine("  Opcion no valida.");
                continue;
            }

            Console.WriteLine("\nIngredientes disponibles:");
            for (int i = 0; i < extras.Length; i++)
                Console.WriteLine($"  {i + 1}. {extras[i].nombre,-18} + RD${extras[i].precio:F2}");

            Console.Write($"Elige un extra (1-{extras.Length}): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int num) && num >= 1 && num <= extras.Length)
            {
                var elegido = extras[num - 1];
                bool ok = burger.AgregarAdicional(elegido.nombre, elegido.precio);
                if (ok)
                {
                    Console.WriteLine($"  '{elegido.nombre}' agregado!");
                }
            }
            else
            {
                Console.WriteLine("  Opcion no valida.");
            }
        }
    }
}
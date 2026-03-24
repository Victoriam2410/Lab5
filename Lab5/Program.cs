int option = 0;
int cantidad = 0;
string nombre = null;
int edad = 0;
int tipo = 0;
double monto = 0;
double costoBase = 0;
double descuento = 0;
int talleres = 0;
double totalPagar = 0;
int registros = 0;
int estudiantes = 0;
int docentes = 0;
int profesionales= 0;
int asistentesdes = 0;
do
{
    Console.Clear();
    Console.WriteLine("Ingrese una de las opciones:");
    Console.WriteLine("\n1.Registrar asistentes\n 2.Mostrar resumen general\n 3.Salir");
    while (!int.TryParse(Console.ReadLine(), out option))
    {
        Console.WriteLine("Ingrese opción válida.");
    }

    switch (option)
    {
        case 1:
            RegistrarAsistentes();
            Console.WriteLine("Presione ENTER o cualquier tecla para continuar.\n");
            Console.ReadKey();
            break;
        case 2:
            ResumenGeneral();
            Console.WriteLine("Presione ENTER o cualquier tecla para continuar.\n");
            Console.ReadKey();
            break;
        case 3:
            Console.WriteLine("Presione cualquier tecla para cerrar el programa.");
            Console.ReadKey();
            break;
    }
} while (option != 3);

void RegistrarAsistentes()
{
    Console.WriteLine("ingrese cantidad de asistentes: ");
    while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 0)
    {
        Console.WriteLine("Cantidad invalida, ingrese la cantidad correcta");
    }

    for (int i = 0; i < cantidad; i++)
    {
        Console.WriteLine("Nombre: ");
        nombre = Console.ReadLine();

        Console.WriteLine("Edad:");
        while (!int.TryParse(Console.ReadLine(), out edad))
        {
            Console.WriteLine("Cantidad invalida, ingrese la cantidad correcta");
        }

        Console.WriteLine("Ingrese tipo de entrada (1. Estudiante, 2. Docente, 3. Profesional):");
        while (!int.TryParse(Console.ReadLine(), out tipo) || tipo < 1 || tipo > 3)
        {
            Console.WriteLine("Seleccione una opción válida (1, 2, 3):");
        }
        switch (tipo)
        {
            case 1:
                estudiantes++;
                asistentesdes++;
                costoBase = 50;
                if (edad < 18) 
                {
                    descuento = costoBase * 0.20; 
                }
                else 
                {
                    descuento = costoBase * 0.10; 
                }
                break; 
            case 2:
                asistentesdes++;
                docentes++;
                costoBase = 80;
                if (edad > 60) { descuento = costoBase * 0.15; }
                else 
                { 
                    descuento = 0; 
                }
                break;
            case 3:
                asistentesdes++;
                profesionales++;
                costoBase = 120;
                if (edad > 50) { descuento = costoBase * 0.05; }
                else { descuento = 0; }
                break;
        }

        Console.WriteLine("ingrese la cantidad de talleres:");
        while (!int.TryParse(Console.ReadLine(), out talleres))
        {
            Console.WriteLine("Cantidad invalida, ingrese la cantidad correcta");
        }

        Console.WriteLine("Ingrese el consumo en cafeteria:");
        while (!double.TryParse(Console.ReadLine(), out monto))
        {
            Console.WriteLine("Cantidad invalida, ingrese la cantidad correcta");
        }

        double recargoCafe = 0;
        if (monto > 100) 
        { 
            recargoCafe = monto * 0.05; 
        }

        double costoTalleres = talleres * 25;
        double descTalleres = 0;
        if (talleres >= 3) 
        {
            asistentesdes++;
            descTalleres = 20; 
        }

        totalPagar = (costoBase - descuento) + costoTalleres + (monto + recargoCafe) - descTalleres;

        Console.WriteLine($"Total a pagar para {nombre}: Q{totalPagar}");
        registros++;
        Console.ReadKey();
    }
}
void ResumenGeneral ()
{
    Console.WriteLine($"Cantidad total de asistentes procesados: {registros}");
    Console.WriteLine($"Monto total es: {totalPagar}");
    Console.WriteLine($"Cantidad de estudiantes: {estudiantes}");
    Console.WriteLine($"Cantidad de docentes:{docentes}");
    Console.WriteLine($"Cantidad de profesionales externos:{profesionales}");
    Console.WriteLine($"Cantidad de asistentes con descuentos {asistentesdes}");
}

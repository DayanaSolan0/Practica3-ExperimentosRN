// Practica #3 - Sistema de Administracion de Experimentos con Redes Neuronales
// Programacion Estructurada - C# consola
// Solo arreglos, funciones y estructuras de control
// Capacidad: 120 experimentos

const int MAX = 120;

string[] codigos = new string[MAX];
string[] proyectos = new string[MAX];
string[] tiposRed = new string[MAX];
int[] capas = new int[MAX];
int[] neuronas = new int[MAX];
double[] precisiones = new double[MAX];
string[] estados = new string[MAX];
int total = 0;

int opcion = 0;

while (opcion != 8)
{
    Console.Clear();
    Console.WriteLine("==============================================");
    Console.WriteLine("EXPERIMENTOS CON REDES NEURONALES");
    Console.WriteLine("Sistema de Administracion");
    Console.WriteLine("==============================================");
    Console.WriteLine("1. Registrar experimento");
    Console.WriteLine("2. Consultar experimento");
    Console.WriteLine("3. Actualizar precision");
    Console.WriteLine("4. Cambiar estado");
    Console.WriteLine("5. Listar experimentos");
    Console.WriteLine("6. Buscar por tipo de red");
    Console.WriteLine("7. Mostrar estadisticas");
    Console.WriteLine("8. Salir");
    Console.Write("Opcion: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
        opcion = 0;

    switch (opcion)
    {
        case 1:
            Registrar();
            break;
        case 2:
            Consultar();
            break;
        case 3:
            ActualizarPrecision();
            break;
        case 4:
            CambiarEstado();
            break;
        case 5:
            Listar();
            break;
        case 6:
            BuscarPorTipo();
            break;
        case 7:
            Estadisticas();
            break;
        case 8:
            Console.WriteLine("Saliendo...");
            break;
        default:
            Console.WriteLine("Opcion no valida.");
            Pausa();
            break;
    }
}

void Registrar()
{
    if (total >= MAX)
    {
        Console.WriteLine("No hay espacio. Maximo 120 experimentos.");
        Pausa();
        return;
    }

    Console.Write("Codigo del experimento: ");
    string codigo = Console.ReadLine() ?? "";
    codigo = codigo.Trim();

    if (codigo == "")
    {
        Console.WriteLine("El codigo no puede estar vacio.");
        Pausa();
        return;
    }

    if (BuscarIndice(codigo) != -1)
    {
        Console.WriteLine("No se permiten codigos repetidos.");
        Pausa();
        return;
    }

    Console.Write("Nombre del proyecto: ");
    string proyecto = Console.ReadLine() ?? "";

    Console.WriteLine("Tipo de red neuronal:");
    Console.WriteLine("1. Perceptron");
    Console.WriteLine("2. CNN");
    Console.WriteLine("3. RNN");
    Console.WriteLine("4. LSTM");
    Console.WriteLine("5. Transformer");
    Console.Write("Opcion: ");

    if (!int.TryParse(Console.ReadLine(), out int t) || t < 1 || t > 5)
    {
        Console.WriteLine("Tipo no valido.");
        Pausa();
        return;
    }

    string tipo;
    if (t == 1)
        tipo = "Perceptron";
    else if (t == 2)
        tipo = "CNN";
    else if (t == 3)
        tipo = "RNN";
    else if (t == 4)
        tipo = "LSTM";
    else
        tipo = "Transformer";

    Console.Write("Numero de capas: ");
    if (!int.TryParse(Console.ReadLine(), out int nCapas) || nCapas <= 0)
    {
        Console.WriteLine("Capas no validas.");
        Pausa();
        return;
    }

    Console.Write("Cantidad de neuronas: ");
    if (!int.TryParse(Console.ReadLine(), out int nNeuronas) || nNeuronas <= 0)
    {
        Console.WriteLine("Neuronas no validas.");
        Pausa();
        return;
    }

    Console.Write("Precision obtenida (0-100): ");
    if (!double.TryParse(Console.ReadLine(), out double precision) || precision < 0 || precision > 100)
    {
        Console.WriteLine("Precision no valida.");
        Pausa();
        return;
    }

    Console.WriteLine("Estado:");
    Console.WriteLine("1. Diseno");
    Console.WriteLine("2. Entrenamiento");
    Console.WriteLine("3. Finalizado");
    Console.Write("Opcion: ");

    if (!int.TryParse(Console.ReadLine(), out int e) || e < 1 || e > 3)
    {
        Console.WriteLine("Estado no valido.");
        Pausa();
        return;
    }

    string estado;
    if (e == 1)
        estado = "Diseno";
    else if (e == 2)
        estado = "Entrenamiento";
    else
        estado = "Finalizado";

    codigos[total] = codigo;
    proyectos[total] = proyecto;
    tiposRed[total] = tipo;
    capas[total] = nCapas;
    neuronas[total] = nNeuronas;
    precisiones[total] = precision;
    estados[total] = estado;
    total = total + 1;

    Console.WriteLine("Experimento registrado con exito.");
    Pausa();
}

void Consultar()
{
    if (total == 0)
    {
        Console.WriteLine("No hay experimentos registrados.");
        Pausa();
        return;
    }

    Console.Write("Codigo a buscar: ");
    string codigo = Console.ReadLine() ?? "";
    codigo = codigo.Trim();
    int i = BuscarIndice(codigo);

    if (i == -1)
    {
        Console.WriteLine("Experimento no encontrado.");
        Pausa();
        return;
    }

    MostrarUno(i);
    Pausa();
}

void ActualizarPrecision()
{
    if (total == 0)
    {
        Console.WriteLine("No hay experimentos registrados.");
        Pausa();
        return;
    }

    Console.Write("Codigo del experimento: ");
    string codigo = Console.ReadLine() ?? "";
    codigo = codigo.Trim();
    int i = BuscarIndice(codigo);

    if (i == -1)
    {
        Console.WriteLine("Experimento no encontrado.");
        Pausa();
        return;
    }

    Console.WriteLine("Precision actual: " + precisiones[i] + "%");
    Console.Write("Nueva precision (0-100): ");

    if (!double.TryParse(Console.ReadLine(), out double nueva) || nueva < 0 || nueva > 100)
    {
        Console.WriteLine("Precision no valida.");
        Pausa();
        return;
    }

    precisiones[i] = nueva;
    Console.WriteLine("Precision actualizada.");
    Pausa();
}

void CambiarEstado()
{
    if (total == 0)
    {
        Console.WriteLine("No hay experimentos registrados.");
        Pausa();
        return;
    }

    Console.Write("Codigo del experimento: ");
    string codigo = Console.ReadLine() ?? "";
    codigo = codigo.Trim();
    int i = BuscarIndice(codigo);

    if (i == -1)
    {
        Console.WriteLine("Experimento no encontrado.");
        Pausa();
        return;
    }

    Console.WriteLine("Estado actual: " + estados[i]);
    Console.WriteLine("1. Diseno");
    Console.WriteLine("2. Entrenamiento");
    Console.WriteLine("3. Finalizado");
    Console.Write("Nuevo estado: ");

    if (!int.TryParse(Console.ReadLine(), out int e) || e < 1 || e > 3)
    {
        Console.WriteLine("Estado no valido.");
        Pausa();
        return;
    }

    if (e == 1)
        estados[i] = "Diseno";
    else if (e == 2)
        estados[i] = "Entrenamiento";
    else
        estados[i] = "Finalizado";

    Console.WriteLine("Estado actualizado.");
    Pausa();
}

void Listar()
{
    if (total == 0)
    {
        Console.WriteLine("No hay experimentos registrados.");
        Pausa();
        return;
    }

    Console.WriteLine("=== LISTA DE EXPERIMENTOS ===");
    for (int i = 0; i < total; i++)
    {
        Console.WriteLine("---------------------------");
        MostrarUno(i);
    }
    Pausa();
}

void BuscarPorTipo()
{
    if (total == 0)
    {
        Console.WriteLine("No hay experimentos registrados.");
        Pausa();
        return;
    }

    Console.WriteLine("Tipo de red:");
    Console.WriteLine("1. Perceptron");
    Console.WriteLine("2. CNN");
    Console.WriteLine("3. RNN");
    Console.WriteLine("4. LSTM");
    Console.WriteLine("5. Transformer");
    Console.Write("Opcion: ");

    if (!int.TryParse(Console.ReadLine(), out int t) || t < 1 || t > 5)
    {
        Console.WriteLine("Tipo no valido.");
        Pausa();
        return;
    }

    string tipo;
    if (t == 1)
        tipo = "Perceptron";
    else if (t == 2)
        tipo = "CNN";
    else if (t == 3)
        tipo = "RNN";
    else if (t == 4)
        tipo = "LSTM";
    else
        tipo = "Transformer";

    bool hay = false;
    Console.WriteLine("=== EXPERIMENTOS TIPO " + tipo + " ===");
    for (int i = 0; i < total; i++)
    {
        if (tiposRed[i] == tipo)
        {
            Console.WriteLine("---------------------------");
            MostrarUno(i);
            hay = true;
        }
    }

    if (!hay)
        Console.WriteLine("No hay experimentos de ese tipo.");

    Pausa();
}

void Estadisticas()
{
    if (total == 0)
    {
        Console.WriteLine("No hay experimentos registrados.");
        Pausa();
        return;
    }

    double sumaPrecision = 0;
    double sumaNeuronas = 0;
    int finalizados = 0;
    int iMax = 0;
    int iMin = 0;

    int cPerceptron = 0;
    int cCNN = 0;
    int cRNN = 0;
    int cLSTM = 0;
    int cTransformer = 0;

    for (int i = 0; i < total; i++)
    {
        sumaPrecision = sumaPrecision + precisiones[i];
        sumaNeuronas = sumaNeuronas + neuronas[i];

        if (estados[i] == "Finalizado")
            finalizados = finalizados + 1;

        if (precisiones[i] > precisiones[iMax])
            iMax = i;

        if (precisiones[i] < precisiones[iMin])
            iMin = i;

        if (tiposRed[i] == "Perceptron")
            cPerceptron = cPerceptron + 1;
        else if (tiposRed[i] == "CNN")
            cCNN = cCNN + 1;
        else if (tiposRed[i] == "RNN")
            cRNN = cRNN + 1;
        else if (tiposRed[i] == "LSTM")
            cLSTM = cLSTM + 1;
        else if (tiposRed[i] == "Transformer")
            cTransformer = cTransformer + 1;
    }

    Console.WriteLine("=== ESTADISTICAS ===");
    Console.WriteLine("Total de experimentos: " + total);
    Console.WriteLine("Precision promedio: " + (sumaPrecision / total).ToString("F2") + "%");
    Console.WriteLine("Mayor precision: " + precisiones[iMax] + "% (codigo " + codigos[iMax] + ")");
    Console.WriteLine("Menor precision: " + precisiones[iMin] + "% (codigo " + codigos[iMin] + ")");
    Console.WriteLine("Por tipo:");
    Console.WriteLine("  Perceptron: " + cPerceptron);
    Console.WriteLine("  CNN: " + cCNN);
    Console.WriteLine("  RNN: " + cRNN);
    Console.WriteLine("  LSTM: " + cLSTM);
    Console.WriteLine("  Transformer: " + cTransformer);
    Console.WriteLine("Experimentos finalizados: " + finalizados);
    Console.WriteLine("Promedio de neuronas: " + (sumaNeuronas / total).ToString("F2"));
    Pausa();
}

int BuscarIndice(string codigo)
{
    for (int i = 0; i < total; i++)
    {
        if (codigos[i] == codigo)
            return i;
    }
    return -1;
}

void MostrarUno(int i)
{
    Console.WriteLine("Codigo: " + codigos[i]);
    Console.WriteLine("Proyecto: " + proyectos[i]);
    Console.WriteLine("Tipo de red: " + tiposRed[i]);
    Console.WriteLine("Capas: " + capas[i]);
    Console.WriteLine("Neuronas: " + neuronas[i]);
    Console.WriteLine("Precision: " + precisiones[i] + "%");
    Console.WriteLine("Estado: " + estados[i]);
}

void Pausa()
{
    Console.WriteLine("Presione Enter para continuar...");
    Console.ReadLine();
}

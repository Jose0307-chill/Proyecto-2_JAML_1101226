using System;
class Program
{
    static void Main()
    {
        //VARIABLES A UTILIZAR A LO LARGO DEL PROGRAMA.
        double dinero = 0;
        double capitalInicial = 0;
        double salario = 0;
        double ingresosTotales = 0;
        double gastoSemillas = 0;
        double manoObra = 0;
        double costo = 0;
        double utilidad = 0;
        double costosMensuales = 0;
        double inventarioProceso = 0;
        double utilidadFinal = 0;
        double ingreso = 0;
        int empleados = 0;
        int meses = 0;
        int filas = 0;
        int columnas = 0;
        int parcelaDisponible;
        int parcelaOcupada = 0;
        int trigo = 0;
        int repollo = 0;
        int tomate = 0;
        int calabaza = 0;
        int esparrago = 0;
        int opcionMenu = 0;
        int tipo = 0;
        int cantidad = 0;
        int f = 0;
        int c = 0;
        int totalMeses = 0;
        int mesesRestantes = 0;
        string respuesta;
        string cultivo = "";
        bool validacion = false;
        //INICIO DEL PROGRAMA, BIENVENIDA E INGRESO DE VALORES INICIALES PARA LA GESTIÓN DE LA GRANJA.
        Console.WriteLine
        ("""
            Bienvenido a la Granja, La Familia Chiguas, El Señor Chigua ha salido de vacaciones
            y necesita que cuides su granja mientras tanto. Has sido solicitado
            para gestionarla y mantenerla a lo largo del tiempo de tu elección,
            para ello, tendrás que tomar decisiones sobre qué semillas comprar
            para sembrar y cosechar en tus parcelas. Tu objetivo es no caer en quiebra
            y llegar al final del tiempo establecido. ¿Estás listo para inciar? (S/N)
         """);
        respuesta = Console.ReadLine().ToUpper();
        while (respuesta != "S" && respuesta != "N")
        {
            MostrarError("Error: Respuesta no válida. Por favor, ingresa 'S' para sí o 'N' para no.");
            respuesta = Console.ReadLine().ToUpper();
        }
        if (respuesta == "S")
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("¡Excelente! Comencemos con la gestión de la granja.");
            Console.WriteLine("Inicializando tú granja... ¡Buena Suerte!");
            Continuar();
            Console.WriteLine("Gracias por aceptar la solicitud del Señor Chigua, tendrás que definir algunos valores iniciales para la granja antes deiniciar.");
            while (!validacion)
            {
                try
                {
                    Console.WriteLine("Ingrese la cantidad de dinero inicial para la granja, intenta iniciar con mínimo Q1000:");
                    dinero = Convert.ToDouble(Console.ReadLine());
                    if (dinero < 1000)
                    {
                        MostrarError("Error: La cantidad de dinero debe ser mayor o igual a Q1000");
                    }
                    else
                    {
                        validacion = true;
                    }
                }
                catch
                {
                    MostrarError("Error: Debe ingresar un número válido para el dinero inicial");
                }
            }
            validacion = false;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Dinero inicial establecido en: Q" + dinero);
            Continuar();
            capitalInicial = dinero;
            while (!validacion)
            {
                try
                {
                    Console.WriteLine("Ingrese la cantidad de empleados que le ayudarán en la gestión de la granja:");
                    empleados = Convert.ToInt32(Console.ReadLine());
                    if (empleados <= 0)
                    {
                        MostrarError("Error: Debe ingresar al menos un empleado para colaborar en la gestión de la granja");
                    }
                    else
                    {
                        validacion = true;
                    }
                }
                catch
                {
                    MostrarError("Error: Debe ingresar un número válido para la cantidad de empleados");
                }
            }
            validacion = false;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Número de empleados establecido en: " + empleados);
            Continuar();
            while (!validacion)
            {
                try
                {
                    Console.WriteLine("Ingrese el salario mensual de cada empleado:");
                    salario = Convert.ToInt32(Console.ReadLine());
                    if (salario <= 0)
                    {
                        MostrarError("Error: El salario mensual debe ser mayor a 0");
                    }
                    else
                    {
                        validacion = true;
                    }
                }
                catch
                {
                    MostrarError("Error: Debe ingresar un número válido para el salario mensual de cada empleado.");
                }
            }
            validacion = false;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Salario de cada empleado establecido en: Q" + salario);
            Continuar();
            while (!validacion)
            {
                try
                {
                    Console.WriteLine("Ingrese el número de meses que desea gestionar la granja:");
                    meses = Convert.ToInt32(Console.ReadLine());
                    if (meses <= 0)
                    {
                        MostrarError("Error: El número de meses debe ser mayor a 0");

                    }
                    else
                    {
                        validacion = true;
                    }
                }
                catch
                {
                    MostrarError("Error: Debe ingresar un número válido para el número de meses que desea gestionar la granja.");
                }
            }
            validacion = false;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Número de meses establecido en: " + meses);
            Continuar();
            Console.WriteLine("Ahora definamos el número de parcelas que gestionarás, cada fila y columna representará una parcela en la que podrás sembrar y cosechar.");
            while (!validacion)
            {
                try
                {
                    Console.WriteLine("Ingrese el número de filas de tu granja:");
                    filas = Convert.ToInt32(Console.ReadLine());
                    if (filas <= 0)
                    {
                        MostrarError("Error: El número de filas debe ser mayor a 0");
                    }
                    else
                    {
                        validacion = true;
                    }
                }
                catch
                {
                    MostrarError("Error: Debe ingresar un número válido para el número de filas de la granja.");
                }
            }
            validacion = false;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Número de filas establecido en: " + filas);
            Console.ResetColor();
            while (!validacion)
            {
                try
                {
                    Console.WriteLine("Ingrese el número de columnas de su granja");
                    columnas = Convert.ToInt32(Console.ReadLine());
                    if (columnas <= 0)
                    {
                        MostrarError("Error: El número de columnas debe ser mayor a 0");
                    }
                    else
                    {
                        validacion = true;
                    }
                }
                catch
                {
                    MostrarError("Error: Debe ingresar un número válido para el número de columnas de la granja.");
                }
            }
            validacion = false;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Número de columnas establecido en: " + columnas);
            Console.WriteLine("El número de parcelas de la granja es de: " + (filas * columnas));
            parcelaDisponible = filas * columnas;
            Console.WriteLine("Inicializando la granja con los valores ingresados...");
            Continuar();
            //MATRICES QUE REPRESENTAN LAS PARCELAS DE LA GRANJA Y EL TIEMPO DE CRECIMIENTO DE LOS CULTIVOS EN CADA PARCELA.
            int[,] granja = new int[filas, columnas];
            int[,] tiempo = new int[filas, columnas];
            do
            {
                try
                {
                    //MENÚ PRINCIPAL DE LA GESTIÓN DE LA GRANJA, DONDE SE MUESTRAN LOS VALORES ACTUALES DE LA GRANJA Y LAS OPCIONES PARA GESTIONARLA.
                    validacion = false;
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("================ GRANJA, LA FAMILIA CHIGUAS ================");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("================ VALORES DE LA GESTIÓN DE LA GRANJA ================");
                    Console.ResetColor();
                    Console.WriteLine("El dinero actual es de: Q" + dinero);
                    Console.WriteLine("La cantidad de empleados es de: " + empleados);
                    Console.WriteLine("El salario mensual para cada empleado es de: Q" + salario);
                    Console.WriteLine("Meses restantes a gestionar: " + meses);
                    Console.WriteLine("Parcelas totales: " + (filas * columnas));
                    Console.WriteLine("Parcelas disponibles: " + parcelaDisponible);
                    Console.WriteLine("Parcelas ocupadas: " + parcelaOcupada);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("================ RECURSOS, SEMILLAS Y GASTOS DE LA GRANJA ================");
                    Console.ResetColor();
                    Console.WriteLine("Dinero recaudado: Q" + ingresosTotales);
                    Console.WriteLine("Dinero gastado en semillas: Q" + gastoSemillas);
                    Console.WriteLine("Dinero gastado en salario de empleados: Q" + manoObra);
                    Console.WriteLine("Semillas de trigo disponibles: " + trigo);
                    Console.WriteLine("Semillas de repollo disponibles: " + repollo);
                    Console.WriteLine("Semillas de tomate disponibles: " + tomate);
                    Console.WriteLine("Semillas de calabaza disponibles: " + calabaza);
                    Console.WriteLine("Semillas de espárrago disponibles: " + esparrago);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("============= MENÚ PRINCIPAL =============");
                    Console.ResetColor();
                    Console.WriteLine("Seleccione una opción para gestionar la granja");
                    Console.WriteLine("1. Comprar semillas");
                    Console.WriteLine("2. Sembrar");
                    Console.WriteLine("3. Consultar parcelas");
                    Console.WriteLine("4. Avanzar mes");
                    Console.WriteLine("5. Salir o terminar la gestión");
                    opcionMenu = Convert.ToInt32(Console.ReadLine());
                    //OPCION 1: TIENDA DE SEMILLAS, DONDE SE PUEDEN COMPRAR LAS SEMILLAS DISPONIBLES PARA SEMBRAR EN LAS PARCELAS, DEPENDIENDO DEL DINERO Y LA UTILIDAD DISPONIBLE.
                    if (opcionMenu == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Ingresando a la tienda de semillas...");
                        Continuar();
                        costosMensuales = salario * empleados;
                        utilidad = dinero - costosMensuales;
                        if (utilidad >= 100)
                        {
                            while (!validacion && utilidad > 100)
                            {
                                utilidad = dinero - costosMensuales;
                                if (utilidad >= 100)
                                {
                                    Console.WriteLine("Posees: Q" + dinero);
                                    Console.WriteLine("Al avanzar el mes, deberá pagar a sus empleados: Q" + costosMensuales);
                                    Console.WriteLine("La utilidad mensual después de pagar a sus empleados sería de: Q" + utilidad);
                                    Console.ForegroundColor = ConsoleColor.Blue;
                                    Console.WriteLine("=========== TIENDA DE SEMILLAS ===========");
                                    Console.ResetColor();
                                    Console.WriteLine("1. Trigo(Q100)");
                                    Console.WriteLine("2. Repollo(Q180)");
                                    Console.WriteLine("3. Tomate(Q250)");
                                    Console.WriteLine("4. Calabaza(Q220)");
                                    Console.WriteLine("5. Espárrago(Q500)");
                                    Console.WriteLine("6. Volver al menú principal");
                                    try
                                    {
                                        Console.WriteLine("Ingrese el número de la semilla que desea comprar:");
                                        tipo = Convert.ToInt32(Console.ReadLine());
                                        if (tipo >= 1 && tipo <= 5)
                                        {
                                            cantidad = PedirEntero("Ingrese la cantidad de semillas:");

                                            if (cantidad < 0)
                                            {
                                                MostrarError("Error: La cantidad no puede ser negativa.");
                                            }
                                            else
                                            {
                                                switch (tipo)
                                                {
                                                    case 1:
                                                        costo = cantidad * 100;
                                                        if (dinero >= costo)
                                                        {
                                                            dinero -= costo;
                                                            gastoSemillas += costo;
                                                            trigo += cantidad;
                                                            Console.ForegroundColor = ConsoleColor.Green;
                                                            Console.WriteLine("Has comprado " + cantidad + " semillas de trigo.");
                                                            Console.ResetColor();
                                                            Continuar();
                                                        }
                                                        else
                                                        {
                                                            MostrarError("Error: No tienes suficiente dinero.");
                                                        }
                                                        break;
                                                    case 2:
                                                        costo = cantidad * 180;
                                                        if (dinero >= costo)
                                                        {
                                                            dinero -= costo;
                                                            gastoSemillas += costo;
                                                            repollo += cantidad;
                                                            Console.ForegroundColor = ConsoleColor.Green;
                                                            Console.WriteLine("Has comprado " + cantidad + " semillas de repollo.");
                                                            Console.ResetColor();
                                                            Continuar();
                                                        }
                                                        else
                                                        {
                                                            MostrarError("Error: No tienes suficiente dinero.");
                                                        }
                                                        break;
                                                    case 3:
                                                        costo = cantidad * 250;
                                                        if (dinero >= costo)
                                                        {
                                                            dinero -= costo;
                                                            gastoSemillas += costo;
                                                            tomate += cantidad;
                                                            Console.ForegroundColor = ConsoleColor.Green;
                                                            Console.WriteLine("Has comprado " + cantidad + " semillas de tomate.");
                                                            Console.ResetColor();
                                                            Continuar();
                                                        }
                                                        else
                                                        {
                                                            MostrarError("Error: No tienes suficiente dinero.");
                                                        }
                                                        break;
                                                    case 4:
                                                        costo = cantidad * 220;
                                                        if (dinero >= costo)
                                                        {
                                                            dinero -= costo;
                                                            gastoSemillas += costo;
                                                            calabaza += cantidad;
                                                            Console.ForegroundColor = ConsoleColor.Green;
                                                            Console.WriteLine("Has comprado " + cantidad + " semillas de calabaza.");
                                                            Console.ResetColor();
                                                            Continuar();
                                                        }
                                                        else
                                                        {
                                                            MostrarError("Error: No tienes suficiente dinero.");
                                                        }
                                                        break;
                                                    case 5:
                                                        costo = cantidad * 500;

                                                        if (dinero >= costo)
                                                        {
                                                            dinero -= costo;
                                                            gastoSemillas += costo;
                                                            esparrago += cantidad;
                                                            Console.ForegroundColor = ConsoleColor.Green;
                                                            Console.WriteLine("Has comprado " + cantidad + " semillas de espárrago.");
                                                            Console.ResetColor();
                                                            Continuar();
                                                        }
                                                        else
                                                        {
                                                            MostrarError("Error: No tienes suficiente dinero.");
                                                        }
                                                        break;
                                                }
                                            }
                                        }
                                        else if (tipo == 6)
                                        {
                                            Console.ForegroundColor = ConsoleColor.Green;
                                            Console.WriteLine("¡Gracias por visitar la tienda de semillas, vuelva pronto!");
                                            Continuar();
                                            validacion = true;
                                        }
                                        else
                                        {
                                            MostrarError("Error: Ingrese una opción válida dentro de la tienda.");
                                        }
                                    }
                                    catch
                                    {
                                        MostrarError("Error: Ingrese una opción válida dentro de la tienda.");
                                    }
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine("Advertencia: No tienes suficiente utilidad para comprar más semillas, intenta avanzar el mes para generar más dinero.");
                                    Console.WriteLine("Saliendo de la tienda...");
                                    Console.ResetColor();
                                    Console.ReadLine();
                                    Console.Clear();
                                    validacion = true;
                                }
                            }
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Advertencia: No tienes suficiente utilidad para comprar más semillas, intenta avanzar el mes para generar más dinero.");
                            Console.ResetColor();
                            Console.ReadLine();
                            Console.Clear();
                            validacion = true;
                        }
                    }
                    //OPCION 2: SEMBRAR EN LAS PARCELAS, DONDE SE PUEDE SEMBRAR LAS SEMILLAS COMPRADAS EN LAS PARCELAS DISPONIBLES, DEPENDIENDO DEL TIPO DE SEMILLA Y EL TIEMPO DE CRECIMIENTO DE CADA CULTIVO.
                    else if (opcionMenu == 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Ingresando a las parcelas...");
                        Continuar();
                        while (!validacion)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Observación: El 0 indica que la parcela está vacía. Cualquier otro valor indica que hay siembra en la parcela, dependiendo del número.");
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("=========== PARCELAS DE LA GRANJA ===========");
                            Console.ResetColor();
                            for (int i = 0; i < filas; i++)
                            {
                                for (int j = 0; j < columnas; j++)
                                {
                                    Console.Write("[" + granja[i, j] + "]");
                                }
                                Console.WriteLine();
                            }
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("============= MENÚ DE SEMILLAS =============");
                            Console.ResetColor();
                            Console.WriteLine("1. Semillas de trigo: " + trigo);
                            Console.WriteLine("2. Semillas de repollo: " + repollo);
                            Console.WriteLine("3. Semillas de tomate: " + tomate);
                            Console.WriteLine("4. Semillas de calabaza: " + calabaza);
                            Console.WriteLine("5. Semillas de espárrago: " + esparrago);
                            Console.WriteLine("6. No sembrar, volver al menú principal");
                            try
                            {
                                Console.WriteLine("Ingrese el número de la semilla que desea sembrar:");
                                tipo = Convert.ToInt32(Console.ReadLine());
                                if (tipo >= 1 && tipo <= 5)
                                {
                                    f = PedirEntero("Ingrese la fila de la parcela:") - 1;
                                    c = PedirEntero("Ingrese la columna de la parcela:") - 1;
                                    if (f >= 0 && f < filas && c >= 0 && c < columnas)
                                    {
                                        if (granja[f, c] == 0)
                                        {
                                            switch (tipo)
                                            {
                                                case 1:

                                                    if (trigo > 0)
                                                    {
                                                        granja[f, c] = 1;
                                                        tiempo[f, c] = 1;
                                                        trigo--;
                                                        parcelaDisponible--;
                                                        parcelaOcupada++;
                                                        Console.ForegroundColor = ConsoleColor.Green;
                                                        Console.WriteLine("Has sembrado trigo.");
                                                        Console.ResetColor();
                                                        Continuar();
                                                    }
                                                    else
                                                    {
                                                        MostrarError("Error: No tienes semillas de trigo.");
                                                    }
                                                    break;
                                                case 2:
                                                    if (repollo > 0)
                                                    {
                                                        granja[f, c] = 2;
                                                        tiempo[f, c] = 2;
                                                        repollo--;
                                                        parcelaDisponible--;
                                                        parcelaOcupada++;
                                                        Console.ForegroundColor = ConsoleColor.Green;
                                                        Console.WriteLine("Has sembrado repollo.");
                                                        Console.ResetColor();
                                                        Continuar();
                                                    }
                                                    else
                                                    {
                                                        MostrarError("Error: No tienes semillas de repollo.");
                                                    }
                                                    break;
                                                case 3:
                                                    if (tomate > 0)
                                                    {
                                                        granja[f, c] = 3;
                                                        tiempo[f, c] = 3;
                                                        tomate--;
                                                        parcelaDisponible--;
                                                        parcelaOcupada++;
                                                        Console.ForegroundColor = ConsoleColor.Green;
                                                        Console.WriteLine("Has sembrado tomate.");
                                                        Console.ResetColor();
                                                        Continuar();
                                                    }
                                                    else
                                                    {
                                                        MostrarError("Error: No tienes semillas de tomate.");
                                                    }
                                                    break;
                                                case 4:
                                                    if (calabaza > 0)
                                                    {
                                                        granja[f, c] = 4;
                                                        tiempo[f, c] = 4;
                                                        calabaza--;
                                                        parcelaDisponible--;
                                                        parcelaOcupada++;
                                                        Console.ForegroundColor = ConsoleColor.Green;
                                                        Console.WriteLine("Has sembrado calabaza.");
                                                        Console.ResetColor();
                                                        Continuar();
                                                    }
                                                    else
                                                    {
                                                        MostrarError("Error: No tienes semillas de calabaza.");
                                                    }

                                                    break;
                                                case 5:
                                                    if (esparrago > 0)
                                                    {
                                                        granja[f, c] = 5;
                                                        tiempo[f, c] = 6;
                                                        esparrago--;
                                                        parcelaDisponible--;
                                                        parcelaOcupada++;
                                                        Console.ForegroundColor = ConsoleColor.Green;
                                                        Console.WriteLine("Has sembrado espárrago.");
                                                        Console.ResetColor();
                                                        Continuar();
                                                    }
                                                    else
                                                    {
                                                        MostrarError("Error: No tienes semillas de espárrago.");
                                                    }
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            MostrarError("Error: La parcela ya está ocupada.");
                                        }
                                    }
                                    else
                                    {
                                        MostrarError("Error: Coordenadas inválidas.");
                                    }
                                }
                                else if (tipo == 6)
                                {
                                    Console.ForegroundColor = ConsoleColor.Cyan;
                                    Console.WriteLine("Saliendo del menú de parcelas...");
                                    Continuar();
                                    validacion = true;
                                }
                                else
                                {
                                    MostrarError("Error: Ingrese un número válido para la opción de semilla.");
                                }
                            }
                            catch
                            {
                                MostrarError("Error: Ingrese una opción válida.");
                            }
                        }
                    }
                    //OPCION 3: CONSULTAR EL ESTADO DE LAS PARCELAS, DONDE SE PUEDE VER SI LAS PARCELAS ESTÁN LIBRES U OCUPADAS, Y SI ESTÁN OCUPADAS, CONSULTAR EL TIPO DE CULTIVO, EL TIEMPO DE CRECIMIENTO Y LOS INGRESOS ESPERADOS DE LA COSECHA.
                    else if (opcionMenu == 3)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Ingresando a la consulta de parcelas...");
                        Continuar();
                        while (!validacion)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("L = Libre, O = Ocupada");
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("========== CONSULTA DE PARCELAS ==========");
                            Console.ResetColor();
                            for (int i = 0; i < filas; i++)
                            {
                                for (int j = 0; j < columnas; j++)
                                {
                                    if (granja[i, j] == 0)
                                    {
                                        Console.Write("[L]");
                                    }
                                    else
                                    {
                                        Console.Write("[O]");
                                    }

                                }
                                Console.WriteLine();
                            }
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("========== OPCIONES ==========");
                            Console.ResetColor();
                            Console.WriteLine("1. Consultar información de una parcela");
                            Console.WriteLine("2. Volver al menú principal");
                            try
                            {
                                Console.WriteLine("Seleccione la opción que desea realizar:");
                                tipo = Convert.ToInt32(Console.ReadLine());
                                if (tipo == 1)
                                {
                                    f = PedirEntero("Ingrese la fila de la parcela:") - 1;
                                    c = PedirEntero("Ingrese la columna de la parcela:") - 1;
                                    if (f >= 0 && f < filas && c >= 0 && c < columnas)
                                    {
                                        if (granja[f, c] == 0)
                                        {
                                            Console.ForegroundColor = ConsoleColor.Green;
                                            Console.WriteLine("La parcela (" + (f + 1) + ", " + (c + 1) + ") está libre y disponible para sembrar.");
                                            Console.ResetColor();
                                            Console.WriteLine("Los ingresos esperados para esta parcela son: Q0.00");
                                            Continuar();
                                        }
                                        else
                                        {
                                            switch (granja[f, c])
                                            {
                                                case 1:
                                                    cultivo = "trigo";
                                                    totalMeses = 1;
                                                    ingreso = 130;
                                                    break;
                                                case 2:
                                                    cultivo = "repollo";
                                                    totalMeses = 2;
                                                    ingreso = 280;
                                                    break;
                                                case 3:
                                                    cultivo = "tomate";
                                                    totalMeses = 3;
                                                    ingreso = 450;
                                                    break;
                                                case 4:
                                                    cultivo = "calabaza";
                                                    totalMeses = 4;
                                                    ingreso = 360;
                                                    break;
                                                case 5:
                                                    cultivo = "espárrago";
                                                    totalMeses = 6;
                                                    ingreso = 1000;
                                                    break;
                                                default:
                                                    cultivo = "Desconocido";
                                                    break;
                                            }
                                            mesesRestantes = tiempo[f, c];
                                            Console.WriteLine("La parcela (" + (f + 1) + ", " + (c + 1) + ") está ocupada por semillas de " + cultivo + ".");
                                            Console.WriteLine("Meses de crecimiento: " + totalMeses);
                                            Console.WriteLine("Meses restantes para la cosecha: " + mesesRestantes);
                                            Console.WriteLine("Los ingresos esperados al cosechar son: Q" + ingreso);
                                            Continuar();
                                        }
                                    }
                                    else
                                    {
                                        MostrarError("Error: Las coordenadas ingresadas de la parcela son inválidas");
                                    }
                                }
                                else if (tipo == 2)
                                {
                                    Console.ForegroundColor = ConsoleColor.Cyan;
                                    Console.WriteLine("Saliendo del consultorio de parcelas...");
                                    Continuar();
                                    validacion = true;
                                }
                                else
                                {
                                    MostrarError("Error: Ingrese un número válido para la opción del consultorio de parcelas.");
                                }
                            }
                            catch
                            {
                                MostrarError("Error: Ingrese una opción válida.");
                            }
                        }
                    }
                    //OPCION 4: AVANZAR AL SIGUIENTE MES, DONDE SE ACTUALIZA EL ESTADO DE LAS PARCELAS, SE CALCULAN LOS INGRESOS DE LAS COSECHAS QUE ESTÁN LISTAS, SE PAGAN LOS SALARIOS DE LOS EMPLEADOS Y SE VERIFICA SI EL DINERO HA CAÍDO POR DEBAJO DE CERO O SI SE HAN COMPLETADO LOS MESES ESTABLECIDOS PARA LA GESTIÓN DE LA GRANJA.
                    else if (opcionMenu == 4)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Avanzando al siguiente mes...");
                        Continuar();
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("========== AVANCE DE MES ==========");
                        for (int i = 0; i < filas; i++)
                        {
                            for (int j = 0; j < columnas; j++)
                            {
                                if (granja[i, j] != 0)
                                {
                                    tiempo[i, j]--;
                                    if (tiempo[i, j] == 0)
                                    {
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        switch (granja[i, j])
                                        {
                                            case 1:
                                                ingresosTotales += 130;
                                                dinero += 130;
                                                Console.WriteLine("La parcela (" + (i + 1) + ", " + (j + 1) + ") ha sido cosechada. Has ganado Q130 por el trigo.");
                                                break;
                                            case 2:
                                                ingresosTotales += 280;
                                                dinero += 280;
                                                Console.WriteLine("La parcela (" + (i + 1) + ", " + (j + 1) + ") ha sido cosechada. Has ganado Q280 por el repollo.");
                                                break;
                                            case 3:
                                                ingresosTotales += 450;
                                                dinero += 450;
                                                Console.WriteLine("La parcela (" + (i + 1) + ", " + (j + 1) + ") ha sido cosechada. Has ganado Q450 por el tomate.");
                                                break;
                                            case 4:
                                                ingresosTotales += 360;
                                                dinero += 360;
                                                Console.WriteLine("La parcela (" + (i + 1) + ", " + (j + 1) + ") ha sido cosechada. Has ganado Q360 por la calabaza.");
                                                break;
                                            case 5:
                                                ingresosTotales += 1000;
                                                dinero += 1000;
                                                Console.WriteLine("La parcela (" + (i + 1) + ", " + (j + 1) + ") ha sido cosechada. Has ganado Q1000 por el espárrago.");
                                                break;
                                            default:
                                                Console.WriteLine("La parcela (" + (i + 1) + ", " + (j + 1) + ") ha sido cosechada. Has ganado una cantidad desconocida de dinero.");
                                                break;
                                        }
                                        granja[i, j] = 0;
                                        parcelaOcupada--;
                                        parcelaDisponible++;
                                    }
                                }
                            }
                        }
                        costo = empleados * salario;
                        meses--;
                        if (dinero >= costo)
                        {
                            dinero -= costo;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Se han pagado salarios a los empleados por un total de Q" + costo + ".");
                            manoObra += costo;
                            validacion = true;
                            if (dinero < 100)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("¡Cuidado! Tu dinero ha caído por debajo de Q100. Considera sembrar cultivos más rentables o reducir tus gastos para evitar la bancarrota.");
                            }
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("========== MESES RESTANTES: " + meses + " ==========");
                            Continuar();
                        }
                        else
                        {
                            dinero -= costo;
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Tu dinero ha caído por debajo de Q0. La gestión de la granja ha terminado.");
                            Continuar();
                        }
                    }
                    //OPCION 5: SALIR DE LA GESTIÓN DE LA GRANJA, DONDE SE MUESTRA UN RESUMEN FINAL DE LOS RESULTADOS OBTENIDOS DURANTE LA GESTIÓN, INCLUYENDO EL CAPITAL INICIAL, LOS INGRESOS TOTALES, EL DINERO DE SIEMBRA NO COSECHADA, EL GASTO EN MANO DE OBRA, EL GASTO EN SEMILLAS Y LA UTILIDAD FINAL.
                    else if (opcionMenu == 5)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("Saliendo de la gestión de la granja...");
                        Continuar();
                        validacion = false;
                    }
                    else
                    {
                        MostrarError("Error: Ingresa una opción válida para el menú principal.");
                        validacion = true;
                    }
                }
                catch
                {
                    MostrarError("Error: Ingresa una opción válida para el menú principal.");
                    validacion = true;
                }
            } while (validacion && meses > 0 && dinero >= 0);
            // Cálculo del dinero de siembra no cosechada
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (granja[i, j] != 0)
                    {
                        switch (granja[i, j])
                        {
                            case 1:
                                inventarioProceso += 130;
                                break;
                            case 2:
                                inventarioProceso += 280;
                                break;
                            case 3:
                                inventarioProceso += 450;
                                break;
                            case 4:
                                inventarioProceso += 360;
                                break;
                            case 5:
                                inventarioProceso += 1000;
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            utilidadFinal = capitalInicial + ingresosTotales + inventarioProceso - manoObra - gastoSemillas;
            // Verificación de resultados finales
            if (dinero < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("¡Has perdido! Tu dinero ha caído por debajo de Q0. La gestión de la granja ha terminado.");
                Continuar();
            }
            else if (meses == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("¡Felicidades! Has completado la gestión de la granja del señor Chigua durante el período establecido.");
                Continuar();
            }
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("========== RESUMEN FINAL ==========");
            Console.ResetColor();
            Console.WriteLine("Capital inicial: Q" + capitalInicial);
            Console.WriteLine("Ingresos totales: Q" + ingresosTotales);
            Console.WriteLine("Dinero de siembra no cosechada: Q" + inventarioProceso);
            Console.WriteLine("Gasto total en mano de obra: Q" + manoObra);
            Console.WriteLine("Gasto total en semillas: Q" + gastoSemillas);
            Console.WriteLine("Utilidad final: Q" + utilidadFinal);
            Continuar();
        }
        else
        {
            Console.WriteLine("¡Entendido! Si cambias de opinión, siempre puedes iniciar la gestión de la granja más tarde. ¡Hasta luego!");
            Continuar();
        }
    }
    // MÉTODOS AUXILIARES
    static void MostrarError(string mensaje)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(mensaje);
        Console.ResetColor();
        Console.ReadLine();
        Console.Clear();
    }
    static void Continuar()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Presione ENTER para continuar");
        Console.ResetColor();
        Console.ReadLine();
        Console.Clear();
    }
    static int PedirEntero(string mensaje)
    {
        int numero;
        bool valido = false;
        do
        {
            try
            {
                Console.WriteLine(mensaje);
                numero = Convert.ToInt32(Console.ReadLine());

                valido = true;
                return numero;
            }
            catch
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Debe ingresar un número válido.");
                Console.ResetColor();
                Console.ReadLine();
                Console.Clear();
            }
        } while (!valido);
        return 0;
    }
}
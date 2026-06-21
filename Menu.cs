 
using System;


class MenuEjercicios
{
    static void Main(string[] args)
    {
        bool salir = false;
        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║         MENÚ PRINCIPAL DE EJERCICIOS C#          ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Cálculos con Salarios y Descuentos           ║");
            Console.WriteLine("║  2. Conversión de Tiempo                         ║");
            Console.WriteLine("║  3. Algoritmos Repetitivos (Series y Contadores) ║");
            Console.WriteLine("║  4. Geometría y Matemáticas                      ║");
            Console.WriteLine("║  5. Operaciones con Números                      ║");
            Console.WriteLine("║  6. Misceláneos                                  ║");
            Console.WriteLine("║  0. Salir                                        ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.Write("\nSeleccione una categoría: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": MenuSalarios(); break;
                case "2": MenuTiempo(); break;
                case "3": MenuRepetitivos(); break;
                case "4": MenuGeometria(); break;
                case "5": MenuNumeros(); break;
                case "6": MenuMiscelaneos(); break;
                case "0": salir = true; Console.WriteLine("\n¡Hasta luego!"); break;
                default: Console.WriteLine("\nOpción inválida. Presione Enter..."); Console.ReadLine(); break;
            }
        }
    }

  
    static void MenuSalarios()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║       1. SALARIOS Y DESCUENTOS                   ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Ejercicio 01 - Salario con horas extra       ║");
            Console.WriteLine("║  2. Ejercicio 02 - Descuento por sueldo          ║");
            Console.WriteLine("║  3. Ejercicio 03 - Descuento por monto           ║");
            Console.WriteLine("║  4. Ejercicio 07 - Suma de salarios (varios trab)║");
            Console.WriteLine("║  5. Ejercicio 08 - Salario básico                ║");
            Console.WriteLine("║  6. Ejercicio 11 - Factura con IVA y descuento   ║");
            Console.WriteLine("║  7. Ejercicio 29 - Egresos de caja (Barner)      ║");
            Console.WriteLine("║  0. Volver al menú principal                     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.Write("\nSeleccione ejercicio: ");
            string op = Console.ReadLine();
            Console.Clear();
            switch (op)
            {
                case "1": Ejercicio01(); break;
                case "2": Ejercicio02(); break;
                case "3": Ejercicio03(); break;
                case "4": Ejercicio07(); break;
                case "5": Ejercicio08(); break;
                case "6": Ejercicio11(); break;
                case "7": Ejercicio29(); break;
                case "0": volver = true; break;
                default: Console.WriteLine("Opción inválida."); Console.ReadLine(); break;
            }
        }
    }

    
    static void MenuTiempo()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║          2. CONVERSIÓN DE TIEMPO                 ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Ejercicio 04 - Segundos a minutos            ║");
            Console.WriteLine("║  2. Ejercicio 05 - Minutos a días, horas y min   ║");
            Console.WriteLine("║  0. Volver al menú principal                     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.Write("\nSeleccione ejercicio: ");
            string op = Console.ReadLine();
            Console.Clear();
            switch (op)
            {
                case "1": Ejercicio04(); break;
                case "2": Ejercicio05(); break;
                case "0": volver = true; break;
                default: Console.WriteLine("Opción inválida."); Console.ReadLine(); break;
            }
        }
    }


    static void MenuRepetitivos()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║    3. ALGORITMOS REPETITIVOS (SERIES)            ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Ejercicio 06 - Suma de N naturales           ║");
            Console.WriteLine("║  2. Ejercicio 13 - Factorial de un número        ║");
            Console.WriteLine("║  3. Ejercicio 14 - Media de 100 números          ║");
            Console.WriteLine("║  4. Ejercicio 15 - Suma y producto pares 20-400  ║");
            Console.WriteLine("║  5. Ejercicio 21 - Operaciones (10 procesos)     ║");
            Console.WriteLine("║  6. Ejercicio 22 - Cubo y raíz cuadrada          ║");
            Console.WriteLine("║  7. Ejercicio 23 - Operaciones hasta ingresar 0  ║");
            Console.WriteLine("║  8. Ejercicio 28 - Suma serie desde 8            ║");
            Console.WriteLine("║  0. Volver al menú principal                     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.Write("\nSeleccione ejercicio: ");
            string op = Console.ReadLine();
            Console.Clear();
            switch (op)
            {
                case "1": Ejercicio06(); break;
                case "2": Ejercicio13(); break;
                case "3": Ejercicio14(); break;
                case "4": Ejercicio15(); break;
                case "5": Ejercicio21(); break;
                case "6": Ejercicio22(); break;
                case "7": Ejercicio23(); break;
                case "8": Ejercicio28(); break;
                case "0": volver = true; break;
                default: Console.WriteLine("Opción inválida."); Console.ReadLine(); break;
            }
        }
    }


    static void MenuGeometria()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║         4. GEOMETRÍA Y MATEMÁTICAS               ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Ejercicio 20 - Ecuación cuadrática           ║");
            Console.WriteLine("║  2. Ejercicio 24 - Área de triángulo (Herón)     ║");
            Console.WriteLine("║  3. Ejercicio 25 - Hipotenusa (Pitágoras)        ║");
            Console.WriteLine("║  4. Ejercicio 26 - Circunferencia, área y esfera ║");
            Console.WriteLine("║  0. Volver al menú principal                     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.Write("\nSeleccione ejercicio: ");
            string op = Console.ReadLine();
            Console.Clear();
            switch (op)
            {
                case "1": Ejercicio20(); break;
                case "2": Ejercicio24(); break;
                case "3": Ejercicio25(); break;
                case "4": Ejercicio26(); break;
                case "0": volver = true; break;
                default: Console.WriteLine("Opción inválida."); Console.ReadLine(); break;
            }
        }
    }

 
    static void MenuNumeros()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║        5. OPERACIONES CON NÚMEROS                ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Ejercicio 10 - Suma de dígitos de un número  ║");
            Console.WriteLine("║  2. Ejercicio 12 - Pares, impares, pos/neg       ║");
            Console.WriteLine("║  3. Ejercicio 19 - Parte fraccionaria            ║");
            Console.WriteLine("║  0. Volver al menú principal                     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.Write("\nSeleccione ejercicio: ");
            string op = Console.ReadLine();
            Console.Clear();
            switch (op)
            {
                case "1": Ejercicio10(); break;
                case "2": Ejercicio12(); break;
                case "3": Ejercicio19(); break;
                case "0": volver = true; break;
                default: Console.WriteLine("Opción inválida."); Console.ReadLine(); break;
            }
        }
    }

  
    static void MenuMiscelaneos()
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine("║              6. MISCELÁNEOS                      ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Ejercicio 09 - Promedio de notas             ║");
            Console.WriteLine("║  2. Ejercicio 18 - Primera vocal ingresada       ║");
            Console.WriteLine("║  3. Ejercicio 30 - Promedio dos notas (aprob/des)║");
            Console.WriteLine("║  4. Ejercicio 31 - Verificación de claves        ║");
            Console.WriteLine("║  0. Volver al menú principal                     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.Write("\nSeleccione ejercicio: ");
            string op = Console.ReadLine();
            Console.Clear();
            switch (op)
            {
                case "1": Ejercicio09(); break;
                case "2": Ejercicio18(); break;
                case "3": Ejercicio30(); break;
                case "4": Ejercicio31(); break;
                case "0": volver = true; break;
                default: Console.WriteLine("Opción inválida."); Console.ReadLine(); break;
            }
        }
    }



    static void Ejercicio01()
    {
        Console.WriteLine("── Ejercicio 01: Salario con horas extra ──");
        double tarifa, horastrabajadas, horasextra, salario, tarifaextra;
        Console.WriteLine("ingrese horas trabajadas");
        horastrabajadas = double.Parse(Console.ReadLine());
        Console.WriteLine("ingrese tarifa");
        tarifa = double.Parse(Console.ReadLine());
        if (horastrabajadas <= 40 && horastrabajadas >= 0)
        {
            salario = horastrabajadas * tarifa;
            Console.WriteLine("el salario es: " + salario);
        }
        else if (horastrabajadas > 40)
        {
            horasextra = horastrabajadas - 40;
            tarifaextra = tarifa + 0.5 * tarifa;
            salario = horasextra * tarifaextra + 40 * tarifa;
            Console.WriteLine("el salario es: " + salario);
        }
        else
            Console.WriteLine("las horas trabajadas no pueden ser negativas");
        Console.ReadLine();
    }

    static void Ejercicio02()
    {
        Console.WriteLine("── Ejercicio 02: Descuento por sueldo ──");
        double sueldo, sueldoneto, descuento;
        Console.WriteLine("ingrese el sueldo");
        sueldo = double.Parse(Console.ReadLine());
        if (sueldo <= 1000 && sueldo >= 0)
        {
            descuento = sueldo * 0.1;
            sueldoneto = sueldo - descuento;
            Console.WriteLine("el descuento es: {0} y el sueldo neto es: {1}", descuento, sueldoneto);
        }
        else if (sueldo <= 2000 && sueldo >= 0)
        {
            descuento = (sueldo - 1000) * 0.05 + (1000 * 0.1);
            sueldoneto = sueldo - descuento;
            Console.WriteLine("el descuento es: {0} y el sueldo neto es: {1}", descuento, sueldoneto);
        }
        else if (sueldo > 2000)
        {
            descuento = (sueldo - 2000) * 0.03 + (1000 * 0.05) + (1000 * 0.10);
            sueldoneto = sueldo - descuento;
            Console.WriteLine("el descuento es: {0} y el sueldo neto es: {1}", descuento, sueldoneto);
        }
        else
            Console.WriteLine("error el sueldo no puede ser negativo");
        Console.ReadLine();
    }

    static void Ejercicio03()
    {
        Console.WriteLine("── Ejercicio 03: Descuento por monto ──");
        double monto, descuento;
        Console.WriteLine("ingrese monto");
        monto = double.Parse(Console.ReadLine());
        if (monto > 100)
        {
            descuento = monto * 0.1;
            Console.WriteLine("el monto  {0} tiene un descuento del {1}", monto, descuento);
        }
        else if (monto <= 100 && monto > 0)
        {
            descuento = monto * 0.2;
            Console.WriteLine("el monto  {0} tiene un descuento del {1}", monto, descuento);
        }
        else
            Console.WriteLine("error el monto no puede ser negativo");
        Console.ReadLine();
    }

    static void Ejercicio04()
    {
        Console.WriteLine("── Ejercicio 04: Segundos a minutos ──");
        int tiemposegundos, minutos, segundosrestantes;
        Console.WriteLine("ingrese el tiempo en segundos");
        tiemposegundos = int.Parse(Console.ReadLine());
        if (tiemposegundos < 60 && tiemposegundos > 0)
        {
            segundosrestantes = 60 - tiemposegundos;
            Console.WriteLine("Le falta {0} segundos para convertirse en minuto", segundosrestantes);
        }
        else if (tiemposegundos >= 60)
        {
            minutos = (tiemposegundos - (tiemposegundos % 60)) / 60;
            segundosrestantes = tiemposegundos % 60;
            Console.WriteLine("equivale a {0} minutos y le faltan {1} segundos para convertirse en minuto", minutos, segundosrestantes);
        }
        else
            Console.WriteLine("la cantidad de segundos debe ser un numero positivo");
        Console.ReadLine();
    }

    static void Ejercicio05()
    {
        Console.WriteLine("── Ejercicio 05: Minutos a días, horas y minutos ──");
        int tiempo, dias, horas, minutos, x;
        Console.WriteLine("ingrese un tiempo en minutos");
        tiempo = int.Parse(Console.ReadLine());
        if (tiempo >= 0)
        {
            dias = (tiempo - (tiempo % 60)) / 1440;
            x = tiempo % 1440;
            horas = (x - (x % 60)) / 60;
            minutos = x % 60;
            Console.WriteLine("equivale a {0} dias con {1} horas y {2} minutos", dias, horas, minutos);
        }
        else
            Console.WriteLine("el tiempo no puede ser negativo");
        Console.ReadLine();
    }

    static void Ejercicio06()
    {
        Console.WriteLine("── Ejercicio 06: Suma de N primeros naturales ──");
        int x, numero, suma;
        Console.Write("ingrese el numero N :  ");
        numero = int.Parse(Console.ReadLine());
        suma = 0;
        for (x = 1; x <= numero; x = x + 1)
        {
            suma = suma + x;
            Console.WriteLine("n{0}: {1}", x, x);
        }
        Console.WriteLine("");
        Console.WriteLine("La suma de la serie es: {0}", suma);
        Console.ReadLine();
    }

    static void Ejercicio07()
    {
        Console.WriteLine("── Ejercicio 07: Suma de salarios de trabajadores ──");
        double x, salario, horastrabajadas, tarifa, suma, numerotrabajadores;
        suma = 0;
        Console.Write("ingrese la cantidad de trabajadores: ");
        numerotrabajadores = double.Parse(Console.ReadLine());
        for (x = 1; x <= numerotrabajadores; x = x + 1)
        {
            Console.WriteLine(" trabajador {0}: ", x);
            Console.Write(" horas trabajasdas : ");
            horastrabajadas = double.Parse(Console.ReadLine());
            Console.Write(" tarifa : ");
            tarifa = double.Parse(Console.ReadLine());
            Console.WriteLine("");
            salario = horastrabajadas * tarifa;
            suma = suma + salario;
        }
        Console.WriteLine("la suma de los salarios es : {0}", suma);
        Console.ReadLine();
    }

    static void Ejercicio08()
    {
        Console.WriteLine("── Ejercicio 08: Salario básico ──");
        double horastrabajadas, tarifa, salario;
        Console.Write("ingrese horas trabajadas: ");
        horastrabajadas = double.Parse(Console.ReadLine());
        Console.Write("ingrese tarifa:  ");
        tarifa = double.Parse(Console.ReadLine());
        salario = horastrabajadas * tarifa;
        Console.WriteLine("El salario del trabajador es: " + salario);
        Console.ReadLine();
    }

    static void Ejercicio09()
    {
        Console.WriteLine("── Ejercicio 09: Promedio de notas ──");
        double nota, sumaAprobadas = 0, sumaDesaprobadas = 0;
        int cantAprobadas = 0, cantDesaprobadas = 0;
        string continuar;
        do
        {
            Console.Write("Introduce la nota: ");
            nota = double.Parse(Console.ReadLine());
            if (nota >= 10.5)
            { sumaAprobadas += nota; cantAprobadas++; }
            else
            { sumaDesaprobadas += nota; cantDesaprobadas++; }
            Console.Write("¿deseas ingresar otra nota?: ");
            continuar = Console.ReadLine();
        } while (continuar == "si");

        double promedioAprobadas = cantAprobadas > 0 ? sumaAprobadas / cantAprobadas : 0;
        double promedioDesaprobadas = cantDesaprobadas > 0 ? sumaDesaprobadas / cantDesaprobadas : 0;
        double promedioFinal = (sumaAprobadas + sumaDesaprobadas) / (cantAprobadas + cantDesaprobadas);

        Console.WriteLine("la cantidad de notas desaprobadas es: " + cantDesaprobadas);
        Console.WriteLine("la cantidad de notas aprobadas es: " + cantAprobadas);
        Console.WriteLine("el promedio de las notas aprobadas es: " + promedioAprobadas);
        Console.WriteLine("el promedio de las notas desaprobadas es: " + promedioDesaprobadas);
        Console.WriteLine("el promedio final es: " + Math.Round(promedioFinal, 1));
        Console.ReadLine();
    }

    static void Ejercicio10()
    {
        Console.WriteLine("── Ejercicio 10: Suma de dígitos ──");
        int numero, suma, residuo;
        suma = 0;
        Console.WriteLine("ingresar un numero");
        numero = int.Parse(Console.ReadLine());
        do
        {
            residuo = numero % 10;
            suma = suma + residuo;
            numero = (numero - (numero % 10)) / 10;
        }
        while (numero != 0);
        Console.WriteLine("");
        Console.WriteLine("la suma es de los digitos es:  {0} ", suma);
        Console.ReadLine();
    }

    static void Ejercicio11()
    {
        Console.WriteLine("── Ejercicio 11: Factura con IVA y descuento ──");
        double precio, numeroarticulos, precioventa, descuento, preciobruto, iva, totalpagar;
        Console.Write("ingrese el precio: ");
        precio = double.Parse(Console.ReadLine());
        Console.Write("ingrese numero de articulos: ");
        numeroarticulos = double.Parse(Console.ReadLine());
        precioventa = precio * numeroarticulos;
        iva = Math.Round(precioventa * 0.15, 2);
        preciobruto = precioventa + iva;
        if (preciobruto >= 50)
            descuento = Math.Round((preciobruto * 5) / 100, 2);
        else
            descuento = 0;
        totalpagar = preciobruto - descuento;
        Console.WriteLine(" ");
        Console.WriteLine(" Datos de la factura ");
        Console.WriteLine(" ");
        Console.WriteLine(" Precio de venta : " + precioventa);
        Console.WriteLine(" Impuesto sobre el valor añadido (IVA) es: " + iva);
        Console.WriteLine(" Precio bruto es : " + preciobruto);
        Console.WriteLine(" Descuento es : " + descuento);
        Console.WriteLine(" Total a pagar: " + totalpagar);
        Console.ReadLine();
    }

    static void Ejercicio12()
    {
        Console.WriteLine("── Ejercicio 12: Clasificar 50 números ──");
        int numero, pares = 0, impares = 0, negativos = 0, positivos = 0;
        for (int i = 1; i <= 50; i++)
        {
            Console.Write("ingrese {0}º numero: ", i);
            numero = int.Parse(Console.ReadLine());
            if (numero % 2 == 0) pares++;
            else impares++;
            if (numero < 0) negativos++;
            else positivos++;
        }
        Console.WriteLine("la cantidad de numeros pares es: " + pares);
        Console.WriteLine("la cantidad de numeros impares es: " + impares);
        Console.WriteLine("la cantidad de numeros negativos es: " + negativos);
        Console.WriteLine("la cantidad de numeros positivos es: " + positivos);
        Console.ReadLine();
    }

    static void Ejercicio13()
    {
        Console.WriteLine("── Ejercicio 13: Factorial de un número ──");
        int numero, factorial, i;
        Console.Write("ingresar numero: ");
        numero = int.Parse(Console.ReadLine());
        factorial = 1;
        for (i = 1; i <= numero; i++)
            factorial = factorial * i;
        Console.WriteLine("");
        Console.WriteLine("Factorial: ");
        Console.WriteLine(" {0}! = {1} ", numero, factorial);
        Console.ReadLine();
    }

    static void Ejercicio14()
    {
        Console.WriteLine("── Ejercicio 14: Media de 100 números ──");
        double suma, media, x, numero;
        suma = 0;
        for (x = 1; x <= 100; x = x + 1)
        {
            Console.Write("ingrese  {0}° numero:  ", x);
            numero = double.Parse(Console.ReadLine());
            suma = suma + numero;
        }
        media = Math.Round(suma / 100, 2);
        Console.WriteLine("");
        Console.WriteLine("la media de los 100 numero ingresados es: " + media);
        Console.ReadLine();
    }

    static void Ejercicio15()
    {
        Console.WriteLine("── Ejercicio 15: Suma y producto de pares 20-400 ──");
        int suma, producto, x;
        suma = 0;
        producto = 1;
        for (x = 20; x <= 30; x = x + 2)
        {
            suma = suma + x;
            producto = producto * x;
        }
        Console.WriteLine("Rango : numeros pares del 20 al 30");
        Console.WriteLine("");
        Console.WriteLine("La suma es: " + suma);
        Console.WriteLine("El producto es: " + producto);
        Console.ReadLine();
    }

    static void Ejercicio18()
    {
        Console.WriteLine("── Ejercicio 18: Primera vocal ingresada ──");
        string caracter;
        int x;
        x = 1;
        do
        {
            Console.WriteLine("ingrese caracter");
            caracter = Console.ReadLine();
            if (caracter.Equals("a") || caracter.Equals("e") ||
                caracter.Equals("i") || caracter.Equals("o") || caracter.Equals("u"))
                x = 0;
        }
        while (x == 1);
        Console.WriteLine("");
        Console.WriteLine("La primera vocal ingresada fue: " + caracter);
        Console.ReadLine();
    }

    static void Ejercicio19()
    {
        Console.WriteLine("── Ejercicio 19: Parte fraccionaria ──");
        double numero, pf;
        Console.WriteLine("ingrese un numero");
        numero = double.Parse(Console.ReadLine());
        pf = Math.Truncate(numero);
        if (numero == pf)
            Console.WriteLine("no tiene parte fraccionaria");
        else
            Console.WriteLine("tiene parte fraccionaria");
        Console.ReadLine();
    }

    static void Ejercicio20()
    {
        Console.WriteLine("── Ejercicio 20: Ecuación cuadrática ──");
        double a, b, c, discriminante, x1, x2, parteReal, parteImag;
        Console.WriteLine("dada la ecuacion aX2 + bx + c = 0 ingresar los coeficientes a,b,c para calcular las posibles valores de X");
        Console.Write("ingrese el coeficiente a\n");
        a = double.Parse(Console.ReadLine());
        Console.Write("ingrese el coeficiente b\n");
        b = double.Parse(Console.ReadLine());
        Console.Write("ingrese el coeficiente c\n");
        c = double.Parse(Console.ReadLine());
        discriminante = (b * b) - (4 * a * c);
        if (discriminante > 0)
        {
            x1 = (-b + Math.Sqrt(discriminante)) / (2 * a);
            x2 = (-b - Math.Sqrt(discriminante)) / (2 * a);
            Console.WriteLine("discriminante es {0} se obtienen las siguientes raices reales: x1={1}, x2={2}", discriminante, x1, x2);
        }
        else if (discriminante == 0)
        {
            x1 = -b / (2 * a);
            Console.WriteLine("discriminante es {0} raiz doble: x={1}", discriminante, x1);
        }
        else
        {
            parteReal = -b / (2 * a);
            parteImag = Math.Round(Math.Sqrt(-discriminante) / (2 * a), 4);
            Console.WriteLine("discriminante es {0} se obtienen las siguientes raices imaginarias:x1 = {1}+i({2}) , x2= {1}+i(-{2})", discriminante, parteReal, parteImag);
        }
        Console.ReadLine();
    }

    static void Ejercicio21()
    {
        Console.WriteLine("── Ejercicio 21: Operaciones (10 procesos) ──");
        double num1, num2, c, suma, resta, multiplicacion, division;
        c = 0;
        do
        {
            c = c + 1;
            Console.WriteLine("PROCESO N°{0}:", c);
            Console.Write("ingrese primer numero: ");
            num1 = double.Parse(Console.ReadLine());
            Console.Write("ingrese segundo numero: ");
            num2 = double.Parse(Console.ReadLine());
            suma = num1 + num2;
            resta = num1 - num2;
            multiplicacion = num1 * num2;
            division = Math.Round(num1 / num2, 2);
            Console.WriteLine("");
            Console.WriteLine("La suma es: " + suma);
            Console.WriteLine("La resta es : " + resta);
            Console.WriteLine("La multiplicacion es: " + multiplicacion);
            Console.WriteLine("La division es: " + division);
            Console.WriteLine(" ");
        }
        while (c <= 9);
        Console.WriteLine("final del proceso");
        Console.ReadLine();
    }

    static void Ejercicio22()
    {
        Console.WriteLine("── Ejercicio 22: Cubo y raíz cuadrada (termina con 0) ──");
        double numero, c, cubo, raizcuadrada;
        c = 0;
        do
        {
            c = c + 1;
            Console.WriteLine("PROCESO N°{0}:", c);
            Console.Write("ingrese un numero:  ");
            numero = double.Parse(Console.ReadLine());
            if (numero != 0)
            {
                cubo = Math.Pow(numero, 3);
                raizcuadrada = Math.Round(Math.Pow(Math.Abs(numero), 0.5), 2);
                Console.WriteLine("El cubo es: " + cubo);
                Console.WriteLine("La raiz cuadrada es: " + raizcuadrada);
                Console.WriteLine("");
            }
        }
        while (numero != 0);
        Console.WriteLine("");
        Console.WriteLine("FINAL DEL PROCESO");
        Console.ReadLine();
    }

    static void Ejercicio23()
    {
        Console.WriteLine("── Ejercicio 23: Operaciones hasta ingresar 0 ──");
        double num1, num2, c, suma, resta, multiplicacion, division;
        c = 0;
        do
        {
            c = c + 1;
            Console.WriteLine("PROCESO N°{0}:", c);
            Console.Write("ingrese primer numero: ");
            num1 = double.Parse(Console.ReadLine());
            if (num1 != 0)
            {
                Console.Write("ingrese segundo numero: ");
                num2 = double.Parse(Console.ReadLine());
                suma = num1 + num2;
                resta = num1 - num2;
                multiplicacion = num1 * num2;
                division = Math.Round(num1 / num2, 2);
                Console.WriteLine("");
                Console.WriteLine("La suma es: " + suma);
                Console.WriteLine("La resta es : " + resta);
                Console.WriteLine("La multiplicacion es: " + multiplicacion);
                Console.WriteLine("La division es: " + division);
                Console.WriteLine(" ");
            }
        }
        while (num1 != 0);
        Console.WriteLine(" ");
        Console.WriteLine("FINAL DEL PROCESO");
        Console.ReadLine();
    }

    static void Ejercicio24()
    {
        Console.WriteLine("── Ejercicio 24: Área de triángulo (Herón) ──");
        double ladoa, ladob, ladoc, sm, areatriangulo;
        Console.Write("ingrese lado A: ");
        ladoa = double.Parse(Console.ReadLine());
        Console.Write("ingrese lado B: ");
        ladob = double.Parse(Console.ReadLine());
        Console.Write("ingrese lado C: ");
        ladoc = double.Parse(Console.ReadLine());
        sm = (ladoa + ladob + ladoc) / 2;
        areatriangulo = Math.Round(Math.Pow(sm * (sm - ladoa) * sm * (sm - ladob) * sm * (sm - ladoc), 0.5), 2);
        Console.WriteLine("El area del triangulo es: " + areatriangulo);
        Console.ReadLine();
    }

    static void Ejercicio25()
    {
        Console.WriteLine("── Ejercicio 25: Hipotenusa (Pitágoras) ──");
        double catetoa, catetob, hipotenusa;
        Console.Write("Ingrese primer cateto: ");
        catetoa = double.Parse(Console.ReadLine());
        Console.Write("Ingrese segundo cateto: ");
        catetob = double.Parse(Console.ReadLine());
        hipotenusa = Math.Round(Math.Pow(Math.Pow(catetoa, 2) + Math.Pow(catetob, 2), 0.5), 2);
        Console.WriteLine("");
        Console.WriteLine("La hipotenusa es: {0}", hipotenusa);
        Console.ReadLine();
    }

    static void Ejercicio26()
    {
        Console.WriteLine("── Ejercicio 26: Circunferencia, área y esfera ──");
        double pi, radio, area, volumen, longitud;
        pi = 3.14;
        Console.Write("Ingrese el radio de la circunferencia: ");
        radio = int.Parse(Console.ReadLine());
        longitud = 2 * pi * radio;
        area = Math.Round(pi * Math.Pow(radio, 2), 2);
        volumen = Math.Round((4.0 / 3) * pi * Math.Pow(radio, 3), 2);
        Console.WriteLine("");
        Console.WriteLine("Longitud de la circunferencia: " + longitud);
        Console.WriteLine("Area de la circunferencia: " + area);
        Console.WriteLine("Volumen de la circunferencia: " + volumen);
        Console.ReadLine();
    }

    static void Ejercicio28()
    {
        Console.WriteLine("── Ejercicio 28: Suma serie desde 8 ──");
        int numero, suma, x;
        suma = 0;
        Console.Write("Ingrese el numero enesimo:  ");
        numero = int.Parse(Console.ReadLine());
        if (numero < 8)
        {
            Console.WriteLine("");
            Console.WriteLine("Error el numero ingresado es menor a 8");
        }
        else
        {
            for (x = 8; x <= numero; x = x + 1)
                suma = suma + x;
            Console.WriteLine("");
            Console.WriteLine("La suma de la serie de rango 8 hasta {0}, con un incremento de 1 es: {1}", numero, suma);
        }
        Console.ReadLine();
    }

    static void Ejercicio29()
    {
        Console.WriteLine("── Ejercicio 29: Egresos de caja (Barner) ──");
        double caja, egreso, cont, totalegresos, restocaja;
        totalegresos = 0;
        caja = 371;
        cont = 0;
        do
        {
            cont = cont + 1;
            Console.Write("Ingrese {0} egreso: ", cont);
            egreso = double.Parse(Console.ReadLine());
            totalegresos = totalegresos + egreso;
            restocaja = caja - totalegresos;
        }
        while (egreso != -1);
        Console.WriteLine("");
        Console.WriteLine("El total de egresos es: {0}", totalegresos + 1);
        Console.WriteLine("Lo sobrante en caja es: {0}", restocaja - 1);
        Console.ReadLine();
    }

    static void Ejercicio30()
    {
        Console.WriteLine("── Ejercicio 30: Promedio dos notas ──");
        double nota1, nota2, promedio;
        Console.Write("ingrese primera nota: ");
        nota1 = double.Parse(Console.ReadLine());
        Console.Write("ingrese seunda nota: ");
        nota2 = double.Parse(Console.ReadLine());
        promedio = (nota1 + nota2) / 2;
        if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
        {
            if (promedio >= 10.5 && promedio <= 20)
            {
                Console.WriteLine(" ");
                Console.WriteLine("Promedio: " + promedio);
                Console.WriteLine("aprobado");
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("Promedio: " + promedio);
                Console.WriteLine("desaprobado");
            }
        }
        else
        {
            Console.WriteLine("");
            Console.WriteLine("EROR... Las notas ingresadas no se encuentran en la escala vigesimal (0-20)");
        }
        Console.ReadLine();
    }

    static void Ejercicio31()
    {
        Console.WriteLine("── Ejercicio 31: Verificación de claves ──");
        string[] claves = { "tienes", "que ser", "invitado", "para", "ingresar" };
        string[] ingresadas = new string[5];
        for (int i = 0; i < 5; i++)
        {
            Console.Write("ingrese {0} clave:  ", OrdinalEspanol(i + 1));
            ingresadas[i] = Console.ReadLine();
        }
        bool acceso = true;
        for (int i = 0; i < 5; i++)
            if (!ingresadas[i].Equals(claves[i])) { acceso = false; break; }
        if (acceso)
            Console.WriteLine("\nBIENVENIDO A LA FIESTA");
        else
            Console.WriteLine("\nACCESO DENEGADO");
        Console.ReadLine();
    }

    static string OrdinalEspanol(int n)
    {
        string[] ordenes = { "primera", "segunda", "tercera", "cuarta", "quinta" };
        return n >= 1 && n <= 5 ? ordenes[n - 1] : n.ToString();
    }
}
using System;

class Program
{
    static void Main(string[] args)
    {
        int opPrincipal;
        do
        {
            Console.Clear();
            Console.WriteLine("MENÚ PRINCIPAL DE GUÍAS");
            Console.WriteLine("1. Estructuras Condicionales");
            Console.WriteLine("2. Conversión de Tiempos");
            Console.WriteLine("3. Bucles y Acumuladores");
            Console.WriteLine("4. Procesos Repetitivos Interactivos");
            Console.WriteLine("5. Cálculos Matemáticos y Geométricos");
            Console.WriteLine("6. Manejo de Cadenas y Caracteres");
            Console.WriteLine("0. Salir del Programa");
            Console.Write("\n  Seleccione una categoría: ");
            opPrincipal = int.Parse(Console.ReadLine());

            switch (opPrincipal)
            {
                case 1: MenuCondicionales(); break;
                case 2: MenuTiempos(); break;
                case 3: MenuBucles(); break;
                case 4: MenuRepetitivos(); break;
                case 5: MenuMatematicos(); break;
                case 6: MenuCadenas(); break;
                case 0: Console.WriteLine("\nChao Chao papu"); break;
                default: Console.WriteLine("\n  Opción inválida."); Console.ReadLine(); break;
            }
        } while (opPrincipal != 0);
    }

    static void MenuCondicionales()
    {
        int op;
        do
        {
            Console.Clear();
            Console.WriteLine("ESTRUCTURAS CONDICIONALES");
            Console.WriteLine("1. Ejercicio 01 - Salario con horas extras");
            Console.WriteLine("2. Ejercicio 02 - Descuento por tramos sueldo");
            Console.WriteLine("3. Ejercicio 03 - Descuento segun monto");
            Console.WriteLine("4. Ejercicio 30 - Promedio dos notas");
            Console.WriteLine("0. Volver al menu principal");
            Console.Write("\n  Seleccione un ejercicio: ");
            op = int.Parse(Console.ReadLine());
        
            switch (op)
            {
                case 1: Ejercicio01(); break;
                case 2: Ejercicio02(); break;
                case 3: Ejercicio03(); break;
                case 4: Ejercicio30(); break;
                case 0: break;
                default: Console.WriteLine("\n  Opcion invalida."); Console.ReadLine(); break;
            }
        } while (op != 0);
    }

    static void MenuTiempos()
    {
        int op;
        do
        {
            Console.Clear();
            Console.WriteLine("CONVERSION DE TIEMPOS");
            Console.WriteLine("1. Ejercicio 04 - Segundos para completar min");
            Console.WriteLine("2. Ejercicio 05 - Minutos a dias/horas/minutos");
            Console.WriteLine("0. Volver al menu principal");
            Console.Write("\n  Seleccione un ejercicio: ");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1: Ejercicio04(); break;
                case 2: Ejercicio05(); break;
                case 0: break;
                default: Console.WriteLine("\n  Opcion invalida."); Console.ReadLine(); break;
            }
        } while (op != 0);
    }

    static void MenuBucles()
    {
        int op;
        do
        {
            Console.Clear();
            Console.WriteLine("BUCLES Y ACUMULADORES");
            Console.WriteLine("1. Ejercicio 06 - Suma N primeros naturales    ║");
            Console.WriteLine("2. Ejercicio 07 - Suma salarios trabajadores   ║");
            Console.WriteLine("3. Ejercicio 10 - Suma de digitos de numero    ║");
            Console.WriteLine("4. Ejercicio 14 - Media de 100 numeros         ║");
            Console.WriteLine("5. Ejercicio 15 - Suma y producto pares 20-30  ║");
            Console.WriteLine("6. Ejercicio 28 - Suma desde 8 hasta N         ║");
            Console.WriteLine("0. Volver al menu principal                    ║");
            Console.Write("\n  Seleccione un ejercicio: ");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1: Ejercicio06(); break;
                case 2: Ejercicio07(); break;
                case 3: Ejercicio10(); break;
                case 4: Ejercicio14(); break;
                case 5: Ejercicio15(); break;
                case 6: Ejercicio28(); break;
                case 0: break;
                default: Console.WriteLine("\n  Opcion invalida."); Console.ReadLine(); break;
            }
        } while (op != 0);
    }

    static void MenuRepetitivos()
    {
        int op;
        do
        {
            Console.Clear();
            Console.WriteLine("PROCESOS REPETITIVOS INTERACTIVOS");
            Console.WriteLine("1. Ejercicio 09 - Conteo y promedio de notas");
            Console.WriteLine("2. Ejercicio 21 - Operaciones en 10 procesos");
            Console.WriteLine("3. Ejercicio 22 - Cubo y raiz cuadrada");
            Console.WriteLine("4. Ejercicio 23 - Operaciones hasta num1=0");
            Console.WriteLine("5. Ejercicio 29 - Egresos caja Barner");
            Console.WriteLine("0. Volver al menu principal");
            Console.Write("\n  Seleccione un ejercicio: ");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1: Ejercicio09(); break;
                case 2: Ejercicio21(); break;
                case 3: Ejercicio22(); break;
                case 4: Ejercicio23(); break;
                case 5: Ejercicio29(); break;
                case 0: break;
                default: Console.WriteLine("\n  Opcion invalida."); Console.ReadLine(); break;
            }
        } while (op != 0);
    }

    static void MenuMatematicos()
    {
        int op;
        do
        {
            Console.Clear();
            Console.WriteLine("CALCULOS MATEMATICOS Y GEOMETRICOS");
            Console.WriteLine("1. Ejercicio 08 - Salario simple");
            Console.WriteLine("2. Ejercicio 11 - Factura con IVA y descuento");
            Console.WriteLine("3. Ejercicio 12 - Clasificacion 50 numeros");
            Console.WriteLine("4. Ejercicio 13 - Factorial de un numero");
            Console.WriteLine("5. Ejercicio 19 - Parte fraccionaria");
            Console.WriteLine("6. Ejercicio 20 - Ecuacion cuadratica");
            Console.WriteLine("7. Ejercicio 24 - Area triangulo (Heron)");
            Console.WriteLine("8. Ejercicio 25 - Hipotenusa (Pitagoras)");
            Console.WriteLine("9. Ejercicio 26 - Circunferencia/area/esfera");
            Console.WriteLine("0. Volver al menu principal");
            Console.Write("\n  Seleccione un ejercicio: ");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1: Ejercicio08(); break;
                case 2: Ejercicio11(); break;
                case 3: Ejercicio12(); break;
                case 4: Ejercicio13(); break;
                case 5: Ejercicio19(); break;
                case 6: Ejercicio20(); break;
                case 7: Ejercicio24(); break;
                case 8: Ejercicio25(); break;
                case 9: Ejercicio26(); break;
                case 0: break;
                default: Console.WriteLine("\n  Opcion invalida."); Console.ReadLine(); break;
            }
        } while (op != 0);
    }

    static void MenuCadenas()
    {
        int op;
        do
        {
            Console.Clear();
            Console.WriteLine("MANEJO DE CADENAS Y CARACTERES");
            Console.WriteLine("1. Ejercicio 18 - Detectar primera vocal");
            Console.WriteLine("2. Ejercicio 27 - Validacion clave de acceso");
            Console.WriteLine("0. Volver al menu principal");
            Console.Write("\n  Seleccione un ejercicio: ");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1: Ejercicio18(); break;
                case 2: Ejercicio27(); break;
                case 0: break;
                default: Console.WriteLine("\n  Opcion invalida."); Console.ReadLine(); break;
            }
        } while (op != 0);
    }

    static void Ejercicio01()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 01: Salario con horas extras ---\n");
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
        Console.Clear();
        Console.WriteLine("--- Ejercicio 02: Descuento por tramos de sueldo ---\n");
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
        Console.Clear();
        Console.WriteLine("--- Ejercicio 03: Descuento segun monto ---\n");
        double monto, descuento;
        Console.WriteLine("ingrese monto");
        monto = double.Parse(Console.ReadLine());
        if (monto > 100)
        {
            descuento = monto * 0.1;
            Console.WriteLine("el monto {0} tiene un descuento del {1}", monto, descuento);
        }
        else if (monto <= 100 && monto > 0)
        {
            descuento = monto * 0.2;
            Console.WriteLine("el monto {0} tiene un descuento del {1}", monto, descuento);
        }
        else
            Console.WriteLine("error el monto no puede ser negativo");
        Console.ReadLine();
    }

    static void Ejercicio04()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 04: Segundos restantes para completar un minuto ---\n");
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
        Console.Clear();
        Console.WriteLine("--- Ejercicio 05: Minutos a dias, horas y minutos ---\n");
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
        Console.Clear();
        Console.WriteLine("--- Ejercicio 06: Suma de los N primeros numeros naturales ---\n");
        int x, numero, suma;
        Console.Write("ingrese el numero N: ");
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
        Console.Clear();
        Console.WriteLine("--- Ejercicio 07: Suma de salarios de trabajadores ---\n");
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
        Console.Clear();
        Console.WriteLine("--- Ejercicio 08: Salario simple ---\n");
        double horastrabajadas, tarifa, salario;
        Console.Write("ingrese horas trabajadas: ");
        horastrabajadas = double.Parse(Console.ReadLine());
        Console.Write("ingrese tarifa: ");
        tarifa = double.Parse(Console.ReadLine());
        salario = horastrabajadas * tarifa;
        Console.WriteLine("El salario del trabajador es: " + salario);
        Console.ReadLine();
    }

    static void Ejercicio09()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 09: Conteo y promedio de notas ---\n");
        double nota, sumaAprobadas, sumaDesaprobadas, promedioAprobadas, promedioDesaprobadas, promedioFinal, totalNotas;
        int cantAprobadas, cantDesaprobadas;
        string respuesta;
        sumaAprobadas = 0; sumaDesaprobadas = 0;
        cantAprobadas = 0; cantDesaprobadas = 0; totalNotas = 0;
        do
        {
            Console.Write("Introduce la nota: ");
            nota = double.Parse(Console.ReadLine());
            totalNotas++;
            if (nota >= 10) { cantAprobadas++; sumaAprobadas += nota; }
            else { cantDesaprobadas++; sumaDesaprobadas += nota; }
            Console.Write("¿deseas ingresar otra nota?: ");
            respuesta = Console.ReadLine();
        } while (respuesta == "si");
        promedioAprobadas = cantAprobadas > 0 ? sumaAprobadas / cantAprobadas : 0;
        promedioDesaprobadas = cantDesaprobadas > 0 ? sumaDesaprobadas / cantDesaprobadas : 0;
        promedioFinal = (sumaAprobadas + sumaDesaprobadas) / totalNotas;
        Console.WriteLine("la cantidad de notas desaprobadas es: " + cantDesaprobadas);
        Console.WriteLine("la cantidad de notas aprobadas es: " + cantAprobadas);
        Console.WriteLine("el promedio de las notas aprobadas es: " + promedioAprobadas);
        Console.WriteLine("el promedio de las notas desaprobadas es: " + promedioDesaprobadas);
        Console.WriteLine("el promedio final es: " + promedioFinal);
        Console.ReadLine();
    }

    static void Ejercicio10()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 10: Suma de digitos de un numero ---\n");
        int numero, suma, residuo;
        suma = 0;
        Console.WriteLine("ingresar un numero");
        numero = int.Parse(Console.ReadLine());
        do
        {
            residuo = numero % 10;
            suma = suma + residuo;
            numero = (numero - (numero % 10)) / 10;
        } while (numero != 0);
        Console.WriteLine("");
        Console.WriteLine("la suma es de los digitos es: {0}", suma);
        Console.ReadLine();
    }

    static void Ejercicio11()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 11: Factura con IVA y descuento ---\n");
        double precio, numeroarticulos, precioventa, descuento, preciobruto, iva, totalpagar;
        Console.Write("ingrese el precio: ");
        precio = double.Parse(Console.ReadLine());
        Console.Write("ingrese numero de articulos: ");
        numeroarticulos = double.Parse(Console.ReadLine());
        precioventa = precio * numeroarticulos;
        iva = Math.Round(precioventa * 0.15, 2);
        preciobruto = precioventa + iva;
        descuento = preciobruto >= 50 ? Math.Round((preciobruto * 5) / 100, 2) : 0;
        totalpagar = preciobruto - descuento;
        Console.WriteLine("\n Datos de la factura");
        Console.WriteLine(" Precio de venta : " + precioventa);
        Console.WriteLine(" Impuesto sobre el valor añadido (IVA) es: " + iva);
        Console.WriteLine(" Precio bruto es : " + preciobruto);
        Console.WriteLine(" Descuento es : " + descuento);
        Console.WriteLine(" Total a pagar: " + totalpagar);
        Console.ReadLine();
    }

    static void Ejercicio12()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 12: Clasificacion de 50 numeros ---\n");
        int numero, pares = 0, impares = 0, positivos = 0, negativos = 0;
        for (int x = 1; x <= 50; x++)
        {
            Console.Write("ingrese {0}° numero: ", x);
            numero = int.Parse(Console.ReadLine());
            if (numero % 2 == 0) pares++; else impares++;
            if (numero > 0) positivos++; else if (numero < 0) negativos++;
        }
        Console.WriteLine("la cantidad de numeros pares es: " + pares);
        Console.WriteLine("la cantidad de numeros impares es: " + impares);
        Console.WriteLine("la cantidad de numeros negativos es: " + negativos);
        Console.WriteLine("la cantidad de numeros positivos es: " + positivos);
        Console.ReadLine();
    }

    static void Ejercicio13()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 13: Factorial de un numero ---\n");
        int numero, factorial = 1;
        Console.Write("ingresar numero: ");
        numero = int.Parse(Console.ReadLine());
        for (int i = 1; i <= numero; i++)
            factorial = factorial * i;
        Console.WriteLine("\nFactorial:");
        Console.WriteLine(" {0}! = {1}", numero, factorial);
        Console.ReadLine();
    }

    static void Ejercicio14()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 14: Media de 100 numeros ---\n");
        double suma = 0, numero;
        for (int x = 1; x <= 100; x++)
        {
            Console.Write("ingrese {0}° numero: ", x);
            numero = double.Parse(Console.ReadLine());
            suma = suma + numero;
        }
        double media = Math.Round(suma / 100, 2);
        Console.WriteLine("\nla media de los 100 numeros ingresados es: " + media);
        Console.ReadLine();
    }

    static void Ejercicio15()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 15: Suma y producto de pares entre 20 y 30 ---\n");
        int suma = 0, producto = 1;
        for (int x = 20; x <= 30; x = x + 2)
        {
            suma = suma + x;
            producto = producto * x;
        }
        Console.WriteLine("Rango: numeros pares del 20 al 30");
        Console.WriteLine("La suma es: " + suma);
        Console.WriteLine("El producto es: " + producto);
        Console.ReadLine();
    }

    static void Ejercicio18()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 18: Detectar la primera vocal ---\n");
        string caracter;
        int x = 1;
        do
        {
            Console.WriteLine("ingrese caracter");
            caracter = Console.ReadLine();
            if (caracter.Equals("a") || caracter.Equals("e") ||
                caracter.Equals("i") || caracter.Equals("o") || caracter.Equals("u"))
                x = 0;
        } while (x == 1);
        Console.WriteLine("\nLa primera vocal ingresada fue: " + caracter);
        Console.ReadLine();
    }

    static void Ejercicio19()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 19: Parte fraccionaria ---\n");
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
        Console.Clear();
        Console.WriteLine("--- Ejercicio 20: Ecuacion cuadratica ---\n");
        double a, b, c, discriminante, x1, x2, x1r, x1i, x2i;
        Console.WriteLine("dada la ecuacion aX2 + bx + c = 0 ingresar los coeficientes a,b,c");
        Console.Write("ingrese el coeficiente a: ");
        a = double.Parse(Console.ReadLine());
        Console.Write("ingrese el coeficiente b: ");
        b = double.Parse(Console.ReadLine());
        Console.Write("ingrese el coeficiente c: ");
        c = double.Parse(Console.ReadLine());
        discriminante = Math.Pow(b, 2) - 4 * a * c;
        if (discriminante > 0)
        {
            x1 = (-b + Math.Sqrt(discriminante)) / (2 * a);
            x2 = (-b - Math.Sqrt(discriminante)) / (2 * a);
            Console.WriteLine("discriminante es {0} raices reales: x1 = {1}, x2 = {2}", discriminante, x1, x2);
        }
        else if (discriminante == 0)
        {
            x1 = -b / (2 * a);
            Console.WriteLine("discriminante es {0} raiz real doble: x = {1}", discriminante, x1);
        }
        else
        {
            x1r = -b / (2 * a);
            x1i = Math.Round(Math.Sqrt(-discriminante) / (2 * a), 4);
            x2i = -x1i;
            Console.WriteLine("discriminante es {0} raices imaginarias: x1={1}+i({2}), x2={3}+i({4})", discriminante, x1r, x1i, x1r, x2i);
        }
        Console.ReadLine();
    }

    static void Ejercicio21()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 21: Operaciones aritmeticas en 10 procesos ---\n");
        double num1, num2, c = 0, suma, resta, multiplicacion, division;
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
            Console.WriteLine("\nLa suma es: " + suma);
            Console.WriteLine("La resta es: " + resta);
            Console.WriteLine("La multiplicacion es: " + multiplicacion);
            Console.WriteLine("La division es: " + division + "\n");
        } while (c <= 9);
        Console.WriteLine("final del proceso");
        Console.ReadLine();
    }

    static void Ejercicio22()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 22: Cubo y raiz cuadrada ---\n");
        double numero, c = 0, cubo, raizcuadrada;
        do
        {
            c = c + 1;
            Console.WriteLine("PROCESO N°{0}:", c);
            Console.Write("ingrese un numero (0 para terminar): ");
            numero = double.Parse(Console.ReadLine());
            if (numero != 0)
            {
                cubo = Math.Pow(numero, 3);
                raizcuadrada = Math.Round(Math.Pow(numero, 0.5), 2);
                Console.WriteLine("El cubo es: " + cubo);
                Console.WriteLine("La raiz cuadrada es: " + raizcuadrada + "\n");
            }
        } while (numero != 0);
        Console.WriteLine("\nFINAL DEL PROCESO");
        Console.ReadLine();
    }

    static void Ejercicio23()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 23: Operaciones aritmeticas hasta num1=0 ---\n");
        double num1, num2, c = 0, suma, resta, multiplicacion, division;
        do
        {
            c = c + 1;
            Console.WriteLine("PROCESO N°{0}:", c);
            Console.Write("ingrese primer numero (0 para terminar): ");
            num1 = double.Parse(Console.ReadLine());
            if (num1 != 0)
            {
                Console.Write("ingrese segundo numero: ");
                num2 = double.Parse(Console.ReadLine());
                suma = num1 + num2;
                resta = num1 - num2;
                multiplicacion = num1 * num2;
                division = Math.Round(num1 / num2, 2);
                Console.WriteLine("\nLa suma es: " + suma);
                Console.WriteLine("La resta es: " + resta);
                Console.WriteLine("La multiplicacion es: " + multiplicacion);
                Console.WriteLine("La division es: " + division + "\n");
            }
        } while (num1 != 0);
        Console.WriteLine("\nFINAL DEL PROCESO");
        Console.ReadLine();
    }

    static void Ejercicio24()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 24: Area del triangulo (Heron) ---\n");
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
        Console.Clear();
        Console.WriteLine("--- Ejercicio 25: Hipotenusa (Pitagoras) ---\n");
        double catetoa, catetob, hipotenusa;
        Console.Write("Ingrese primer cateto: ");
        catetoa = double.Parse(Console.ReadLine());
        Console.Write("Ingrese segundo cateto: ");
        catetob = double.Parse(Console.ReadLine());
        hipotenusa = Math.Round(Math.Pow(Math.Pow(catetoa, 2) + Math.Pow(catetob, 2), 0.5), 2);
        Console.WriteLine("\nLa hipotenusa es: {0}", hipotenusa);
        Console.ReadLine();
    }

    static void Ejercicio26()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 26: Circunferencia, area y volumen de esfera ---\n");
        double pi = 3.14, radio, area, volumen, longitud;
        Console.Write("Ingrese el radio: ");
        radio = int.Parse(Console.ReadLine());
        longitud = 2 * pi * radio;
        area = Math.Round(pi * Math.Pow(radio, 2), 2);
        volumen = Math.Round((4.0 / 3.0) * pi * Math.Pow(radio, 3), 2);
        Console.WriteLine("\nLongitud de la circunferencia: " + longitud);
        Console.WriteLine("Area de la circunferencia: " + area);
        Console.WriteLine("Volumen de la esfera: " + volumen);
        Console.ReadLine();
    }

    static void Ejercicio27()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 27: Validacion de clave de acceso ---\n");
        string c1, c2, c3, c4, c5;
        Console.Write("ingrese primera clave: ");  c1 = Console.ReadLine();
        Console.Write("ingrese segunda clave: ");  c2 = Console.ReadLine();
        Console.Write("ingrese tercera clave: ");  c3 = Console.ReadLine();
        Console.Write("ingrese cuarta clave: ");   c4 = Console.ReadLine();
        Console.Write("ingrese quinta clave: ");   c5 = Console.ReadLine();
        if (c1 == "tienes" && c2 == "que ser" && c3 == "invitado" && c4 == "para" && c5 == "ingresar")
            Console.WriteLine("\nBIENVENIDO A LA FIESTA");
        else
            Console.WriteLine("\nACCESO DENEGADO");
        Console.ReadLine();
    }

    static void Ejercicio28()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 28: Suma desde 8 hasta N ---\n");
        int numero, suma = 0;
        Console.Write("Ingrese el numero enesimo: ");
        numero = int.Parse(Console.ReadLine());
        if (numero < 8)
            Console.WriteLine("\nError el numero ingresado es menor a 8");
        else
        {
            for (int x = 8; x <= numero; x = x + 1)
                suma = suma + x;
            Console.WriteLine("\nLa suma de la serie de rango 8 hasta {0}, con un incremento de 1 es: {1}", numero, suma);
        }
        Console.ReadLine();
    }

    static void Ejercicio29()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 29: Egresos caja empresa Barner ---\n");
        double caja = 371, egreso, cont = 0, totalegresos = 0, restocaja;
        do
        {
            cont = cont + 1;
            Console.Write("Ingrese {0} egreso (-1 para terminar): ", cont);
            egreso = double.Parse(Console.ReadLine());
            totalegresos = totalegresos + egreso;
            restocaja = caja - totalegresos;
        } while (egreso != -1);
        Console.WriteLine("\nEl total de egresos es: {0}", totalegresos + 1);
        Console.WriteLine("Lo sobrante en caja es: {0}", restocaja - 1);
        Console.ReadLine();
    }

    static void Ejercicio30()
    {
        Console.Clear();
        Console.WriteLine("--- Ejercicio 30: Promedio de dos notas ---\n");
        double nota1, nota2, promedio;
        Console.Write("ingrese primera nota: ");
        nota1 = double.Parse(Console.ReadLine());
        Console.Write("ingrese segunda nota: ");
        nota2 = double.Parse(Console.ReadLine());
        promedio = (nota1 + nota2) / 2;
        if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
        {
            Console.WriteLine("\nPromedio: " + promedio);
            if (promedio >= 10.5)
                Console.WriteLine("aprobado");
            else
                Console.WriteLine("desaprobado");
        }
        else
            Console.WriteLine("\nERROR... Las notas no se encuentran en la escala vigesimal (0-20)");
        Console.ReadLine();
    }
}
using System;

class Program
{
    static void Main(string[] args)
    {
        bool salir = false;

        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("======================================");
            Console.WriteLine("         ESTRUCTURAS REPETITIVAS");
            Console.WriteLine("======================================");
            Console.WriteLine("1.Contador simple");
            Console.WriteLine("2.Suma de los primeros 100 numero naturales");
            Console.WriteLine("3.Tabla de multiplicar");
            Console.WriteLine("4.Números pares del 1 al 50");
            Console.WriteLine("5.Promedio de notas");
            Console.WriteLine("6.Arreglo de 5 numeros");
            Console.WriteLine("7.Mayor y menor en un arreglo");
            Console.WriteLine("8.Positivos, negativos y ceros");
            Console.WriteLine("9.Búsqueda en un arreglo");
            Console.WriteLine("10.Frecuencia de valores");
            Console.WriteLine("0.Salir");
            Console.WriteLine("--------------------------------------");
            Console.Write("Seleccione un ejercicio: ");

            string opcion = Console.ReadLine();
            Console.WriteLine();

            switch (opcion)
            {
                case "1": Ejercicio1(); break;
                case "2": Ejercicio2(); break;
                case "3": Ejercicio3(); break;
                case "4": Ejercicio4(); break;
                case "5": Ejercicio5(); break;
                case "6": Ejercicio6(); break;
                case "7": Ejercicio7(); break;
                case "8": Ejercicio8(); break;
                case "9": Ejercicio9(); break;
                case "10": Ejercicio10(); break;
                case "0": salir = true; break;
                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();

            }
        }

        Console.WriteLine("\n¡Hasta luego!");
    }

    // ------------------------------
    // EJERCICIO 1 — Contador simple
    // ------------------------------
    static void Ejercicio1()
    {
        Console.WriteLine("==EJERCICIO 1: Contador simple==\n");

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"Numero:{i}");
        }
    }

    // ---------------------------------------------------------
    // EJERCICIO 2 — Suma de los primeros 100 numeros naturales
    // ---------------------------------------------------------
    static void Ejercicio2()
    {
        Console.WriteLine("==Suma de los primeros 100 numeros naturales==\n");

        int numero = 1;
        int suma = 0;

        while (numero <= 100)
        {
            suma += numero;
            numero++;
        }

        Console.WriteLine($"La suma de los primeros 100 numeros naturales es: {suma}");
    }
    
    // -----------------------------------
    // EJERCICIO 3 — Tabla de multiplicar
    // -----------------------------------
    static void Ejercicio3()
    {
        Console.WriteLine("==EJERCICIO 3: Tabla de multiplicar==\n");

        Console.Write("Ingrese un numero: ");
        int n;
        while (!int.TryParse(Console.ReadLine(), out n))
        {
            Console.Write("Valor invalido. Ingrese un numero entero: ");
        }

        Console.WriteLine($"\n---Tabla del {n}---");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{n} x {i,2} = {n * i,3}");
        }
    }

    // -----------------------------------------
    // EJERCICIO 4 — Numeros pares entre 1 y 50
    // -----------------------------------------
    static void Ejercicio4()
    {
        Console.WriteLine("==EJERCICIO 4: Numeros pares del 1 al 50==\n");

        Console.Write("Los numeros pares son: ");
        for (int i = 2; i <= 50; i += 2)
        {
            Console.Write(i + (i < 50 ? ", " : "\n"));
        }
    }

    // --------------------------------
    // EJERCICIO 5 — Promedio de notas
    // --------------------------------
    static void Ejercicio5()
    {
        Console.WriteLine("==EJERCICIO 5: Promedio de notas==\n");

        Console.Write("¿Cuantas notas desea ingresar?: ");
        int cantidad;
        while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
        {
            Console.Write("Ingrese un numero entero positivo: ");
        }

        double suma = 0;

        for (int i = 1; i <= cantidad; i++)
        {
            double nota;
            Console.Write($"Ingrese la nota {i}: ");
            while (!double.TryParse(Console.ReadLine(), out nota))
            {
                Console.Write("Valor invalido. Ingrese la nota nuevamente: ");
            }
            suma += nota;
        }

        double promedio = suma / cantidad;
        Console.WriteLine($"\nPromedio de {cantidad} nota(s): {promedio:F2}");
    }

    // -------------------------------------------
    // EJERCICIO 6 — Arreglo de 5 números enteros 
    // -------------------------------------------
    static void Ejercicio6()
    {
        Console.WriteLine("==EJERCICIO 6: Arreglo de 5 numeros enteros==\n");

        int[] arreglo = new int[5];

        Console.WriteLine("---Carga de valores---");
        for (int i = 0; i < arreglo.Length; i++)
        {
            Console.Write($"Ingrese el valor [{i}]: ");
            while (!int.TryParse(Console.ReadLine(), out arreglo[i]))
            {
                Console.Write("Valor invalido. Intente de nuevo: ");
            }
        }

        Console.WriteLine("\n---Valores almacenados---");
        int indice = 0;
        foreach (int valor in arreglo)
        {
            Console.WriteLine($" arreglo[{indice++}] = {valor}");
        }
    }

    // --------------------------------------------------------
    // EJERCICIO 7 — Mayor y menor en un arreglo de 10 numeros
    // --------------------------------------------------------
    static void Ejercicio7()
    {
        Console.WriteLine("===EJERCICIO 7: Mayor y menor en un arreglo===\n");

        int[] numeros = new int[10];

        for (int i = 0; i < numeros.Length; i++)
        {
            Console.Write($"Ingrese el numero {i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out numeros[i]))
            {
                Console.Write("Valor invalido. Intente de nuevo: ");
            }
        }

        int mayor = numeros[0];
        int menor = numeros[0];

        for (int i = 1; i < numeros.Length; i++)
        {
            if (numeros[i] > mayor) mayor = numeros[i];
            if (numeros[i] < menor) menor = numeros[i];
        }

        Console.WriteLine($"\nNumero mayor: {mayor}");
        Console.WriteLine($"Numero menor: {menor}");
    }

    // --------------------------------------------------
    // EJERCICIO 8 — Contar positivos, negativos y ceros
    // --------------------------------------------------
    static void Ejercicio8()
    {
        Console.WriteLine("===EJERCICIO 8: Positivos, negativos y ceros===\n");

        Console.Write("¿Cuántos números desea ingresar?: ");
        int n;
        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.Write("Ingrese un numero entero positivo: ");
        }

        int[] arreglo = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Numero {i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out arreglo[i]))
            {
                Console.Write("Valor invalido. Intente de nuevo: ");
            }
        }

        int positivos = 0, negativos = 0, ceros = 0;

        foreach (int num in arreglo)
        {
            if (num > 0) positivos++;
            else if (num < 0) negativos++;
            else ceros++;
        }

        Console.WriteLine($"\nPositivos: {positivos}");
        Console.WriteLine($"Negativos: {negativos}");
        Console.WriteLine($"Ceros    : {ceros}");
    }

    // -------------------------------------
    // EJERCICIO 9 — Búsqueda en un arreglo
    // -------------------------------------
    static void Ejercicio9()
    {
        Console.WriteLine("===EJERCICIO 9: Busqueda en un arreglo===\n");

        Console.Write("¿Cuantos numeros desea almacenar?: ");
        int n;
        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.Write("Ingrese un numero entero positivo: ");
        }

        int[] arreglo = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Numero [{i}]: ");
            while (!int.TryParse(Console.ReadLine(), out arreglo[i]))
            {
                Console.Write("Valor invalido. Intente de nuevo: ");
            }
        }

        Console.Write("\nIngrese el valor a buscar: ");
        int buscar;
        while (!int.TryParse(Console.ReadLine(), out buscar))
        {
            Console.Write("Valor invalido. Intente de nuevo: ");
        }

        int i2 = 0;
        bool encontrado = false;

        while (i2 < arreglo.Length)
        {
            if (arreglo[i2] == buscar)
            {
                Console.WriteLine($" Valor {buscar} encontrado en la posicion [{i2}].");
                encontrado = true;
            }
            i2++;
        }

        if (!encontrado)
        {
            Console.WriteLine($" El valor {buscar} no se encontro en el arreglo.");
        }
    }

    // -------------------------------------
    // EJERCICIO 10 — Frecuencia de valores 
    // -------------------------------------
    static void Ejercicio10()
    {
        Console.WriteLine("===EJERCICIO 10: Frecuencia de valores===\n");

        Console.Write("¿Cuantos numeros desea ingresar?: ");
        int n;
        while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.Write("Ingrese un numero entero positivo: ");
        }

        int[] arreglo = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Numero {i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out arreglo[i]))
            {
                Console.Write("Valor invalido. Intente de nuevo: ");
            }
        }

        bool[] contado = new bool[n];

        Console.WriteLine("\n---Frecuencia de cada valor---");

        for (int i = 0; i < n; i++)
        {
            if (contado[i]) continue; 

            int frecuencia = 1;

            for (int j = i + 1; j < n; j++)
            {
                if (arreglo[j] == arreglo[i])
                {
                    frecuencia++;
                    contado[j] = true;
                }
            }

            Console.WriteLine($"  Valor {arreglo[i],5}  aparece {frecuencia} vez/veces");
        }
    }
}
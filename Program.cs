using System;
using System.Collections.Generic;

class Traductor
{
    static void Main()
    {
        Dictionary<string, string> diccionario = new Dictionary<string, string>();

        // Lista completa de palabras base (Español -> Inglés)

        diccionario.Add("tiempo", "time");
        diccionario.Add("persona", "person");
        diccionario.Add("año", "year");
        diccionario.Add("camino", "way");
        diccionario.Add("forma", "way");
        diccionario.Add("día", "day");
        diccionario.Add("cosa", "thing");
        diccionario.Add("hombre", "man");
        diccionario.Add("mundo", "world");
        diccionario.Add("vida", "life");
        diccionario.Add("mano", "hand");
        diccionario.Add("parte", "part");
        diccionario.Add("niño", "child");
        diccionario.Add("niña", "child");
        diccionario.Add("ojo", "eye");
        diccionario.Add("mujer", "woman");
        diccionario.Add("lugar", "place");
        diccionario.Add("trabajo", "work");
        diccionario.Add("semana", "week");
        diccionario.Add("caso", "case");
        diccionario.Add("punto", "point");
        diccionario.Add("tema", "point");
        diccionario.Add("gobierno", "government");
        diccionario.Add("empresa", "company");
        diccionario.Add("compañía", "company");

        int opcion;

        do
        {
            Console.WriteLine("==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("\nIngrese la frase: ");
                    string frase = Console.ReadLine().ToLower();
                    string[] palabras = frase.Split(' ');
                    string traduccion = "";

                    foreach (string palabra in palabras)
                    {
                        string palabraLimpia = palabra.Replace(".", "")
                                                     .Replace(",", "")
                                                     .Replace(";", "");

                        if (diccionario.ContainsKey(palabraLimpia))
                        {
                            traduccion += diccionario[palabraLimpia] + " ";
                        }
                        else
                        {
                            traduccion += palabra + " ";
                        }
                    }

                    Console.WriteLine("\nTraducción: " + traduccion);
                    Console.WriteLine();
                    break;

                case 2:
                    Console.Write("\nIngrese la palabra en español: ");
                    string esp = Console.ReadLine().ToLower();

                    Console.Write("Ingrese la traducción en inglés: ");
                    string ing = Console.ReadLine().ToLower();

                    if (!diccionario.ContainsKey(esp))
                    {
                        diccionario.Add(esp, ing);
                        Console.WriteLine("Palabra agregada correctamente.\n");
                    }
                    else
                    {
                        Console.WriteLine("La palabra ya existe en el diccionario.\n");
                    }
                    break;

                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.\n");
                    break;
            }

        } while (opcion != 0);
    }
}
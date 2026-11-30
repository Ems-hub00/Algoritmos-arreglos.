using System;
using System.IO;

class Libros
{
    public string Codigo { get; set; }
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public int Anio { get; set; }
    public string Editorial { get; set; }
    public int NumeroPaginas { get; set; }
}

class Program
{
    static void Main()
    {
        Libros[] libros = new Libros[5];

        // Captura de datos por teclado
        for (int i = 0; i < libros.Length; i++)
        {
            libros[i] = new Libros();
            Console.WriteLine("Libro " + (i + 1));

            Console.Write("Código: ");
            libros[i].Codigo = Console.ReadLine();

            Console.Write("Título: ");
            libros[i].Titulo = Console.ReadLine();

            Console.Write("Autor: ");
            libros[i].Autor = Console.ReadLine();

            Console.Write("Año: ");
            libros[i].Anio = int.Parse(Console.ReadLine());

            Console.Write("Editorial: ");
            libros[i].Editorial = Console.ReadLine();

            Console.Write("Número de páginas: ");
            libros[i].NumeroPaginas = int.Parse(Console.ReadLine());

            Console.WriteLine();
        }

        // Mostrar los datos en pantalla
        Console.WriteLine("DATOS DE LOS LIBROS");
        for (int i = 0; i < libros.Length; i++)
        {
            Console.WriteLine("Libro " + (i + 1));
            Console.WriteLine("Código: " + libros[i].Codigo);
            Console.WriteLine("Título: " + libros[i].Titulo);
            Console.WriteLine("Autor: " + libros[i].Autor);
            Console.WriteLine("Año: " + libros[i].Anio);
            Console.WriteLine("Editorial: " + libros[i].Editorial);
            Console.WriteLine("Número de páginas: " + libros[i].NumeroPaginas);
            Console.WriteLine();
        }

        // Guardar los datos en un archivo de texto
        string ruta = "libros.txt";
        using (StreamWriter archivo = new StreamWriter(ruta))
        {
            for (int i = 0; i < libros.Length; i++)
            {
                archivo.WriteLine("Libro " + (i + 1));
                archivo.WriteLine("Código: " + libros[i].Codigo);
                archivo.WriteLine("Título: " + libros[i].Titulo);
                archivo.WriteLine("Autor: " + libros[i].Autor);
                archivo.WriteLine("Año: " + libros[i].Anio);
                archivo.WriteLine("Editorial: " + libros[i].Editorial);
                archivo.WriteLine("Número de páginas: " + libros[i].NumeroPaginas);
                archivo.WriteLine();
            }
        }

        Console.WriteLine("Datos guardados en: " + Path.GetFullPath(ruta));
    }
}

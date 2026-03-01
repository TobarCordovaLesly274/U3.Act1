namespace Act1.Practica
{
    internal class Program
    {
        //programa principal
        static void Main(string[] args)
        {
            int cantidadPersonas = PedirCantidadPersonas();

            List<string> nombres = new List<string>();
            List<int> edades = new List<int>();

            for (int i = 0; i < cantidadPersonas; i++)
            {
                Console.WriteLine("Persona " + (i + 1));

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();
                nombres.Add(nombre);

                int edad = PedirEdad();
                edades.Add(edad);
            }

            MostrarResultados(nombres, edades);
        }

        //funcion 1
        static int PedirCantidadPersonas()
        {
            int numero;

            while (true)
            {
                Console.Write("Ingrese la cantidad de personas: ");
                string entrada = Console.ReadLine();

                if (int.TryParse(entrada, out numero) && numero >= 1)
                {
                    return numero;
                }
                else
                {
                    Console.WriteLine("Error: Ingrese un número válido mayor o igual a 1.");
                }
            }
        }

        //funcion 2
        static int PedirEdad()
        {
            int edad;

            while (true)
            {
                Console.Write("Edad: ");
                string entrada = Console.ReadLine();

                if (int.TryParse(entrada, out edad) && edad > 0)
                {
                    return edad;
                }
                else
                {
                    Console.WriteLine("Error: Ingrese una edad válida.");
                }
            }
        }

        //procedimiento
        static void MostrarResultados(List<string> nombres, List<int> edades)
        {
            //una persona
            if (nombres.Count == 1)
            {
                Console.WriteLine("RESULTADO");

                if (edades[0] >= 18)
                {
                    Console.WriteLine(nombres[0] + " es mayor de edad.");
                }
                else
                {
                    Console.WriteLine(nombres[0] + " es menor de edad.");
                }
                return; 
                   
            }

            //varias personas
            Console.WriteLine("LISTA GENERAL");

            for (int i = 0; i < nombres.Count; i++)
            {
                Console.WriteLine(nombres[i] + " - " + edades[i] + " años");
            }

            Console.WriteLine("\nMAYORES DE EDAD");

            for (int i = 0; i < nombres.Count; i++)
            {
                if (edades[i] >= 18)
                {
                    Console.WriteLine(nombres[i] + " - " + edades[i] + " años");
                }
            }

            Console.WriteLine("\nMENORES DE EDAD");

            for (int i = 0; i < nombres.Count; i++)
            {
                if (edades[i] < 18)
                {
                    Console.WriteLine(nombres[i] + " - " + edades[i] + " años");
                }
            }
        }
    }
}

//Julio Florentino 
//Matricula: 2023-1406

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Monoprocesamiento
{
    internal class Monoprocesamiento
    {

        class Tarea
        {
            public string Nombre_tarea { get; set; }
            public double Duracion { get; private set; }

            public Tarea(string nombre_tarea)
            {
                Nombre_tarea = nombre_tarea;
                Duracion = 0;
            }

            public void ejecutar()
            {

                Console.WriteLine("");
                Console.WriteLine($"Ejecutando tarea {Nombre_tarea}");
                Console.WriteLine("");
                Console.WriteLine("");

                Stopwatch clock = new Stopwatch(); //Para tomar el tiempo de ejecucion
                clock.Start();
                Thread.Sleep(new Random().Next(1000, 4000));
                clock.Stop();

                Duracion = clock.Elapsed.TotalSeconds; //Pa' obtener los segundos reales de ejecucion

                Console.WriteLine($"tarea compledata: {Nombre_tarea} con tiempo de ejecucion de: {Duracion:F2}s");

            }

        }

        class Monoprocesador
        {
            private List<Tarea> cola_tareas; //definimos una lista para las tareas

            public Monoprocesador() // constructor de la clase Monoprocesaor :)
            {
                cola_tareas = new List<Tarea>();
            }

            public void agTarea(Tarea Tarea) //metodo para agregar las tareas
            {
                cola_tareas.Add(Tarea);
            }


            public void Ex_tarea()
            {
                Console.WriteLine("");
                Console.WriteLine("Iniciando ejecucion de tareas... \n");

                foreach (var tarea in cola_tareas)
                {
                    Console.WriteLine("_______________________________________________________");
                    tarea.ejecutar();
                    Console.WriteLine("_______________________________________________________");
                }

  
            }

        }


        static void Main(string[] args)
        {

            Monoprocesador cpu = new Monoprocesador(); //creamos un objeto de nuestra clase que simula el monoprocesador
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Simulacion de un Monoprocesador \n");
            Console.WriteLine("Realizado por Julio Florentino       Matricula: 2023-1406");
            Console.WriteLine("");
            Console.WriteLine(@"
░██╗░░░░░░░██╗███████╗██╗░░░░░░█████╗░░█████╗░███╗░░░███╗███████╗
░██║░░██╗░░██║██╔════╝██║░░░░░██╔══██╗██╔══██╗████╗░████║██╔════╝
░╚██╗████╗██╔╝█████╗░░██║░░░░░██║░░╚═╝██║░░██║██╔████╔██║█████╗░░
░░████╔═████║░██╔══╝░░██║░░░░░██║░░██╗██║░░██║██║╚██╔╝██║██╔══╝░░
░░╚██╔╝░╚██╔╝░███████╗███████╗╚█████╔╝╚█████╔╝██║░╚═╝░██║███████╗
░░░╚═╝░░░╚═╝░░╚══════╝╚══════╝░╚════╝░░╚════╝░╚═╝░░░░░╚═╝╚══════╝
");
            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("Desea agregar tareas de manera manual? (y/n): ");
            string opcion = Console.ReadLine().ToLower();


            try
            {


                if (opcion == "y")
                {
                    bool continuar = true;
                    while (continuar)
                    {
                        Console.WriteLine("Ingrese el nombre de la tarea que quiere procesar");
                        string nombre = Console.ReadLine();

                        cpu.agTarea(new Tarea(nombre));

                        Console.WriteLine("Quieres agregar otra tarea? (s/n)");
                        string respuesta = Console.ReadLine().ToLower();
                        if (respuesta != "s")
                        {  continuar = false;}

                    }
                }
                else
                {

                    cpu.agTarea(new Tarea("Tarea 1"));
                    cpu.agTarea(new Tarea("Tarea 2"));
                    cpu.agTarea(new Tarea("Tarea 3"));
                    cpu.agTarea(new Tarea("Tarea 4"));

                }


                cpu.Ex_tarea();
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("");
                Console.WriteLine("Todas las tarea completadas, presione una tecla para salir");
                Console.WriteLine("");
                Console.WriteLine(@"
⠀⠀⠀⠀⢀⣀⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⡀⢀⡀⠀⠀⠀
⣤⣶⣶⡿⠿⠿⠿⠿⠿⣶⣶⣶⠄⠀⠀⠐⢶⣶⣶⣿⡿⠿⠿⠿⠿⢿⣷⠦⠀
⠙⠏⠁⠀⣤⣶⣶⣶⣶⣒⢳⣆⠀⠀⠀⠀⢠⡞⣒⣲⣶⣖⣶⣦⡀⠀⠉⠛⠁
⠀⠀⠴⢯⣁⣿⣿⣿⣏⣿⡀⠟⠀⠀⠀⠀⠸⠀⣼⣋⣿⣿⣿⣦⣭⠷⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⠟⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡄⠀⢰⠏⠀⠀⠀
⠀⠀⠀⠀⠀⠀⢀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣠⡴⠟⠁⢀⡟⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠸⡗⠶⠶⠶⠶⠶⠖⠚⠛⠛⠋⠉⠀⠀⠀⠀⢸⠁⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠛⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠒⠒⠒⠒⠁⠀⠀


");
                Console.ReadKey();

            }
            catch (Exception ex)
            {
                
                    Console.WriteLine("Mi estimado, ha ocurrido un error" + ex + "\n");
                    Console.WriteLine("Hay un bug entre nosotros" + ex + "\n");
                    Console.WriteLine(@"


⠀⠀⠀⠀⣠⡴⠞⠛⠛⠛⠛⢶⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⢀⡾⠃⠀⠀⠀⠀⠀⠀⠀⠈⢷⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⣼⡷⠶⠒⠒⠒⠶⢶⣄⠀⠀⠀⢻⡆⠀⠀⠀⠀⠀⠀⠀⠀⠀
⢠⡞⠁⠀⠀⠀⠀⠀⠀⠀⢻⡄⠀⠀⠈⣧⠀⠀⠀⠀⠀⠀⠀⠀⠀
⢸⡅⠀⠀⠀⠀⠀⠀⠀⠀⣼⠃⠀⠀⠀⣿⠛⠛⢻⡆⠀⠀⠀⠀⠀
⠀⢹⡷⠶⣤⣤⣤⣤⣤⡾⠃⠀⠀⠀⠀⢻⠀⠀⠈⣧⠀⠀⠀⠀⠀
⠀⢸⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⡄⠀⠀⣿⠀⠀⠀⠀⠀
⠀⢸⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⡇⠀⠀⣿⠀⠀⠀⠀⠀
⠀⢸⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⡇⠀⠀⣿⠀⠀⠀⠀⠀
⠀⠸⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⢷⣤⡴⠟⠀⠀⠀⠀⢀
⠀⠀⣿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠙⠶⢤⣤⣤⠶⢾⡿
⠀⠀⠸⣇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣠⡾⠋⠀
⠀⠀⠀⠈⠛⠶⠶⠶⣤⣀⠀⠀⠀⠀⢠⡶⠞⠛⠒⠛⠋⠁⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⠳⠶⠴⠶⠋⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
");


            }
        }
    }
}

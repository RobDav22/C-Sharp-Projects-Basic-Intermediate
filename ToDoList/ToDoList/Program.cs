using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bienvenido al programa de lista de tareas pendientes");
            List<string> taskList = new List<string>();
            string option = "";

            while(option != "s")
            {
                Console.WriteLine("¿Qué te gustaría hacer?");
                Console.WriteLine("Ingresa 1 para añadir una tarea a la lista");
                Console.WriteLine("Ingresa 2 para remover una tarea de la lista");
                Console.WriteLine("Ingresa 3 para ver la lista");
                Console.WriteLine("Ingresa 's' para salir del programa");

                option = Console.ReadLine();

                if(option == "1")
                {
                    Console.WriteLine("Por favor ingresa el nombre de la tarea para añadir a la lista.");
                    string task = Console.ReadLine();
                    taskList.Add(task);
                    Console.WriteLine("Tarea añadida a la lista");
                }
                else if (option == "2")
                {
                    for (int i = 0; i < taskList.Count; i++)
                    {
                        Console.WriteLine(i + " : " + taskList[i]);
                    }

                    Console.WriteLine("Por favor ingresa el número de la tarea para remover de la lista.");
                    int taskNumber = Convert.ToInt32(Console.ReadLine());
                    taskList.RemoveAt(taskNumber);
                }
                else if(option == "3")
                {
                    Console.WriteLine("Lista actual de tareas: ");

                    for (int i = 0; i < taskList.Count; i++)
                    {
                        Console.WriteLine(taskList[i]);
                    }
                }
                else if(option == "s")
                {
                    Console.WriteLine("Saliendo del programa");
                }
                else
                {
                    Console.WriteLine("Opción inválida, por favor intente de nuevo.");
                }
            }
            Console.WriteLine("¡Gracias por usar el programa! ^^");
            Console.ReadKey();
        }
    }
}
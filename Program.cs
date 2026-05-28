using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> tasks = new List<string>();

        while (true)
        {
            Console.WriteLine("\n1 - Добавить задачу");
            Console.WriteLine("2 - Показать задачи");
            Console.WriteLine("3 - Удалить задачу");
            Console.WriteLine("0 - Выход");

            string input = Console.ReadLine();

            if (input == "1")
            {
                Console.Write("Задача: ");
                tasks.Add(Console.ReadLine());
            }
            else if (input == "2")
            {
                Console.WriteLine("Список задач:");
                for (int i = 0; i < tasks.Count; i++)
                    Console.WriteLine($"{i + 1}. {tasks[i]}");
            }
            else if (input == "3")
            {
                Console.Write("Номер: ");
                int i = int.Parse(Console.ReadLine());
                tasks.RemoveAt(i - 1);
            }
            else if (input == "0")
            {
                break;
            }
        }
    }
}
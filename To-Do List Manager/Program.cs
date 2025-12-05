using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace To_Do_List_Manager
{
    public class ToDo
    {
        private string title;
        private string description;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public ToDo(string title, string description)
        {
            this.title = title;
            this.description = description;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<ToDo> toDos = new List<ToDo>();

            while (true)
            {
                string title = "";
                string description = "";
                int index = -1;

                Console.WriteLine("Create [0], Read [1], Update [2], Delete [3], List [4]");
                Console.Write("Enter the option: ");

                int op = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("");
                switch (op)
                {
                    case 0:
                        Console.WriteLine("Create");
                        Console.WriteLine("==============================");
                        Console.Write("Title: ");

                        title = Console.ReadLine();
                        index = toDos.FindIndex(item => item.Title == title);

                        if (index == -1)
                        {
                            Console.Write("Description: ");

                            description = Console.ReadLine();

                            toDos.Add(new ToDo(title, description));
                            Console.WriteLine("\nTo-Do added.");
                        }
                        else
                        {
                            Console.WriteLine("\nTo-Do title already existed.");
                        }

                        break;
                    case 1:
                        Console.WriteLine("Read");
                        Console.WriteLine("==============================");
                        Console.Write("To-Do title to read: ");

                        title = Console.ReadLine();
                        index = toDos.FindIndex(item => item.Title == title);

                        if (index != -1)
                        {
                            Console.WriteLine($"\nTitle: {toDos[index].Title}");
                            Console.WriteLine($"Description: {toDos[index].Description}");
                        }
                        else
                        {
                            Console.WriteLine("\nTo-Do doesn't exists.");
                        }

                        break;
                    case 2:
                        Console.WriteLine("Update");
                        Console.WriteLine("==============================");
                        Console.Write("To-Do title to update: ");

                        title = Console.ReadLine();
                        index = toDos.FindIndex(item => item.Title == title);

                        if (index != -1)
                        {
                            Console.Write("\nTitle: ");

                            title = Console.ReadLine();

                            Console.Write("Description: ");

                            description = Console.ReadLine();
                            toDos[index] = new ToDo(title, description);

                            Console.WriteLine("\nTo-Do updated.");
                        }
                        else
                        {
                            Console.WriteLine("\nTo-Do doesn't exists.");
                        }

                        break;
                    case 3:
                        Console.WriteLine("Delete");
                        Console.WriteLine("==============================");
                        Console.Write("To-Do title to delete: ");

                        title = Console.ReadLine();
                        index = toDos.FindIndex(item => item.Title == title);

                        if (index != -1)
                        {
                            toDos.RemoveAt(index);
                            Console.WriteLine("\nTo-Do deleted.");
                        }
                        else
                        {
                            Console.WriteLine("\nTo-Do doesn't exists.");
                        }

                        break;
                    case 4:
                        Console.WriteLine("List");
                        Console.WriteLine("==============================\n");

                        foreach (ToDo toDo in toDos)
                        {
                            Console.WriteLine($"Title: {toDo.Title}");
                            Console.WriteLine($"Description: {toDo.Description}\n");
                        }

                        break;
                }

                Console.WriteLine("\nPress enter to continue....");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}

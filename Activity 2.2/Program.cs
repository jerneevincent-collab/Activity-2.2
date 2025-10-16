using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList<int> list = new LinkedList<int>();
            int choice = 0;

            Console.WriteLine("Welcome bro");

            while (choice != 7)
            {
                Console.WriteLine("\npili ka bro");
                Console.WriteLine("1 - TRAVERSE");
                Console.WriteLine("2 - APPEND");
                Console.WriteLine("3 - PREPEND");
                Console.WriteLine("4 - INSERT");
                Console.WriteLine("5 - DELETE");
                Console.WriteLine("6 - COUNT");
                Console.WriteLine("7 - EXIT");
                Console.Write("ano pinili mo bro: ");
                choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                {
                    if (list.Count == 0)
                        Console.WriteLine("List is empty!");
                    else
                    {
                        Console.WriteLine("wala pa bro:");
                        foreach (int item in list)
                            Console.Write(item + " ");
                        Console.WriteLine();
                    }
                }
                else if (choice == 2)
                {
                    Console.Write("Enter new data to append: ");
                    int data = Convert.ToInt32(Console.ReadLine());
                    list.AddLast(data);
                    Console.WriteLine("na add na");
                }
                else if (choice == 3)
                {
                    Console.Write("Enter new data to prepend: ");
                    int data = Convert.ToInt32(Console.ReadLine());
                    list.AddFirst(data);
                    Console.WriteLine("na add na");
                }
                else if (choice == 4)
                {
                    Console.WriteLine("1 - BEFORE");
                    Console.WriteLine("2 - AFTER");
                    Console.Write("Enter your choice: ");
                    int insertChoice = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter item to be searched: ");
                    int search = Convert.ToInt32(Console.ReadLine());

                    LinkedListNode<int> node = list.Find(search);

                    if (node == null)
                    {
                        Console.WriteLine("wala makita bro");
                    }
                    else
                    {
                        Console.Write("Enter item to be inserted: ");
                        int newItem = Convert.ToInt32(Console.ReadLine());

                        if (insertChoice == 1)
                            list.AddBefore(node, newItem);
                        else if (insertChoice == 2)
                            list.AddAfter(node, newItem);
                        else
                            Console.WriteLine("Invalid ata boy");

                        Console.WriteLine("ok na");
                    }
                }
                else if (choice == 5)
                {
                    Console.Write("ano idedelete mo: ");
                    int del = Convert.ToInt32(Console.ReadLine());

                    if (list.Remove(del))
                        Console.WriteLine("wala na bro!");
                    else
                        Console.WriteLine("not found boy");
                }
                else if (choice == 6)
                {
                    Console.WriteLine("Number of items in the list: " + list.Count);
                }
                else if (choice == 7)
                {
                    Console.WriteLine("bye na!");
                }
                else
                {
                    Console.WriteLine("mali bro ulit.");
                }
            }
        }
    }
}
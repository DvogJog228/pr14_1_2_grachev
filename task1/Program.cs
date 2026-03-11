using System;
using System.Collections;

namespace task1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите значение n: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int n) && n > 0)
            {
                
                Stack myStack = new Stack();

                
                Console.WriteLine($"\nЗаполняем стек числами от 1 до {n}:");
                for (int i = 1; i <= n; i++)
                {
                    myStack.Push(i);
                    Console.Write($"Записали: {i} -> Верхушка стека теперь: {myStack.Peek()}\n");
                }

                Console.WriteLine($"\nСтек заполнен. Всего элементов: {myStack.Count}");

                
                Console.WriteLine($"\nИзвлекаем элементы из стека:");
                while (myStack.Count > 0)
                {
                    int poppedElement = (int)myStack.Pop(); 
                    Console.WriteLine($"Извлекли: {poppedElement}. Осталось в стеке: {myStack.Count}");
                }

                Console.WriteLine("\nСтек пуст.");
            }
            else
            {
                Console.WriteLine("Ошибка ввода. Пожалуйста, введите целое положительное число.");
            }

            Console.ReadKey();
        }
    }
}
}

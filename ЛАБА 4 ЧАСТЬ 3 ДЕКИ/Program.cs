using System;
using System.Collections.Generic;

namespace LR_4_3_Kolpakova_D_A_24_01
{
    // Класс для реализации дека (двусторонней очереди)
    public class Deque<T> where T : IComparable<T>
    {
        private LinkedList<T> list;

        public Deque()
        {
            list = new LinkedList<T>();
        }

        public int Count
        {
            get { return list.Count; }
        }

        public bool IsEmpty
        {
            get { return list.Count == 0; }
        }

        // Добавление в начало
        public void AddFirst(T item)
        {
            list.AddFirst(item);
        }

        // Добавление в конец
        public void AddLast(T item)
        {
            list.AddLast(item);
        }

        // Удаление из начала
        public T RemoveFirst()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Дек пуст");
            T item = list.First.Value;
            list.RemoveFirst();
            return item;
        }

        // Удаление из конца
        public T RemoveLast()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Дек пуст");
            T item = list.Last.Value;
            list.RemoveLast();
            return item;
        }

        // Просмотр первого элемента
        public T PeekFirst()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Дек пуст");
            return list.First.Value;
        }

        // Просмотр последнего элемента
        public T PeekLast()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Дек пуст");
            return list.Last.Value;
        }

        // Очистка дека
        public void Clear()
        {
            list.Clear();
        }

        // Вывод дека на экран
        public void Print(string name)
        {
            if (IsEmpty)
            {
                Console.WriteLine($"{name}: пуст");
                return;
            }

            Console.Write($"{name}: ");
            foreach (T item in list)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine($"| Всего: {Count}");
        }

        // Получение всех элементов в виде массива
        public T[] ToArray()
        {
            T[] array = new T[Count];
            int index = 0;
            foreach (T item in list)
            {
                array[index++] = item;
            }
            return array;
        }

        // Заполнение дека из массива
        public void FillFromArray(T[] array)
        {
            Clear();
            foreach (T item in array)
            {
                AddLast(item);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Формирование нового дека с сортировкой");


            Deque<int> deque1 = new Deque<int>();
            Deque<int> deque2 = new Deque<int>();
            Deque<int> resultDeque = new Deque<int>();

            // Ввод первого дека
            Console.WriteLine("ВВОД ПЕРВОГО ДЕКА");
            InputDeque(deque1, "первого дека");

            // Ввод второго дека
            Console.WriteLine("\nВВОД ВТОРОГО ДЕКА");
            InputDeque(deque2, "второго дека");


            Console.WriteLine("ИСХОДНЫЕ ДЕКИ:");
            deque1.Print("Дек 1");
            deque2.Print("Дек 2");

            // Объединение деков
            List<int> allElements = new List<int>();
            allElements.AddRange(deque1.ToArray());
            allElements.AddRange(deque2.ToArray());

            Console.WriteLine("\nВЫБОР ТИПА СОРТИРОВКИ");
            Console.WriteLine("1 - Сортировка по возрастанию");
            Console.WriteLine("2 - Сортировка по убыванию");
            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                allElements.Sort();
                Console.WriteLine("\nВыбрана сортировка по ВОЗРАСТАНИЮ");
            }
            else if (choice == "2")
            {
                allElements.Sort();
                allElements.Reverse();
                Console.WriteLine("\nВыбрана сортировка по УБЫВАНИЮ");
            }
            else
            {
                Console.WriteLine("Неверный выбор. Будет выполнена сортировка по возрастанию.");
                allElements.Sort();
            }

            resultDeque.FillFromArray(allElements.ToArray());


            Console.WriteLine("РЕЗУЛЬТИРУЮЩИЙ ДЕК:");
            resultDeque.Print("Новый дек");


            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void InputDeque(Deque<int> deque, string name)
        {
            Console.WriteLine($"Введите целые числа для {name} (для завершения введите 0):");
            Console.Write("Число: ");
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    if (value == 0)
                        break;
                    deque.AddLast(value);
                    Console.Write("Число: ");
                }
                else
                {
                    Console.Write("Ошибка. Введите целое число (0 для завершения): ");
                }
            }
        }
    }
}
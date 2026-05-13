using System;

namespace Lab5_StacksAndQueues
{
    // 1. Клас для даних першого завдання (Книга)
    public class Book
    {
        public string Title { get; set; }
        public int PageCount { get; set; }

        public Book(string title, int pageCount)
        {
            Title = title;
            PageCount = pageCount;
        }

        public override string ToString()
        {
            return $"«{Title}» ({PageCount} стор.)";
        }
    }

    // 2. Реалізація власного Стеку (LIFO)
    public class StackNode<T>
    {
        public T Data { get; set; }
        public StackNode<T> Next { get; set; }

        public StackNode(T data, StackNode<T> next = null)
        {
            Data = data;
            Next = next;
        }
    }

    public class CustomStack<T>
    {
        public StackNode<T> Head { get; private set; }
        public int Count { get; private set; }

        public void Push(T data)
        {
            Head = new StackNode<T>(data, Head);
            Count++;
        }

        public T Pop()
        {
            if (Head == null)
                throw new InvalidOperationException("Стек порожній!");

            T data = Head.Data;
            Head = Head.Next;
            Count--;
            return data;
        }

        public T Peek()
        {
            if (Head == null)
                throw new InvalidOperationException("Стек порожній!");

            return Head.Data;
        }

        public void Print()
        {
            if (Head == null)
            {
                Console.WriteLine("  [Стек порожній]");
                return;
            }

            StackNode<T> current = Head;
            Console.WriteLine("  --- Вершина стеку ---");
            while (current != null)
            {
                Console.WriteLine($"  {current.Data}");
                current = current.Next;
            }
            Console.WriteLine("  -------- Дно --------");
        }
    }

    // 3. Реалізація власної Черги (FIFO)
    public class QueueNode<T>
    {
        public T Data { get; set; }
        public QueueNode<T> Next { get; set; }

        public QueueNode(T data, QueueNode<T> next = null)
        {
            Data = data;
            Next = next;
        }
    }

    public class CustomQueue<T>
    {
        public QueueNode<T> Head { get; private set; }
        public QueueNode<T> Tail { get; private set; }
        public int Count { get; private set; }

        public void EnQueue(T data)
        {
            QueueNode<T> newNode = new QueueNode<T>(data);
            if (Count == 0)
            {
                Head = Tail = newNode;
            }
            else
            {
                Tail.Next = newNode;
                Tail = newNode;
            }
            Count++;
        }

        public T DeQueue()
        {
            if (Head == null)
                throw new InvalidOperationException("Черга порожня!");

            T data = Head.Data;
            if (Head == Tail)
            {
                Head = Tail = null;
            }
            else
            {
                Head = Head.Next;
            }
            Count--;
            return data;
        }

        public T Peek()
        {
            if (Head == null)
                throw new InvalidOperationException("Черга порожня!");

            return Head.Data;
        }

        public void Print()
        {
            if (Head == null)
            {
                Console.WriteLine("  [Черга порожня]");
                return;
            }

            QueueNode<T> current = Head;
            Console.Write("  Початок -> ");
            while (current != null)
            {
                Console.Write($"[{current.Data}] ");
                if (current.Next != null) Console.Write("-> ");
                current = current.Next;
            }
            Console.WriteLine("<- Кінець");
        }
    }

    // 4. Головний клас програми (Консольне меню)
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Ініціалізація структур даних
            CustomStack<Book> bookStack = new CustomStack<Book>();
            CustomQueue<double> doubleQueue = new CustomQueue<double>();

            // Початкові дані для стеку
            bookStack.Push(new Book("Алгоритми і структури даних", 450));
            bookStack.Push(new Book("Мова програмування C#", 800));
            bookStack.Push(new Book("Системний аналіз", 320));

            // Початкові дані для черги дійсних чисел
            doubleQueue.EnQueue(12.5);
            doubleQueue.EnQueue(-3.14);
            doubleQueue.EnQueue(42.0);
            doubleQueue.EnQueue(0.75);
            doubleQueue.EnQueue(-8.9);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=================================================");
                Console.WriteLine(" ЛАБОРАТОРНА РОБОТА №5: СТЕКИ І ЧЕРГИ");
                Console.WriteLine(" Варіант 4");
                Console.WriteLine("=================================================");

                Console.WriteLine("\n--- ЗАВДАННЯ 1: СТЕК КНИГ ---");
                Console.WriteLine("1. Показати вміст стеку");
                Console.WriteLine("2. Додати книгу в стек (Push)");
                Console.WriteLine("3. Видалити книгу з вершини стеку (Pop)");
                Console.WriteLine("4. Визначити кількість книг у стеці");

                Console.WriteLine("\n--- ЗАВДАННЯ 2: ЧЕРГА ДІЙСНИХ ЧИСЕЛ ---");
                Console.WriteLine("5. Показати вміст черги чисел");
                Console.WriteLine("6. Додати число в чергу (EnQueue)");
                Console.WriteLine("7. Видалити число з черги (DeQueue)");
                Console.WriteLine("8. Знайти МІНІМАЛЬНИЙ елемент черги");

                Console.WriteLine("\n0. Вихід");
                Console.Write("\nОберіть дію: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        // --- СТЕК ---
                        case "1":
                            Console.WriteLine("Вміст стеку книг:");
                            bookStack.Print();
                            break;

                        case "2":
                            Console.Write("Введіть назву книги: ");
                            string title = Console.ReadLine();
                            Console.Write("Введіть кількість сторінок: ");
                            if (int.TryParse(Console.ReadLine(), out int pages))
                            {
                                bookStack.Push(new Book(title, pages));
                                Console.WriteLine("Книгу успішно додано до стеку!");
                            }
                            else Console.WriteLine("Помилка вводу.");
                            break;

                        case "3":
                            Console.WriteLine($"Видалено: {bookStack.Pop()}");
                            break;

                        case "4":
                            Console.WriteLine($"Кількість книг у стеці: {bookStack.Count}");
                            break;

                        // --- ЧЕРГА ---
                        case "5":
                            Console.WriteLine("Вміст черги дійсних чисел:");
                            doubleQueue.Print();
                            break;

                        case "6":
                            Console.Write("Введіть дійсне число (наприклад, 5,42 або 5.42): ");
                            // Замінюємо крапку на кому чи навпаки залежно від локалі системи
                            string input = Console.ReadLine().Replace('.', ',');
                            if (double.TryParse(input, out double val))
                            {
                                doubleQueue.EnQueue(val);
                                Console.WriteLine("Число додано до черги!");
                            }
                            else Console.WriteLine("Некоректне число.");
                            break;

                        case "7":
                            Console.WriteLine($"Вилучено з початку черги: {doubleQueue.DeQueue()}");
                            break;

                        case "8":
                            FindAndPrintMinimum(doubleQueue);
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Невідома команда.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
            }
        }

        // Метод для пошуку мінімального елемента з відновленням черги
        static void FindAndPrintMinimum(CustomQueue<double> queue)
        {
            if (queue.Count == 0)
            {
                Console.WriteLine("Черга порожня, неможливо знайти мінімум.");
                return;
            }

            int count = queue.Count;
            // Початкове припущення: перший елемент є мінімальним
            double min = queue.DeQueue();
            queue.EnQueue(min); // одразу повертаємо в кінець

            // Перевіряємо решту (count - 1) елементів
            for (int i = 1; i < count; i++)
            {
                double current = queue.DeQueue();
                if (current < min)
                {
                    min = current;
                }
                queue.EnQueue(current); // повертаємо в кінець
            }

            Console.WriteLine($"\n  Мінімальний елемент у черзі: {min}");
            Console.WriteLine("  (Всі елементи успішно пройшли цикл і повернулися на свої місця)");
        }
    }
}
using System;
using System.IO;
namespace Zad_15
{
    internal class Program
    {
        public class MyArrayDeque<T>
        {
            private T[] elements;
            private int head;
            private int tail;
            private int count;
            public MyArrayDeque(int capacity = 16)
            {
                elements = new T[capacity];
                head = 0;
                tail = 0;
                count = 0;
            }
            private void Resize()
            {
                T[] newArr = new T[elements.Length * 2];
                for (int i = 0; i < count; i++)
                    newArr[i] = elements[(head + i) % elements.Length];

                elements = newArr;
                head = 0;
                tail = count;
            }
            public bool IsEmpty() => count == 0;
            public void AddLast(T item)
            {
                if (count == elements.Length)
                    Resize();
                elements[tail] = item;
                tail = (tail + 1) % elements.Length;
                count++;
            }
            public void AddFirst(T item)
            {
                if (count == elements.Length)
                    Resize();
                head = (head - 1 + elements.Length) % elements.Length;
                elements[head] = item;
                count++;
            }
            public T PollFirst()
            {
                if (IsEmpty()) return default;

                T val = elements[head];
                head = (head + 1) % elements.Length;
                count--;
                return val;
            }
            public T[] ToArray()
            {
                T[] result = new T[count];
                for (int i = 0; i < count; i++)
                    result[i] = elements[(head + i) % elements.Length];
                return result;
            }
        }
        static void Main()
        {
            MyArrayDeque<string> dq = new MyArrayDeque<string>();

            if (!File.Exists("input.txt"))
            {
                Console.WriteLine("Файл input.txt не найден.");
                return;
            }
            string[] lines = File.ReadAllLines("input.txt");
            if (lines.Length == 0)
            {
                Console.WriteLine("Файл пуст.");
                return;
            }
            dq.AddLast(lines[0]);
            int firstDigits = CountDigits(lines[0]);
            for (int i = 1; i < lines.Length; i++)
            {
                string s = lines[i];
                int digits = CountDigits(s);
                if (digits > firstDigits)
                    dq.AddLast(s);
                else
                    dq.AddFirst(s);
            }
            File.WriteAllLines("sorted.txt", dq.ToArray());
            Console.Write("Введите n (максимум пробелов): ");
            int n = int.Parse(Console.ReadLine());
            RemoveSpaces(dq, n);
            Console.WriteLine("\nОставшиеся строки:");
            foreach (var s in dq.ToArray())
                Console.WriteLine(s);
        }
        static int CountDigits(string s)
        {
            int cnt = 0;
            foreach (char c in s)
                if (char.IsDigit(c)) cnt++;
            return cnt;
        }
        static int CountSpaces(string s)
        {
            int cnt = 0;
            foreach (char c in s)
                if (c == ' ') cnt++;
            return cnt;
        }
        static void RemoveSpaces(MyArrayDeque<string> dq, int n)
        {
            MyArrayDeque<string> temp = new MyArrayDeque<string>();

            while (!dq.IsEmpty())
            {
                string s = dq.PollFirst();
                if (CountSpaces(s) <= n)
                    temp.AddLast(s);
            }
            while (!temp.IsEmpty())
                dq.AddLast(temp.PollFirst());
        }
    }
}

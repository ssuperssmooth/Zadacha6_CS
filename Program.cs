using System;
using System.Collections;
using System.Collections.Generic;

public interface PriorityQueueComparer<T>
{
    int Compare(T x, T y);
}

public class MyPriorityQueue<T> : IEnumerable<T>
{
    private T[] queue;
    private int size;
    private PriorityQueueComparer<T> comparator;

    // Конструкторы
    public MyPriorityQueue() : this(11, null) { }

    public MyPriorityQueue(T[] a)
    {
        if (a == null) throw new ArgumentNullException(nameof(a));

        size = a.Length;
        queue = new T[size];
        Array.Copy(a, queue, size);
        comparator = null;

        // Построение кучи
        Heapify();
    }

    public MyPriorityQueue(int initialCapacity) : this(initialCapacity, null) { }

    public MyPriorityQueue(int initialCapacity, PriorityQueueComparer<T> comparator)
    {
        if (initialCapacity < 1)
            throw new ArgumentException("Начальная емкость должна быть больше 0", nameof(initialCapacity));

        queue = new T[initialCapacity];
        size = 0;
        this.comparator = comparator;
    }

    public MyPriorityQueue(MyPriorityQueue<T> c)
    {
        if (c == null) throw new ArgumentNullException(nameof(c));

        size = c.size;
        queue = new T[Math.Max(size, 11)];
        Array.Copy(c.queue, queue, size);
        comparator = c.comparator;
    }

    // Приватные вспомогательные методы
    private int Compare(T x, T y)
    {
        if (comparator != null)
        {
            return comparator.Compare(x, y);
        }

        if (x is IComparable<T> comparableX)
        {
            return comparableX.CompareTo(y);
        }

        if (x is IComparable plainComparableX)
        {
            return plainComparableX.CompareTo(y);
        }

        throw new InvalidOperationException($"Тип {typeof(T)} не реализует IComparable<T> или IComparable");
    }

    private void Heapify()
    {
        for (int i = (size / 2) - 1; i >= 0; i--)
        {
            SiftDown(i);
        }
    }

    private void SiftUp(int index)
    {
        while (index > 0)
        {
            int parent = (index - 1) / 2;

            if (Compare(queue[parent], queue[index]) <= 0)
                break;

            Swap(parent, index);
            index = parent;
        }
    }

    private void SiftDown(int index)
    {
        while (true)
        {
            int left = 2 * index + 1;
            int right = 2 * index + 2;
            int smallest = index;

            if (left < size && Compare(queue[left], queue[smallest]) < 0)
                smallest = left;

            if (right < size && Compare(queue[right], queue[smallest]) < 0)
                smallest = right;

            if (smallest == index)
                break;

            Swap(index, smallest);
            index = smallest;
        }
    }

    private void Swap(int i, int j)
    {
        T temp = queue[i];
        queue[i] = queue[j];
        queue[j] = temp;
    }

    private void EnsureCapacity(int minCapacity)
    {
        if (minCapacity <= queue.Length)
            return;

        int newCapacity;
        if (queue.Length < 64)
        {
            newCapacity = queue.Length * 2;
        }
        else
        {
            newCapacity = queue.Length + (queue.Length / 2);
        }

        if (newCapacity < minCapacity)
            newCapacity = minCapacity;

        Array.Resize(ref queue, newCapacity);
    }

    // Публичные методы
    public void Add(T e)
    {
        if (e == null && default(T) != null)
            throw new ArgumentNullException(nameof(e));

        EnsureCapacity(size + 1);
        queue[size] = e;
        size++;
        SiftUp(size - 1);
    }

    public void AddAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException(nameof(a));

        foreach (T item in a)
        {
            Add(item);
        }
    }

    public void Clear()
    {
        for (int i = 0; i < size; i++)
        {
            queue[i] = default(T);
        }
        size = 0;
    }

    public bool Contains(object o)
    {
        if (o == null)
        {
            for (int i = 0; i < size; i++)
            {
                if (queue[i] == null)
                    return true;
            }
        }
        else if (o is T)
        {
            T item = (T)o;
            for (int i = 0; i < size; i++)
            {
                if (EqualityComparer<T>.Default.Equals(queue[i], item))
                    return true;
            }
        }
        return false;
    }

    public bool ContainsAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException(nameof(a));

        foreach (T item in a)
        {
            if (!Contains(item))
                return false;
        }
        return true;
    }

    public bool IsEmpty()
    {
        return size == 0;
    }

    public bool Remove(object o)
    {
        if (o == null)
        {
            for (int i = 0; i < size; i++)
            {
                if (queue[i] == null)
                {
                    RemoveAt(i);
                    return true;
                }
            }
        }
        else if (o is T)
        {
            T item = (T)o;
            for (int i = 0; i < size; i++)
            {
                if (EqualityComparer<T>.Default.Equals(queue[i], item))
                {
                    RemoveAt(i);
                    return true;
                }
            }
        }
        return false;
    }

    private void RemoveAt(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index));

        size--;
        if (size > 0 && index != size)
        {
            queue[index] = queue[size];
            SiftDown(index);
            if (EqualityComparer<T>.Default.Equals(queue[index], queue[size]))
            {
                SiftUp(index);
            }
        }
        queue[size] = default(T);
    }

    public void RemoveAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException(nameof(a));

        foreach (T item in a)
        {
            while (Remove(item)) { }
        }
    }

    public void RetainAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException(nameof(a));

        List<T> toRemove = new List<T>();
        for (int i = 0; i < size; i++)
        {
            bool found = false;
            foreach (T item in a)
            {
                if (EqualityComparer<T>.Default.Equals(queue[i], item))
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                toRemove.Add(queue[i]);
            }
        }

        foreach (T item in toRemove)
        {
            Remove(item);
        }
    }

    public int Size()
    {
        return size;
    }

    public T[] ToArray()
    {
        T[] result = new T[size];
        Array.Copy(queue, result, size);
        return result;
    }

    public T[] ToArray(T[] a)
    {
        if (a == null)
        {
            return ToArray();
        }

        if (a.Length < size)
        {
            return ToArray();
        }

        Array.Copy(queue, a, size);

        if (a.Length > size)
        {
            a[size] = default(T);
        }

        return a;
    }

    public T Element()
    {
        if (size == 0)
            throw new InvalidOperationException("Очередь пуста");

        return queue[0];
    }

    public bool Offer(T obj)
    {
        try
        {
            Add(obj);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public T Peek()
    {
        if (size == 0)
            return default(T);

        return queue[0];
    }

    public T Poll()
    {
        if (size == 0)
            return default(T);

        T result = queue[0];
        RemoveAt(0);
        return result;
    }

    // Реализация IEnumerable<T> для поддержки foreach
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < size; i++)
        {
            yield return queue[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}

// Пример использования компаратора
public class IntComparer : PriorityQueueComparer<int>
{
    public int Compare(int x, int y)
    {
        return x.CompareTo(y);
    }
}

// Пример использования
public class Program
{
    public static void Main()
    {
        // Пример 1: Создание очереди с естественным порядком
        MyPriorityQueue<int> queue1 = new MyPriorityQueue<int>();
        queue1.Add(5);
        queue1.Add(3);
        queue1.Add(7);
        queue1.Add(1);

        Console.WriteLine("Элементы queue1:");
        while (!queue1.IsEmpty())
        {
            Console.Write(queue1.Poll() + " ");
        }
        Console.WriteLine();

        // Пример 2: Создание из массива
        int[] arr = { 9, 2, 6, 4, 8 };
        MyPriorityQueue<int> queue2 = new MyPriorityQueue<int>(arr);

        Console.WriteLine("Элементы queue2 (из массива):");
        foreach (int item in queue2)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();

        // Пример 3: Использование компаратора
        MyPriorityQueue<string> queue3 = new MyPriorityQueue<string>(10,
            new StringLengthComparer());
        queue3.Add("apple");
        queue3.Add("banana");
        queue3.Add("kiwi");
        queue3.Add("strawberry");

        Console.WriteLine("Элементы queue3 (по длине строки):");
        while (!queue3.IsEmpty())
        {
            Console.Write(queue3.Poll() + " ");
        }
    }
}

public class StringLengthComparer : PriorityQueueComparer<string>
{
    public int Compare(string x, string y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        return x.Length.CompareTo(y.Length);
    }
}
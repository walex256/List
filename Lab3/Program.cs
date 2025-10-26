using System;

class AlexseyList
{
    int[] items;
    int count;
    public AlexseyList()
    {
        count = 0;
        items = new int[10];
    }
    public void Add(int item)
    {
        if (count == items.Length)
        {
            Resize();
        }
        items[count++] = item;
    }
    public void Insert(int index, int item)
    {
        if (index < 0 || index > count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        if (count == items.Length)
        {
            Resize();
        }
        for (int i = count; i > index; i--)
        {
            items[i] = items[i - 1];
        }

        items[index] = item;
        count++;
    }
    public void Remove(int item)
    {
        int index = IndexOf(item);
        if (index != -1)
        {
            RemoveAt(index);
        }
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index > count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        for (int i = index; i < count - 1; i++)
        {
            items[i] = items[i + 1];
        }
        count--;
    }
    public int this[int index]
    {
        get
        {
            if (index < 0 || index >= count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            return items[index];
        }
        set
        {
            if (index < 0 || index >= count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            items[index] = value;
        }
    }
    private void Resize()
    {
        int newSize = items.Length * 2;
        int[] newArray = new int[newSize];
        for (int i = 0; i < count; i++)
        {
            newArray[i] = items[i];
        }
        items = newArray;
    }
    private int IndexOf(int item)
    {
        for (int i = 0; i < count; i++)
        {
            if (items[i] == item) return i;
        }
        return -1;
    }

    public void Clear()
    {
        count = 0;
    }
    public int Count => count;
}
class Program
{
    static void Main()
    {
        AlexseyList list = new AlexseyList();

        list.Add(10);
        list.Add(20);
        list.Add(30);
        list.Insert(1, 15);

        Console.WriteLine("Список:");
        for (int i = 0; i < list.Count; i++)
        {
            Console.Write(list[i] + " ");
        }           

        Console.WriteLine("\nУдаляем 20...");
        list.Remove(20);

        for (int i = 0; i < list.Count; i++)
        {
            Console.Write(list[i] + " ");
        }           

        Console.WriteLine("\nОчистка списка...");
        list.Clear();
        Console.WriteLine("Элементов теперь: " + list.Count);
    }
}
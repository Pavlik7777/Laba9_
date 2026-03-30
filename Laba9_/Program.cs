//Лабораторная работа №9
//Динамические структуры: списки
//Вариант 10 средний уровень
OurList list = new OurList();
Random random = new Random();
for (int i = 0; i < 15; i++)
    list.Add(random.Next(1, 10));
Console.WriteLine("Исходный список:");
list.Print();
list.ProcessList();
Console.WriteLine("Вставка 0 перед 1, удаление после 4:");
list.Print();
public class Node
{
    public int Data { get; set; }
    public Node? Next { get; set; }
    public Node? Prev { get; set; }
    public Node(int data)
    {
        Data = data;
    }
}
public class OurList
{
    private Node? head;
    private Node? tail;
    public void Add(int data)
    {
        Node node = new Node(data);
        if (head == null)
        {
            head = node;
        }
        else
        {
            tail!.Next = node;
            node.Prev = tail;
        }
        tail = node;
    }
    public void ProcessList()
    {
        Node? current = head;
        while (current != null)
        {
            Node? nextNode = current.Next;
            if (current.Data == 1)
            {
                Node newNode = new Node(0);
                newNode.Next = current;
                newNode.Prev = current.Prev;
                if (current.Prev != null)
                    current.Prev.Next = newNode;
                else
                    head = newNode;
                current.Prev = newNode;
            }
            if (current.Data == 4 && current.Next != null)
            {
                Node nodeDelete = current.Next;
                current.Next = nodeDelete.Next;
                if (nodeDelete.Next != null)
                    nodeDelete.Next.Prev = current;
                else
                    tail = current;
                nextNode = current.Next;
            }
            current = nextNode;
        }
    }
    public void Print()
    {
        if (head == null)
        {
            Console.WriteLine("Список пуст");
            return;
        }
        Node? current = head;
        while (current != null)
        {
            Console.Write(current.Data + " ");
            current = current.Next;
        }
        Console.WriteLine();
    }
}
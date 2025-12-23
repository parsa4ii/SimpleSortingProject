class Program
{
    static void Main()
    {
        int[] numbers = new int[100];
        Random r = new Random();

        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = r.Next(1, 500);

        Console.WriteLine("ghabl morotab sazi:");
        Print(numbers);

        BubbleSort sort = new BubbleSort();
      

        sort.Sort(numbers);

        Console.WriteLine("\nbad moratab sazi:");
        Print(numbers);
    }

    static void Print(int[] arr)
    {
        foreach (int n in arr)
            Console.Write(n + " ");
    }
}
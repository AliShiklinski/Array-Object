// Ədədlər siyahısındakı ən böyük ədədi tap

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 10, 25, 3, 56, 87, 7 };

        int max = numbers[0]; // ilk elementi ən böyük qəbul edirik

        foreach (int num in numbers)
        {
            if (num > max)
                max = num; // əgər böyükdürsə yenilə
        }

        Console.WriteLine("The largest number: " + max);
    }
}

namespace giatrilonnhat
{
    internal class Program
    {
        static void Main()
        {
            int size;
            int[] array;
            do
            {
                Console.WriteLine("Enter a size:");
                if (!Int32.TryParse(Console.ReadLine(), out size))
                {
                    Console.WriteLine("Invalid input!");
                    return;
                }
                if (size > 20)
                    Console.WriteLine("Size should not exceed 20");
            } while (size > 20);
            array = new int[size];
            int i = 0;
            while (i < array.Length)
            {
                Console.WriteLine("Enter element " + (i + 1) + " : ");
                if (!Int32.TryParse(Console.ReadLine(), out array[i]))
                {
                    Console.WriteLine("Invalid input!");
                    return;
                }
                i++;
            }
            Console.WriteLine("Property list: ");
            for (int j = 0; j < array.Length; j++)
            {
                Console.WriteLine(array[j] + "\t");
            }
            int max = array[0];
            int index = 1;
            for (int j = 0; j < array.Length; j++)
            {
                if (array[j] > max)
                {
                    max = array[j];
                    index = j + 1;
                }
            }
            Console.WriteLine("The largest property value in the list is " + max + " , at position " + index);
        }
    }
}

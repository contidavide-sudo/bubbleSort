namespace bubbleSort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 1, 5, 3, 10, 23, 2 };
            int x = 0;

            for(int j=0; j<arr.Length; j++)
            {
                for (int i = 0; i < arr.Length - 1 - j; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        x = arr[i];

                        arr[i] = arr[i + 1];

                        arr[i + 1] = x;
                    }
                }
            }

            for(int i=0; i < arr.Length; i++)
            {
                Console.Write("[" + arr[i] + "]");
            }
        }
    }
}

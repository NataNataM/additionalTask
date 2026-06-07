class Program
{
    static void Main()
    {
        Console.Write("Введите количество новых цветов: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("Введите значения (0 или 1) через пробел:");
        int[] flowerbed = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        Solution solution = new Solution();
        bool result = solution.CanPlaceFlowers(flowerbed, n);

        Console.WriteLine(result);
    }
}
class Solution
{
    public bool CanPlaceFlowers(int[] flowerbed, int n)
    {
        if (n == 0) return true;

        int length = flowerbed.Length;
        int planted = 0;

        for (int i = 0; i < length; i++)
        {
            if (flowerbed[i] == 0)
            {
                bool leftEmpty = (i == 0) || (flowerbed[i - 1] == 0);
                bool rightEmpty = (i == length - 1) || (flowerbed[i + 1] == 0);

                if (leftEmpty && rightEmpty)
                {
                    flowerbed[i] = 1; 
                    planted++;

                    if (planted >= n) return true;

                    i++;
                }
            }
        }
        return planted >= n;
    }
}
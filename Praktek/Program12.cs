using System;

class BelajarLooping
{
    static public void Main()
    {
        for(int i = 1; i <= 5; i++)
        {
            Console.WriteLine();
            for(int b = 5; b >= i; b--)
            {
                Console.Write("  ");
            }
            for (int a = 1; a <= (2 * i - 1); a++)
            {
                Console.Write("* ");
            }
        }
    }
}
//tamrin 3 - amir malmir
using System;

namespace hadseGoldbach
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Adad zoj va bozorgtar az 2 vared kon:");
                string input = Console.ReadLine();
                int n = int.Parse(input);

                if (n % 2 != 0 || n <= 2)
                {
                    Console.WriteLine("adad zoj va bozorgtar az 2 bashe");
                    return;
                }

                bool found = false;
                for (int p1 = 2; p1 <= n / 2; p1++)
                {
                    int p2 = n - p1;

                    bool p1Prime = IsPrime(p1);
                    bool p2Prime = IsPrime(p2);

                    if (p1Prime && p2Prime)
                    {
                        Console.WriteLine(p1 + " + " + p2 + " = " + n);
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("peyda nashod");
                }
            }
        }

        static bool IsPrime(int num)
        {
            if (num < 2) return false;
            for (int i = 2; i * i <= num; i++)
            {
                if (num % i == 0) return false;
            }
            return true;
            }
        }
    }

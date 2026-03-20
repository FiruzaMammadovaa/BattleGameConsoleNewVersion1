using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleGameConsoleVersion1
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Mage mage = new Mage("Lunox", 200, 20);
            Warrior warrior = new Warrior("Pho", 200, 30);

            Console.WriteLine("===== Our Players =====");

            mage.ShowInfo();
            warrior.ShowInfo();
            int fightLoop = 0;
            Console.WriteLine("=========== Battle Start===========");
            Random rnd = new Random();
            int turn = rnd.Next(0, 2);
            while (mage.Health>0&& warrior.Health>0)
            {
                fightLoop++;
                Console.WriteLine($"{fightLoop} Round");

                if (turn==0)
                {
                    if (warrior.Health <= 0) break;
                    warrior.Attack(mage);
                    Console.WriteLine("------------------------------");
                    if (mage.Health <= 0) break;
                    mage.Attack(warrior);

                }
                else
                {
                    if (mage.Health <= 0) break;
                    mage.Attack(warrior);
                    Console.WriteLine("------------------------------");
                    if (warrior.Health <= 0) break;
                    warrior.Attack(mage);
                }
                Console.WriteLine();

               
            }

            Console.WriteLine("=========== End ===========");
            mage.ShowInfo();
            warrior.ShowInfo();

            if (mage.Health > 0) {
                Console.WriteLine($"Our Winner = {mage.Name} =");
            }
            else if (warrior.Health>0)
            {
                Console.WriteLine($"Our Winner = {warrior.Name} =");
            }
            else
            {
                Console.WriteLine("NO WINNER");
            }

        }
    }
}

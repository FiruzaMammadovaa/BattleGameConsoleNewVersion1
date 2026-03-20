using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleGameConsoleVersion1
{
    internal class Warrior:Character
    {
       
        public Warrior(string name, int health,int baseDamage) : base (name,health,baseDamage)
        {
            Weapon = new Weapon("Sword", 10);
        }

       
        public override void Attack(Character TargetEnemy)
        {

            if (Health <= 0)
            {

                Console.WriteLine($"{Name},You are dead you cant attack");
                return;

            }
            else if (TargetEnemy.Health <= 0)
            {

                Console.WriteLine($"{TargetEnemy.Name} is dead you cant attack");
                return;

            }
            int extraDamage = random.Next(0, 60);
            int totalDamage = BaseDamage + extraDamage + Weapon.WeaponDamage;

            Console.WriteLine($"{Name} Attacked {TargetEnemy.Name} with {totalDamage} Psychial power");
            TargetEnemy.TakeDamage(totalDamage);
        }
    }


}

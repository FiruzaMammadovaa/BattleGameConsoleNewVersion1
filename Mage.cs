using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleGameConsoleVersion1
{
    internal class Mage:Character
    {
       
        public Mage(string name, int health, int baseDamage) : base(name, health,baseDamage)
        {
            Weapon = new Weapon("Staff", 15);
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
            int extraDamage = random.Next(0, 50);
            int totalDamage = BaseDamage + extraDamage + Weapon.WeaponDamage;
            Console.WriteLine($"{Name}Attacked {TargetEnemy.Name} with {totalDamage} Magic power");
            TargetEnemy.TakeDamage(totalDamage);
        }

    }
}

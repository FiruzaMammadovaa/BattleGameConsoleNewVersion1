using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleGameConsoleVersion1
{
    internal class Character
    {
        public Character(string name, int health, int baseDamage)
        {
            Name = name;
            Health = health;
            BaseDamage = baseDamage;
        }

      

        private int _health;
        private int _baseDamage;
        public Weapon Weapon { get; set; }
        public int Health{ get =>_health; set { 
                if (value <0)
                {
                   _health=0 ;
                }
                else
                {
                    _health=value;
                }
            } }
        public bool isAlive => Health > 0;
        public int  BaseDamage { get => _baseDamage;
            set{
                if (value>=0)
                {
                    _baseDamage = value;
                }

            }
             }
        public string Name { get; set; }
        protected static Random random = new Random();

        public void ShowInfo()
        {
            Console.WriteLine($"Name:{Name}");
            Console.WriteLine($"CurrentHP:{Health}");
            Console.Write("============================");
            Console.WriteLine();
        }
        public void TakeDamage(int damage)

        {
            Health -= damage;

            if (Health <=0)
            {
                Health = 0;
                Console.WriteLine($"{Name}is dead.You cant Attack");

            }
            Console.WriteLine($"{Name} got {damage}damage. Current HP:{Health}");
        }
        public virtual void Attack(Character TargetEnemy)
        {



            if (Health <= 0)
            {

                Console.WriteLine($"{Name},You are dead you cant attack");
                return;

            }
            else if  (TargetEnemy.Health <= 0)
            {
               
                Console.WriteLine($"{TargetEnemy.Name} is dead you cant attack");
                return;

            }

            else
            {

                int extraDamage = random.Next(5, 20);
                int totalDamage = BaseDamage + extraDamage+Weapon.WeaponDamage;

                Console.WriteLine($"{Name}Attacked {TargetEnemy.Name} with Magic power");
                TargetEnemy.TakeDamage(totalDamage);
            }
            

           

          
        }
        

    }
}

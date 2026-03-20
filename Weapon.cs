using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BattleGameConsoleVersion1
{
    internal class Weapon
    {
        public Weapon(string name,int weaponDamage)
        {
            Name= name; 
            WeaponDamage= weaponDamage;
            Console.WriteLine($"{weaponDamage} Silah elava edildi");
        }
    
        public string Name{ get; set; }
        public int WeaponDamage { get; set; }
    }
}

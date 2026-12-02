using BlaisePascal.WarSystem.Domain;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Character merchant = new Character("Frederick", 13);

        Console.WriteLine(merchant.Describe());

        List<IAttacker> battleParty = new List<IAttacker>();

        battleParty.Add(new Sword("Iron", 90));
        battleParty.Add(new MagicStaff("Wood", "Fire"));
        battleParty.Add(new Warrior("Tom", 20));

        foreach (IAttacker attacker in battleParty)
        {
            if (attacker is Character character)
            {
                Console.WriteLine(character.Describe());
            }
            else if (attacker is Weapon weapon)
            {
                Console.WriteLine($"Weapon in {weapon.Material}");
            }

            Console.WriteLine(attacker.Attack());

            Console.WriteLine();
        }
    }
}
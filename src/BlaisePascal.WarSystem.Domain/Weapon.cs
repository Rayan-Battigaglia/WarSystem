using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.WarSystem.Domain
{
    public abstract class Weapon : IAttacker
    {
        public string Material { get; protected set; }
        public int Durability { get; protected set; }

        public Weapon(string material, int durability)
        {
            if(durability < 0)
            {
                throw new ArgumentException("Durability cannot be negative.");
            }
            else
            {

                CanAttack = true;

            }
            Material = material;
            Durability = durability;
        }

        public abstract int Attack();
        public abstract string GetActionDescription();
        public abstract bool CanAttack { get; set; }



    }
}

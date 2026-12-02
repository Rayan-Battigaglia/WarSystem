using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.WarSystem.Domain
{
    public abstract class Weapon : IAttacker
    {
        public string Material { get; protected set; }

        public Weapon(string material)
        {
            Material = material;
        }

        public abstract string Attack();
    }
}

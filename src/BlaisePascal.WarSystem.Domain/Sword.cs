using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.WarSystem.Domain
{
    public class Sword : Weapon
    {
        public int BladeLength { get; set; }


        public override bool CanAttack { set => throw new NotImplementedException(); }


        public Sword(string material, int bladeLength, int durability) : base(material, durability)
        {
            BladeLength = bladeLength;
        }

        public override string GetActionDescription()
        {
            return $"Attacked with a {Material} sword that is {BladeLength} cm.";
        }
        public override int Attack()
        {
            return 0;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.WarSystem.Domain
{
    public class MagicStaff : Weapon
    {
        public string Element { get; set; }

        public override bool CanAttack => throw new NotImplementedException();

        public MagicStaff(string material, string element, int durability) : base(material, durability)
        {
            Element = element;
        }

        public override string GetActionDescription()
        {
            return $"Launched {Element} spell from the {Material} staff.";
        }
        public override int Attack()
        {
            return 0;
        }
    }
}

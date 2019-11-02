using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;

namespace Gealach.Tiles
{
    public class GardenBrick : ModTile
    {
        public override void SetDefaults()
		{
			Main.tileSolid[Type] = true;
			Main.tileMergeDirt[Type] = true;
			Main.tileBlendAll[this.Type] = true;
			Main.tileBlockLight[Type] = true;
			//AddMapEntry(new Color(87, 85, 81));
			drop = mod.ItemType("GardenBrick");
			dustType = 54;
		}

		public override bool CanExplode(int i, int j)
		{
           
            return true;
		}
		public override bool CanKillTile(int i, int j, ref bool blockDamaged)
		{
           
            return true;
		}
    }
}

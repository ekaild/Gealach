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
    public class GardenGrass : ModTile
    {
        public override void SetDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = true;

			Main.tileMerge[Type][mod.TileType("GardenGrass")] = true;
			Main.tileBlendAll[this.Type] = true;
			Main.tileMergeDirt[Type] = true;
			Main.tileBlockLight[Type] = true;
			//Main.tileLighted[Type] = true;
			//AddMapEntry(new Color(104, 156, 70));
			drop = mod.ItemType("GardenGrass");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using static Terraria.ModLoader.ModContent;
using Terraria.World.Generation;

namespace Gealach.Tiles
{
    public class GardenDirt : ModTile
    {
        public override void SetDefaults()
        {
            //Main.tileFrameImportant[Type] = true;
            //TileID.Sets.Crimson[Type] = true;
            Main.tileMergeDirt[Type] = true;
			Main.tileMerge[Type][mod.TileType("GardenDirt")] = true;
			Main.tileBlendAll[this.Type] = true;
			Main.tileMergeDirt[Type] = true;
			Main.tileBlockLight[Type] = true;
            Main.tileSolid[Type] = true;
			//Main.tileLighted[Type] = true;
			//AddMapEntry(new Color(104, 156, 70));
		//	drop = mod.ItemType("GardenDirt");
            

            dustType = 84;
			drop = ItemType<Items.Placeable.GardenDirt>();
			soundType = 21;
			soundStyle = 3;
			//mineResist = 4f;
			//minPick = 200;

        }
    }
}

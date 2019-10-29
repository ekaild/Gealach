using Terraria;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace Gealach.Tiles {

    public class GardenWall : ModTile
    {
        public override void SetDefaults(){
        
            //Main.tileFrameImportant[Type] = true;
            //TileID.Sets.Crimson[Type] = true;
           // Main.tileMergeDirt[Type] = true;
		//	Main.tileMerge[Type][mod.TileType("GardenWall")] = true;
		//	Main.tileBlendAll[this.Type] = true;
			//Main.tileMergeDirt[Type] = true;
		//	Main.tileBlockLight[Type] = true;
          //  Main.tileSolid[Type] = false;
            Main.wallHouse[Type] = true;
			//Main.tileLighted[Type] = true;
			//AddMapEntry(new Color(104, 156, 70));
		//	drop = mod.ItemType("GardenDirt");
        
            

            dustType = 84;
		//	drop = ItemType<Items.Placeable.GardenDirt>();
			soundType = 21;
			soundStyle = 3;
			//mineResist = 4f;
			//minPick = 200;
        }
    }
}
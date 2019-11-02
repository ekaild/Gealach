using Terraria;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace Gealach.Tiles {

    public class GardenWall : ModWall
    {
        public override void SetDefaults(){
        
            



		  
            Main.wallHouse[Type] = true;
	  //	AddMapEntry(new Color(150, 150, 150));
        
            

          //  dustType = 84;
		//	drop = ItemType<Items.Placeable.GardenDirt>();
		//	soundType = 21;
		//	soundStyle = 3;
			//mineResist = 4f;
			//minPick = 200;
        }
		/* public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}

		public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			r = 0.4f;
			g = 0.4f;
			b = 0.4f;
		}*/
    }
}
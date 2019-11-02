using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Terraria.GameContent.Generation;

namespace Gealach.Tiles
{
    public class GardenGrassTile : ModTile
    {
        public override void SetDefaults()
        {
           // Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = true;

			Main.tileMerge[Type][mod.TileType("GardenGrassTile")] = true;
			Main.tileBlendAll[this.Type] = true;
			Main.tileMergeDirt[Type] = true;
			Main.tileBlockLight[Type] = true;
            Main.tileBlendAll[this.Type] = true;
			//Main.tileLighted[Type] = true;
			//AddMapEntry(new Color(104, 156, 70));
			drop = mod.ItemType("GardenGrass");
        }
        public static bool PlaceObject(int x, int y, int type, bool mute = false, int style = 0, int alternate = 0, int random = -1, int direction = -1)
		{
			TileObject toBePlaced;
			if (!TileObject.CanPlace(x, y, type, style, direction, out toBePlaced, false))
			{
				return false;
			}
			toBePlaced.random = random;
			if (TileObject.Place(toBePlaced) && !mute)
			{
				WorldGen.SquareTileFrame(x, y, true);
				//   Main.PlaySound(0, x * 16, y * 16, 1, 1f, 0f);
			}
			return false;
		}
    }
}

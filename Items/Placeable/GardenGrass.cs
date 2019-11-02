using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;
using Terraria.World.Generation;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation;
using System.Collections.Generic;

namespace Gealach.Items.Placeable
{
	public class GardenGrass : ModItem
	{
		public override void SetStaticDefaults()
		{
			//ItemID.Sets.SortingPriorityMaterials[item.type] = 58;
			
		}

		public override void SetDefaults()
		{
			item.useStyle = 1;
			item.useTurn = true;
			item.useAnimation = 15;
			item.useTime = 10;
			item.autoReuse = true;
			item.maxStack = 999;
			item.consumable = true;
			//item.createTile = TileType<Tiles.GardenGrass>();
			item.width = 12;
			item.height = 12;
			item.value = 3000;
            
            item.width = 16;
			item.height = 14;

			item.maxStack = 999;

            item.useTurn = true;

            item.createTile = mod.TileType("GardenGrassTile");
		}
	}
}
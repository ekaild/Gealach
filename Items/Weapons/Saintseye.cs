using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;
using static Terraria.ModLoader.ModContent;

namespace Gealach.Items.Weapons
{
	public class Saintseye : ModItem
	{
		public override void SetStaticDefaults() 
		{
			// DisplayName.SetDefault("Lannhar"); // By default, capitalization in classnames will add spaces to the display name. You can customize the display name here by uncommenting this line.
			Tooltip.SetDefault("He is still watching.");
		}

		public override void SetDefaults() 
		{
			item.CloneDefaults(3278);
			item.damage = 17;
			item.value = 60150;
			item.rare = 3;
			item.knockBack = 2f;
			item.channel = true;
			item.useStyle = 5;
			item.useAnimation = 25;
			item.useTime = 25;
			item.shoot = mod.ProjectileType("SaintseyeP");
		}

		public override void AddRecipes() 
		{
			ModRecipe recipe = new ModRecipe(mod);
			recipe.AddIngredient(ItemType<Placeable.TeloriteBar>(), 10);
			recipe.AddTile(TileID.Anvils);
			recipe.SetResult(this);
			recipe.AddRecipe();
		}
	}
}

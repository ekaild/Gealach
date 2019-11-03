using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;
using Gealach;

namespace Gealach.Items.Weapons
{
	public class Knight : ModItem
	{
		public override void SetStaticDefaults() 
		{
			 DisplayName.SetDefault("War-Saint Blade"); 
			 Tooltip.SetDefault("The sword of a renowed Saint.\nCan parry and reflect attacks.");
		}
		public override void SetDefaults() 
		{
			GPlayer plx = new GPlayer();
			item.damage = 20 + plx.luck;
			item.melee = true;
			item.width = 40;
			item.height = 40;
			item.useTime = 20;
			item.useAnimation = 20;
			item.useStyle = 1;
			item.knockBack = 6;
			item.value = 10000;
			item.rare = 2;
			item.UseSound = SoundID.Item1;
			item.autoReuse = true;
			//item.crit = plx.luck * 5;
			item.crit = 5;
		}

	

		public override void AddRecipes() 
		{
			ModRecipe recipe = new ModRecipe(mod);
			recipe.AddIngredient(ItemID.DirtBlock, 10);
			recipe.AddTile(TileID.WorkBenches);
			recipe.SetResult(this);
			recipe.AddRecipe();
		}
	}
}
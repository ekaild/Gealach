using System;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Gealach.Items.Consumable.Potions
{
    public class HerbalTea : ModItem
    {
		public override void SetStaticDefaults()
		{
			DisplayName.SetDefault("Third-Eye Potion");
			Tooltip.SetDefault("A potion brewed to enhance the senses.\nAllows you to see things that might not be there otherwise.");
		}


        public override void SetDefaults()
        {
            item.width = 20; 
            item.height = 30;
            item.rare = 6;
            item.maxStack = 30;

            item.useStyle = 2;
            item.useTime = item.useAnimation = 20;

            item.consumable = true;
            item.autoReuse = false;

            item.buffType = mod.BuffType("Tripping");
            item.buffType = BuffID.NightOwl;
            item.buffTime = 14400;

            item.UseSound = SoundID.Item3;
        }

        public override void AddRecipes()
        {
            ModRecipe recipe = new ModRecipe(mod);
        //    recipe.AddIngredient(null, "BismiteCrystal", 1);
          //  recipe.AddIngredient(null, "EnchantedLeaf", 1);
            recipe.AddIngredient(ItemID.Waterleaf, 1);
            recipe.AddIngredient(ItemID.BottledWater, 1);
            recipe.AddTile(TileID.Bottles);
            recipe.SetResult(this);
            recipe.AddRecipe();
        }
    }
}

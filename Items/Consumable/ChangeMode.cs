using System;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Gealach.Items.Consumable
{
    public class ChangeMode : ModItem
    {
		public override void SetStaticDefaults()
		{
			DisplayName.SetDefault("Revert Expert");
			//Tooltip.SetDefault("A potion brewed to enhance the senses.\nAllows you to see things that might not be there otherwise.");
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



            item.UseSound = SoundID.Item3;
        }
         public override bool UseItem(Player player)
        {
            if(Main.expertMode == true){

            Main.PlaySound(2,player.Center,1);
            Main.expertMode = false;
            return true;
            }

            return false;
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

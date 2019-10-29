using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;

namespace Gealach.Items.Armour.Ossene
{
        [AutoloadEquip(EquipType.Head)]
	public class OsseneHelm : ModItem
	{
        
		public override void SetStaticDefaults() 
		{
			// DisplayName.SetDefault("Lannhar"); // By default, capitalization in classnames will add spaces to the display name. You can customize the display name here by uncommenting this line.
			Tooltip.SetDefault("A metallic helmet, sturdy and silvery. Issued to Corranai generals.");
		}

		public override void SetDefaults() 
		{
            
			item.melee = false;
            item.defense = 12;
            item.width = 22;
            item.height = 30;
            item.vanity = false;
			item.value = 10000;
			item.rare = 7;
		}

		public override void UpdateEquip(Player player){
			player.GetModPlayer<GPlayer>().luck = 5;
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
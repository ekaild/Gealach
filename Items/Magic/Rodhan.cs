using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;

namespace Gealach.Items.Magic
{
	public class Rodhan : ModItem
	{
		public override void SetStaticDefaults() 
		{
			// DisplayName.SetDefault("Lannhar"); // By default, capitalization in classnames will add spaces to the display name. You can customize the display name here by uncommenting this line.
			Tooltip.SetDefault("Radiates a gust of autumn.");
		}
        public override bool Shoot(Player player, ref Vector2 position, ref float speedX, ref float speedY, ref int type, ref int damage, ref float knockBack)
        {
            int numberProjectiles = 6 + Main.rand.Next(6); // 4 or 5 shots
            for (int i = 0; i < numberProjectiles; i++)
            {
                Vector2 perturbedSpeed = new Vector2(speedX, speedY).RotatedByRandom(MathHelper.ToRadians(30)); // 30 degree spread.
                // If you want to randomize the speed to stagger the projectiles
                float scale = 1f - (Main.rand.NextFloat() * .3f);
                perturbedSpeed = perturbedSpeed * scale;
                Projectile.NewProjectile(position.X, position.Y, perturbedSpeed.X, perturbedSpeed.Y, type, damage, knockBack, player.whoAmI);
            }
            return false; // return false because we don't want tmodloader to shoot projectile
        }
		public override void SetDefaults() 
		{
			GPlayer plx = new GPlayer();
			item.damage = 30;
            item.magic = true;
            //103 84
			item.width = 24;
			item.height = 28;
			item.useTime = 26;
			item.useAnimation = 26;
			item.useStyle = 5;
			item.knockBack = 6;
			item.value = 10000;
			item.rare = 8;
			item.UseSound = SoundID.Item20;
			item.autoReuse = true;
			//item.crit = 23;
			//item.crit = 15 + plx.luck;
			item.crit = 15;
           // item.shoot = 400;
          //  item.shoot = 156;
            item.shoot = mod.ProjectileType("RP");
            item.shootSpeed = 16f;
            item.flame = true;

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
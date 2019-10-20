using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;

namespace Gealach.Items.Trinkets
{
	public class Claiomh : ModItem
	{
		public override void SetStaticDefaults() 
		{
			DisplayName.SetDefault("Claiomh-na-Faol"); // By default, capitalization in classnames will add spaces to the display name. You can customize the display name here by uncommenting this line.
			Tooltip.SetDefault("Allows the user to walk through thin walls.");
		}
		public override void SetDefaults() 
		{

			item.width = 24;
			item.height = 28;
			item.value = 10000;
			item.rare = 10;
            item.expert = true;
            item.accessory = true;  

		}
		public override void AddRecipes() 
		{
			ModRecipe recipe = new ModRecipe(mod);
			recipe.AddIngredient(ItemID.DirtBlock, 10);
			recipe.AddTile(TileID.WorkBenches);
			recipe.SetResult(this);
			recipe.AddRecipe();
            
		}

        public override void UpdateAccessory(Player player, bool hideVisual){
            if(hideVisual) return;
            Claiomh.DustVisuals(player,DustID.AncientLight);
            //TODO: Double tap key to teleport in the chosen direction. Ignores thin walls, width <=4
           // if(player.KeyDoubleTap(1))
          // player.GetModPlayer<GPlayer>().luck;
          {
         // player.GetModPlayer<GPlayer>().luck += 20;
            player.GetModPlayer<GPlayer>(mod).luck += 20;
          }
        }

        //Only for HANDS
        public static void DustVisuals(Player player, int dustType, float scale = 1.3f)
        {
            Vector2 hand = Main.OffsetsPlayerOnhand[player.bodyFrame.Y / 56] * 2f;
            if (player.direction != 1)
            {
                hand.X = (float)player.bodyFrame.Width - hand.X;
            }
            if (player.gravDir != 1f)
            {
                hand.Y = (float)player.bodyFrame.Height - hand.Y;
            }
            hand -= new Vector2((float)(player.bodyFrame.Width - player.width), (float)(player.bodyFrame.Height - 42)) / 2f;
            Vector2 dustPos = player.RotatedRelativePoint(player.position + hand, true) - player.velocity;
            
            for (int i = 0; i < 3; i++)
            {
                Dust d = Main.dust[Dust.NewDust
                    (player.Center, 0, 0, dustType, (float)(player.direction * 2), 0f,
                    100, default(Color), scale)
                    ];
                d.position = dustPos + player.velocity;
                d.velocity = Utils.RandomVector2(Main.rand, -0.5f, 0.5f) + player.velocity * 0.5f;
                d.noGravity = true;
            }
        }
        
	}
    
}
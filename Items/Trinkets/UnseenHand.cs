using Terraria;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;

namespace Gealach.Items.Trinkets {

    [AutoloadEquip(EquipType.Neck)]
    public class UnseenHand : ModItem
    {
        public override void SetStaticDefaults(){
            DisplayName.SetDefault("The Unseen Hand");
            Tooltip.SetDefault("Are you worthy of His protection?"+"\n"+"Increased magic critical chance and lifesteal, sometimes.");
        }

        public override void SetDefaults(){
            item.rare = 8;
            item.accessory = true;
            item.width = 40;
            item.height = 50;

        }

        public override void UpdateAccessory(Player player, bool hideVisual){
            if(hideVisual) return;
            player.magicCrit += 10;

            if(player.statLife < player.statLifeMax2 / 2)
            player.lifeSteal += 5f;
          // player.moveSpeed += 20f;
           // UnseenHand.DustVisuals(player,DustID.Vortex);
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
using Terraria;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace Gealach.Effects.Buffs
{
	public class Tripping : ModBuff
	{
		public override void SetDefaults() {
			DisplayName.SetDefault("Tripping out");
			Description.SetDefault("You are tripping out, man.");
			Main.buffNoSave[Type] = true;
			Main.buffNoTimeDisplay[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			GPlayer modPlayer = player.GetModPlayer<GPlayer>();
			
			
		}


		public static void Effects(Player player){



		}
	}
}
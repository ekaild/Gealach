using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Gealach.NPCs
{
	public class TelosMonk : ModNPC
	{
		public override void SetStaticDefaults()
		{
			DisplayName.SetDefault("Telos Monk");
			Main.npcFrameCount[npc.type] = Main.npcFrameCount[NPCID.Necromancer];
		}

		public override void SetDefaults()
		{
			npc.width = 40;
			npc.height = 56;
			npc.damage = 23;
			npc.defense = 9;
			npc.lifeMax = 70;
			npc.HitSound = SoundID.NPCHit48;
			npc.DeathSound = SoundID.NPCDeath50;
			npc.value = 120f;
			npc.knockBackResist = .9f;
		//	npc.aiStyle = -1;
			npc.aiStyle = 8;
		//	aiType = NPCID.DiabolistRed;
			animationType = NPCID.Necromancer;

		}

		public override void NPCLoot()
		{
			{
				//Item.NewItem((int)npc.position.X, (int)npc.position.Y, npc.width, npc.height, mod.ItemType("OldLeather"));
			}
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			//return spawnInfo.spawnTileY < Main.rockLayer && (!Main.dayTime) && spawnInfo.player.ZoneOverworldHeight ? 0.03f : 0f;
			return spawnInfo.spawnTileY < Main.rockLayer && spawnInfo.player.ZoneCorrupt ? 0.5f : 0f;
		}

		public override void HitEffect(int hitDirection, double damage)
		{
			for (int k = 0; k < 40; k++)
			{
				Dust.NewDust(npc.position, npc.width, npc.height, 5, hitDirection, -1f, 0, default(Color), .45f);
			}
			if (npc.life <= 0)
			{
				Gore.NewGore(npc.position, npc.velocity, mod.GetGoreSlot("Gores/Archer2"), 1f);
				Gore.NewGore(npc.position, npc.velocity, mod.GetGoreSlot("Gores/Archer1"), 1f);
				for (int k = 0; k < 80; k++)
				{
					Dust.NewDust(npc.position, npc.width, npc.height, 5, hitDirection, -1f, 0, default(Color), .85f);
				}
			}
		}
		public override bool PreDraw(SpriteBatch spriteBatch, Color drawColor)
		{
			var effects = npc.direction == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            spriteBatch.Draw(Main.npcTexture[npc.type], npc.Center - Main.screenPosition + new Vector2(0, npc.gfxOffY), npc.frame,
                             drawColor, npc.rotation, npc.frame.Size() / 2, npc.scale, effects, 0);
			return false;
		}
        
 	/* 	public override void AI()
		{
	 	bool flag6;
        bool flag8 = true;
        int num1 = -1;
        int num2 = -1;
        if (npc.confused)
        {
          npc.ai[2] = 0.0f;
        }
        else
        {
          if ((double) npc.ai[1] > 0.0)
            --npc.ai[1];
          if (npc.justHit)
          {
            npc.ai[1] = 30f;
            npc.ai[2] = 0.0f;
          }
          int num3 = 70;
          bool flag9 = false;
          int num4 = num3 / 2;
          if ((double) npc.ai[2] > 0.0)
          {
            if (flag8)
              npc.TargetClosest(true);
            if ((double) npc.ai[1] == (double) num4)
            {
		 	float num5 = 11f;
			Vector2 vector2 = new Vector2(npc.position.X + (float) npc.width * 0.5f, npc.position.Y + (float) npc.height * 0.5f);  
            float num6 = Main.player[npc.target].position.X + (float) Main.player[npc.target].width * 0.5f - vector2.X;
            float num7 = Math.Abs(num6) * 0.1f;  
            float num8 = Main.player[npc.target].position.Y + (float) Main.player[npc.target].height * 0.5f - vector2.Y - num7; 
            float num14 = (float) Math.Sqrt((double) num6 * (double) num6 + (double) num8 * (double) num8);
            npc.netUpdate = true;
            float num15 = num5 / num14;
            float num16 = num6 * num15;
            float SpeedY = num8 * num15;
            int Damage = 12;
            int Type = 81;    
            vector2.X += num16;
            vector2.Y += SpeedY;  
            int p = Projectile.NewProjectile(vector2.X, vector2.Y, num16, SpeedY, Type, Damage, 0.0f, Main.myPlayer, 0.0f, 0.0f);
            Main.projectile[p].hostile = true;
			Main.projectile[p].friendly = false;
			npc.ai[2] = (double) Math.Abs(SpeedY) <= (double) Math.Abs(num16) * 2.0 ? ((double) Math.Abs(num16) <= (double) Math.Abs(SpeedY) * 2.0 ? ((double) SpeedY <= 0.0 ? 4f : 2f) : 3f) : ((double) SpeedY <= 0.0 ? 5f : 1f);
            
            if ((double) npc.velocity.Y != 0.0 || (double) npc.ai[1] <= 0.0)
            {
              npc.ai[2] = 0.0f;
              npc.ai[1] = 0.0f;
            }
            else if ( num1 != -1 && (double) npc.ai[1] >= (double) num1 && (double) npc.ai[1] < (double) (num1 + num2) && ( (double) npc.velocity.Y == 0.0))
            {
              npc.velocity.X *= 0.9f;
              npc.spriteDirection = npc.direction;
            }
          }
				}
			}
		}
		*/

		// This AI was adapted from the Dungeon Guardian AI and then modified. Below are some notes I used while figuring out what each ai value represented. It is a good skill to develop if you wish to make AI.
		// npc.ai[0]: Just Spawned
		//		0: just spawned, needs target
		//		1: has target
		// npc.ai[1]:
		//		0: No roar yet
		//		2: played roar, chasing
		//		3: Retreat Down
		// npc.ai[2]: Not Used
		// npc.ai[3]:
		//		0: death drama not activated
		//		>0: dying animation timer
	/*	public override void AI() {
			
			// death drama
			if (npc.ai[3] > 0f) {
				npc.dontTakeDamage = true;
				npc.ai[3] += 1f; // increase our death timer.
								 //npc.velocity = Vector2.UnitY * npc.velocity.Length();
				if (npc.ai[3] > 120f) {
					//		npc.Opacity = 1f - (npc.ai[3] - 120f) / 60f;
				}
				if (Main.rand.NextBool(5) && npc.ai[3] < 120f) {
					// This dust spawn adapted from the Pillar death code in vanilla.
					for (int dustNumber = 0; dustNumber < 3; dustNumber++) {
						Dust dust = Main.dust[Dust.NewDust(npc.Left, npc.width, npc.height / 2, 242, 0f, 0f, 0, default(Color), 1f)];
						dust.position = npc.Center + Vector2.UnitY.RotatedByRandom(4.1887903213500977) * new Vector2(npc.width * 1.5f, npc.height * 1.1f) * 0.8f * (0.8f + Main.rand.NextFloat() * 0.2f);
						dust.velocity.X = 0f;
						dust.velocity.Y = -Math.Abs(dust.velocity.Y - (float)dustNumber + npc.velocity.Y - 4f) * 3f;
						dust.noGravity = true;
						dust.fadeIn = 1f;
						dust.scale = 1f + Main.rand.NextFloat() + (float)dustNumber * 0.3f;
					}
				}

				if (npc.ai[3] % 60f == 1f) {
					//Main.PlaySound(4, npc.Center, 22);
					Main.PlaySound(SoundID.NPCDeath48, npc.Center); // every second while dying, play a sound
				}
				if (npc.ai[3] >= 180f) {
					npc.life = 0;
					npc.HitEffect(0, 0);
					npc.checkDead(); // This will trigger ModNPC.CheckDead the second time, causing the real death.
				}
				return;
			}
			Vector2 vector2 = new Vector2(npc.position.X + (float) npc.width * 0.5f, npc.position.Y + (float) npc.height * 0.5f);  
			// Below this point is the normal AI code.
			int timer = 0;
			timer++;
			if (npc.ai[0] == 0f && Main.netMode != 1) {
				npc.TargetClosest(true);
				npc.ai[0] = 1f;
			}
			if (npc.ai[1] != 3f && npc.ai[1] != 2f) {
				Main.PlaySound(17, (int)npc.position.X, (int)npc.position.Y, 0, 1f, 0f);
				npc.ai[1] = 2f;
			}
			if (Main.player[npc.target].dead || Math.Abs(npc.position.X - Main.player[npc.target].position.X) > 2000f || Math.Abs(npc.position.Y - Main.player[npc.target].position.Y) > 2000f) {
				npc.TargetClosest(true);
				if (Main.player[npc.target].dead || Math.Abs(npc.position.X - Main.player[npc.target].position.X) > 2000f || Math.Abs(npc.position.Y - Main.player[npc.target].position.Y) > 2000f) {
					npc.ai[1] = 3f;
				}
			}
			if (npc.ai[1] == 2f) {
					if(timer == 150)

				{
					
						Projectile.NewProjectile(vector2.X,vector2.Y,10f,10f,96,15,0.2f,npc.whoAmI,0,Main.myPlayer);
						timer = 0;
				

				npc.velocity *= 0.98f;
				npc.velocity.X = Utils.Clamp(npc.velocity.X, -4, 4);
				npc.velocity.Y = Utils.Clamp(npc.velocity.Y, -2, 2);
				//npc.velocity = Utils.Clamp(npc.velocity.Length(), -3, 3) * npc.velocity.SafeNormalize(Vector2.Zero);
				}
			}
			else if (npc.ai[1] == 3f) {
				npc.velocity.Y = npc.velocity.Y + 0.1f;
				if (npc.velocity.Y < 0f) {
					npc.velocity.Y = npc.velocity.Y * 0.95f;
				}
				npc.velocity.X = npc.velocity.X * 0.95f;
				if (npc.timeLeft > 50) {
					npc.timeLeft = 50;
				}
			}
			base.AI();
		}*/
		public override void OnHitPlayer(Player target, int damage, bool crit)
		{
			if (Main.rand.Next(4) == 0)
			{
				target.AddBuff(BuffID.Darkness, 180);
			}
		}
	}
}

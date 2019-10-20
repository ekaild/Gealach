using Gealach.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace Gealach.NPCs.WardenBoss {
    
    public class WardenBoss: ModNPC
    {

        //TODO: Examine and modify generic values below
        private float attackCool {
			get => npc.ai[0];
			set => npc.ai[0] = value;
		}

		private float moveCool {
			get => npc.ai[1];
			set => npc.ai[1] = value;
		}

		private float rotationSpeed {
			get => npc.ai[2];
			set => npc.ai[2] = value;
		}

		private float captiveRotation {
			get => npc.ai[3];
			set => npc.ai[3] = value;
		}

		private int moveTime = 300;
		private int moveTimer = 60;
		internal int laserTimer;
		internal int laser1 = -1;
		internal int laser2 = -1;
		private bool dontDamage;

        public override void SetStaticDefaults(){
            DisplayName.SetDefault("Warden-Saint Vorvadoss");
            Main.npcFrameCount[npc.type] = 2;
        }

        public override void SetDefaults(){
            npc.aiStyle = -1;
            npc.lifeMax = 1500;
            npc.damage = 30;
            npc.defense = 10;
            npc.knockBackResist = 0f;
            npc.width = 70;
            npc.height = 300;
            npc.npcSlots = 15f;
            npc.boss = true;
            npc.lavaImmune = true;
            npc.noGravity = true;
            npc.noTileCollide = true;
            music = MusicID.LunarBoss;
        }

        public override void ScaleExpertStats(int numPlayers, float bossLifeScale){
            npc.lifeMax = (int)(npc.lifeMax*0.625f*bossLifeScale);
            npc.damage = (int)(npc.damage*0.625f);
        }

        
    }
}
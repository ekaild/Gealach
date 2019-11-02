using Gealach.Items;
using Gealach.Projectiles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using static Terraria.ModLoader.ModContent;

namespace Gealach
{
    public class GPlayer : ModPlayer
    {
        public int luck = 0;
        public bool ZoneGarden;

        public override void UpdateBiomes()
        {
            ZoneGarden = GealachWorld.GardenTiles > 100;
        }
    }
}
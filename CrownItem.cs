using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;
using Terraria.Utilities;
using Microsoft.Xna.Framework;
using System;


namespace Gealach{

    public abstract class CrownItem : ModItem
    {
        internal Player player;
        public override void SetDefaults()
        {
            item.melee = false;
            item.ranged = false;
            item.magic = false;
            item.thrown = false;
            item.summon = false;
        }

        public override void GetWeaponCrit(Player player, ref int crit){
            crit += player.GetModPlayer<GPlayer>().luck;
        }
    }
}
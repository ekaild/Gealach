using Terraria;
using Terraria.ID;

namespace Gealach
{
    public static class GetPlayer
    {
        public static GPlayer GetGPlayer(this Player player) => player.GetModPlayer<GPlayer>();
        //public static MyPlayer GetSpiritPlayer(this Player player) => player.GetModPlayer<MyPlayer>();
    }
}
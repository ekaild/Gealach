using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;

namespace Gealach {

    public class GealachWorld : ModWorld
    {
        public static bool downedWardenBoss;
        public static bool downedAvatarBoss;
        public static bool downedSunBoss;
        public static bool downedMonkBoss;

        public override void Initialize(){
            downedAvatarBoss = false;
            downedMonkBoss = false;
            downedSunBoss = false;
            downedWardenBoss = false;
        }

        public override void ModifyWorldGenTasks(System.Collections.Generic.List<Terraria.World.Generation.GenPass> tasks, ref float totalWeight){

            int evilGen = tasks.FindIndex(genpass => genpass.Name.Equals("Corruption") || genpass.Name.Equals("Crimson"));

        }


    }
}
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation;
using Terraria.World.Generation;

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

          /*  int evilGen = tasks.FindIndex(genpass => genpass.Name.Equals("Corruption"));
            tasks.Insert(evilGen + 1, new PassLegacy("Garden Generation", delegate (GenerationProgress progress)
            {
                WorldGen.TileRunner(Main.spawnTileX, Main.spawnTileY - 46, 6, Main.rand.Next(1, 3), mod.TileType("GardenBrick"), true, 0f, 0f, true, true);
            }));*/

          /*  int jungleGen = tasks.FindIndex(genpass => genpass.Name.Equals("Jungle"));
            //tasks[jungleGen] = new PassLegacy("More Dirt Blobs", delegate (GenerationProgress progress)
            tasks.Insert(jungleGen + 1, new PassLegacy("Garden Generation", delegate (GenerationProgress progress)
            {
                WorldGen.TileRunner(Main.spawnTileX, Main.spawnTileY + 12, 6, Main.rand.Next(1, 3), TileID.Dirt, false, 0f, 0f, true, true);
                
            }));*/

            int genIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Micro Biomes"));
            tasks.Insert(genIndex + 1, new PassLegacy("Dirt Blob", delegate (GenerationProgress progress)
            {
                WorldGen.TileRunner(Main.spawnTileX, Main.spawnTileY - 46, 6, Main.rand.Next(1, 3), mod.TileType("GardenBrick"), true, 0f, 0f, true, true);
            }));



        }


    }
}
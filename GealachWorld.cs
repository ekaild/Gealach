using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Generation;
using Terraria.World.Generation;
using Gealach.Tiles;

namespace Gealach {

    public class GealachWorld : ModWorld
    {
        public static bool downedWardenBoss;
        public static bool downedAvatarBoss;
        public static bool downedSunBoss;
        public static bool downedMonkBoss;

		public static int GardenTiles = 0;

        public override void Initialize(){
            downedAvatarBoss = false;
            downedMonkBoss = false;
            downedSunBoss = false;
            downedWardenBoss = false;
        }
        private void PlaceHideout(int i, int j, int[,] BlocksArray, int[,] WallsArray) 
		{
			for (int y = 0; y < WallsArray.GetLength(0); y++) 
			{
				for (int x = 0; x < WallsArray.GetLength(1); x++)
				 {
					int k = i - 3 + x;
					int l = j - 6 + y;
					if (WorldGen.InWorld(k, l, 30)){
						Tile tile = Framing.GetTileSafely(k, l);
						switch (WallsArray[y, x]) {
							case 0:
								break;
							case 1:
								WorldGen.KillWall(k, l);
								Framing.GetTileSafely(k, l).ClearTile();
								break;	
							case 2:
								WorldGen.KillWall(k, l);
								Framing.GetTileSafely(k, l).ClearTile();
								break;	
							case 4:
								WorldGen.KillWall(k, l);
								Framing.GetTileSafely(k, l).ClearTile();
								break;			
						}
					}
				}
			}			
			for (int y = 0; y < BlocksArray.GetLength(0); y++) 
			{
				for (int x = 0; x < BlocksArray.GetLength(1); x++)
				 {
					int k = i - 3 + x;
					int l = j - 6 + y;
					if (WorldGen.InWorld(k, l, 30)){
						Tile tile = Framing.GetTileSafely(k, l);
						switch (BlocksArray[y, x]) {
							case 0:
								break;
							case 1:
								Framing.GetTileSafely(k, l).ClearTile();
								break;	
							case 2:
								Framing.GetTileSafely(k, l).ClearTile();
								break;		
						}
					}
				}
			}			
			for (int y = 0; y < BlocksArray.GetLength(0); y++) 
			{
				for (int x = 0; x < BlocksArray.GetLength(1); x++)
				 {
					int k = i - 3 + x;
					int l = j - 6 + y;
					if (WorldGen.InWorld(k, l, 30)){
						Tile tile = Framing.GetTileSafely(k, l);
						switch (BlocksArray[y, x]) {
							case 0:
								break;
							case 1:
								WorldGen.PlaceTile(k, l, mod.TileType("GardenGrass"));
								tile.active(true);
								break;	
							case 2:
								WorldGen.PlaceTile(k, l, mod.TileType("GardenDirt"));
								tile.active(true);
								break;		
						}
					}
				}
			}
			for (int y = 0; y < WallsArray.GetLength(0); y++) 
			{
				for (int x = 0; x < WallsArray.GetLength(1); x++)
				 {
					int k = i - 3 + x;
					int l = j - 6 + y;
					if (WorldGen.InWorld(k, l, 30)){
						Tile tile = Framing.GetTileSafely(k, l);
						switch (WallsArray[y, x]) {
							case 0:
								break;
							case 1:
								WorldGen.PlaceWall(k, l, 63);
								break;	
							case 2:
								WorldGen.PlaceWall(k, l, mod.TileType("GardenWall"));
								break;		
						}
					}
				}
			}
		}
		public void GenerateHideout()
		{
			
			int[,] HideoutShape = new int[,]
			{
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,2,0,0,0,2,2,0,2,1,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,1,2,2,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,2,2,2,0,0,0,0,0,0,0,0,1,2,2,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,0,1,1,1,2,0,0,0,0,1,1,1,0,0,0,0,0},
				{0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,1,0,0,0,0,0},
				{0,0,0,0,0,0,0,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,0,1,1,0,0,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0},
			};
			int[,] HideoutWalls = new int[,]
			{
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,1,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,0,2,2,2,1,1,2,2,1,1,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,2,2,2,0,0,0,1,2,2,1,1,2,2,1,1,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,2,2,2,2,2,2,2,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,2,0,2,2,1,1,0,1,1,2,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,2,2,0,0,0,1,1,0,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,2,2,2,2,0,0,0,2,0,0,0,1,1,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,1,1,0,0,0,0,2,0,0,0,0,0,1,1,1,2,0,1,1,1,1,1,1,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,1,1,1,0,0,0,0,0,0,1,1,0,0,0,0,0,0,0,0,0,1,1,1,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0},
				{0,0,0,0,0,0,0,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,0,1,1,0,0,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0},
			};
			int[,] HideoutLoot = new int[,]
			{
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,2,0,0,0,2,2,0,2,1,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,1,2,2,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,2,2,2,0,0,0,0,0,0,0,0,1,2,2,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,2,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,3,0,0,0,0,0,0,0,0,0,0,0,4,0,2,0,0,0,0,0,3,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,3,0,1,1,0,6,0,6,0,0,5,0,0,0,1,1,1,2,0,6,0,6,1,1,1,0,0,0,0,0},
				{0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,1,0,0,0,0,0},
				{0,0,0,0,0,0,0,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,0,0},
				{0,0,0,0,0,0,0,0,0,0,0,0,0,1,1,1,1,0,1,1,0,0,1,1,1,1,1,0,0,0,0,0,0,0,0,0,0},
			};
			bool placed = false;
			while (!placed)
			{
				// Select a place in the first 6th of the world
				int hideoutX = (Main.rand.Next(Main.maxTilesX /6, Main.maxTilesX/6*5)); // from 50 since there's a unaccessible area at the world's borders
				// 50% of choosing the last 6th of the world
				if (WorldGen.genRand.NextBool())
				{
					hideoutX = Main.maxTilesX - hideoutX;
				}
				int hideoutY = 0;
				// We go down until we hit a solid tile or go under the world's surface
				while (!WorldGen.SolidTile(hideoutX, hideoutY) && hideoutY <= Main.worldSurface)
				{
					hideoutY++;
				}
				// If we went under the world's surface, try again
				if (hideoutY > Main.worldSurface)
				{
					continue;
				}
				Tile tile = Main.tile[hideoutX, hideoutY];
				// If the type of the tile we are placing the hideout on doesn't match what we want, try again
				if (tile.type != TileID.Dirt && tile.type != TileID.Grass && tile.type != TileID.Stone)
				{
					continue;
				}
				Tile treeCheck = Framing.GetTileSafely(hideoutX, hideoutY);

				if (treeCheck.active())
				{
					if (treeCheck.type == TileID.Trees || treeCheck.type == TileID.PalmTree || treeCheck.type == TileID.MushroomTrees)
					{
						WorldGen.KillTile(hideoutX, hideoutY, false, false, false);
						WorldGen.KillTile(hideoutX -1, hideoutY-12, false, false, false);
						WorldGen.KillTile(hideoutX -2, hideoutY-12, false, false, false);
						WorldGen.KillTile(hideoutX -3, hideoutY-12, false, false, false);
						WorldGen.KillTile(hideoutX -4, hideoutY-12, false, false, false);
						WorldGen.KillTile(hideoutX -5, hideoutY-12, false, false, false);
						WorldGen.KillTile(hideoutX -6, hideoutY-12, false, false, false);
						WorldGen.KillTile(hideoutX -7, hideoutY-12, false, false, false);
						WorldGen.KillTile(hideoutX -8, hideoutY-12, false, false, false);
					}
				}
				// place the hideout
				PlaceHideout(hideoutX, hideoutY - 4, HideoutShape, HideoutWalls);
				placed = true;
			}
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

           /*   int genIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Micro Biomes"));
            tasks.Insert(genIndex + 1, new PassLegacy("Dirt Blob", delegate (GenerationProgress progress)
            {
                WorldGen.TileRunner(Main.spawnTileX, Main.spawnTileY - 46, 6, Main.rand.Next(1, 3), mod.TileType("GardenDirt"), true, 0f, 0f, true, true);
            }));*/


            int genMain = tasks.FindIndex(genpass => genpass.Name.Equals("Sunflowers"));
            
			tasks.Insert(genMain + 1, new PassLegacy("GardenBiome", 
				delegate (GenerationProgress progress)
			{

				//GenerateHideout();
				
			}));



        }

		public override void TileCountsAvailable(int[] tileCounts)
		{

			//now you don't gotta have 6 separate things for tilecount
			GardenTiles = tileCounts[mod.TileType("GardenGrass")];
		}


    }
}
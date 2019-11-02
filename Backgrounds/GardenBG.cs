using Terraria;
using Terraria.ModLoader;

namespace Gealach.Backgrounds
{
    public class GardenBG : ModSurfaceBgStyle
	{
        public override int ChooseFarTexture() => mod.GetBackgroundSlot("Backgrounds/Background_102");

        public override int ChooseMiddleTexture() => mod.GetBackgroundSlot("Backgrounds/Background_103");

        public override int ChooseCloseTexture(ref float scale, ref double parallax, ref float a, ref float b)
        {
            scale *= .6f;
            b -= 680;
            return mod.GetBackgroundSlot("Backgrounds/Background_104");
        }

        public override bool ChooseBgStyle() => !Main.gameMenu && Main.LocalPlayer.GetGPlayer().ZoneGarden;

        // Use this to keep far Backgrounds like the mountains.
        public override void ModifyFarFades(float[] fades, float transitionSpeed)
		{
			for (int i = 0; i < fades.Length; i++)
			{
				if (i == Slot)
				{
					fades[i] += transitionSpeed;
					if (fades[i] > 1f)
					{
						fades[i] = 1f;
					}
				}
				else
				{
					fades[i] -= transitionSpeed;
					if (fades[i] < 0f)
					{
						fades[i] = 0f;
					}
				}
			}
		}
	}
}
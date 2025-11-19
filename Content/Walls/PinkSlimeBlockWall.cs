using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Walls;

public class PinkSlimeBlockWall : ModWall
{
	public override void SetStaticDefaults()
	{
		Main.wallHouse[Type] = true;

		DustType = DustID.PinkSlime;

		AddMapEntry(new Color(132, 69, 105));
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = fail ? 3 : 10;
	}
}

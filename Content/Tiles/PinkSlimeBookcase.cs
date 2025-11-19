using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace PinkSlimeFurniture.Content.Tiles;

public class PinkSlimeBookcase : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileTable[Type] = true;
		Main.tileSolidTop[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileLavaDeath[Type] = true;
		Main.tileFrameImportant[Type] = true;
		TileID.Sets.IgnoredByNpcStepUp[Type] = true;

		DustType = -1;
		AdjTiles = [TileID.Bookcases];

		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4);
		TileObjectData.addTile(Type);

		AddMapEntry(new Color(191, 142, 111), Language.GetText("ItemName.Bookcase"));
	}
}

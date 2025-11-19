using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace PinkSlimeFurniture.Content.Tiles;

public class PinkSlimeBathtub : ModTile
{
	public override void SetStaticDefaults()
	{
		TileObjectData.newTile = new(); // this is the first tile to load

		Main.tileFrameImportant[Type] = true;
		Main.tileLavaDeath[Type] = true;

		DustType = -1;
		AdjTiles = [TileID.Bathtubs];

		TileObjectData.newTile.CopyFrom(TileObjectData.Style4x2);
		TileObjectData.addTile(Type);

		AddMapEntry(new Color(144, 148, 144), Language.GetText("ItemName.Bathtub"));
	}
}

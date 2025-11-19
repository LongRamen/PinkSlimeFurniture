using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace PinkSlimeFurniture.Content.Tiles;

public class PinkSlimeLantern : ModTile
{
	private Asset<Texture2D> flameTexture;

	public override void Load()
	{
		flameTexture = ModContent.Request<Texture2D>(Texture + "_Flame", AssetRequestMode.ImmediateLoad);
	}

	public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[Type] = true;
		Main.tileLavaDeath[Type] = true;
		Main.tileLighted[Type] = true;
		TileID.Sets.MultiTileSway[Type] = true;
		TileID.Sets.IsAMechanism[Type] = true;

		AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);

		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x2Top);
		TileObjectData.newTile.AnchorTop = new AnchorData(AnchorType.SolidTile | AnchorType.SolidSide | AnchorType.SolidBottom | AnchorType.PlanterBox, TileObjectData.newTile.Width, 0);
		TileObjectData.newTile.DrawYOffset = -2;
		TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
		TileObjectData.newAlternate.AnchorTop = new AnchorData(AnchorType.Platform, 1, 0);
		TileObjectData.newAlternate.DrawYOffset = -10;
		TileObjectData.addAlternate(0);
		TileObjectData.addTile(Type);

		AddMapEntry(new Color(251, 235, 127), Language.GetText("MapObject.Lantern"));

		DustType = -1;
		AdjTiles = [TileID.HangingLanterns];
	}

	public override void HitWire(int i, int j)
	{
		Tile tile = Main.tile[i, j];
		int topX = i;
		int topY = j - (tile.TileFrameY % 36) / 18;

		short frameAdjustment = (short)(tile.TileFrameY >= 36 ? -36 : 36);

		int x = topX;
		for (int y = topY; y < topY + 2; y++)
		{
			Main.tile[x, y].TileFrameY += frameAdjustment;
			Wiring.SkipWire(x, y);
		}

		if (Main.netMode != NetmodeID.SinglePlayer)
		{
			NetMessage.SendTileSquare(-1, topX, topY, 1, 2);
		}
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		if (Main.tile[i, j].TileFrameY >= 36)
		{
			return;
		}

		r = PinkSlimeFurniture.LightR;
		g = PinkSlimeFurniture.LightG;
		b = PinkSlimeFurniture.LightB;
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
	{
		Tile tile = Main.tile[i, j];
		if (TileObjectData.IsTopLeft(tile))
		{
			Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.MultiTileVine);
		}
		
		return false; // don't draw default tile
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		offsetY += 2;
		return;
	}

	public override void AdjustMultiTileVineParameters(int i, int j, ref float? overrideWindCycle, ref float windPushPowerX, ref float windPushPowerY, ref bool dontRotateTopTiles, ref float totalWindMultiplier, ref Texture2D glowTexture, ref Color glowColor)
	{
		overrideWindCycle = 0f;
		windPushPowerY = 0;
	}

	public override void GetTileFlameData(int i, int j, ref TileDrawing.TileFlameData tileFlameData)
	{
		ulong flameSeed = Main.TileFrameSeed ^ (ulong)(((long)i << 32) | (uint)j);

		tileFlameData.flameTexture = flameTexture.Value;
		tileFlameData.flameSeed = flameSeed;

		tileFlameData.flameCount = 7;
		tileFlameData.flameColor = PinkSlimeFurniture.FlameColor;
		tileFlameData.flameRangeXMin = -10;
		tileFlameData.flameRangeXMax = 11;
		tileFlameData.flameRangeYMin = -10;
		tileFlameData.flameRangeYMax = 1;
		tileFlameData.flameRangeMultX = 0.15f;
		tileFlameData.flameRangeMultY = 0.35f;
	}
}
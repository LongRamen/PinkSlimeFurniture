using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace PinkSlimeFurniture.Content.Tiles;

public class PinkSlimeLamp : ModTile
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
		TileID.Sets.IsAMechanism[Type] = true;

		AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);

		TileObjectData.newTile.CopyFrom(TileObjectData.Style1xX);
		TileObjectData.newTile.Height = 3;
		TileObjectData.newTile.Origin = new Point16(0, 2);
		TileObjectData.newTile.LavaDeath = true;
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.addTile(Type);

		AddMapEntry(new Color(253, 221, 3), Language.GetText("MapObject.FloorLamp"));

		DustType = -1;
		AdjTiles = [TileID.Lamps];
	}

	public override void HitWire(int i, int j)
	{
		Tile tile = Main.tile[i, j];
		int topX = i;
		int topY = j - tile.TileFrameY / 18;

		short frameAdjustment = (short)(tile.TileFrameX >= 18 ? -18 : 18);

		int x = topX;
		for (int y = topY; y < topY + 3; y++)
		{
			Main.tile[x, y].TileFrameX += frameAdjustment;
			Wiring.SkipWire(x, y);
		}

		if (Main.netMode != NetmodeID.SinglePlayer)
		{
			NetMessage.SendTileSquare(-1, topX, topY, 1, 3);
		}
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		if (Main.tile[i, j].TileFrameX >= 18)
		{
			return;
		}

		r = PinkSlimeFurniture.LightR;
		g = PinkSlimeFurniture.LightG;
		b = PinkSlimeFurniture.LightB;
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		Tile tile = Main.tile[i, j];
		if (tile.TileFrameX != 0 || tile.TileFrameY != 0 || !TileDrawing.IsVisible(tile)) return;

		Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange, Main.offScreenRange);

		Vector2 pos = new(
			(i * 16) - Main.screenPosition.X,
			(j * 16) - Main.screenPosition.Y + TileObjectData.GetTileData(tile).DrawYOffset
		);

		Vector2 drawPos = pos + zero;

		ulong flameSeed = Main.TileFrameSeed ^ (ulong)(((long)i << 32) | (uint)j);

		int flameCount = 7;
		Color flameColor = PinkSlimeFurniture.FlameColor;
		int flameRangeXMin = -10;
		int flameRangeXMax = 11;
		int flameRangeYMin = -10;
		int flameRangeYMax = 1;
		float flameRangeMultX = 0.15f;
		float flameRangeMultY = 0.35f;

		for (int k = 0; k < flameCount; k++)
		{
			Vector2 shake = new(
				Utils.RandomInt(ref flameSeed, flameRangeXMin, flameRangeXMax) * flameRangeMultX,
				Utils.RandomInt(ref flameSeed, flameRangeYMin, flameRangeYMax) * flameRangeMultY
			);

			spriteBatch.Draw(
				flameTexture.Value,
				drawPos + shake,
				new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, 16),
				flameColor,
				0,
				new Vector2(0, 0),
				1f,
				SpriteEffects.None,
				0f
			);
		}
	}
}
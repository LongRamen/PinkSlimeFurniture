using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace PinkSlimeFurniture.Content.Tiles;

public class TrappedPinkSlimeChest : ModTile
{
	private static int AnimationType;

	public override void SetStaticDefaults()
	{
		Main.tileSpelunker[Type] = true;
		Main.tileFrameImportant[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileOreFinderPriority[Type] = 500;
		TileID.Sets.HasOutlines[Type] = true;
		TileID.Sets.DisableSmartCursor[Type] = true;
		TileID.Sets.AvoidedByNPCs[Type] = true;
		TileID.Sets.InteractibleByNPCs[Type] = true;
		TileID.Sets.FriendlyFairyCanLureTo[Type] = false;
		TileID.Sets.GeneralPlacementTiles[Type] = true;

		DustType = -1;
		AdjTiles = [TileID.FakeContainers];

		AddMapEntry(new Color(174, 129, 92), Language.GetText("Mods.PinkSlimeFurniture.Items.PinkSlimeChest.DisplayName"));

		TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
		TileObjectData.newTile.Origin = new Point16(0, 1);
		TileObjectData.newTile.CoordinateHeights = [16, 18];
		
		TileObjectData.newTile.AnchorInvalidTiles = [
			TileID.MagicalIceBlock,
			TileID.Boulder,
			TileID.BouncyBoulder,
			TileID.LifeCrystalBoulder,
			TileID.RollingCactus
		];

		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
		TileObjectData.addTile(Type);

		AnimationType = Animation.RegisterTemporaryAnimation(frameRate: 6, frames: [1, 2, 2, 2, 1]);
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override bool RightClick(int i, int j)
	{
		Tile tile = Main.tile[i, j];

		int left = i - tile.TileFrameX / 18;
		int top = j - (tile.TileFrameY % 38) / 18;

		Wiring.TripWire(left, top, 2, 2);

		SoundEngine.PlaySound(SoundID.Mech);

		Animation.NewTemporaryAnimation(AnimationType, Type, left, top);

		//Player player = Main.LocalPlayer;
		//player.TileInteractionsCheck(left - 2, top);

		return true;
	}

	public override void AnimateIndividualTile(int type, int i, int j, ref int frameXOffset, ref int frameYOffset)
	{
		Tile tile = Main.tile[i, j];

		int left = i - tile.TileFrameX / 18;
		int top = j - (tile.TileFrameY % 38) / 18;

		int frameHeight = 38;

		if (Animation.GetTemporaryFrame(left, top, out int frameData))
		{
			frameYOffset = frameHeight * frameData;
		}
	}

	public override void MouseOver(int i, int j)
	{
		Player player = Main.LocalPlayer;

		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
		player.cursorItemIconID = ModContent.ItemType<Items.PinkSlimeChest>();
	}
}
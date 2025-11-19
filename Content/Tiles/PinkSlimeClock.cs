using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using TwentyFourHourWatch;

namespace PinkSlimeFurniture.Content.Tiles;

public class PinkSlimeClock : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileLavaDeath[Type] = true;
		TileID.Sets.HasOutlines[Type] = true;
		TileID.Sets.DisableSmartCursor[Type] = true;
		TileID.Sets.Clock[Type] = true;

		DustType = -1;
		AdjTiles = [TileID.GrandfatherClocks];

		TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
		TileObjectData.newTile.Origin = new Point16(0, 4);
		TileObjectData.newTile.Height = 5;
		TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16, 16];
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.addTile(Type);

		AddMapEntry(new Color(191, 142, 111), Language.GetText("ItemName.GrandfatherClock"));
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	[JITWhenModsEnabled("TwentyFourHourWatch")]
	private static bool TwentyFourHour => ModContent.GetInstance<TwentyFourHourWatchConfig>().ModifyGrandfatherClocks;

	public override bool RightClick(int x, int y)
	{
		if (ModLoader.HasMod("TwentyFourHourWatch") && TwentyFourHour)
		{
			// Code from 24-Hour Watch v1.0.1 by Andrio Celos
			// https://steamcommunity.com/sharedfiles/filedetails/?id=2963539481

			int clockTime = ((int)Main.time + (Main.dayTime ? 16200 : 70200)) % 86400;
			int hour = clockTime / 3600;
			int minute = clockTime / 60 % 60;

			switch (Main.player[Main.myPlayer].accWatch)
			{
				case 1: minute = 0; break;
				case 2: minute = minute >= 30 ? 30 : 0; break;
			}

			Main.NewText(Language.GetTextValue("Game.Time", $"{hour:00}:{minute:00}"), 255, 240, 20);
		}
		else
		{
			// Vanilla code (refactored)

			double time = Main.time;
			if (!Main.dayTime) time += 54000.0;

			time = (time / 86400.0 * 24.0) - 19.5;
			
			if (time < 0.0)
				time += 24.0;

			string AMorPM = Language.GetTextValue(time >= 12.0 ? "GameUI.TimePastMorning" : "GameUI.TimeAtMorning");

			int hour = (int)time;
			double minute = (int)((time - hour) * 60.0);
			string minuteText = minute.ToString();

			if (minute < 10.0)
				minuteText = "0" + minuteText;

			if (hour > 12)
				hour -= 12;

			if (hour == 0)
				hour = 12;

			Main.NewText(Language.GetTextValue("Game.Time", hour + ":" + minuteText + " " + AMorPM), 255, 240, 20);
		}

		return true;
	}

	public override void MouseOver(int i, int j)
	{
		Player player = Main.LocalPlayer;

		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
		player.cursorItemIconID = ModContent.ItemType<Items.PinkSlimeClock>();
	}
}
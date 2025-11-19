using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace PinkSlimeFurniture;

public class PinkSlimeFurniture : Mod
{
	public static Color FlameColor { get; private set; } = new(127, 52, 97, 0);

	private static Color LightColor = new(255, 127, 203);
	public static float LightR { get; private set; } = LightColor.R / 255f;
	public static float LightG { get; private set; } = LightColor.G / 255f;
	public static float LightB { get; private set; } = LightColor.B / 255f;
}
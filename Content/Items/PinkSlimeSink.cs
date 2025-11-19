using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Items;

public class PinkSlimeSink : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.SlimeSink);

		Item.createTile = ModContent.TileType<Tiles.PinkSlimeSink>();
		Item.placeStyle = 0;
	}

	public override void AddRecipes()
	{
		CreateRecipe()
			.AddIngredient(ItemID.PinkSlimeBlock, 6)
			.AddIngredient(ItemID.WaterBucket)
			.AddTile(TileID.Solidifier)
            .SortAfterFirstRecipesOf(ModContent.ItemType<PinkSlimePiano>())
            .Register();
	}
}
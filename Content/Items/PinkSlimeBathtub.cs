using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Items;

public class PinkSlimeBathtub : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.SlimeBathtub);

		Item.createTile = ModContent.TileType<Tiles.PinkSlimeBathtub>();
		Item.placeStyle = 0;
	}

	public override void AddRecipes()
	{
		CreateRecipe()
			.AddIngredient(ItemID.PinkSlimeBlock, 14)
			.AddTile(TileID.Solidifier)
			.SortAfterFirstRecipesOf(ItemID.SlimeWorkBench)
			.Register();
	}
}
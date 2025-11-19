using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Items;

public class PinkSlimeLamp : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.SlimeLamp);

		Item.createTile = ModContent.TileType<Tiles.PinkSlimeLamp>();
		Item.placeStyle = 0;
	}

	public override void AddRecipes()
	{
		CreateRecipe()
            .AddIngredient(ItemID.Torch)
            .AddIngredient(ItemID.PinkSlimeBlock, 3)
			.AddTile(TileID.Solidifier)
            .SortAfterFirstRecipesOf(ModContent.ItemType<PinkSlimeDresser>())
            .Register();
	}
}
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Items;

public class PinkSlimePiano : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.SlimePiano);

		Item.createTile = ModContent.TileType<Tiles.PinkSlimePiano>();
		Item.placeStyle = 0;
	}

	public override void AddRecipes()
	{
		CreateRecipe()
            .AddIngredient(ItemID.Bone, 4)
            .AddIngredient(ItemID.PinkSlimeBlock, 15)
			.AddIngredient(ItemID.Book)
			.AddTile(TileID.Solidifier)
            .SortAfterFirstRecipesOf(ModContent.ItemType<PinkSlimeLantern>())
            .Register();
	}
}
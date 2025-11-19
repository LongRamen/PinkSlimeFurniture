using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Items;

public class PinkSlimeTable : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.SlimeTable);

		Item.createTile = ModContent.TileType<Tiles.PinkSlimeTable>();
		Item.placeStyle = 0;
	}

	public override void AddRecipes()
	{
		CreateRecipe()
			.AddIngredient(ItemID.PinkSlimeBlock, 8)
			.AddTile(TileID.Solidifier)
            .SortAfterFirstRecipesOf(ModContent.ItemType<PinkSlimeSofa>())
            .Register();
	}
}
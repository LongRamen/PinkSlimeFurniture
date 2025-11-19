using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Items;

public class PinkSlimeChandelier : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.SlimeChandelier);

		Item.createTile = ModContent.TileType<Tiles.PinkSlimeChandelier>();
		Item.placeStyle = 0;
	}

	public override void AddRecipes()
	{
		CreateRecipe()
			.AddIngredient(ItemID.PinkSlimeBlock, 4)
			.AddIngredient(ItemID.Torch, 4)
			.AddIngredient(ItemID.Chain)
			.AddTile(TileID.Solidifier)
            .SortAfterFirstRecipesOf(ModContent.ItemType<PinkSlimeChair>())
            .Register();
	}
}
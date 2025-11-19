using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Items;

public class TrappedPinkSlimeChest : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.Fake_SlimeChest);

		Item.createTile = ModContent.TileType<Tiles.TrappedPinkSlimeChest>();
		Item.placeStyle = 0;
	}

	public override void AddRecipes()
	{
		CreateRecipe()
			.AddIngredient(ModContent.ItemType<PinkSlimeChest>())
			.AddIngredient(ItemID.Wire, 10)
			.AddTile(TileID.HeavyWorkBench)
			.SortAfterFirstRecipesOf(ItemID.Fake_SlimeChest)
			.Register();
	}
}
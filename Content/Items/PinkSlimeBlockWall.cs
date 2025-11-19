using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Items;

public class PinkSlimeBlockWall : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 400;
	}

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.SlimeBlockWall);

		Item.createWall = ModContent.WallType<Walls.PinkSlimeBlockWall>();
	}

	public override void AddRecipes()
    {
        Recipe wallRecipe = CreateRecipe(4)
            .AddIngredient(ItemID.PinkSlimeBlock)
            .AddTile(TileID.WorkBenches)
			.SortAfterFirstRecipesOf(ItemID.PinkSlimeBlock)
            .Register();

        Recipe.Create(ItemID.PinkSlimeBlock)
			.AddIngredient(Type, 4)
			.AddTile(TileID.WorkBenches)
			.DisableDecraft()
			.SortAfter(wallRecipe)
			.Register();
	}
}
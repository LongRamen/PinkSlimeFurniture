using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace PinkSlimeFurniture.Content.Items;

public class PinkSlimePlatform : ModItem
{
	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 200;
	}

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.SlimePlatform);

		Item.createTile = ModContent.TileType<Tiles.PinkSlimePlatform>();
		Item.placeStyle = 0;
	}

	public override void AddRecipes()
    {
        Recipe platformRecipe = CreateRecipe(2)
            .AddIngredient(ItemID.PinkSlimeBlock)
			.SortAfter(Main.recipe.First(recipe => recipe.createItem.type == ItemID.SlimeBlock && recipe.HasIngredient(ItemID.SlimePlatform)))
            .Register();

		Recipe.Create(ItemID.PinkSlimeBlock)
			.AddIngredient(Type, 2)
			.DisableDecraft()
			.SortAfter(platformRecipe)
			.Register();
	}
}
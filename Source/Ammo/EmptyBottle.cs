using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Rehydrated.Ammo;

public class EmptyBottle : ModItem
{
    public override string Texture => Assets.Sprites.Ammo.empty_bottle;

    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 25;
    }

    public override void SetDefaults()
    {
        Item.width = 14;
        Item.height = 28;
        Item.maxStack = Item.CommonMaxStack;
    }

    public override void AddRecipes()
    {
        CreateRecipe(25)
            .AddIngredient(ItemID.Glass, 1)
            .AddTile(TileID.Furnaces)
            .Register();
    }
}
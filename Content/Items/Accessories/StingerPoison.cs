using Terraria;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;
using TheOldGreyMod.Common.Players;

namespace TheOldGreyMod.Content.Items.Accessories
{
    public class StingerPoison : ModItem
    {
        public override void SetDefaults()
        {
            Item.accessory = true;
            Item.value = Item.buyPrice(gold: 5);
            Item.rare = ItemRarityID.Pink;

            Item.material = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<StingerPoisonPlayer>().StingerPoisonEquipped = true;
        }

        public override void AddRecipes()
        {
            //Two recipes for methods of creation
            Recipe recipe1 = CreateRecipe();
                recipe1.AddIngredient(ItemID.Stinger, 4);
                recipe1.AddIngredient(ItemID.BottledWater, 1);
                recipe1.AddTile(TileID.Bottles);
                recipe1.Register();

            Recipe recipe2 = CreateRecipe();
                recipe2.AddIngredient(ItemID.Stinger, 4);
                recipe2.AddIngredient(ItemID.BottledWater, 1);
                recipe2.AddTile(TileID.AlchemyTable);
                recipe2.Register();

        }
    }
}
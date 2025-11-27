using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheOldGreyMod.Common.Players;

namespace TheOldGreyMod.Content.Items.Accessories
{
    public class ShadowflameFlask : ModItem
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
            player.GetModPlayer<ShadowflameFlaskPlayer>().ShadowflameFlaskEquipped = true;
        }
        //
        // TODO: Add item drop to Hardmode Goblin Army to replace Shadowflame Hexdoll in recipe here.
        //

        public override void AddRecipes()
        {
            //Two recipes for methods of creation
            Recipe recipe1 = CreateRecipe();
            recipe1.AddIngredient(ItemID.SpikyBall, 50);
            recipe1.AddIngredient(ItemID.BottledWater, 1);
            recipe1.AddIngredient(ItemID.ShadowFlameHexDoll, 1);
            recipe1.AddTile(TileID.Bottles);
            recipe1.Register();

            Recipe recipe2 = CreateRecipe();
            recipe2.AddIngredient(ItemID.SpikyBall, 50);
            recipe2.AddIngredient(ItemID.BottledWater, 1);
            recipe2.AddIngredient(ItemID.ShadowFlameHexDoll, 1);
            recipe2.AddTile(TileID.AlchemyTable);
            recipe2.Register();

        }
    }
}

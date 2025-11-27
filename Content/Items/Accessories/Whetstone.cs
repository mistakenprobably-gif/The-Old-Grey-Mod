using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheOldGreyMod.Content.Items.Accessories
{
    public class Whetstone : GreyAccessoryBase
    {

        public override void SetDefaults()
        {
            Item.accessory = true;
            Item.width = 40;
            Item.height = 40;
            Item.rare = Terraria.ID.ItemRarityID.Blue;
            Item.value = Item.buyPrice(silver: 50);

            Item.material = true;

        }

        public override void ApplyGreyAccessoryEffects(Player player)
        {
            player.GetDamage(DamageClass.Melee).Flat += 5f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Marble, 10)
                .AddTile(TileID.WorkBenches)
                .Register();

        }
    }
}

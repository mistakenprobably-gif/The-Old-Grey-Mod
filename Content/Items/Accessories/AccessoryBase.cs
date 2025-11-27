using Terraria;
using Terraria.ModLoader;

namespace TheOldGreyMod.Content.Items.Accessories
{
    public abstract class GreyAccessoryBase : ModItem
    {
        // Apply the accessory's effects when equipped
        public abstract void ApplyGreyAccessoryEffects(Player player);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            ApplyGreyAccessoryEffects(player);
        }
    }
}
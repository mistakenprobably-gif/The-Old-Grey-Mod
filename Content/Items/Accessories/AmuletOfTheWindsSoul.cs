using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria.GameContent.ItemDropRules;
using TheOldGreyMod.Common.ItemDropRules.DropConditions;

namespace TheOldGreyMod.Content.Items.Accessories
{
    public class AmuletOfTheWindsSoul : GreyAccessoryBase
    {

        public override void SetDefaults()
        {
            Item.accessory = true;
            Item.width = 40;
            Item.height = 40;
            Item.rare = ItemRarityID.Orange;
            Item.value = Item.buyPrice(gold: 2);
        }


        public override void ApplyGreyAccessoryEffects(Player player)
        {
            player.GetModPlayer<WindSoulPlayer>().restoreWingTimeOnMelee = true;
        }
    }

    // ---------------------------------------------------------
    //                      ModPlayer
    // ---------------------------------------------------------
    public class WindSoulPlayer : ModPlayer
    {
        public bool restoreWingTimeOnMelee;

        public override void ResetEffects()
        {
            restoreWingTimeOnMelee = false;
        }

        private void RestoreFlightTime()
        {
            if (Player.wingTimeMax > 0)
            {
                Player.wingTime = MathHelper.Clamp(Player.wingTime + 10, 0, Player.wingTimeMax);
            }
        }
        public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (restoreWingTimeOnMelee && item.DamageType == DamageClass.Melee)
            {
                RestoreFlightTime();
            }
        }
        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (restoreWingTimeOnMelee && proj.DamageType == DamageClass.Melee)
            {
                RestoreFlightTime();
            }
        }
    }
}
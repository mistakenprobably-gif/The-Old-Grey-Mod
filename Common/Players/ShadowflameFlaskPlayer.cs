using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheOldGreyMod.Content.Items.Weapons;

namespace TheOldGreyMod.Common.Players
{
    public class ShadowflameFlaskPlayer : ModPlayer
    {
        public bool ShadowflameFlaskEquipped;

        public override void ResetEffects()
        {
            ShadowflameFlaskEquipped = false;
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!ShadowflameFlaskEquipped)
                return;

            if (proj.DamageType != DamageClass.Melee || proj.owner != Player.whoAmI)
                return;

            int held = Player.HeldItem.type;

            bool usingAllowedWeapon =
                   held == ModContent.ItemType<OldSword>();

            if (usingAllowedWeapon)
            {
                target.AddBuff(BuffID.ShadowFlame, 300);
            }
        }
    }
}

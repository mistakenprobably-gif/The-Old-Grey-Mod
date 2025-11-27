using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheOldGreyMod.Content.Items.Weapons;

namespace TheOldGreyMod.Common.Players
{
    public class StingerPoisonPlayer : ModPlayer
    {
        public bool StingerPoisonEquipped;

        public override void ResetEffects()
        {
            StingerPoisonEquipped = false;
        }

        public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!StingerPoisonEquipped)
                return;

            if (proj.DamageType != DamageClass.Melee || proj.owner != Player.whoAmI)
                return;

            int held = Player.HeldItem.type;

            bool usingAllowedWeapon =
                   held == ModContent.ItemType<OldSword>();

            if (usingAllowedWeapon)
            {
                target.AddBuff(BuffID.Poisoned, 300);
            }
        }
    }
}
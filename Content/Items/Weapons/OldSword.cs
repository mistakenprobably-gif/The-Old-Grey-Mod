using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Creative;
using TheOldGreyMod.Content.Projectiles.Weapons;
using TheOldGreyMod.Content.Items.Materials;
using Terraria.ModLoader.Exceptions;

namespace TheOldGreyMod.Content.Items.Weapons
{
    internal class OldSword : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {

            //Use and Anim Style
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.shootSpeed = 0f;
            Item.noMelee = true; 
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.autoReuse = true;
            Item.noUseGraphic = true;

            //Damage Values
            Item.DamageType = DamageClass.Melee;
            Item.damage = 35;
            Item.knockBack = 2f;
            Item.crit = 5;

            //Misc
            Item.value = Item.buyPrice(gold: 10);
            Item.rare = ItemRarityID.Expert;

            //Sound
            Item.UseSound = SoundID.Item1;

            //Projectile
            Item.shoot = ModContent.ProjectileType<OldBladeSwing>();
            Item.channel = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<AncientIronLump>(), 1)
                .AddIngredient(ItemID.Wood, 20)
                .AddTile(TileID.Anvils)
                .Register();
                
        }
    }
}

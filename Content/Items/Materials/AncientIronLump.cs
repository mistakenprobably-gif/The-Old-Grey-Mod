using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TheOldGreyMod.Content.Items.Materials;

namespace TheOldGreyMod.Content.Items.Materials
{
    public class AncientIronLump : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 22;
            Item.maxStack = 1;
            Item.value = Item.sellPrice(copper: 0);
            Item.rare = ItemRarityID.Green;


            Item.material = true;
        }
    }
}
namespace TheOldGreyMod.Content.Items.Materials
{
    public class MyGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.EyeofCthulhu)
            {
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AncientIronLump>(), 1));
            }
        }
    }
}
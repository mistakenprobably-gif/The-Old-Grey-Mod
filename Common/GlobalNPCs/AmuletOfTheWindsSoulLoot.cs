using TheOldGreyMod.Common.ItemDropRules.DropConditions;
using TheOldGreyMod.Content.Items;
using System.Linq;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TheOldGreyMod.Content.Items.Accessories;


namespace TheOldGreyMod.Common.GlobalNPCs
{
    public class HarpyGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.Harpy)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new EyeDropCondition(), ModContent.ItemType<AmuletOfTheWindsSoul>(), chanceDenominator: 5));
            }
        }
    }
}

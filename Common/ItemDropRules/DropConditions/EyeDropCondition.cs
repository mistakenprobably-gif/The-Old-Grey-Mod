using Terraria.GameContent.ItemDropRules;
using Terraria;
using Terraria.Localization;


namespace TheOldGreyMod.Common.ItemDropRules.DropConditions
{
    public class EyeDropCondition : IItemDropRuleCondition
    {
        private static LocalizedText Description;

        public EyeDropCondition()
        {
            Description ??= Language.GetOrRegister("Mods.TheOldGreyMod.DropConditions.EyeDropCondition");
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            return NPC.downedBoss1;
        }

        public bool CanShowItemDropInUI()
        {
            return true;
        }

        public string GetConditionDescription()
        {
            return Description.Value;
        }
    }
}

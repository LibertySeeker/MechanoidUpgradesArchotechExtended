using System.Collections.Generic;
using System.Xml;
using Verse;

namespace ArchotechSalvage
{
    /// <summary>All settings of the salvage change. They are in Defs/FragmentSalvage.xml.</summary>
    public class FragmentSalvageDef : Def
    {
        public ThingDef fragment;
        public List<RecipeDef> recipes = new List<RecipeDef>();
        public float fullEfficiency = 1.25f;
        public float fullEfficiencyWithExpertise = 2.25f;
        public string expertiseMod = "vanillaexpanded.skills";
        public float difficultyPerTier = 0.5f;
        public int guaranteedSkill = 10;
        public int guaranteedFragments = 1;
        public int maxTier = 5;
        public List<NameTier> researchTiers = new List<NameTier>();
        public List<NameTier> weightClassTiers = new List<NameTier>();
        public List<NameTier> mechTiers = new List<NameTier>();
    }

    /// <summary>Written as &lt;Name&gt;tier&lt;/Name&gt;. The name is plain text, so a missing mod gives no error.</summary>
    public class NameTier
    {
        public string name;
        public int tier;

        public void LoadDataFromXmlCustom(XmlNode xmlRoot)
        {
            name = xmlRoot.Name;
            tier = ParseHelper.FromString<int>(xmlRoot.InnerText);
        }
    }
}

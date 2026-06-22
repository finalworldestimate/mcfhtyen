using System.Collections.Generic;
using System.Xml;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.CreateMyWarband.Uitls;

public class CreateMyWarbandBaseUitls
{
	[HarmonyPatch(typeof(CharacterObject), "Deserialize")]
	internal class HarmonyDeserialize
	{
		public static bool Prefix(CharacterObject __instance, ref MBObjectManager objectManager, ref XmlNode node)
		{
			CharacterObjectNode.Add(__instance, node);
			return true;
		}
	}

	public static XmlNode node2;

	public static Dictionary<CharacterObject, XmlNode> CharacterObjectNode = new Dictionary<CharacterObject, XmlNode>();
}

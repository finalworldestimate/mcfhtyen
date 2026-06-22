using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace BaseOverhaul.HarmonyChanges;

[HarmonyPatch(typeof(Module))]
public static class HarmonyActionSets
{
	[HarmonyPrefix]
	[HarmonyPatch("CreateProcessedActionSetsXMLForNative")]
	public static bool ActionSetsPrefix(ref string __result)
	{
		List<string> list = default(List<string>);
		XmlDocument mergedXmlForNative = MBObjectManager.GetMergedXmlForNative("sika_action_sets", ref list);
		XDocument xDocument = MBObjectManager.ToXDocument(mergedXmlForNative);
		for (int i = 0; i < xDocument.Descendants("action_set").Count(); i++)
		{
			for (int j = i + 1; j < xDocument.Descendants("action_set").Count(); j++)
			{
				if (xDocument.Descendants("action_set").ElementAt(i).FirstAttribute.ToString() == xDocument.Descendants("action_set").ElementAt(j).FirstAttribute.ToString())
				{
					xDocument.Descendants("action_set").ElementAt(i).Add(xDocument.Descendants("action_set").ElementAt(j).Descendants());
					xDocument.Descendants("action_set").ElementAt(j).Remove();
					j--;
				}
			}
		}
		mergedXmlForNative = MBObjectManager.ToXmlDocument(xDocument);
		StringWriter stringWriter = new StringWriter();
		XmlTextWriter w = new XmlTextWriter(stringWriter);
		mergedXmlForNative.WriteTo(w);
		__result = stringWriter.ToString();
		return false;
	}
}

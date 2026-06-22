using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using HarmonyLib;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace BaseOverhaul.HarmonyChanges;

[HarmonyPatch(typeof(Module))]
public static class HarmonySikaSkin
{
	[HarmonyPrefix]
	[HarmonyPatch("CreateProcessedSkinsXMLForNative")]
	public static bool ActionSetsPrefix(out string baseSkinsXmlPath, ref string __result)
	{
		List<string> source = default(List<string>);
		XmlNode mergedXmlForNative = MBObjectManager.GetMergedXmlForNative("sika_skins_change", ref source);
		StringWriter stringWriter = new StringWriter();
		XmlTextWriter w = new XmlTextWriter(stringWriter);
		mergedXmlForNative.WriteTo(w);
		baseSkinsXmlPath = source.First();
		__result = stringWriter.ToString();
		return false;
	}
}

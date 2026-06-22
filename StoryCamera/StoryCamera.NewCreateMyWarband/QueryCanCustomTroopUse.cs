using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using TaleWorlds.Core;
using TaleWorlds.ModuleManager;
using TaleWorlds.ObjectSystem;

namespace StoryCamera.NewCreateMyWarband;

internal static class QueryCanCustomTroopUse
{
	private static XmlDocument xmlDocument = null;

	private static XDocument xdocument = null;

	private static List<XElement> xElements = null;

	private static Dictionary<string, XElement> xElementDictionary = new Dictionary<string, XElement>();

	public static bool CanCustomTroopUse(ItemObject itemObject)
	{
		if (xmlDocument == null)
		{
			xmlDocument = new XmlDocument();
			xmlDocument.Load(ModuleHelper.GetModuleFullPath("TheLandOfSika") + "ModuleData/Sika_spitems/Sika_customtroop_items.xml");
		}
		if (xdocument == null)
		{
			xdocument = MBObjectManager.ToXDocument(xmlDocument);
		}
		if (xElements == null)
		{
			xElements = xdocument.Descendants("Item").ToList();
			foreach (XElement xElement in xElements)
			{
				xElementDictionary.Add(xElement.LastAttribute.Value, xElement);
			}
		}
		if (xElementDictionary.ContainsKey(((MBObjectBase)itemObject).StringId))
		{
			return true;
		}
		return false;
	}
}

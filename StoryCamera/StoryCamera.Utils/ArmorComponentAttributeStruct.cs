using System.Collections;
using System.Reflection;
using TaleWorlds.Localization;

namespace StoryCamera.Utils;

public struct ArmorComponentAttributeStruct : IEnumerable
{
	public TextObject Name { get; set; }

	public int Difficulty { get; set; }

	public int HeadArmor { get; set; }

	public int BodyArmor { get; set; }

	public int LegArmor { get; set; }

	public int ArmArmor { get; set; }

	public string ItemId { get; set; }

	public IEnumerator GetEnumerator()
	{
		int i = 1;
		PropertyInfo[] publicAll = Invoke.GetPublicAll(this);
		foreach (PropertyInfo item in publicAll)
		{
			if (item.GetValue(this) != null && int.TryParse(item.GetValue(this).ToString(), out i) && i != 0)
			{
				yield return item;
			}
		}
	}
}

using System.Collections;
using System.Reflection;
using TaleWorlds.Localization;

namespace StoryCamera.Utils;

public struct PrimaryWeaponAttributeStruct : IEnumerable
{
	public int ThrustDamage { get; set; }

	public int ThrustSpeed { get; set; }

	public int SwingDamage { get; set; }

	public int SwingSpeed { get; set; }

	public int Handling { get; set; }

	public TextObject Name { get; set; }

	public int Difficulty { get; set; }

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

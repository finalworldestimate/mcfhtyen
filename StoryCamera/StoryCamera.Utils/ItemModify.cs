using System.Collections.Generic;

namespace StoryCamera.Utils;

public class ItemModify
{
	public delegate void sss<T>(object item, T AttributeStruct);

	public delegate void InvokeSetNotPublicPro(object instance, string varName, object newVar);

	public List<PrimaryWeaponAttributeStruct> primaryWeaponAttributeStructList = new List<PrimaryWeaponAttributeStruct>();

	public List<ArmorComponentAttributeStruct> armorComponentAttributeStructList = new List<ArmorComponentAttributeStruct>();

	public void AddAttributeStruct(params ArmorComponentAttributeStruct[] AttributeStructs)
	{
		foreach (ArmorComponentAttributeStruct item in AttributeStructs)
		{
			armorComponentAttributeStructList.Add(item);
		}
	}

	public void AddAttributeStruct(params PrimaryWeaponAttributeStruct[] AttributeStructs)
	{
		foreach (PrimaryWeaponAttributeStruct item in AttributeStructs)
		{
			primaryWeaponAttributeStructList.Add(item);
		}
	}

	public void function()
	{
		SetItem(primaryWeaponAttributeStructList);
		SetItem(armorComponentAttributeStructList);
	}

	public void SetItem(List<PrimaryWeaponAttributeStruct> AttributeStructs)
	{
		foreach (PrimaryWeaponAttributeStruct AttributeStruct in AttributeStructs)
		{
			NewItem.weaponId.Add(AttributeStruct.ItemId);
			NewItem.InitAllNewWeapon();
			IFInvokeSetNotPublicPro(delegate(object oj1, string s, object oj2)
			{
				Invoke.SetNotPublicPro(oj1, s, oj2);
			}, AttributeStruct);
		}
	}

	public void SetItem(List<ArmorComponentAttributeStruct> AttributeStructs)
	{
		foreach (ArmorComponentAttributeStruct AttributeStruct in AttributeStructs)
		{
			NewItem.weaponId.Add(AttributeStruct.ItemId);
			NewItem.InitAllNewWeapon();
			IFInvokeSetNotPublicPro(delegate(object oj1, string s, object oj2)
			{
				Invoke.SetNotPublicPro(oj1, s, oj2);
			}, AttributeStruct);
		}
	}

	public void IFInvokeSetNotPublicPro(InvokeSetNotPublicPro invokeSetNotPublicPro, PrimaryWeaponAttributeStruct AttributeStruct)
	{
		foreach (object item in AttributeStruct)
		{
			if (item != null)
			{
				switch (item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1))
				{
				case "Name":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId), item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.Name);
					break;
				case "Difficulty":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId), item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.Difficulty);
					break;
				case "ThrustDamage":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId).PrimaryWeapon, item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.ThrustDamage);
					break;
				case "ThrustSpeed":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId).PrimaryWeapon, item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.ThrustSpeed);
					break;
				case "SwingDamage":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId).PrimaryWeapon, item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.SwingDamage);
					break;
				case "SwingSpeed":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId).PrimaryWeapon, item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.SwingSpeed);
					break;
				case "Handling":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId).PrimaryWeapon, item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.Handling);
					break;
				}
			}
		}
	}

	public void IFInvokeSetNotPublicPro(InvokeSetNotPublicPro invokeSetNotPublicPro, ArmorComponentAttributeStruct AttributeStruct)
	{
		foreach (object item in AttributeStruct)
		{
			if (item != null)
			{
				switch (item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1))
				{
				case "Name":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId), item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.Name);
					break;
				case "Difficulty":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId), item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.Difficulty);
					break;
				case "HeadArmor":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId).ArmorComponent, item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.HeadArmor);
					break;
				case "BodyArmor":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId).ArmorComponent, item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.BodyArmor);
					break;
				case "LegArmor":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId).ArmorComponent, item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.LegArmor);
					break;
				case "ArmArmor":
					invokeSetNotPublicPro(NewItem.GetNewItem(AttributeStruct.ItemId).ArmorComponent, item.ToString().Substring(item.ToString().LastIndexOf(" ") + 1), AttributeStruct.ArmArmor);
					break;
				}
			}
		}
	}
}

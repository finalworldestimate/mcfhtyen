using StoryCamera.NewCreateMyWarband.MyWarbandUnit;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace StoryCamera.NewCreateMyWarband.ViewModels;

public class UnitViewModel : ViewModel
{
	private bool isEnable;

	private string name;

	private string level;

	private ImageIdentifierVM image;

	private MyWarbandUnitBase MyWarbandUnitBase { get; set; }

	private CreateMyWarbandBaseVM CreateMyWarbandBaseVM { get; set; }

	[DataSourceProperty]
	public ImageIdentifierVM Image
	{
		get
		{
			return image;
		}
		set
		{
			if (value != image)
			{
				image = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Image");
			}
		}
	}

	[DataSourceProperty]
	public string Level
	{
		get
		{
			return level;
		}
		set
		{
			if (value != level)
			{
				level = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Level");
			}
		}
	}

	[DataSourceProperty]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (value != name)
			{
				name = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "Name");
			}
		}
	}

	[DataSourceProperty]
	public bool IsEnable
	{
		get
		{
			return isEnable;
		}
		set
		{
			if (value != isEnable)
			{
				isEnable = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "IsEnable");
			}
		}
	}

	public UnitViewModel(MyWarbandUnitBase myWarbandUnitBase, CreateMyWarbandBaseVM createMyWarbandBaseVM)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		Name = myWarbandUnitBase.Name;
		IsEnable = myWarbandUnitBase.IsEnable;
		Image = new ImageIdentifierVM(CharacterCode.CreateFrom((BasicCharacterObject)(object)myWarbandUnitBase.CharacterObject));
		MyWarbandUnitBase = myWarbandUnitBase;
		level = ((BasicCharacterObject)myWarbandUnitBase.CharacterObject).Level.ToString();
		CreateMyWarbandBaseVM = createMyWarbandBaseVM;
	}

	public void ExchangeUnit()
	{
		CreateMyWarbandBaseVM.MyWarbandUnitBase = MyWarbandUnitBase;
		MyWarbandUnitBase.SkillChange(DefaultSkills.OneHanded);
		MyWarbandUnitBase.SkillChange(DefaultSkills.OneHanded, CounterEffect: true);
		CreateMyWarbandBaseVM.Updata();
	}
}

using StoryCamera.BackgroundMenu.Datas;
using StoryCamera.BackgroundMenu.Screens;
using StoryCamera.BackgroundMenu.ViewModelS;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.BackgroundMenu.Core;

public class BackgroundMenuEvent
{
	public static void AddOnStoryMenu(BackgroundMenuInquiryData backgroundMenuInquiryData, bool flag)
	{
		StoryMenuItemBaseScreen._dataSource = new StoryMenuItemVM(backgroundMenuInquiryData, flag);
		ScreenManager.PushScreen(ViewCreatorManager.CreateScreenView<StoryMenuItemBaseScreen>());
	}

	public static void AddOnShowInquiry(BackgroundMenuInquiryData backgroundMenuInquiryData, bool flag)
	{
		BackgroundMenuBaseScreen._dataSource = new BackgroundMenuItemVM(backgroundMenuInquiryData, flag);
		ScreenManager.PushScreen(ViewCreatorManager.CreateScreenView<BackgroundMenuBaseScreen>());
	}
}

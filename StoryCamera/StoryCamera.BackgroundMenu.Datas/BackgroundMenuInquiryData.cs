using System;

namespace StoryCamera.BackgroundMenu.Datas;

public class BackgroundMenuInquiryData
{
	public string TitleText;

	public string Text;

	public readonly bool IsAffirmativeOptionShown;

	public readonly bool IsNegativeOptionShown;

	public readonly string AffirmativeText;

	public readonly string NegativeText;

	public readonly string SoundEventPath;

	public readonly string Background;

	public Action<string> AffirmativeAction;

	public Action AffirmativeAction2;

	public Action NegativeAction;

	public BackgroundMenuInquiryData(string titleText, string text, string background, bool isAffirmativeOptionShown, bool isNegativeOptionShown, string affirmativeText, string negativeText, Action<string> affirmativeAction, Action negativeAction, string soundEventPath = "")
	{
		TitleText = titleText;
		Text = text;
		Background = background;
		IsAffirmativeOptionShown = isAffirmativeOptionShown;
		IsNegativeOptionShown = isNegativeOptionShown;
		AffirmativeText = affirmativeText;
		NegativeText = negativeText;
		AffirmativeAction = affirmativeAction;
		NegativeAction = negativeAction;
		SoundEventPath = soundEventPath;
	}

	public BackgroundMenuInquiryData(string titleText, string text, string background, bool isAffirmativeOptionShown, bool isNegativeOptionShown, string affirmativeText, string negativeText, Action affirmativeAction, Action negativeAction, string soundEventPath = "")
	{
		TitleText = titleText;
		Text = text;
		Background = background;
		IsAffirmativeOptionShown = isAffirmativeOptionShown;
		IsNegativeOptionShown = isNegativeOptionShown;
		AffirmativeText = affirmativeText;
		NegativeText = negativeText;
		AffirmativeAction2 = affirmativeAction;
		NegativeAction = negativeAction;
		SoundEventPath = soundEventPath;
	}

	public void SetText(string text)
	{
		Text = text;
	}

	public void SetTitleText(string titleText)
	{
		TitleText = titleText;
	}

	public void AddAffirmativeAction(Action<string> newAffirmativeAction)
	{
		AffirmativeAction = (Action<string>)Delegate.Combine(AffirmativeAction, newAffirmativeAction);
	}

	public void AddNegativeAction(Action newNegativeAction)
	{
		NegativeAction = (Action)Delegate.Combine(NegativeAction, newNegativeAction);
	}

	public void AddAffirmativeAction2(Action newAffirmativeAction)
	{
		AffirmativeAction2 = (Action)Delegate.Combine(AffirmativeAction2, newAffirmativeAction);
	}

	public void SetAffirmativeAction2(Action newAffirmativeAction)
	{
		AffirmativeAction2 = newAffirmativeAction;
	}

	public void SetAffirmativeAction(Action<string> newAffirmativeAction)
	{
		AffirmativeAction = newAffirmativeAction;
	}

	public void SetNegativeAction(Action newNegativeAction)
	{
		NegativeAction = newNegativeAction;
	}
}

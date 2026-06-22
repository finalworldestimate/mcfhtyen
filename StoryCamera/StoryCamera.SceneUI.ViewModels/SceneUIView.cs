using System;
using System.Collections.ObjectModel;
using StoryCamera.SceneUI.ActivityCycle;
using StoryCamera.SceneUI.Layer;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.SceneUI.ViewModels;

internal class SceneUIView : ViewModel, IActivityCycle
{
	private Timer timer;

	public static SceneUIView Current { get; private set; }

	private MBBindingList<BackgroundView> backgroundView { get; set; } = new MBBindingList<BackgroundView>();

	private MBBindingList<DynamicView> dynamicView { get; set; } = new MBBindingList<DynamicView>();

	public bool isSkippable { get; private set; } = false;

	public string skippableText { get; private set; }

	private MBBindingList<TextObjectView> textObjectView { get; set; } = new MBBindingList<TextObjectView>();

	[DataSourceProperty]
	public bool IsSkippable
	{
		get
		{
			return isSkippable;
		}
		set
		{
			if (value != isSkippable)
			{
				isSkippable = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "IsSkippable");
			}
		}
	}

	[DataSourceProperty]
	public string SkippableText
	{
		get
		{
			return skippableText;
		}
		set
		{
			if (value != skippableText)
			{
				skippableText = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "SkippableText");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<TextObjectView> TextObjectView
	{
		get
		{
			return textObjectView;
		}
		set
		{
			if (value != textObjectView)
			{
				textObjectView = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "TextObjectView");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<DynamicView> DynamicView
	{
		get
		{
			return dynamicView;
		}
		set
		{
			if (value != dynamicView)
			{
				dynamicView = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "DynamicView");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<BackgroundView> BackgroundView
	{
		get
		{
			return backgroundView;
		}
		set
		{
			if (value != backgroundView)
			{
				backgroundView = value;
				((ViewModel)this).OnPropertyChangedWithValue((object)value, "BackgroundView");
			}
		}
	}

	public ActivityCycleState activityCycleState { get; private set; }

	public event Action Start;

	public event Action Skippable;

	public event Action Finish;

	public SceneUIView()
	{
		Current = this;
		activityCycleState = ActivityCycleState.Start;
		Start += SkippableFunction;
	}

	public SceneUIView SetBackgroundView(BackgroundView backgroundView)
	{
		if (((Collection<BackgroundView>)(object)BackgroundView).Count == 0)
		{
			((Collection<BackgroundView>)(object)BackgroundView).Add(backgroundView);
		}
		else if (((Collection<BackgroundView>)(object)BackgroundView).Count != 0)
		{
			((Collection<BackgroundView>)(object)BackgroundView)[0] = backgroundView;
		}
		return this;
	}

	public SceneUIView AddDynamicView(DynamicView dynamicView)
	{
		((Collection<DynamicView>)(object)DynamicView).Add(dynamicView);
		return this;
	}

	public SceneUIView AddTextObjectView(TextObjectView textObjectView)
	{
		((Collection<TextObjectView>)(object)TextObjectView).Add(textObjectView);
		return this;
	}

	public SceneUIView SetSkippableTimer(float Timer)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		timer = new Timer(MBCommon.GetApplicationTime(), Timer, true);
		return this;
	}

	public SceneUIView SetISkippable(bool isSkippable)
	{
		IsSkippable = isSkippable;
		return this;
	}

	public SceneUIView SetSkippableText(string skippableText)
	{
		SkippableText = skippableText;
		return this;
	}

	public SceneUIView AddStart(Action start)
	{
		Start += start;
		return this;
	}

	public SceneUIView AddSkippable(Action skippable)
	{
		Skippable += skippable;
		return this;
	}

	public SceneUIView AddFinish(Action finish)
	{
		Finish += finish;
		return this;
	}

	public void OnTick(float dt)
	{
		if (activityCycleState.HasFlag(ActivityCycleState.Start))
		{
			OnStart();
		}
		if (activityCycleState.HasFlag(ActivityCycleState.Skippable))
		{
			OnSkippable();
		}
		if (activityCycleState.HasFlag(ActivityCycleState.Finish))
		{
			OnFinish();
		}
	}

	public void SkippableFunction()
	{
		if (timer.Check(MBCommon.GetApplicationTime()))
		{
			activityCycleState |= ActivityCycleState.Skippable;
		}
	}

	public void SkippableFunction2()
	{
		activityCycleState |= ActivityCycleState.Skippable;
	}

	public void OnStart()
	{
		activityCycleState |= ActivityCycleState.Start;
		if (this.Start != null)
		{
			this.Start();
		}
		foreach (BackgroundView item in (Collection<BackgroundView>)(object)BackgroundView)
		{
			item.OnStart();
		}
		foreach (DynamicView item2 in (Collection<DynamicView>)(object)DynamicView)
		{
			item2.OnStart();
		}
		foreach (TextObjectView item3 in (Collection<TextObjectView>)(object)TextObjectView)
		{
			item3.OnStart();
		}
	}

	public void Skip()
	{
		activityCycleState |= ActivityCycleState.Finish;
	}

	public void OnSkippable()
	{
		activityCycleState |= ActivityCycleState.Skippable;
		if (this.Skippable != null)
		{
			this.Skippable();
		}
		IsSkippable = true;
		if (Input.IsReleased((InputKey)224))
		{
			Skip();
		}
		foreach (BackgroundView item in (Collection<BackgroundView>)(object)BackgroundView)
		{
			item.OnSkippable();
		}
		foreach (DynamicView item2 in (Collection<DynamicView>)(object)DynamicView)
		{
			item2.OnSkippable();
		}
		foreach (TextObjectView item3 in (Collection<TextObjectView>)(object)TextObjectView)
		{
			item3.OnSkippable();
		}
	}

	public void OnFinish()
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		activityCycleState |= ActivityCycleState.Finish;
		if (this.Finish != null)
		{
			this.Finish();
		}
		foreach (BackgroundView item in (Collection<BackgroundView>)(object)BackgroundView)
		{
			item.OnFinish();
		}
		foreach (DynamicView item2 in (Collection<DynamicView>)(object)DynamicView)
		{
			item2.OnFinish();
		}
		foreach (TextObjectView item3 in (Collection<TextObjectView>)(object)TextObjectView)
		{
			item3.OnFinish();
		}
		Game.Current.GameStateManager.UnregisterActiveStateDisableRequest((object)SceneUIManager.Current);
		ScreenManager.RemoveGlobalLayer((GlobalLayer)(object)SceneUIManager.Current);
		CharacterObject characterObject = Hero.MainHero.CharacterObject;
		CharacterObject val = CharacterObject.Find("story_sika_knight_leader");
		ConversationCharacterData val2 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val2))._002Ector(characterObject, (PartyBase)null, false, false, false, false, false);
		ConversationCharacterData val3 = default(ConversationCharacterData);
		((ConversationCharacterData)(ref val3))._002Ector(val, (PartyBase)null, false, false, false, false, false);
		CampaignMapConversation.OpenConversation(val2, val3);
	}
}

using System;

namespace StoryCamera.SceneUI.ActivityCycle;

internal interface IActivityCycle
{
	ActivityCycleState activityCycleState { get; }

	event Action Start;

	event Action Skippable;

	event Action Finish;

	void OnStart();

	void OnSkippable();

	void OnFinish();
}

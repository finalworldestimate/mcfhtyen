using System;

namespace StoryCamera.SceneUI.ActivityCycle;

[Flags]
internal enum ActivityCycleState
{
	Start = 1,
	Skippable = 2,
	Finish = 4
}

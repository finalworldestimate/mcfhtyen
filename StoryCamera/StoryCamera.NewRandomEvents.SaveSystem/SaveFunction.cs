using StoryCamera.NewBanditSystem.CreateNewBanditModule.Extends;
using StoryCamera.NewRandomEvents.Globals;
using StoryCamera.NewRandomEvents.RandomEventSetting;
using TaleWorlds.SaveSystem;

namespace StoryCamera.NewRandomEvents.SaveSystem;

internal class SaveFunction
{
	[SaveableProperty(1)]
	public string Id { get; set; } = "";

	[SaveableProperty(2)]
	public bool IsPermittedOperation { get; set; } = false;

	[SaveableProperty(3)]
	public int Count { get; set; } = 0;

	[SaveableProperty(4)]
	public bool IsPermanent { get; set; } = false;

	public RandomEventBase RandomEventBase { get; set; } = null;

	[SaveableProperty(5)]
	public int IntervalTime { get; set; } = 0;

	[SaveableProperty(6)]
	public int IntervalTimeCount { get; set; } = 0;

	[SaveableProperty(7)]
	public float Weight { get; set; } = 0f;

	public SaveFunction(RandomEventBase randomEventBase)
	{
		Id = randomEventBase.Id;
		Count = randomEventBase.Count;
		IsPermanent = randomEventBase.IsPermanent;
		IsPermittedOperation = randomEventBase.IsPermittedOperation;
		RandomEventBase = randomEventBase;
		IntervalTime = randomEventBase.IntervalTime;
		IntervalTimeCount = randomEventBase.IntervalTimeCount;
		Weight = randomEventBase.Weight;
	}

	public void Save(RandomEventBase randomEventBase)
	{
		Id = randomEventBase.Id;
		Count = randomEventBase.Count;
		IsPermanent = randomEventBase.IsPermanent;
		IsPermittedOperation = randomEventBase.IsPermittedOperation;
		RandomEventBase = randomEventBase;
		IntervalTime = randomEventBase.IntervalTime;
		IntervalTimeCount = randomEventBase.IntervalTimeCount;
		Weight = randomEventBase.Weight;
		SaveGlobals.saveFunctions.ADD(Id, this);
	}

	public void Save()
	{
		Id = RandomEventBase.Id;
		Count = RandomEventBase.Count;
		IsPermanent = RandomEventBase.IsPermanent;
		IsPermittedOperation = RandomEventBase.IsPermittedOperation;
		IntervalTime = RandomEventBase.IntervalTime;
		IntervalTimeCount = RandomEventBase.IntervalTimeCount;
		Weight = RandomEventBase.Weight;
		SaveGlobals.saveFunctions.ADD(Id, this);
	}

	public void Extract(RandomEventBase randomEventBase)
	{
		randomEventBase.Id = Id;
		randomEventBase.Count = Count;
		randomEventBase.IsPermanent = IsPermanent;
		randomEventBase.IsPermittedOperation = IsPermittedOperation;
		randomEventBase.IntervalTime = IntervalTime;
		randomEventBase.IntervalTimeCount = IntervalTimeCount;
		randomEventBase.Weight = Weight;
	}
}

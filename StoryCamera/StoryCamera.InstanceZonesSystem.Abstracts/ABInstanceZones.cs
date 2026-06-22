using System;
using StoryCamera.ComponentSystem.Base;
using StoryCamera.ComponentSystem.UnderlyingStructure;
using StoryCamera.InstanceZonesSystem.Interfaces;
using StoryCamera.Utils;

namespace StoryCamera.InstanceZonesSystem.Abstracts;

internal abstract class ABInstanceZones : Componentization, IFInstanceZones
{
	public string SceneId { get; private set; }

	public event Action GameSuccess;

	public event Action GameOver;

	public ABInstanceZones()
	{
	}

	public ABInstanceZones(string componentizationId)
	{
		ComponentizationId = componentizationId;
	}

	public ABInstanceZones(string componentizationId, int allowList)
	{
		ComponentizationId = componentizationId;
		AllowList = allowList;
	}

	public ABInstanceZones(string componentizationId, int allowList, RelayDeviceBase relayDeviceBase)
	{
		ComponentizationId = componentizationId;
		AllowList = allowList;
		relayDeviceBase.RegistrationComponentizationFunction(this);
	}

	public virtual IFInstanceZones SceneEnvironment(string sceneId)
	{
		SceneId = sceneId;
		NewSelfSettlementMissionMethod.OpenSikaFirstNight2(sceneId);
		return this;
	}

	public virtual IFInstanceZones Success()
	{
		if (this.GameSuccess != null)
		{
			this.GameSuccess();
		}
		return this;
	}

	public virtual IFInstanceZones Over()
	{
		if (this.GameOver != null)
		{
			this.GameOver();
		}
		return this;
	}
}

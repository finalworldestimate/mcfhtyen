using StoryCamera.SpecialEffectTemplates;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.Screens;

namespace StoryCamera.Utils;

public struct AbstractSpecialEffectTemplateStruct
{
	public struct AttributeStruct
	{
		public AbstractSpecialEffectTemplate abstractSpecialEffectTemplate { get; set; }

		public float speed { get; set; }

		public float blackTime { get; set; }

		public float fadeOutTime { get; set; }

		public float fadeInTime { get; set; }

		public MatrixFrame targetMatrixFramee { get; set; }

		public Vec3 targetVec3 { get; set; }

		public Mat3 targetMat3 { get; set; }

		public Camera controlCamera { get; set; }

		public int typeEnum { get; set; }

		public float movingDistanceORradian { get; set; }

		public MatrixFrame originalPosition { get; set; }

		public Mission controlMission { get; set; }

		public UseBool useBool { get; set; }

		public float time { get; set; }

		public Agent agent { get; set; }

		public float radianS { get; set; }

		public float radianF { get; set; }

		public float radianU { get; set; }

		public ControllerType controllerType { get; set; }

		public float distance { get; set; }

		public MissionScreen missionScreen { get; set; }
	}

	public enum UseBool
	{
		ENABLETARGETMAT3 = 1,
		USETARGETMATRIXFRAMEE,
		USECONTROLCAMERA,
		USEMISSIONSCREEN,
		USETARGETMAT3,
		USEFADEOUTANDINSPEED,
		USETARGETVEC3,
		USETARGETVEC3ANDTARGETMAT3,
		USEROTATESWINGCOORDINATEVERSION,
		USEFOLLOWTHECAMERA,
		USEAGENTCONTROLLERSWITCH,
		USEPOINTTOPOINTROTATIONANDMOVEMENTTARGETMAT3
	}

	public AttributeStruct attributeStruct { get; set; }

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, float speed = 1f, MatrixFrame targetMatrixFramee = default(MatrixFrame))
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			targetMatrixFramee = targetMatrixFramee,
			speed = speed,
			useBool = UseBool.USETARGETMATRIXFRAMEE
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, Mat3 targetMat3, float speed)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			targetMat3 = targetMat3,
			speed = speed,
			useBool = UseBool.USETARGETMAT3
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, Vec3 targetVec3, float speed)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			targetVec3 = targetVec3,
			speed = speed,
			useBool = UseBool.USETARGETVEC3
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, ref MatrixFrame originalPosition, int type, float movingDistanceORradian)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			originalPosition = originalPosition,
			movingDistanceORradian = movingDistanceORradian,
			typeEnum = type,
			useBool = UseBool.ENABLETARGETMAT3
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, MissionScreen missionScreen, MatrixFrame targetMatrixFramee = default(MatrixFrame), float speed = 1f)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			missionScreen = missionScreen,
			speed = speed,
			targetMatrixFramee = targetMatrixFramee,
			useBool = UseBool.USEMISSIONSCREEN
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, float fadeOutTime, float backTime, float fadeInTime)
	{
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			fadeOutTime = fadeOutTime,
			blackTime = backTime,
			fadeInTime = fadeInTime,
			useBool = UseBool.USEFADEOUTANDINSPEED
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, Vec3 targetVec3, Mat3 targetMat3)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			targetVec3 = targetVec3,
			targetMat3 = targetMat3,
			useBool = UseBool.USETARGETVEC3ANDTARGETMAT3
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, Vec3 targetVec3)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			targetVec3 = targetVec3,
			useBool = UseBool.USEROTATESWINGCOORDINATEVERSION
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, Mat3 targetMat3)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			targetMat3 = targetMat3,
			useBool = UseBool.USEPOINTTOPOINTROTATIONANDMOVEMENTTARGETMAT3
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, Agent agent, float distance, float time, float radianS = 0f, float radianF = 0f, float radianU = 0f)
	{
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			agent = agent,
			distance = distance,
			time = time,
			radianS = radianS,
			radianF = radianF,
			radianU = radianU,
			useBool = UseBool.USEFOLLOWTHECAMERA
		};
	}

	public AbstractSpecialEffectTemplateStruct(AbstractSpecialEffectTemplate abstractSpecialEffectTemplate, Agent agent, ControllerType controllerType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		attributeStruct = new AttributeStruct
		{
			abstractSpecialEffectTemplate = abstractSpecialEffectTemplate,
			agent = agent,
			controllerType = controllerType,
			useBool = UseBool.USEAGENTCONTROLLERSWITCH
		};
	}
}

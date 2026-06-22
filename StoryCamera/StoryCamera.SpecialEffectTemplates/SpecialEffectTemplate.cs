using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace StoryCamera.SpecialEffectTemplates;

internal interface SpecialEffectTemplate
{
	MatrixFrame targetMatrixFrame { get; set; }

	Camera controlCamera { get; set; }

	Mission controlMission { get; set; }

	float speed { get; set; }

	bool trigger { get; set; }

	void SpecialEffectOperation(ref Camera controlCamera, Mission controlMission = null, float speed = 1f, MatrixFrame targetMatrixFrame = default(MatrixFrame), float dt = 0f);
}

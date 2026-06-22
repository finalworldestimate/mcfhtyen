namespace StoryCamera.NewRandomEvents.Tool;

internal static class FloatTool
{
	public static bool Comparison(this double one, double two, double Accuracy = 0.009999999776482582)
	{
		double num = one - two;
		if (num <= Accuracy && num > 0.0)
		{
			return true;
		}
		return false;
	}
}

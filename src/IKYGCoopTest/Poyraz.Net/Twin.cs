namespace Poyraz.Net;

public static class Twin
{
	public static bool Is(int model, string plate, V3 pos, int theirModel, string theirPlate, V3 theirPos, bool ours)
	{
		if (model != theirModel)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(theirPlate) && !theirPlate.Contains("MENYOO") && !theirPlate.Contains("SCRIPT") && plate == theirPlate)
		{
			return true;
		}
		float num = pos.X - theirPos.X;
		float num2 = pos.Y - theirPos.Y;
		float num3 = pos.Z - theirPos.Z;
		if (!ours)
		{
			return num * num + num2 * num2 + num3 * num3 < 4f;
		}
		return false;
	}
}

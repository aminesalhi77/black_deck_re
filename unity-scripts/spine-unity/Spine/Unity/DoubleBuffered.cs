namespace Spine.Unity;

public class DoubleBuffered<T> where T : notnull, new()
{
	private readonly T a;

	private readonly T b;

	private bool usingA;

	public T GetCurrent()
	{
		return default;
	}

	public T GetNext()
	{
		return default;
	}
}

namespace System.Runtime.InteropServices;

public sealed class HandleCollector
{
	private const int deltaPercent = 10;

	private string name;

	private int initialThreshold;

	private int maximumThreshold;

	private int threshold;

	private int handleCount;

	private int[] gc_counts;

	private int gc_gen;

	public int Count => 0;

	public int InitialThreshold => 0;

	public int MaximumThreshold => 0;

	public string Name => null;

	public HandleCollector(string name, int initialThreshold)
	{
	}

	public HandleCollector(string name, int initialThreshold, int maximumThreshold)
	{
	}

	public void Add()
	{
	}

	public void Remove()
	{
	}
}

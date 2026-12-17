namespace System.Runtime.InteropServices;

public sealed class HandleCollector
{
	private const int deltaPercent = 10; //Field offset: 0x0
	private string name; //Field offset: 0x10
	private int initialThreshold; //Field offset: 0x18
	private int maximumThreshold; //Field offset: 0x1C
	private int threshold; //Field offset: 0x20
	private int handleCount; //Field offset: 0x24
	private Int32[] gc_counts; //Field offset: 0x28
	private int gc_gen; //Field offset: 0x30

	public int Count
	{
		 get { } //Length: 8
	}

	public int InitialThreshold
	{
		 get { } //Length: 8
	}

	public int MaximumThreshold
	{
		 get { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
	}

	public HandleCollector(string name, int initialThreshold) { }

	public HandleCollector(string name, int initialThreshold, int maximumThreshold) { }

	public void Add() { }

	public int get_Count() { }

	public int get_InitialThreshold() { }

	public int get_MaximumThreshold() { }

	public string get_Name() { }

	public void Remove() { }

}


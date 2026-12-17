namespace UnityEngine.Localization.SmartFormat.Core.Parsing;

[Nullable(0)]
[NullableContext(1)]
public class Selector : FormatItem
{
	private string m_Operator; //Field offset: 0x40
	internal int operatorStart; //Field offset: 0x48
	[CompilerGenerated]
	private int <SelectorIndex>k__BackingField; //Field offset: 0x4C

	public string Operator
	{
		 get { } //Length: 88
	}

	public internal int SelectorIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public Selector() { }

	public virtual void Clear() { }

	public string get_Operator() { }

	[CompilerGenerated]
	public int get_SelectorIndex() { }

	[CompilerGenerated]
	internal void set_SelectorIndex(int value) { }

}


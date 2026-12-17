namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True, Inherited = True)]
public sealed class ToolboxItemFilterAttribute : Attribute
{
	private string _typeId; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <FilterString>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ToolboxItemFilterType <FilterType>k__BackingField; //Field offset: 0x20

	public string FilterString
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ToolboxItemFilterType FilterType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual object TypeId
	{
		 get { } //Length: 104
	}

	public ToolboxItemFilterAttribute(string filterString) { }

	public ToolboxItemFilterAttribute(string filterString, ToolboxItemFilterType filterType) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_FilterString() { }

	[CompilerGenerated]
	public ToolboxItemFilterType get_FilterType() { }

	public virtual object get_TypeId() { }

	public virtual int GetHashCode() { }

	public virtual bool Match(object obj) { }

	public virtual string ToString() { }

}


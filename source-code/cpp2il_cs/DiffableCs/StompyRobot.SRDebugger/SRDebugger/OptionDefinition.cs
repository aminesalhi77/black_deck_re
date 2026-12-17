namespace SRDebugger;

[Nullable(0)]
[NullableContext(1)]
public sealed class OptionDefinition
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Category>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <SortPriority>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private MethodReference <Method>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private PropertyReference <Property>k__BackingField; //Field offset: 0x30

	public private string Category
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool IsMethod
	{
		 get { } //Length: 16
	}

	public bool IsProperty
	{
		 get { } //Length: 16
	}

	public private MethodReference Method
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private PropertyReference Property
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private int SortPriority
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public OptionDefinition(string name, string category, int sortPriority, PropertyReference property) { }

	public OptionDefinition(string name, string category, int sortPriority, MethodReference method) { }

	private OptionDefinition(string name, string category, int sortPriority) { }

	public static OptionDefinition Create(string name, Func<T> getter, Action<T> setter = null, string category = "Default", int sortPriority = 0) { }

	public static OptionDefinition FromMethod(string name, Action callback, string category = "Default", int sortPriority = 0) { }

	[CompilerGenerated]
	public string get_Category() { }

	public bool get_IsMethod() { }

	public bool get_IsProperty() { }

	[CompilerGenerated]
	public MethodReference get_Method() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public PropertyReference get_Property() { }

	[CompilerGenerated]
	public int get_SortPriority() { }

	[CompilerGenerated]
	private void set_Category(string value) { }

	[CompilerGenerated]
	private void set_Method(MethodReference value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

	[CompilerGenerated]
	private void set_Property(PropertyReference value) { }

	[CompilerGenerated]
	private void set_SortPriority(int value) { }

}


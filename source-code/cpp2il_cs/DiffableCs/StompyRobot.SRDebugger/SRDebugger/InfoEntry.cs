namespace SRDebugger;

[Nullable(0)]
[NullableContext(1)]
public sealed class InfoEntry
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public object value; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal object <Create>b__0() { }

	}

	[CompilerGenerated]
	private string <Title>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsPrivate>k__BackingField; //Field offset: 0x18
	private Func<Object> _valueGetter; //Field offset: 0x20

	public private bool IsPrivate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public string Title
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public object Value
	{
		 get { } //Length: 328
	}

	public InfoEntry() { }

	public static InfoEntry Create(string name, Func<Object> getter, bool isPrivate = false) { }

	public static InfoEntry Create(string name, object value, bool isPrivate = false) { }

	[CompilerGenerated]
	public bool get_IsPrivate() { }

	[CompilerGenerated]
	public string get_Title() { }

	public object get_Value() { }

	[CompilerGenerated]
	private void set_IsPrivate(bool value) { }

	[CompilerGenerated]
	public void set_Title(string value) { }

}


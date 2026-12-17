namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public abstract class SheetScheme
{
	private readonly Dictionary<String, Int32> _propertyIndex; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <SheetName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Type <ObjectType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Nullable<Vector2Int> <Size>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Offest>k__BackingField; //Field offset: 0x34

	public Type ObjectType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Offest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Dictionary<String, Int32> PropertyIndex
	{
		 get { } //Length: 8
	}

	public string SheetName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Nullable<Vector2Int> Size
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		 set { } //Length: 12
	}

	internal SheetScheme(Type objectType, string sheetName) { }

	internal void AddLine(int line) { }

	[CompilerGenerated]
	public Type get_ObjectType() { }

	[CompilerGenerated]
	public int get_Offest() { }

	public Dictionary<String, Int32> get_PropertyIndex() { }

	[CompilerGenerated]
	public string get_SheetName() { }

	[CompilerGenerated]
	public Nullable<Vector2Int> get_Size() { }

	[CompilerGenerated]
	public void set_Offest(int value) { }

	[CompilerGenerated]
	public void set_Size(Nullable<Vector2Int> value) { }

	internal void SetPropertyIndex(string fieldName, int index, int line) { }

}


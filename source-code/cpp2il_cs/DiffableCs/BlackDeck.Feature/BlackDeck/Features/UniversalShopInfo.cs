namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class UniversalShopInfo
{
	[CompilerGenerated]
	private readonly string <IconKey>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <LabelKey>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<Boolean> <IsLocked>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <OpenSecondaryBeforeUniversal>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly Func<IBaseWindow> <OpenSecondary>k__BackingField; //Field offset: 0x30

	public string IconKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Func<Boolean> IsLocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string LabelKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<IBaseWindow> OpenSecondary
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool OpenSecondaryBeforeUniversal
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UniversalShopInfo(string iconKey, string labelKey, Func<Boolean> isLocked, bool openSecondaryBeforeUniversal, Func<IBaseWindow> openSecondary) { }

	[CompilerGenerated]
	public string get_IconKey() { }

	[CompilerGenerated]
	public Func<Boolean> get_IsLocked() { }

	[CompilerGenerated]
	public string get_LabelKey() { }

	[CompilerGenerated]
	public Func<IBaseWindow> get_OpenSecondary() { }

	[CompilerGenerated]
	public bool get_OpenSecondaryBeforeUniversal() { }

}


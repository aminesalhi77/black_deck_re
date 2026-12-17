namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class SpriteNameAttribute : PropertyAttribute
{
	[NullableContext(0)]
	internal enum IconsType
	{
		Ability = 0,
		Tribe = 1,
	}

	[CompilerGenerated]
	private readonly string <Filter>k__BackingField; //Field offset: 0x10

	public string Filter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SpriteNameAttribute() { }

	public SpriteNameAttribute(IconsType type) { }

	[CompilerGenerated]
	public string get_Filter() { }

	private string GetFilter(IconsType type) { }

}


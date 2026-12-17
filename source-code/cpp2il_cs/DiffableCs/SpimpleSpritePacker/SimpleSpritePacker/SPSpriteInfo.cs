namespace SimpleSpritePacker;

[Nullable(0)]
[NullableContext(1)]
public class SPSpriteInfo : IComparable<SPSpriteInfo>
{
	public object source; //Field offset: 0x10
	public long dateTime; //Field offset: 0x18
	public Sprite targetSprite; //Field offset: 0x20

	public string name
	{
		 get { } //Length: 212
	}

	public Vector2 sizeForComparison
	{
		 get { } //Length: 368
	}

	public SPSpriteInfo() { }

	public override int CompareTo(SPSpriteInfo other) { }

	public string get_name() { }

	public Vector2 get_sizeForComparison() { }

}


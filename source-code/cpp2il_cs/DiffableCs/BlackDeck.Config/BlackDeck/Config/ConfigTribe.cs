namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigTribe
{
	public const string TAG_FIELD = "tag"; //Field offset: 0x0
	public const string ICON_FIELD = "icon"; //Field offset: 0x0
	[CardTag]
	[SerializeField]
	private string tag; //Field offset: 0x10
	[SerializeField]
	[SpriteName(IconsType::Tribe (1))]
	private string icon; //Field offset: 0x18

	public string Icon
	{
		 get { } //Length: 8
	}

	public string Tag
	{
		 get { } //Length: 8
	}

	public ConfigTribe() { }

	public string get_Icon() { }

	public string get_Tag() { }

}


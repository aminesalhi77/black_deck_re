namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardEffectInfoTitleRow : PoolElement
{
	[SerializeField]
	private Image[] background; //Field offset: 0x50
	[SerializeField]
	private TMP_Text label; //Field offset: 0x58

	public Color BackgroundColor
	{
		 get { } //Length: 96
		 set { } //Length: 152
	}

	public string Text
	{
		 get { } //Length: 36
		 set { } //Length: 36
	}

	public BattleCardEffectInfoTitleRow() { }

	public Color get_BackgroundColor() { }

	public string get_Text() { }

	public void set_BackgroundColor(Color value) { }

	public void set_Text(string value) { }

}


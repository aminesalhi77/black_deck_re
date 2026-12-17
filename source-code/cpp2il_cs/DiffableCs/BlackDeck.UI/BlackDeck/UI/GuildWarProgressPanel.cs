namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarProgressPanel : BaseElement
{
	[SerializeField]
	private Slider slider; //Field offset: 0x30

	public Slider Slider
	{
		 get { } //Length: 8
	}

	public GuildWarProgressPanel() { }

	public Slider get_Slider() { }

	[NullableContext(0)]
	public void Setup(ValueTuple<Int32, Int32> points) { }

}


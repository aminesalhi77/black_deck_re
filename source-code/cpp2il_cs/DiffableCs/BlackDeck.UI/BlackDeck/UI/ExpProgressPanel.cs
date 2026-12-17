namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ExpProgressPanel : BaseElement
{
	[SerializeField]
	private Slider slider; //Field offset: 0x30
	[SerializeField]
	private Image fillBottom; //Field offset: 0x38
	[SerializeField]
	private Image fillTop; //Field offset: 0x40
	[SerializeField]
	private Color greenBottom; //Field offset: 0x48
	[SerializeField]
	private Color greenTop; //Field offset: 0x58
	[SerializeField]
	private Color yellowBottom; //Field offset: 0x68
	[SerializeField]
	private Color yellowTop; //Field offset: 0x78

	public Slider Slider
	{
		 get { } //Length: 8
	}

	public float Value
	{
		 get { } //Length: 36
		 set { } //Length: 364
	}

	public ExpProgressPanel() { }

	public Slider get_Slider() { }

	public float get_Value() { }

	public virtual void ResetElement() { }

	public void set_Value(float value) { }

	public void SetYellow(bool isYellow) { }

}


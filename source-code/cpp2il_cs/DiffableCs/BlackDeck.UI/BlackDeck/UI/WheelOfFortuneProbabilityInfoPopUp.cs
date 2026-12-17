namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class WheelOfFortuneProbabilityInfoPopUp : BaseWindowWithData<WheelOfFortunePopUpData>
{
	[SerializeField]
	private TMP_Text title; //Field offset: 0x120
	[SerializeField]
	private TMP_Text description; //Field offset: 0x128
	[SerializeField]
	[Space]
	private TMP_Text goldTableName; //Field offset: 0x130
	[SerializeField]
	private TMP_Text goldTableItemName; //Field offset: 0x138
	[SerializeField]
	private TMP_Text goldTableQuantityName; //Field offset: 0x140
	[SerializeField]
	private TMP_Text goldTableProbabilityName; //Field offset: 0x148
	[SerializeField]
	private WheelOfFortuneProbabilityRow[] goldTable; //Field offset: 0x150
	[SerializeField]
	[Space]
	private TMP_Text silverTableName; //Field offset: 0x158
	[SerializeField]
	private TMP_Text silverTableItemName; //Field offset: 0x160
	[SerializeField]
	private TMP_Text silverTableQuantityName; //Field offset: 0x168
	[SerializeField]
	private TMP_Text silverTableProbabilityName; //Field offset: 0x170
	[SerializeField]
	private WheelOfFortuneProbabilityRow[] silverTable; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public WheelOfFortuneProbabilityInfoPopUp() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	private void SetTable(WheelOfFortuneProbabilityRow[] rows, IReadOnlyList<IConfigWheelOfFortuneItem> data) { }

}


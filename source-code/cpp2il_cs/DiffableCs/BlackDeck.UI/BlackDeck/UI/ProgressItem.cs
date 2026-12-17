namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ProgressItem : GameItem
{
	[SerializeField]
	private TMP_Text rankText; //Field offset: 0x158
	[SerializeField]
	private GameObject checkState; //Field offset: 0x160
	private readonly DisabledState _disabledState; //Field offset: 0x168

	public ProgressItem() { }

	public virtual void ResetElement() { }

	public void SetDisableState(bool isReceivedState) { }

	public void Setup(IDataModelItem item, int rank) { }

}


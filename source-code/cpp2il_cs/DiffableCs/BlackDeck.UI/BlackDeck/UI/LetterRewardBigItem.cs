namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LetterRewardBigItem : GameItem
{
	[SerializeField]
	private GameObject checkState; //Field offset: 0x158
	private readonly DisabledState _disabledState; //Field offset: 0x160

	public LetterRewardBigItem() { }

	public virtual void ResetElement() { }

	public void SetDisabledState(bool isDisabledState) { }

}


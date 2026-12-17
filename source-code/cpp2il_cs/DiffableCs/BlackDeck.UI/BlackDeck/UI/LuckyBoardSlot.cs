namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LuckyBoardSlot : MonoBehaviour
{
	[SerializeField]
	private LootItem gameItem; //Field offset: 0x20
	[SerializeField]
	private Image glow; //Field offset: 0x28
	[SerializeField]
	private Image winGlow; //Field offset: 0x30
	[SerializeField]
	private CanvasGroup bestLabel; //Field offset: 0x38

	public Image Glow
	{
		 get { } //Length: 8
	}

	public bool IsBest
	{
		 set { } //Length: 176
	}

	public Image WinGlow
	{
		 get { } //Length: 8
	}

	public LuckyBoardSlot() { }

	public Image get_Glow() { }

	public Image get_WinGlow() { }

	public void ResetElement() { }

	public void set_IsBest(bool value) { }

	public void SetItem(IDataModelItem item) { }

}


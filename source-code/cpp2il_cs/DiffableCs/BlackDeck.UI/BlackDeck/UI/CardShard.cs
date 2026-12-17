namespace BlackDeck.UI;

[ExecuteInEditMode]
[Nullable(0)]
[NullableContext(1)]
public class CardShard : PoolElement
{
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x50
	[SerializeField]
	private RarityFrame rarityFrame; //Field offset: 0x58
	[SerializeField]
	private GameObject shadowState; //Field offset: 0x60
	[SerializeField]
	private RectTransform shadowRect; //Field offset: 0x68
	[SerializeField]
	[Space]
	private RectTransform transformRect; //Field offset: 0x70
	private bool _isShadow; //Field offset: 0x78

	public CardShard() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigCard configCard, bool isShadow = true) { }

	public void UpdateUI() { }

}


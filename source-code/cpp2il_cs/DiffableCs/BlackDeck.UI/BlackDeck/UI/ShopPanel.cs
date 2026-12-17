namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ShopPanel : PoolElement
{
	[SerializeField]
	private TextMeshProUGUI label; //Field offset: 0x50
	[SerializeField]
	private Transform shopPacksParent; //Field offset: 0x58
	[SerializeField]
	private GameObject labelBar; //Field offset: 0x60
	[SerializeField]
	private GridLayoutGroup gridLayout; //Field offset: 0x68
	private int _defaultConstraintCount; //Field offset: 0x70
	private Vector2 _defaultCellSize; //Field offset: 0x74

	public Transform GetShopPacksParent
	{
		 get { } //Length: 8
	}

	public ShopPanel() { }

	public Transform get_GetShopPacksParent() { }

	public virtual void OnReturnToPool() { }

	public void SetActiveTopBar(bool state) { }

	public void SetContentCount(int length) { }

	public void SetLabel(string text) { }

}


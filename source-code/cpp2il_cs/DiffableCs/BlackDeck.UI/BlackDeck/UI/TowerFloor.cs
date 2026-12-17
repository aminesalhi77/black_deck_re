namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerFloor : PoolElement
{
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x50
	[SerializeField]
	private RectTransform rectTransform; //Field offset: 0x58
	[SerializeField]
	private LayoutElement layoutElement; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GameObject openedDoors; //Field offset: 0x68
	[SerializeField]
	private GameObject closedDoors; //Field offset: 0x70
	[SerializeField]
	[Space]
	private RectTransform effectRect; //Field offset: 0x78

	public RectTransform EffectRect
	{
		 get { } //Length: 8
	}

	public TowerFloor() { }

	public RectTransform get_EffectRect() { }

	public virtual void OnGetInPool() { }

	public virtual void ResetElement() { }

	public void SetAnchor(Vector2 value) { }

	public void SetLayoutElement(bool value) { }

	public void SetTowerState(TowerDoorState state, bool ignoreLayout = false) { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TowerFirstFloor : PoolElement
{
	[SerializeField]
	private DownloadImage backgroundImage; //Field offset: 0x50
	[SerializeField]
	private RectTransform rectTransform; //Field offset: 0x58
	[SerializeField]
	private LayoutElement layoutElement; //Field offset: 0x60
	[SerializeField]
	[Space]
	private List<TowerFloor> towerFloors; //Field offset: 0x68

	public IReadOnlyList<TowerFloor> GetTowerFloors
	{
		 get { } //Length: 8
	}

	public TowerFirstFloor() { }

	public IReadOnlyList<TowerFloor> get_GetTowerFloors() { }

	public virtual void ResetElement() { }

	public void Setup(bool isIgnoreLayoutElement) { }

}


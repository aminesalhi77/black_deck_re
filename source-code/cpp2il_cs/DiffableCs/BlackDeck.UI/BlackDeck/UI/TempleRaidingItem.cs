namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingItem : PoolElement
{
	[NullableContext(0)]
	internal enum ItemState
	{
		Invisible = 0,
		Visible = 1,
		Collected = 2,
	}

	[SerializeField]
	private Image shadow; //Field offset: 0x50
	[SerializeField]
	private RectTransform shadowRect; //Field offset: 0x58
	[SerializeField]
	private Vector2 shadowOffset; //Field offset: 0x60
	[SerializeField]
	private Vector2Int size; //Field offset: 0x68
	private RectInt _itemRect; //Field offset: 0x70
	private ItemState _state; //Field offset: 0x80
	[CompilerGenerated]
	private TempleRaidingDoorSlot <Slot>k__BackingField; //Field offset: 0x88

	public RectInt ItemRect
	{
		 get { } //Length: 12
	}

	public Vector2Int Size
	{
		 get { } //Length: 8
	}

	public TempleRaidingDoorSlot Slot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ItemState State
	{
		 get { } //Length: 8
	}

	public TempleRaidingItem() { }

	[CompilerGenerated]
	private void <MoveToSlot>b__19_0() { }

	public RectInt get_ItemRect() { }

	public Vector2Int get_Size() { }

	[CompilerGenerated]
	public TempleRaidingDoorSlot get_Slot() { }

	public ItemState get_State() { }

	public Tween MoveToSlot() { }

	[CompilerGenerated]
	public void set_Slot(TempleRaidingDoorSlot value) { }

	public void SetState(ItemState value) { }

	public void Setup(Vector2Int position) { }

}


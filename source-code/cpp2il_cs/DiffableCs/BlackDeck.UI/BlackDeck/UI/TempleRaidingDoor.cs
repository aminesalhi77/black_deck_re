namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingDoor : PoolElement
{
	[SerializeField]
	private Image fader; //Field offset: 0x50
	[SerializeField]
	private LootItem reward; //Field offset: 0x58
	[SerializeField]
	private Mask doorMask; //Field offset: 0x60
	[SerializeField]
	private RectTransform doorRectTransform; //Field offset: 0x68
	[SerializeField]
	private ParticlePlay openEffect; //Field offset: 0x70
	[SerializeField]
	private Image roomFader; //Field offset: 0x78
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private TempleRaidingDoorSlot[] _slots; //Field offset: 0x80

	public Image Fader
	{
		 get { } //Length: 8
	}

	public Image RoomFader
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<TempleRaidingDoorSlot> Slots
	{
		 get { } //Length: 108
	}

	public TempleRaidingDoor() { }

	private void ActiveDoorMask() { }

	public Image get_Fader() { }

	public Image get_RoomFader() { }

	public IReadOnlyList<TempleRaidingDoorSlot> get_Slots() { }

	public Tween OpenDoor() { }

	public virtual void ResetElement() { }

	public void SetReward(IDataModelItem loot) { }

	public void TakeReward() { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TempleRaidingDoorSlot : MonoBehaviour
{
	[SerializeField]
	private string keyPoolTag; //Field offset: 0x20
	[SerializeField]
	private RectTransform pivot; //Field offset: 0x28
	[SerializeField]
	private GameObject activeState; //Field offset: 0x30
	[SerializeField]
	private GameObject inactiveState; //Field offset: 0x38
	[SerializeField]
	private ParticlePlay particlePlay; //Field offset: 0x40
	private RectTransform _rectTransform; //Field offset: 0x48

	public bool IsActive
	{
		 get { } //Length: 28
		 set { } //Length: 72
	}

	public string KeyPoolTag
	{
		 get { } //Length: 8
	}

	public RectTransform Pivot
	{
		 get { } //Length: 8
	}

	public RectTransform RectTransform
	{
		 get { } //Length: 168
	}

	public TempleRaidingDoorSlot() { }

	public void Activate() { }

	public bool get_IsActive() { }

	public string get_KeyPoolTag() { }

	public RectTransform get_Pivot() { }

	public RectTransform get_RectTransform() { }

	public void set_IsActive(bool value) { }

}


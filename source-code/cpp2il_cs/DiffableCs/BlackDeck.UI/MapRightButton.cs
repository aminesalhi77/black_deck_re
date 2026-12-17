//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class MapRightButton : MonoBehaviour
{
	[NullableContext(0)]
	internal enum MapRightButtonState
	{
		Enable = 0,
		ComingSoon = 1,
		Locked = 2,
	}

	[SerializeField]
	private GameObject _rightArrow; //Field offset: 0x20
	[SerializeField]
	private GameObject _comingSoon; //Field offset: 0x28
	[SerializeField]
	private GameObject _lockedItem; //Field offset: 0x30
	private MapRightButtonState _state; //Field offset: 0x38

	public MapRightButtonState State
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public MapRightButton() { }

	public MapRightButtonState get_State() { }

	private void OnStateChanged() { }

	public void set_State(MapRightButtonState value) { }

}


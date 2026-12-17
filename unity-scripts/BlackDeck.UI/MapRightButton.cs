using UnityEngine;

public class MapRightButton : MonoBehaviour
{
	public enum MapRightButtonState
	{
		Enable = 0,
		ComingSoon = 1,
		Locked = 2
	}

	[SerializeField]
	private GameObject _rightArrow;

	[SerializeField]
	private GameObject _comingSoon;

	[SerializeField]
	private GameObject _lockedItem;

	private MapRightButtonState _state;

	public MapRightButtonState State
	{
		get
		{
			return MapRightButtonState.Enable;
		}
		set
		{
		}
	}

	private void OnStateChanged()
	{
	}
}

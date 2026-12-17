using UnityEngine;

namespace BlackDeck.UI;

public class TempleRaidingDoorSlot : MonoBehaviour
{
	[SerializeField]
	private string keyPoolTag;

	[SerializeField]
	private RectTransform pivot;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private GameObject inactiveState;

	[SerializeField]
	private ParticlePlay particlePlay;

	private RectTransform _rectTransform;

	public RectTransform RectTransform => null;

	public bool IsActive
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public RectTransform Pivot => null;

	public string KeyPoolTag => null;

	public void Activate()
	{
	}
}

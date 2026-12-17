using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TempleRaidingDoor : PoolElement
{
	[SerializeField]
	private Image fader;

	[SerializeField]
	private LootItem reward;

	[SerializeField]
	private Mask doorMask;

	[SerializeField]
	private RectTransform doorRectTransform;

	[SerializeField]
	private ParticlePlay openEffect;

	[SerializeField]
	private Image roomFader;

	private TempleRaidingDoorSlot[]? _slots;

	public Image RoomFader => null;

	public Image Fader => null;

	public IReadOnlyList<TempleRaidingDoorSlot> Slots => null;

	public void SetReward(IDataModelItem loot)
	{
	}

	public void TakeReward()
	{
	}

	public Tween OpenDoor()
	{
		return null;
	}

	public override void ResetElement()
	{
	}

	private void ActiveDoorMask()
	{
	}
}

using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildLevelFeatureItem : PoolElement
{
	[SerializeField]
	private GameObject shopSlotState;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	[Space]
	private RectTransform buttonRect;

	[SerializeField]
	private GameObject collectedState;

	[SerializeField]
	private GameObject collectedMarkState;

	[SerializeField]
	[Space]
	protected ParticlePlay appendFx;

	private Sequence _startAnimation;

	public void SetupShopSlot(bool isShowAnimation = false)
	{
	}

	public void SetCollectedState(bool isCollected)
	{
	}

	public void SetCollectedMarkState(bool isCollected)
	{
	}

	public void SetDescriptionText(string text)
	{
	}

	public void ShowInfo()
	{
	}

	public override void ResetElement()
	{
	}

	private void ShowAnimation()
	{
	}
}

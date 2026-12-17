using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonTypeTab : BaseElement
{
	[SerializeField]
	protected TMP_Text nameText;

	[SerializeField]
	protected DownloadImage icon;

	[SerializeField]
	protected TMP_Text countText;

	[SerializeField]
	protected Color color;

	[SerializeField]
	protected SummonLiveOpsAlert liveOpsAlert;

	protected IFeatureSummon FeatureSummon;

	protected IFeatureLiveOps FeatureLiveOps;

	public string SummonType { get; private set; }

	public Color Color => default;

	public override void OnCreate()
	{
	}

	public void Setup(string summonType, string localizationKey, ConfigEnums.ResourceType resourceType, int amount)
	{
	}

	public virtual void Setup(string summonType, string localizationKey, string iconName, int amount)
	{
	}

	protected void SetupNameAndAlert(string summonType, string localizationKey)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateResourceCount(int amount)
	{
	}
}

using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonLiveOpsAlert : BaseElement
{
	[SerializeField]
	private TextMeshProUGUI text;

	[SerializeField]
	private GameObject defaultBackState;

	[SerializeField]
	private GameObject specialBackState;

	[SerializeField]
	private DownloadImage imageBack;

	[SerializeField]
	private LiveOpsEffect specialEffect;

	[SerializeField]
	private MoveYAnimation moveYAnimation;

	[SerializeField]
	private DownloadImage[] items;

	private IFeatureLiveOps _featureLiveOps;

	private Animator _animator;

	public override void OnCreate()
	{
	}

	protected override void Awake()
	{
	}

	public void Setup(ConfigEnums.LiveOpsEventType type, string id)
	{
	}

	private void Setup(string id, string localizationFormat)
	{
	}

	private void SetDefaultEffect()
	{
	}

	private void SetFeaturedEventEffect()
	{
	}

	public override void ResetElement()
	{
	}
}

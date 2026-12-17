using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class FeatureUnlockWindow : BaseWindowWithData<FeatureUnlockWindowData>
{
	[SerializeField]
	private TextMeshProUGUI label;

	[SerializeField]
	private TextMeshProUGUI description;

	[SerializeField]
	private DownloadImage image;

	private ConfigEnums.LockFeature _feature;

	private IFeatureUnlock _featureUnlock;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	protected override void ResetWindow()
	{
	}
}

using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LiveOpsStartedPopUp : BaseWindowWithData<LiveOpsWindowData>
{
	[Space]
	[SerializeField]
	private DownloadImage banner;

	[Space]
	[SerializeField]
	private TextMeshProUGUI label;

	[SerializeField]
	private TextMeshProUGUI bar;

	[SerializeField]
	private TextMeshProUGUI description;

	[SerializeField]
	private DefaultButton yellowButton;

	[SerializeField]
	private TextMeshProUGUI yellowButtonText;

	[SerializeField]
	private DefaultButton violetButton;

	[SerializeField]
	private TextMeshProUGUI violetButtonText;

	[SerializeField]
	[Space]
	private EffectScroll scroll;

	[SerializeField]
	private RectTransform scrollRect;

	[SerializeField]
	private RectTransform barRect;

	[SerializeField]
	[Space]
	private LiveOpsRulesPanel liveOpsRulesPanel;

	private IFeatureLiveOps _featureLiveOps;

	private IConfigLiveOpsEvent _liveOpsConfig;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnActionButtonTap()
	{
	}

	public override void OnBack()
	{
	}
}

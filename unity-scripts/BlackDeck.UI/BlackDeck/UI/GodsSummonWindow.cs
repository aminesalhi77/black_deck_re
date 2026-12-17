using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsSummonWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[SerializeField]
	[Header("Controller")]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private RectTransform altarsRoot;

	[SerializeField]
	private SummonSnapScroll summonSnapScroll;

	[SerializeField]
	private GodsSummonButtonsPanel summonButtonsPanel;

	[SerializeField]
	private RectTransform previewInfoButton;

	private readonly List<GodsSummonCardUI> _altarCards;

	private IFeatureTutorial _featureTutorial;

	private IFeatureTimer _featureTimer;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnFindTapHandler()
	{
	}

	public void OnInfoTapHandler()
	{
	}

	public void OnPreviewInfoTapHandler()
	{
	}

	private void TriggerOpen()
	{
	}

	private void SetupAltars()
	{
	}

	private void SetupGods()
	{
	}
}

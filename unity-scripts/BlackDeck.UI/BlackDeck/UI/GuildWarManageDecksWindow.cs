using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildWarManageDecksWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private List<GuildWarManageDeckPanel> decks;

	private IFeatureDecks _featureDecks;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureTutorial _featureTutorial;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	private void TriggerOpen()
	{
	}

	private void SetupDecks()
	{
	}
}

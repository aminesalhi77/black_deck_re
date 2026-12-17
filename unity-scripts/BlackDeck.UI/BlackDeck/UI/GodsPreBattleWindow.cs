using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsPreBattleWindow : BaseWindow, ITopPanelWindow
{
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DecksPreBattlePanel enemyDecks;

	[SerializeField]
	private DecksPreBattlePanel myDecks;

	private IFeatureTutorial _featureTutorial;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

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

	private void OnAutoEquipDeckHandler(string changedDeckId)
	{
	}

	public void Setup(IReadOnlyList<IDeckCard> cards)
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void AfterOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void AfterClose()
	{
	}

	public void OnBattleTap()
	{
	}
}

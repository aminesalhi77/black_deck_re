using UnityEngine;

namespace BlackDeck.UI;

internal sealed class ArenaPanelDefence : ArenaPanel
{
	[SerializeField]
	private DecksPreBattlePanel decksPanel;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	public override void OnCreate()
	{
	}

	public override void OnOpen(ITabInfoPayload payload)
	{
	}

	public override void OnRefresh()
	{
	}

	public override void ResetElement()
	{
	}

	private void OnAutoEquipDeckHandler(string changedDeckId)
	{
	}

	public void OnEditTap()
	{
	}
}

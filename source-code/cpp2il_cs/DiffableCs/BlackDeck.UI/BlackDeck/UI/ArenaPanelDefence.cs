namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArenaPanelDefence : ArenaPanel
{
	[SerializeField]
	private DecksPreBattlePanel decksPanel; //Field offset: 0x30
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x38
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x40

	public ArenaPanelDefence() { }

	private void OnAutoEquipDeckHandler(string changedDeckId) { }

	public virtual void OnCreate() { }

	public void OnEditTap() { }

	public virtual void OnOpen(ITabInfoPayload payload) { }

	public virtual void OnRefresh() { }

	public virtual void ResetElement() { }

}


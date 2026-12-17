namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArenaPanelPlayerInfo : BaseElement
{
	[SerializeField]
	private TMP_Text playerPosition; //Field offset: 0x30
	[SerializeField]
	private ArenaPlayerInfo playerInfo; //Field offset: 0x38
	[SerializeField]
	[Space]
	private List<GameObject> panelObjects; //Field offset: 0x40

	public ArenaPanelPlayerInfo() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetActive(bool b) { }

	public void Setup(IDataModelArenaPlayer profile, NetworkGuildInfo guildInfo, bool isPlayer = false) { }

}


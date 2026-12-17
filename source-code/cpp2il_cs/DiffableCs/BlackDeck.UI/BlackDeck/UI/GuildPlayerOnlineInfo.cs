namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildPlayerOnlineInfo : MonoBehaviour
{
	[SerializeField]
	private TMP_Text orangeStateLabel; //Field offset: 0x20
	[SerializeField]
	private TMP_Text redStateLabel; //Field offset: 0x28
	[SerializeField]
	[Space]
	private GameObject greenState; //Field offset: 0x30
	[SerializeField]
	private GameObject orangeState; //Field offset: 0x38
	[SerializeField]
	private GameObject redState; //Field offset: 0x40

	public GuildPlayerOnlineInfo() { }

	private string GetLabel(int days) { }

	public void Setup(IDataModelArenaPlayer data) { }

}


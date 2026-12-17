namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class MissionPanelList : MonoBehaviour
{
	[SerializeField]
	private RectTransform container; //Field offset: 0x20
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x28
	protected List<MissionPanel> missionPanels; //Field offset: 0x30

	public List<MissionPanel> MissionPanels
	{
		 get { } //Length: 8
	}

	public MissionPanelList() { }

	public List<MissionPanel> get_MissionPanels() { }

	public void ResetElement() { }

	public void Setup(IEnumerable<IDataModelMission> missions, IEnumerable<IDataModelMission> rawMissions, bool resetScroll = true) { }

}


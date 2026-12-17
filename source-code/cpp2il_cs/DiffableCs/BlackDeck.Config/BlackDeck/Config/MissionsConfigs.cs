namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "MissionsConfigs", menuName = "ScriptableObject/Missions/MissionsConfigs", order = 102)]
[Nullable(0)]
[NullableContext(1)]
internal class MissionsConfigs : BaseConfig, IConfigMissions, IAutoConfigurable
{
	[SerializeField]
	private List<MissionConfig> missions; //Field offset: 0x18
	private Dictionary<String, IConfigMission> missionsIdCache; //Field offset: 0x20
	private Dictionary<Int32, IConfigMission> missionsIndexCache; //Field offset: 0x28

	private override IReadOnlyList<IConfigMission> BlackDeck.IConfigMissions.Missions
	{
		private get { } //Length: 8
	}

	public MissionsConfigs() { }

	private override IReadOnlyList<IConfigMission> BlackDeck.IConfigMissions.get_Missions() { }

	private override IConfigMission BlackDeck.IConfigMissions.GetMission(string missionId) { }

	private override IConfigMission BlackDeck.IConfigMissions.GetMission(int index) { }

	public override IConfigMission GetMissionPrevious(IConfigMission mission) { }

	public override IEnumerable<IConfigMission> GetMissions(Func<IConfigMission, Boolean> predicate) { }

	public override void UpdateConfig(bool strict) { }

}


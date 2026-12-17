namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TribesConfig", menuName = "ScriptableObject/TribesConfig", order = 23)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigTribes : BaseConfig, IConfigTribes
{
	[SerializeField]
	private string localizationPrefix; //Field offset: 0x18
	[SerializeField]
	private ConfigTribe[] tribes; //Field offset: 0x20
	private ITribe[] _allTribes; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private Dictionary<String, ITribe> _tribeMap; //Field offset: 0x30

	public override IReadOnlyList<ITribe> AllTribes
	{
		 get { } //Length: 8
	}

	public override string LocalizationPrefix
	{
		 get { } //Length: 8
	}

	private Dictionary<String, ITribe> TribeMap
	{
		private get { } //Length: 64
	}

	public ConfigTribes() { }

	private Dictionary<String, ITribe> CreateTribeMap() { }

	public override IReadOnlyList<ITribe> get_AllTribes() { }

	public override string get_LocalizationPrefix() { }

	private Dictionary<String, ITribe> get_TribeMap() { }

	public override bool TryGetTribe(string tag, out ITribe tribe) { }

	public override bool TryGetTribe(IEnumerable<String> tags, out ITribe tribe) { }

}


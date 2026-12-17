namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildDonationLimits", menuName = "ScriptableObject/Guilds/GuildDonationLimits", order = 103)]
public class ConfigGuildDonationLimits : BaseConfig, IConfigGuildDonationLimits, IAutoConfigurable
{
	[Nullable(1)]
	[SerializeField]
	internal List<ConfigGuildDonation> configGuildDonations; //Field offset: 0x18
	[Nullable(1)]
	private Dictionary<RarityType, List`1<ConfigGuildDonation>> _donationsLimitsDict; //Field offset: 0x20

	public ConfigGuildDonationLimits() { }

	public override int GetDonationHelpLimit(RarityType rarityType, int campaingChapter) { }

	[NullableContext(1)]
	public override IReadOnlyList<IDataLootConfig> GetDonationLoot(RarityType rarityType, int campaingChapter) { }

	public override int GetDonationRequestLimit(RarityType rarityType, int campaingChapter) { }

	private void Prepare() { }

	public override void UpdateConfig(bool strict) { }

}


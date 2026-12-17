namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CheatGuildWarInfo : PoolElement
{
	[SerializeField]
	[Space]
	private TMP_Text warIdText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text dateText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text guildIdText; //Field offset: 0x60
	private string _warId; //Field offset: 0x68
	private string _guildId; //Field offset: 0x70
	private IFeatureCheats _featureCheats; //Field offset: 0x78
	private IFeatureGuilds _featureGuilds; //Field offset: 0x80

	public CheatGuildWarInfo() { }

	public void CopyGuildId() { }

	public void CopyWarId() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SelectGuildId() { }

	public void SelectWarId() { }

	public void Setup(NetworkGuildWarInfo warInfo) { }

}


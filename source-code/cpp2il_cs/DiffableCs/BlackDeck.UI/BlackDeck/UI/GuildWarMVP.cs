namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarMVP : BaseElement
{
	[SerializeField]
	private UserIcon userIcon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text userNameText; //Field offset: 0x38
	[SerializeField]
	private EffectGradientText userNameEffect; //Field offset: 0x40
	private IFeatureGuilds _featureGuilds; //Field offset: 0x48
	private NetworkGuildWarChampion _champion; //Field offset: 0x50

	public GuildWarMVP() { }

	public virtual void OnCreate() { }

	public void OnTap(bool isAttack) { }

	public virtual void ResetElement() { }

	public void Setup(NetworkGuildWarChampion champion) { }

}


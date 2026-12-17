namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossFrameCard : BaseElement
{
	[SerializeField]
	private DefaultButton button; //Field offset: 0x30
	[SerializeField]
	private Transform bossCardRoot; //Field offset: 0x38
	private SpineAnimationCard _card; //Field offset: 0x40
	private bool _isTapped; //Field offset: 0x48
	private IConfigGuildBoss _bossConfig; //Field offset: 0x50
	private IConfigGuildBossDifficulty _bossDifficultyConfig; //Field offset: 0x58

	public SpineAnimationCard Card
	{
		 get { } //Length: 8
	}

	public GuildBossFrameCard() { }

	public SpineAnimationCard get_Card() { }

	public void OnTap() { }

	private void OpenInfoPopUp() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty bossDifficultyConfig, bool isTapped = true) { }

}


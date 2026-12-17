namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossDifficulty : BaseElement
{
	[SerializeField]
	private DownloadImage difficultyIcon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text difficultyText; //Field offset: 0x38

	public GuildBossDifficulty() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigGuildBossDifficulty bossDifficultyConfig) { }

}


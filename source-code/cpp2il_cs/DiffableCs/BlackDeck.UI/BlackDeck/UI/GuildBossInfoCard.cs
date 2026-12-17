namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossInfoCard : StageInfoCardUI
{
	[SerializeField]
	private DownloadImage imageWithMask; //Field offset: 0xD8
	[SerializeField]
	private GameObject maskState; //Field offset: 0xE0
	private string _cardID; //Field offset: 0xE8

	public GuildBossInfoCard() { }

	public virtual void ResetElement() { }

	protected virtual void SetupImage(string cardID) { }

	private void UpdateImageStates() { }

}


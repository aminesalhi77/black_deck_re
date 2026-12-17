namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArenaLeagueIcon : BaseElement
{
	[SerializeField]
	private TMP_Text positionLabel; //Field offset: 0x30
	[SerializeField]
	private DownloadImage main; //Field offset: 0x38
	[SerializeField]
	private DownloadImage number; //Field offset: 0x40
	private bool _isShowCurrentLeague; //Field offset: 0x48

	public ArenaLeagueIcon() { }

	private void OnEnable() { }

	public virtual void ResetElement() { }

	public void SetupLeagueIcon(Leagues leagues, int position = -1, bool isShowCurrentLeague = true) { }

	private void UpdateSprite(Leagues league, int position) { }

}


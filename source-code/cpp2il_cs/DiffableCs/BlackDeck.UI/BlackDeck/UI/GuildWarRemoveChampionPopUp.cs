namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildWarRemoveChampionPopUp : GuildWarPositionPopUpBase<GuildWarRemoveChampionPopUpData>
{
	[FormerlySerializedAs("_removeChampionIcon")]
	[Header("Controller")]
	[SerializeField]
	private GameObject removeChampionIcon; //Field offset: 0x128
	[SerializeField]
	private GameObject bastions; //Field offset: 0x130
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x138
	private IFeatureGuilds _featureGuilds; //Field offset: 0x140

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildWarRemoveChampionPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnRoleChanged(bool isPromoted) { }

	protected virtual void ResetWindow() { }

}


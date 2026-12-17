namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class RoleChangedPopUp : BaseWindowWithData<RoleChangedWindowData>, IGuildWindow
{
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x120
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x128
	[SerializeField]
	private GameObject promotedState; //Field offset: 0x130
	[SerializeField]
	private GameObject demotedState; //Field offset: 0x138
	private IFeatureGuilds _featureGuilds; //Field offset: 0x140

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public RoleChangedPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

}


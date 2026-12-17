namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UserIcon : BaseElement
{
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text rankText; //Field offset: 0x38
	[SerializeField]
	private GameObject rankState; //Field offset: 0x40

	public UserIcon() { }

	public virtual void ResetElement() { }

	public void Setup(NetworkUserInfo userInfo) { }

	public void Setup(int avatarIndex, int rank) { }

}


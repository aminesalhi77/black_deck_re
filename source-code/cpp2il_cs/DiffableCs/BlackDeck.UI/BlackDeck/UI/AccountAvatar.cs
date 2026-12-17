namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AccountAvatar : PoolElement
{
	[NullableContext(0)]
	internal sealed class AvatarSelectedDelegate : MulticastDelegate
	{

		public AvatarSelectedDelegate(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(int index, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(int index) { }

	}

	[CompilerGenerated]
	private AvatarSelectedDelegate OnSelected; //Field offset: 0x50
	[SerializeField]
	private DownloadImage avatarImage; //Field offset: 0x58
	[SerializeField]
	private GameObject avatartPickGo; //Field offset: 0x60
	[SerializeField]
	private Material grayScaleMaterial; //Field offset: 0x68
	private bool _selected; //Field offset: 0x70
	private bool _isActive; //Field offset: 0x71
	private string _disableTooltip; //Field offset: 0x78
	private AvatarGroupType _avatarGroupType; //Field offset: 0x80
	private IFeatureCardSkins _featureCardSkins; //Field offset: 0x88
	[CompilerGenerated]
	private int <Index>k__BackingField; //Field offset: 0x90

	public event AvatarSelectedDelegate OnSelected
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public int Index
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsActive
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public AccountAvatar() { }

	[CompilerGenerated]
	public void add_OnSelected(AvatarSelectedDelegate value) { }

	[CompilerGenerated]
	public int get_Index() { }

	public bool get_IsActive() { }

	public void OnClicked() { }

	public virtual void OnCreate() { }

	[CompilerGenerated]
	public void remove_OnSelected(AvatarSelectedDelegate value) { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	public void set_Index(int value) { }

	public void set_IsActive(bool value) { }

	private void SetActive(bool value) { }

	public void SetAvatarGroupType(AvatarGroupType avatarGroupType) { }

	public void SetAvatarSprite(string spriteName) { }

	public void SetDisableTooltip(string tooltip) { }

	public void SetSelected(bool bSelected) { }

}


namespace Facebook.Unity;

internal abstract class FacebookGameObject : MonoBehaviour, IFacebookCallbackHandler
{
	[CompilerGenerated]
	private IFacebookImplementation <Facebook>k__BackingField; //Field offset: 0x20

	public IFacebookImplementation Facebook
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected FacebookGameObject() { }

	public void Awake() { }

	[CompilerGenerated]
	public IFacebookImplementation get_Facebook() { }

	public override void OnAppRequestsComplete(string message) { }

	protected override void OnAwake() { }

	public override void OnGetAppLinkComplete(string message) { }

	public override void OnInitComplete(string message) { }

	public override void OnLoginComplete(string message) { }

	public override void OnLogoutComplete(string message) { }

	public override void OnShareLinkComplete(string message) { }

	[CompilerGenerated]
	public void set_Facebook(IFacebookImplementation value) { }

}


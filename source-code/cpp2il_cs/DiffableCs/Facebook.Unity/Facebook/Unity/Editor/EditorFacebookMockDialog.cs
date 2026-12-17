namespace Facebook.Unity.Editor;

internal abstract class EditorFacebookMockDialog : MonoBehaviour
{
	private Rect modalRect; //Field offset: 0x20
	private GUIStyle modalStyle; //Field offset: 0x30
	[CompilerGenerated]
	private Callback<ResultContainer> <Callback>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <CallbackID>k__BackingField; //Field offset: 0x40

	public Callback<ResultContainer> Callback
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string CallbackID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected abstract string DialogTitle
	{
		 get { } //Length: 0
	}

	protected EditorFacebookMockDialog() { }

	protected abstract void DoGui() { }

	[CompilerGenerated]
	protected Callback<ResultContainer> get_Callback() { }

	[CompilerGenerated]
	protected string get_CallbackID() { }

	protected abstract string get_DialogTitle() { }

	public void OnGUI() { }

	private void OnGUIDialog(int windowId) { }

	protected override void SendCancelResult() { }

	protected override void SendErrorResult(string errorMessage) { }

	protected abstract void SendSuccessResult() { }

	[CompilerGenerated]
	public void set_Callback(Callback<ResultContainer> value) { }

	[CompilerGenerated]
	public void set_CallbackID(string value) { }

	public void Start() { }

}


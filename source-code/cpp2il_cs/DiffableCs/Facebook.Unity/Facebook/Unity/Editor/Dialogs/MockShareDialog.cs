namespace Facebook.Unity.Editor.Dialogs;

internal class MockShareDialog : EditorFacebookMockDialog
{
	[CompilerGenerated]
	private string <SubTitle>k__BackingField; //Field offset: 0x48

	protected virtual string DialogTitle
	{
		 get { } //Length: 108
	}

	public private string SubTitle
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public MockShareDialog() { }

	protected virtual void DoGui() { }

	private string GenerateFakePostID() { }

	protected virtual string get_DialogTitle() { }

	[CompilerGenerated]
	private string get_SubTitle() { }

	protected virtual void SendCancelResult() { }

	protected virtual void SendSuccessResult() { }

	[CompilerGenerated]
	public void set_SubTitle(string value) { }

}


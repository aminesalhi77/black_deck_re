namespace Facebook.Unity.Editor.Dialogs;

internal class EmptyMockDialog : EditorFacebookMockDialog
{
	[CompilerGenerated]
	private string <EmptyDialogTitle>k__BackingField; //Field offset: 0x48

	protected virtual string DialogTitle
	{
		 get { } //Length: 8
	}

	public string EmptyDialogTitle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public EmptyMockDialog() { }

	protected virtual void DoGui() { }

	protected virtual string get_DialogTitle() { }

	[CompilerGenerated]
	public string get_EmptyDialogTitle() { }

	protected virtual void SendSuccessResult() { }

	[CompilerGenerated]
	public void set_EmptyDialogTitle(string value) { }

}


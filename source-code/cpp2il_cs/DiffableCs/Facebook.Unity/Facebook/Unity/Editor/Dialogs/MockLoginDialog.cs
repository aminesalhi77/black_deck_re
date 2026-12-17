namespace Facebook.Unity.Editor.Dialogs;

internal class MockLoginDialog : EditorFacebookMockDialog
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public MockLoginDialog <>4__this; //Field offset: 0x10
		public string graphDomain; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal void <SendSuccessResult>b__0(IGraphResult graphResult) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		public string facebookID; //Field offset: 0x10
		public <>c__DisplayClass4_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass4_1() { }

		internal void <SendSuccessResult>b__1(IGraphResult permResult) { }

	}

	private string accessToken; //Field offset: 0x48

	protected virtual string DialogTitle
	{
		 get { } //Length: 64
	}

	public MockLoginDialog() { }

	protected virtual void DoGui() { }

	protected virtual string get_DialogTitle() { }

	protected virtual void SendSuccessResult() { }

}


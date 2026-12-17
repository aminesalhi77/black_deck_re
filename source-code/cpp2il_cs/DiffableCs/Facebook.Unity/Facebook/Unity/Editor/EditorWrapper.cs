namespace Facebook.Unity.Editor;

internal class EditorWrapper : IEditorWrapper
{
	private IFacebookCallbackHandler callbackHandler; //Field offset: 0x10

	public EditorWrapper(IFacebookCallbackHandler callbackHandler) { }

	public override void Init() { }

	public override void ShowAppRequestMockDialog(Callback<ResultContainer> callback, string callbackId) { }

	private void ShowEmptyMockDialog(Callback<ResultContainer> callback, string callbackId, string title) { }

	public override void ShowLoginMockDialog(Callback<ResultContainer> callback, string callbackId, string permsisions) { }

	public override void ShowMockFriendFinderDialog(Callback<ResultContainer> callback, string subTitle, string callbackId) { }

	public override void ShowMockShareDialog(Callback<ResultContainer> callback, string subTitle, string callbackId) { }

}


namespace Facebook.Unity.Editor;

internal interface IEditorWrapper
{

	public void Init() { }

	public void ShowAppRequestMockDialog(Callback<ResultContainer> callback, string callbackId) { }

	public void ShowLoginMockDialog(Callback<ResultContainer> callback, string callbackId, string permissions) { }

	public void ShowMockFriendFinderDialog(Callback<ResultContainer> callback, string subTitle, string callbackId) { }

	public void ShowMockShareDialog(Callback<ResultContainer> callback, string subTitle, string callbackId) { }

}


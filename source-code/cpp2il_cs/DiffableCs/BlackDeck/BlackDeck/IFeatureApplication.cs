namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureApplication : IFeature
{

	public event Action OnFocus
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnIsBetaAvailableChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OnReady
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public string BuildHash
	{
		 get { } //Length: 0
	}

	public GameMode GameMode
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsBetaAvailable
	{
		 get { } //Length: 0
	}

	public bool IsFatalError
	{
		 get { } //Length: 0
	}

	public bool IsPurchasesAvailable
	{
		 get { } //Length: 0
	}

	public bool IsReady
	{
		 get { } //Length: 0
	}

	public bool OpenDefeatHelpDialog
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnFocus(Action value) { }

	[CompilerGenerated]
	public void add_OnIsBetaAvailableChanged(Action value) { }

	[CompilerGenerated]
	public void add_OnReady(Action value) { }

	public void ChangeServer() { }

	public string get_BuildHash() { }

	public GameMode get_GameMode() { }

	public bool get_IsBetaAvailable() { }

	public bool get_IsFatalError() { }

	public bool get_IsPurchasesAvailable() { }

	public bool get_IsReady() { }

	public bool get_OpenDefeatHelpDialog() { }

	public string GetBuildInfoString() { }

	public bool IsValidBundles() { }

	public void LoadingCompleted() { }

	public void OpenLink(string link) { }

	public void Reconnect() { }

	[CompilerGenerated]
	public void remove_OnFocus(Action value) { }

	[CompilerGenerated]
	public void remove_OnIsBetaAvailableChanged(Action value) { }

	[CompilerGenerated]
	public void remove_OnReady(Action value) { }

	public void SaveStatistics() { }

	public void set_GameMode(GameMode value) { }

	public void set_OpenDefeatHelpDialog(bool value) { }

	public void SetIsBetaAvailable(bool isBetaAvailable) { }

	public UniTask TryShowRateUs() { }

}


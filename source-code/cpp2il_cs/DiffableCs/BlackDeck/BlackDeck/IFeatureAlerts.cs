namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureAlerts : IFeature
{

	public event Action OnChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnChanged(Action value) { }

	public int GetAlertCount(AlertType alertType) { }

	public int GetAlertCount(string alertName) { }

	public void OnSummonPanelTap(AlertType alertType) { }

	public void OpenFeature(LockFeature lockFeature) { }

	[CompilerGenerated]
	public void remove_OnChanged(Action value) { }

	public void UpdateAlert() { }

}


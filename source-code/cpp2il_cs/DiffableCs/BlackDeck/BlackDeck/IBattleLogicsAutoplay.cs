namespace BlackDeck;

[NullableContext(1)]
public interface IBattleLogicsAutoplay
{

	public event Action OnBattleSpeedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool AutoPlayEnable
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnBattleSpeedChanged(Action value) { }

	public void BlockAutoplay() { }

	public void CancelAutoplay() { }

	public bool get_AutoPlayEnable() { }

	public int GetBattleSpeed() { }

	public int GetDisplayableSpeed() { }

	public void OnAutoplayButtonClick() { }

	public void OnXSpeedButtonClick() { }

	[CompilerGenerated]
	public void remove_OnBattleSpeedChanged(Action value) { }

	public void Reset() { }

	public void RestorePlayerSettings() { }

	public void SetStateAutoplayButton(bool state, bool animation = true, bool sendAnalytics = true) { }

	public void StopAutoplay() { }

}


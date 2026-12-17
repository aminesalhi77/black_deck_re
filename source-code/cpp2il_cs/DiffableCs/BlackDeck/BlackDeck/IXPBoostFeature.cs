namespace BlackDeck;

[NullableContext(1)]
public interface IXPBoostFeature : IFeature
{

	public event Action<Boolean> OnStateChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsActive
	{
		 get { } //Length: 0
	}

	public bool IsBoostEndSoon
	{
		 get { } //Length: 0
	}

	public bool IsNeedResetShowTimer
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnStateChanged(Action<Boolean> value) { }

	public void CheckToActivate() { }

	public bool get_IsActive() { }

	public bool get_IsBoostEndSoon() { }

	public bool get_IsNeedResetShowTimer() { }

	public string GetTimeLeft() { }

	public bool IsNeedShowPopUp(OfferDisplayArea displayArea) { }

	[CompilerGenerated]
	public void remove_OnStateChanged(Action<Boolean> value) { }

	public void ResetShowPopUpCooldown(bool isNeedReset = true) { }

	public UniTask UseBoost(int amount, CancellationToken token) { }

}


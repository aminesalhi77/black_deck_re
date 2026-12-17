namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FactionDungeonUnlockedPopUp : UnlockedPopUp
{
	[SerializeField]
	private StaticButton bgButton; //Field offset: 0x148
	[SerializeField]
	private GameObject closeButtonState; //Field offset: 0x150
	private IFeatureDungeons _featureDungeons; //Field offset: 0x158
	private bool _isUnlockCloseButton; //Field offset: 0x160

	public FactionDungeonUnlockedPopUp() { }

	public void GoToFactionDungeonsTap() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	public virtual void OnPageChanged() { }

	protected virtual void ResetWindow() { }

}


namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class DungeonNoEnergyPopUp : BaseWindowWithData<DungeonNoEnergyWindowData>
{
	[SerializeField]
	private TMP_Text descriptionText; //Field offset: 0x120
	[SerializeField]
	private TimerBarUI timer; //Field offset: 0x128
	[SerializeField]
	private DownloadImage energyImage; //Field offset: 0x130
	private ILocalization _localization; //Field offset: 0x138
	private IFeatureTimer _featureTimer; //Field offset: 0x140

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public DungeonNoEnergyPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdated() { }

	protected virtual void ResetWindow() { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LetterPanel : PoolElement
{
	[SerializeField]
	private GameObject iconReadState; //Field offset: 0x50
	[SerializeField]
	private GameObject iconUnreadState; //Field offset: 0x58
	[SerializeField]
	private GameObject rewardsState; //Field offset: 0x60
	[SerializeField]
	private GameObject disabledState; //Field offset: 0x68
	[SerializeField]
	private GameObject newState; //Field offset: 0x70
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x78
	[SerializeField]
	private TimerBarUI timerBar; //Field offset: 0x80
	[SerializeField]
	private Transform rewardsRoot; //Field offset: 0x88
	[SerializeField]
	private int maxRewards; //Field offset: 0x90
	private IFeatureMail _featureMail; //Field offset: 0x98
	private IFeatureTimer _featureTimer; //Field offset: 0xA0
	private IFeatureRewards _featureRewards; //Field offset: 0xA8
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0xB0
	private IDataModelLetter _dataLetter; //Field offset: 0xB8
	private readonly List<GameItem> _items; //Field offset: 0xC0

	public string LetterId
	{
		 get { } //Length: 164
	}

	public LetterPanel() { }

	public string get_LetterId() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void Setup(IDataModelLetter dataLetter) { }

	private void UpdateInfo(IDataModelLetter dataLetter) { }

	private void UpdateTimer() { }

}


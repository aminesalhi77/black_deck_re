namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonTypeTab : BaseElement
{
	[SerializeField]
	protected TMP_Text nameText; //Field offset: 0x30
	[SerializeField]
	protected DownloadImage icon; //Field offset: 0x38
	[SerializeField]
	protected TMP_Text countText; //Field offset: 0x40
	[SerializeField]
	protected Color color; //Field offset: 0x48
	[SerializeField]
	protected SummonLiveOpsAlert liveOpsAlert; //Field offset: 0x58
	protected IFeatureSummon FeatureSummon; //Field offset: 0x60
	protected IFeatureLiveOps FeatureLiveOps; //Field offset: 0x68
	[CompilerGenerated]
	private string <SummonType>k__BackingField; //Field offset: 0x70

	public Color Color
	{
		 get { } //Length: 12
	}

	public private string SummonType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public SummonTypeTab() { }

	public Color get_Color() { }

	[CompilerGenerated]
	public string get_SummonType() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_SummonType(string value) { }

	public void Setup(string summonType, string localizationKey, ResourceType resourceType, int amount) { }

	public override void Setup(string summonType, string localizationKey, string iconName, int amount) { }

	protected void SetupNameAndAlert(string summonType, string localizationKey) { }

	public void UpdateResourceCount(int amount) { }

}


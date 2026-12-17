namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildBossProgressPanel : BaseElement
{
	[SerializeField]
	private Slider slider; //Field offset: 0x30
	[SerializeField]
	private List<ProgressChest> lines; //Field offset: 0x38
	[SerializeField]
	private List<Single> checkPoints; //Field offset: 0x40
	private IFeaturePackage _featurePackage; //Field offset: 0x48

	public GuildBossProgressPanel() { }

	[NullableContext(0)]
	public ValueTuple<Int32, Single> CalculateSliderValue(IConfigGuildBossReward rewardConfig, long score) { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardEffectInfoPanel : MonoBehaviour
{
	private readonly List<IPoolElement> _dynamicItems; //Field offset: 0x20
	[SerializeField]
	private CardTitlePanel cardTitlePanel; //Field offset: 0x28
	[SerializeField]
	private BattleCardEffectButtonPanel buttonPanel; //Field offset: 0x30
	[SerializeField]
	private GameObject cardInfo; //Field offset: 0x38
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x40
	[SerializeField]
	private UnitTypeIcon unitTypeIcon; //Field offset: 0x48
	[SerializeField]
	private ScrollRect scrollRect; //Field offset: 0x50
	private IReadOnlyList<IBattleCardEffectUIData> _effectsData; //Field offset: 0x58
	private IFeatureCardEffectInfo _featureCardEffectInfo; //Field offset: 0x60
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x68
	[CompilerGenerated]
	private IBattleCard <BattleCardData>k__BackingField; //Field offset: 0x70

	public private IBattleCard BattleCardData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public BattleCardEffectInfoPanel() { }

	private BattleCardEffectInfoTitleRow CreateHeader(Color color, string text) { }

	[CompilerGenerated]
	public IBattleCard get_BattleCardData() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_BattleCardData(IBattleCard value) { }

	private void SetState(bool isEffectInfo) { }

	public void Setup(IBattleCard battleCard) { }

	private void SetupEffects(AbilityEffectQualityType effectQualityType) { }

	private void SetupInfoPanel() { }

	public void ToggleState() { }

}


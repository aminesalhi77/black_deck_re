//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class LootItem : GameItem
{
	[SerializeField]
	protected ParticlePlay appendFx; //Field offset: 0x158
	[SerializeField]
	protected UIParticle[] appendFxParticles; //Field offset: 0x160
	[SerializeField]
	protected ButtonController button; //Field offset: 0x168
	[SerializeField]
	protected GameObject checkState; //Field offset: 0x170
	[SerializeField]
	protected bool startWithZeroScale; //Field offset: 0x178
	private readonly DisabledState _disabledState; //Field offset: 0x180
	private Sequence _startAnimation; //Field offset: 0x188
	private int _order; //Field offset: 0x190
	private Action<Int32> _onStartAnimation; //Field offset: 0x198
	private bool _isAppendFxNotNull; //Field offset: 0x1A0
	private bool _isAppendParticlesFxNotNull; //Field offset: 0x1A1
	private readonly List<Single> _appendFxParticlesScales; //Field offset: 0x1A8
	private bool _isCheckStateNotNull; //Field offset: 0x1B0
	private bool _isButtonNotNull; //Field offset: 0x1B1
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x1B8
	private IFeatureApplication _featureApplication; //Field offset: 0x1C0
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x1C8

	public LootItem() { }

	private void EffectTask(float delay, int order) { }

	private void OnCompleteAnimation() { }

	public virtual void OnCreate() { }

	private void OnStartAnimation() { }

	public void ResetAnimation() { }

	public virtual void ResetElement() { }

	public void SetCard(string cardId, int amount) { }

	public void SetDisabledState(bool isDisabledState) { }

	public void SetItem(IDataModelItem inItem) { }

	public void SetScaleFxParticles(float scale = 1) { }

	public virtual void ShowInfo(CardInfoPage page = -1) { }

	public void ShowInfo() { }

	public void ShowInstantly() { }

	public void StartAnimation(float delay, int order, Action<Int32> onStartAnimation = null) { }

}


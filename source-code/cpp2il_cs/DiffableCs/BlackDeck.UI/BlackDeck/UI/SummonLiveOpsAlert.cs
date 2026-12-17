namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonLiveOpsAlert : BaseElement
{
	[SerializeField]
	private TextMeshProUGUI text; //Field offset: 0x30
	[SerializeField]
	private GameObject defaultBackState; //Field offset: 0x38
	[SerializeField]
	private GameObject specialBackState; //Field offset: 0x40
	[SerializeField]
	private DownloadImage imageBack; //Field offset: 0x48
	[SerializeField]
	private LiveOpsEffect specialEffect; //Field offset: 0x50
	[SerializeField]
	private MoveYAnimation moveYAnimation; //Field offset: 0x58
	[SerializeField]
	private DownloadImage[] items; //Field offset: 0x60
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x68
	private Animator _animator; //Field offset: 0x70

	public SummonLiveOpsAlert() { }

	protected virtual void Awake() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	private void SetDefaultEffect() { }

	private void SetFeaturedEventEffect() { }

	public void Setup(LiveOpsEventType type, string id) { }

	private void Setup(string id, string localizationFormat) { }

}


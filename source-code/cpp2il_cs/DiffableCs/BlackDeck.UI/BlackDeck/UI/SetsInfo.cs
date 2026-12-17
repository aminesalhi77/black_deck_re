namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SetsInfo : BaseElement
{
	[SerializeField]
	private Transform setInfoIconsRoot; //Field offset: 0x30
	[SerializeField]
	private GameObject normalState; //Field offset: 0x38
	[SerializeField]
	private GameObject noneState; //Field offset: 0x40
	private IFeatureEquipmentCollection _featureEquipmentCollection; //Field offset: 0x48
	private IFeatureRank _featureRank; //Field offset: 0x50
	private IDeckCard _deckCard; //Field offset: 0x58
	private readonly List<SetInfoIcon> _setInfoIcons; //Field offset: 0x60
	private bool _isArtifactsLocked; //Field offset: 0x68
	private bool _isNoneState; //Field offset: 0x69
	private Tween _animationTween; //Field offset: 0x70
	private int _animationIndex; //Field offset: 0x78

	public SetsInfo() { }

	public void OnInfoTap() { }

	private void ProcessAnimation() { }

	public void Refresh() { }

	private void ResetAnimation() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

	public void StartAnimation(int index) { }

}


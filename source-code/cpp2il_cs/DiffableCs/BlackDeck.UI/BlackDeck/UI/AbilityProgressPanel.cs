namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AbilityProgressPanel : BaseElement
{
	[SerializeField]
	private RectTransform progressRect; //Field offset: 0x30
	[SerializeField]
	private Transform root; //Field offset: 0x38
	[SerializeField]
	private GameObject normalState; //Field offset: 0x40
	[SerializeField]
	private GameObject activeState; //Field offset: 0x48
	[SerializeField]
	private ParticlePlay fx; //Field offset: 0x50
	[SerializeField]
	private float border; //Field offset: 0x58
	[SerializeField]
	private float space; //Field offset: 0x5C
	private readonly List<ProgressFill> _progresses; //Field offset: 0x60

	public AbilityProgressPanel() { }

	public virtual void ResetElement() { }

	private void ResetProgress() { }

	public void SetProgress(int counter, int totalCount) { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TraitUpgrade : BaseElement
{
	[SerializeField]
	private TraitIcon traitIcon; //Field offset: 0x30
	[SerializeField]
	private GameObject epicState; //Field offset: 0x38
	[SerializeField]
	private GameObject legengaryState; //Field offset: 0x40
	[SerializeField]
	private List<TraitUpgradeLevel> traitEpicsLevels; //Field offset: 0x48
	[SerializeField]
	private List<TraitUpgradeLevel> traitLegengaryLevels; //Field offset: 0x50

	public TraitUpgrade() { }

	public virtual void ResetElement() { }

	public void Setup(int traitLevel, int traitLevelMax) { }

}


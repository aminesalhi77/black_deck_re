namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ArtifactUpgradeStatsPopUp : InfoPopUp
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public int toLevel; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(UpIcon i) { }

	}

	[NullableContext(0)]
	internal class UpIcon
	{
		[Nullable(1)]
		public Sprite sprite; //Field offset: 0x10
		public int level; //Field offset: 0x18
		public bool isLight; //Field offset: 0x1C

		public UpIcon() { }

	}

	[SerializeField]
	private Image icon; //Field offset: 0x1B8
	[SerializeField]
	private GameObject lightState; //Field offset: 0x1C0
	[SerializeField]
	private ArtifactUpgradeStats upgradeStats; //Field offset: 0x1C8
	[SerializeField]
	private UpIcon[] icons; //Field offset: 0x1D0

	public ArtifactUpgradeStatsPopUp() { }

	protected virtual void ResetWindow() { }

	public void Setup(IDataModelEquipment dataEquipment, int toLevel, RectTransform rect) { }

}


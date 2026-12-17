namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BigAlertPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <SetupMaxLevelReachedEpicLegendState>b__9_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public TownHallWindow targetWindow; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		internal bool <SetupMaxLevelReachedEpicLegendState>b__1(IBaseWindow window) { }

	}

	[SerializeField]
	private GameObject alertIconState; //Field offset: 0x30
	[SerializeField]
	private GameObject townHallAlertIconState; //Field offset: 0x38
	[SerializeField]
	private TMP_Text alertText; //Field offset: 0x40
	[SerializeField]
	private GameObject buttonState; //Field offset: 0x48
	[Nullable(2)]
	private Action _onGoTap; //Field offset: 0x50

	public BigAlertPanel() { }

	public void OnGoTap() { }

	public virtual void ResetElement() { }

	public void SetupEvolveAlertState(bool isMaxLevel, bool isMaxRank, int maxLevel) { }

	public void SetupMaxLevelReachedEpicLegendState() { }

	public void SetupMaxLevelReachedState(bool isMaxRank) { }

	public void SetupUpgradeSkillsState() { }

}


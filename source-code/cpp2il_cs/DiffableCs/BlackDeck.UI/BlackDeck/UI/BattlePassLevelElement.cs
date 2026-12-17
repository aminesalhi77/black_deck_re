namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattlePassLevelElement : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__18_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__18_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__18_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__18_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__18_4; //Field offset: 0x28
		[Nullable(0)]
		public static Func<IDataModelMission, Boolean> <>9__18_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <Setup>b__18_0(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <Setup>b__18_1(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <Setup>b__18_2(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <Setup>b__18_3(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <Setup>b__18_4(IDataModelMission m) { }

		[NullableContext(0)]
		internal bool <Setup>b__18_5(IDataModelMission m) { }

	}

	[SerializeField]
	private BattlePassRewardItem freeReward; //Field offset: 0x50
	[SerializeField]
	private BattlePassRewardItem defaultReward; //Field offset: 0x58
	[SerializeField]
	private BattlePassRewardItem premiumReward; //Field offset: 0x60
	[SerializeField]
	private BattlePassRewardItem freeZeroReward; //Field offset: 0x68
	[SerializeField]
	private BattlePassRewardItem defaultZeroReward; //Field offset: 0x70
	[SerializeField]
	private BattlePassRewardItem premiumZeroReward; //Field offset: 0x78
	[SerializeField]
	private BattlePassRewardItem chestReward; //Field offset: 0x80
	[SerializeField]
	private GameObject defaultLevelState; //Field offset: 0x88
	[SerializeField]
	private GameObject zeroLevelState; //Field offset: 0x90
	[SerializeField]
	private GameObject bonusLevelState; //Field offset: 0x98
	[SerializeField]
	private TMP_Text levelIndex; //Field offset: 0xA0
	[SerializeField]
	private GameObject buyLevelPanel; //Field offset: 0xA8
	[SerializeField]
	private GameObject bonusLevelPanel; //Field offset: 0xB0
	[SerializeField]
	private GameObject lockedBackground; //Field offset: 0xB8
	[SerializeField]
	private GameObject starIcon; //Field offset: 0xC0
	[SerializeField]
	private GameObject blackGradient; //Field offset: 0xC8
	[SerializeField]
	private GameObject goldGradient; //Field offset: 0xD0
	[SerializeField]
	private GameObject bottomChain; //Field offset: 0xD8

	public BattlePassLevelElement() { }

	public void OnBuyLevelClicked() { }

	public void Setup(BattlePassDynamicGridController controller) { }

}


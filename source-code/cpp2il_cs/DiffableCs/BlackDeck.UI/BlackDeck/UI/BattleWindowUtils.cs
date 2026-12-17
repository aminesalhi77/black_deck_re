namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleWindowUtils : IBattleWindowUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public Action onClick; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		internal void <OpenLeaveWindow>b__0() { }

	}

	[CompilerGenerated]
	private BattleWindowFields <Fields>k__BackingField; //Field offset: 0x10

	public private BattleWindowFields Fields
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BattleWindowUtils() { }

	public override void ClearDebug() { }

	[CompilerGenerated]
	private BattleWindowFields get_Fields() { }

	public override void HideBalanceInfoDebug() { }

	public override void HideTurnBasedDebug() { }

	public void OpenAutoplayInfo(Vector3 position) { }

	public void OpenLeaveWindow(GameMode gameMode, Action onClick) { }

	public void ResetElement() { }

	[CompilerGenerated]
	public void set_Fields(BattleWindowFields value) { }

	public override void SetMoveInfoDebug(bool isMoveInfoDebug) { }

	public override void SetPowersInfoDebug(bool isPowersInfoDebug) { }

	public override void ShowBalanceInfoDebug() { }

	public override void ShowTurnBasedDebug() { }

}


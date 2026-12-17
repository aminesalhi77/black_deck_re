namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(BattleWindowFields))]
public class BattleWindow : BaseWindow, IBattleWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public BattleWindow <>4__this; //Field offset: 0x10
		public Vector3 position; //Field offset: 0x18

		public <>c__DisplayClass29_0() { }

		internal void <OnAutoplayButtonClick>b__0() { }

	}

	private BattleWindowFields _fields; //Field offset: 0x118
	private BattleWindowAsset _asset; //Field offset: 0x120
	private BattleWindowAnimation _animation; //Field offset: 0x128
	private BattleWindowFX _fx; //Field offset: 0x130
	private BattleWindowLogic _logic; //Field offset: 0x138
	private BattleWindowUtils _utils; //Field offset: 0x140
	private IFeatureBattle _featureBattle; //Field offset: 0x148
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x150
	private IFeatureLogin _featureLogin; //Field offset: 0x158
	private IFeatureApplication _featureApplication; //Field offset: 0x160

	public override IBattleWindowAnimation Animation
	{
		 get { } //Length: 8
	}

	public override IBattleWindowAsset Asset
	{
		 get { } //Length: 8
	}

	public override IBattleWindowFields Fields
	{
		 get { } //Length: 8
	}

	public override IBattleWindowFX FX
	{
		 get { } //Length: 8
	}

	public override IBattleWindowLogic Logic
	{
		 get { } //Length: 8
	}

	public override IBattleWindowUtils Utils
	{
		 get { } //Length: 8
	}

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public BattleWindow() { }

	public override void ForceReset() { }

	public override IBattleWindowAnimation get_Animation() { }

	public override IBattleWindowAsset get_Asset() { }

	public override IBattleWindowFields get_Fields() { }

	public override IBattleWindowFX get_FX() { }

	public override IBattleWindowLogic get_Logic() { }

	public override IBattleWindowUtils get_Utils() { }

	public virtual WindowType get_WindowType() { }

	public void OnAutoplayButtonClick() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	public void OnLeaveButtonClick() { }

	protected virtual void OnOpen() { }

	public void OnXSpeedButtonClick() { }

	protected virtual void ResetWindow() { }

	private void SetupEnemyInfo() { }

}


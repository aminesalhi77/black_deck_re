namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(BattleCardUIButton))]
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(BattleCardUIFields))]
public class BattleCardUI : CardBaseUI, IBattleCardUI
{
	[CompilerGenerated]
	private BattleCardUIFields <Fields>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private BattleCardUIButton <Button>k__BackingField; //Field offset: 0x98
	private BattleCardUILogic _logic; //Field offset: 0xA0
	private BattleCardUIFX _fx; //Field offset: 0xA8
	[CompilerGenerated]
	private Vector3 <PositionOnDesk>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Vector2 <ScaleDefault>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private CardOrderEffectsType <Order>k__BackingField; //Field offset: 0xC4
	public IFeatureBattle FeatureBattle; //Field offset: 0xC8
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0xD0

	public private BattleCardUIButton Button
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private BattleCardUIFields Fields
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override IBattleCardUIFX FX
	{
		 get { } //Length: 8
	}

	public override IBattleCardUILogic Logic
	{
		 get { } //Length: 8
	}

	public override CardOrderEffectsType Order
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override Vector3 PositionOnDesk
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override Vector2 ScaleDefault
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BattleCardUI() { }

	[CompilerGenerated]
	public BattleCardUIButton get_Button() { }

	[CompilerGenerated]
	public BattleCardUIFields get_Fields() { }

	public override IBattleCardUIFX get_FX() { }

	public override IBattleCardUILogic get_Logic() { }

	[CompilerGenerated]
	public override CardOrderEffectsType get_Order() { }

	[CompilerGenerated]
	public override Vector3 get_PositionOnDesk() { }

	[CompilerGenerated]
	public override Vector2 get_ScaleDefault() { }

	public virtual void OnCreate() { }

	public override void OnPress() { }

	public override void OnTap() { }

	protected virtual bool RarityFrameVisible() { }

	public override void Release() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_Button(BattleCardUIButton value) { }

	[CompilerGenerated]
	private void set_Fields(BattleCardUIFields value) { }

	[CompilerGenerated]
	public override void set_Order(CardOrderEffectsType value) { }

	[CompilerGenerated]
	public override void set_PositionOnDesk(Vector3 value) { }

	[CompilerGenerated]
	public override void set_ScaleDefault(Vector2 value) { }

	public override void Setup(IBattleCard card) { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleWindowFX : IBattleWindowFX
{
	private float _scale; //Field offset: 0x10
	[CompilerGenerated]
	private BattleWindowFields <Fields>k__BackingField; //Field offset: 0x18
	private readonly Dictionary<IBattleCardUI, CardDamageEffectsUI> _uiDamageFxByCard; //Field offset: 0x20
	private readonly Dictionary<IBattleCardUI, CardEffectsUI> _fxByCard; //Field offset: 0x28
	private readonly List<CardEffectsUI> _animationFxEffects; //Field offset: 0x30

	public private BattleWindowFields Fields
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BattleWindowFX() { }

	private CardEffectsUI CreateEffect(bool isFront = false) { }

	[CompilerGenerated]
	private BattleWindowFields get_Fields() { }

	private CardEffectsUI GetEffect(IBattleCardUI card, bool create = false, bool isFront = false) { }

	private CardDamageEffectsUI GetUIDamageEffect(IBattleCardUI card) { }

	public override void HideDamageBubble(IBattleCardUI cardUI) { }

	public override void PlayFX(IBattleCardUI cardUI, CardParticleEffectsType type, bool isFrontFx, Action callback) { }

	public override void PlayFX(IBattleCardUI cardUI, CardCanvasEffectsType type) { }

	[NullableContext(2)]
	public override void PlayFX(IBattleCardUI cardUI, CardAnimationEffectsType type, Action callback = null, Action animationCallback = null) { }

	public void ResetElement() { }

	[CompilerGenerated]
	public void set_Fields(BattleWindowFields value) { }

	public void SetScale(float scale) { }

	public override void SetState(bool state, IBattleCardUI cardUI) { }

	public override void ShowDamageBubble(IBattleCardUI cardUI, BigNumber damage, BattleCardUIDamageEffectType type) { }

	public override void StopFX(IBattleCardUI cardUI, CardCanvasEffectsType type) { }

	public void UpdateOrder(IBattleCardUI cardUI, CardOrderEffectsType order) { }

}


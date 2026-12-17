namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardEffectUIData
{
	[CompilerGenerated]
	private CardParticleEffectsType <ParticleType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private CardCanvasEffectsType <CanvasType>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private CardAnimationEffectsType <AnimationType>k__BackingField; //Field offset: 0x18
	private Tween _tween; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IsPlay>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private RectTransform <FollowTarget>k__BackingField; //Field offset: 0x30

	public CardAnimationEffectsType AnimationType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public CardCanvasEffectsType CanvasType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool FollowRotation
	{
		 get { } //Length: 36
	}

	public RectTransform FollowTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsPlay
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public CardParticleEffectsType ParticleType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Tween Tween
	{
		 get { } //Length: 8
		 set { } //Length: 76
	}

	public CardEffectUIData(CardParticleEffectsType particleType) { }

	public CardEffectUIData(CardCanvasEffectsType canvasType) { }

	public CardEffectUIData(CardAnimationEffectsType animationType) { }

	[CompilerGenerated]
	public CardAnimationEffectsType get_AnimationType() { }

	[CompilerGenerated]
	public CardCanvasEffectsType get_CanvasType() { }

	public bool get_FollowRotation() { }

	[CompilerGenerated]
	public RectTransform get_FollowTarget() { }

	[CompilerGenerated]
	public bool get_IsPlay() { }

	[CompilerGenerated]
	public CardParticleEffectsType get_ParticleType() { }

	public Tween get_Tween() { }

	[CompilerGenerated]
	public void set_AnimationType(CardAnimationEffectsType value) { }

	[CompilerGenerated]
	public void set_CanvasType(CardCanvasEffectsType value) { }

	[CompilerGenerated]
	public void set_FollowTarget(RectTransform value) { }

	[CompilerGenerated]
	public void set_IsPlay(bool value) { }

	[CompilerGenerated]
	public void set_ParticleType(CardParticleEffectsType value) { }

	public void set_Tween(Tween value) { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BattleWindowAnimation : IBattleWindowAnimation
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Tween, Boolean> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ResetElement>b__0_0(Tween animation) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		[Nullable(0)]
		public BattleWindowAnimation <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IBattleCardUI cardUI; //Field offset: 0x18
		public Vector3 baseScale; //Field offset: 0x20
		public float duration; //Field offset: 0x2C
		public BattleTeamType cardTeamType; //Field offset: 0x30
		[Nullable(0)]
		public Action onFinish; //Field offset: 0x38

		public <>c__DisplayClass16_0() { }

		internal void <MoveToPosition>g__Action1|0() { }

		internal void <MoveToPosition>g__Action2|1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public Action onCompleteHit; //Field offset: 0x10
		[Nullable(0)]
		public IBattleCardUI attackCardUI; //Field offset: 0x18
		[Nullable(0)]
		public BattleWindowAnimation <>4__this; //Field offset: 0x20
		[Nullable(0)]
		public Action onCompleteFull; //Field offset: 0x28
		public BattleTeamType attackCardTeamType; //Field offset: 0x30

		public <>c__DisplayClass17_0() { }

		internal void <BaseAttack>g__Action1|0() { }

		internal void <BaseAttack>g__Action2|1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_1
	{
		public Vector3 endScale; //Field offset: 0x10
		public float duration1; //Field offset: 0x1C
		[Nullable(0)]
		public <>c__DisplayClass17_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass17_1() { }

		internal void <BaseAttack>g__Action4|2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		[Nullable(0)]
		public BattleWindowAnimation <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IBattleCardUI attackCardUI; //Field offset: 0x18
		[Nullable(0)]
		public IBattleCardUI targetCardUI; //Field offset: 0x20
		public ParticleArrowType type; //Field offset: 0x28
		[Nullable(0)]
		public Action onCompleteHit; //Field offset: 0x30
		public Vector3 endScale; //Field offset: 0x38
		[Nullable(0)]
		public Action onCompleteFull; //Field offset: 0x48
		public BattleTeamType attackCardTeamType; //Field offset: 0x50

		public <>c__DisplayClass18_0() { }

		internal void <RangedAttack>g__Action1|0() { }

		internal void <RangedAttack>g__Action2|1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(0)]
		public IBattleCardUI cardUI; //Field offset: 0x10
		public Vector3 endScale; //Field offset: 0x18
		public float duration; //Field offset: 0x24

		public <>c__DisplayClass19_0() { }

		internal void <AttackScale>g__Action3|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		[Nullable(0)]
		public Action onCompleteHit; //Field offset: 0x10
		[Nullable(0)]
		public ArrowsParticlesUI arrow; //Field offset: 0x18

		public <>c__DisplayClass21_0() { }

		internal void <EffectArrow>g__Action|0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public BattleWindowAnimation <>4__this; //Field offset: 0x10
		[Nullable(0)]
		public IBattleCardUI cardUI; //Field offset: 0x18

		public <>c__DisplayClass22_0() { }

		internal void <ScaleShakeAnimation>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_1
	{
		public Vector3 endScale; //Field offset: 0x10
		[Nullable(0)]
		public <>c__DisplayClass22_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass22_1() { }

		internal void <ScaleShakeAnimation>g__Action|1() { }

	}

	private const float Epsilon = 0.0001; //Field offset: 0x0
	[CompilerGenerated]
	private BattleWindowFields <Fields>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private BattleWindowLogic <Logic>k__BackingField; //Field offset: 0x18
	private IConfigFightAnimationData _config; //Field offset: 0x20
	private readonly List<Tween> _animations; //Field offset: 0x28
	private bool _cameraIsShake; //Field offset: 0x30

	public private BattleWindowFields Fields
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private BattleWindowLogic Logic
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public BattleWindowAnimation() { }

	private Tweener AddAnimation(Tweener animation) { }

	public override void AttackScale(IBattleCardUI cardUI, float duration) { }

	public override void BaseAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, BattleTeamType attackCardTeamType, Action onCompleteHit, Action onCompleteFull) { }

	private ArrowsParticlesUI CreateArrow(Transform parent, Vector3 start, Vector3 finish) { }

	public override void EffectArrow(Vector3 start, Vector3 finish, ParticleArrowType type, Action onCompleteHit, bool overhead = false) { }

	public override void EffectArrow(RectTransform start, RectTransform finish, ParticleArrowType type, Action onCompleteHit, bool overhead = false) { }

	[CompilerGenerated]
	private BattleWindowFields get_Fields() { }

	[CompilerGenerated]
	private BattleWindowLogic get_Logic() { }

	public void MoveToPosition(IBattleCardUI cardUI, BattleTeamType cardTeamType, float duration, float startAngle, Action onStart, Action onFinish) { }

	public override void MoveToPositionFast(IBattleCardUI cardUI) { }

	public override void RangedAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, BattleTeamType attackCardTeamType, ParticleArrowType type, Action onCompleteHit, Action onCompleteFull) { }

	private void RemoveFinishedAnimations() { }

	public void ResetElement() { }

	private void ResetWindowPosition() { }

	public override void ScaleShakeAnimation(IBattleCardUI cardUI) { }

	[CompilerGenerated]
	public void set_Fields(BattleWindowFields value) { }

	[CompilerGenerated]
	public void set_Logic(BattleWindowLogic value) { }

	public void Setup(IConfigFightAnimationData config) { }

	public override void ShakeUI(bool full = true) { }

	public override void ShakeUIGuildBossAttack() { }

}


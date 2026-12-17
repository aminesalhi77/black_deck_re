namespace UnityEngine.Localization.PropertyVariants.TrackedObjects;

[CustomTrackedObject(typeof(RectTransform), False)]
[DisplayName("Rect Transform", null)]
[Nullable(0)]
[NullableContext(1)]
public class TrackedRectTransform : TrackedTransform
{
	private Vector3 m_AnchorPosToApply; //Field offset: 0x58
	private Vector2 m_AnchorMinToApply; //Field offset: 0x64
	private Vector2 m_AnchorMaxToApply; //Field offset: 0x6C
	private Vector2 m_PivotToApply; //Field offset: 0x74
	private Vector2 m_SizeDeltaToApply; //Field offset: 0x7C

	public TrackedRectTransform() { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_0(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_1(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_10(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_2(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_3(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_4(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_5(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_6(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_7(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_8(float val) { }

	[CompilerGenerated]
	private void <AddPropertyHandlers>b__5_9(float val) { }

	protected virtual void AddPropertyHandlers(Dictionary<String, Action`1<Single>> handlers) { }

	public virtual AsyncOperationHandle ApplyLocale(Locale variantLocale, Locale defaultLocale) { }

}


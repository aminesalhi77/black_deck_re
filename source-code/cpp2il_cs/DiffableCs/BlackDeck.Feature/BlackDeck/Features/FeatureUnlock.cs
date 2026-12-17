namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public class FeatureUnlock : FeatureBase, IFeatureUnlock, IFeature
{
	private ILocalization _localization; //Field offset: 0x10

	public FeatureUnlock() { }

	public override string GetDescription(LockFeature feature) { }

	public override string GetLabel(LockFeature feature) { }

	public override string GetPopUpTag(LockFeature feature) { }

	public override string GetSpriteName(LockFeature feature) { }

	public virtual void OnInitialized() { }

	public override void OnWindowShown(LockFeature feature) { }

}


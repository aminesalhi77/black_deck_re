namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureUnlock : IFeature
{

	public string GetDescription(LockFeature feature) { }

	public string GetLabel(LockFeature feature) { }

	public string GetPopUpTag(LockFeature feature) { }

	public string GetSpriteName(LockFeature feature) { }

	public void OnWindowShown(LockFeature feature) { }

}


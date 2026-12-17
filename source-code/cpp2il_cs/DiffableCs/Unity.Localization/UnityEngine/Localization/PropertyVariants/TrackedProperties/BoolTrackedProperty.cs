namespace UnityEngine.Localization.PropertyVariants.TrackedProperties;

[Nullable(0)]
[NullableContext(1)]
public class BoolTrackedProperty : TrackedProperty<Boolean>
{

	public BoolTrackedProperty() { }

	protected virtual bool ConvertFromString(string value) { }

	protected virtual string ConvertToString(bool value) { }

}


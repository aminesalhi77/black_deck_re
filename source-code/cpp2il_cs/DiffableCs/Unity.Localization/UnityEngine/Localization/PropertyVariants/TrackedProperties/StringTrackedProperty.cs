namespace UnityEngine.Localization.PropertyVariants.TrackedProperties;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class StringTrackedProperty : TrackedProperty<String>
{

	public StringTrackedProperty() { }

	protected virtual string ConvertFromString(string value) { }

	protected virtual string ConvertToString(string value) { }

}


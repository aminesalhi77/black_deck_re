namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class StringOrRegexTypeConverter : TypeConverter
{

	public StringOrRegexTypeConverter() { }

	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

}


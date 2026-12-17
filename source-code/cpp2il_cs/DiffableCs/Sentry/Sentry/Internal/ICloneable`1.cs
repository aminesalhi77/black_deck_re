namespace Sentry.Internal;

[NullableContext(1)]
internal interface ICloneable
{

	public T Clone() { }

}


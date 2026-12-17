namespace Sentry.Internal;

[NullableContext(1)]
internal interface IUpdatable
{

	public void UpdateFrom(object source) { }

}


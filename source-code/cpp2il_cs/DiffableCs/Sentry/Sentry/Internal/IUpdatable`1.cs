namespace Sentry.Internal;

internal interface IUpdatable : IUpdatable
{

	[NullableContext(1)]
	public void UpdateFrom(T source) { }

}


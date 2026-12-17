namespace Sentry.Internal;

[NullableContext(1)]
internal interface IPing
{

	public Task<Boolean> IsAvailableAsync(CancellationToken cancellationToken) { }

}


namespace Sentry;

[NullableContext(1)]
public interface ISentryScopeStateProcessor
{

	public void Apply(Scope scope, object state) { }

}


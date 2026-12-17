namespace HelpshiftExample;

public class ProactiveConfigCollector : IHelpshiftProactiveAPIConfigCollector
{

	public ProactiveConfigCollector() { }

	[NullableContext(1)]
	public override Dictionary<String, Object> getLocalApiConfig() { }

}


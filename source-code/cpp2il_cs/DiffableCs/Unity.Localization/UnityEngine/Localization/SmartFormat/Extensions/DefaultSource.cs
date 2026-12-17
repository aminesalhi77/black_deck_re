namespace UnityEngine.Localization.SmartFormat.Extensions;

public class DefaultSource : ISource
{

	[NullableContext(1)]
	public DefaultSource(SmartFormatter formatter) { }

	[NullableContext(1)]
	public override bool TryEvaluateSelector(ISelectorInfo selectorInfo) { }

}


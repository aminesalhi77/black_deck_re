namespace UnityEngine.Localization.SmartFormat.Core.Extensions;

[NullableContext(1)]
public interface ISource
{

	public bool TryEvaluateSelector(ISelectorInfo selectorInfo) { }

}


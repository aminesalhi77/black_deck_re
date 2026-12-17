namespace UnityEngine.Localization.SmartFormat.Extensions;

[Obsolete("Please use PersistentVariablesSource instead (UnityUpgradable) -> PersistentVariablesSource")]
public class GlobalVariablesSource : PersistentVariablesSource
{

	[NullableContext(1)]
	public GlobalVariablesSource(SmartFormatter formatter) { }

}


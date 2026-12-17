namespace UnityEngine.Localization.SmartFormat.PersistentVariables;

[NullableContext(1)]
public interface IVariableGroup
{

	public bool TryGetValue(string key, out IVariable value) { }

}


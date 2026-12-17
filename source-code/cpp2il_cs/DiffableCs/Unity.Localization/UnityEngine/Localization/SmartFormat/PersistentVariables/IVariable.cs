namespace UnityEngine.Localization.SmartFormat.PersistentVariables;

[NullableContext(1)]
public interface IVariable
{

	public object GetSourceValue(ISelectorInfo selector) { }

}


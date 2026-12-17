namespace UnityEngine.Localization.Settings;

[NullableContext(1)]
public interface ITablePostprocessor
{

	public void PostprocessTable(LocalizationTable table) { }

}


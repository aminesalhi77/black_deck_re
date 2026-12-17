namespace UnityEngine.Rendering;

public interface IDebugDisplaySettings : IDebugDisplaySettingsQuery
{

	[NullableContext(1)]
	public void ForEach(Action<IDebugDisplaySettingsData> onExecute) { }

	public void Reset() { }

}


namespace UnityEngine.Rendering;

public interface IDebugDisplaySettingsData : IDebugDisplaySettingsQuery
{

	[NullableContext(1)]
	public IDebugDisplaySettingsPanelDisposable CreatePanel() { }

}


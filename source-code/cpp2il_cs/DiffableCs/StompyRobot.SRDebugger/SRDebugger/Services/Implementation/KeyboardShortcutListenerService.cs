namespace SRDebugger.Services.Implementation;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
[Service(typeof(KeyboardShortcutListenerService))]
public class KeyboardShortcutListenerService : SRServiceBase<KeyboardShortcutListenerService>
{
	private List<KeyboardShortcut> _shortcuts; //Field offset: 0x30

	public KeyboardShortcutListenerService() { }

	protected virtual void Awake() { }

	private void ExecuteShortcut(KeyboardShortcut shortcut) { }

	private void ToggleTab(DefaultTabs t) { }

	protected virtual void Update() { }

	private void UpdateLegacyInputSystem() { }

}


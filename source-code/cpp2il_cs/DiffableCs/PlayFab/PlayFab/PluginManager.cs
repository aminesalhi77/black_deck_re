namespace PlayFab;

[Nullable(0)]
[NullableContext(1)]
public class PluginManager
{
	private static readonly PluginManager Instance; //Field offset: 0x0
	private ConcurrentDictionary<PluginContractKey, IPlayFabPlugin> plugins; //Field offset: 0x10

	private static PluginManager() { }

	private PluginManager() { }

	private ITransportPlugin CreatePlayFabTransportPlugin() { }

	private IPlayFabPlugin CreatePlugin() { }

	public static T GetPlugin(PluginContract contract, string instanceName = "") { }

	private IPlayFabPlugin GetPluginInternal(PluginContract contract, string instanceName) { }

	public static void SetPlugin(IPlayFabPlugin plugin, PluginContract contract, string instanceName = "") { }

	private void SetPluginInternal(IPlayFabPlugin plugin, PluginContract contract, string instanceName) { }

}


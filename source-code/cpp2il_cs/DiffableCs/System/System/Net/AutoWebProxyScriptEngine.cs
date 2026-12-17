namespace System.Net;

internal class AutoWebProxyScriptEngine
{
	[CompilerGenerated]
	private Uri <AutomaticConfigurationScript>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <AutomaticallyDetectSettings>k__BackingField; //Field offset: 0x18

	public bool AutomaticallyDetectSettings
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public Uri AutomaticConfigurationScript
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AutoWebProxyScriptEngine(WebProxy proxy, bool useRegistry) { }

	public void Abort(ref int syncStatus) { }

	public void CheckForChanges() { }

	public void Close() { }

	[CompilerGenerated]
	public bool get_AutomaticallyDetectSettings() { }

	[CompilerGenerated]
	public Uri get_AutomaticConfigurationScript() { }

	public bool GetProxies(Uri destination, out IList<String>& proxyList) { }

	public bool GetProxies(Uri destination, out IList<String>& proxyList, ref int syncStatus) { }

	[CompilerGenerated]
	public void set_AutomaticallyDetectSettings(bool value) { }

	[CompilerGenerated]
	public void set_AutomaticConfigurationScript(Uri value) { }

}


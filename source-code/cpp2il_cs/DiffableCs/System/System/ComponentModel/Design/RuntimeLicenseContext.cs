namespace System.ComponentModel.Design;

internal class RuntimeLicenseContext : LicenseContext
{
	private static TraceSwitch s_runtimeLicenseContextSwitch; //Field offset: 0x0
	internal Hashtable savedLicenseKeys; //Field offset: 0x10

	private static RuntimeLicenseContext() { }

	public RuntimeLicenseContext() { }

	private Stream CaseInsensitiveManifestResourceStreamLookup(Assembly satellite, string name) { }

	private string GetLocalPath(string fileName) { }

	public virtual string GetSavedLicenseKey(Type type, Assembly resourceAssembly) { }

}


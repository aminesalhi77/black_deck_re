namespace System.ComponentModel;

public class LicenseContext : IServiceProvider
{

	public override LicenseUsageMode UsageMode
	{
		 get { } //Length: 8
	}

	public LicenseContext() { }

	public override LicenseUsageMode get_UsageMode() { }

	public override string GetSavedLicenseKey(Type type, Assembly resourceAssembly) { }

	public override object GetService(Type type) { }

	public override void SetSavedLicenseKey(Type type, string key) { }

}


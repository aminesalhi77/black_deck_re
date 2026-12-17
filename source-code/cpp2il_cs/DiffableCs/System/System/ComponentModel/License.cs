namespace System.ComponentModel;

public abstract class License : IDisposable
{

	public abstract string LicenseKey
	{
		 get { } //Length: 0
	}

	protected License() { }

	public abstract void Dispose() { }

	public abstract string get_LicenseKey() { }

}


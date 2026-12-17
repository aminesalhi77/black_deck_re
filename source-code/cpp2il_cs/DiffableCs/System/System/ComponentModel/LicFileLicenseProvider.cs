namespace System.ComponentModel;

public class LicFileLicenseProvider : LicenseProvider
{
	private class LicFileLicense : License
	{
		private LicFileLicenseProvider _owner; //Field offset: 0x10
		[CompilerGenerated]
		private readonly string <LicenseKey>k__BackingField; //Field offset: 0x18

		public virtual string LicenseKey
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public LicFileLicense(LicFileLicenseProvider owner, string key) { }

		public virtual void Dispose() { }

		[CompilerGenerated]
		public virtual string get_LicenseKey() { }

	}


	public LicFileLicenseProvider() { }

	protected override string GetKey(Type type) { }

	public virtual License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions) { }

	protected override bool IsKeyValid(string key, Type type) { }

}


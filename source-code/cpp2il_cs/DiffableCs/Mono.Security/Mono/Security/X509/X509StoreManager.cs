namespace Mono.Security.X509;

public sealed class X509StoreManager
{
	private static string _userPath; //Field offset: 0x0
	private static string _localMachinePath; //Field offset: 0x8
	private static string _newUserPath; //Field offset: 0x10
	private static string _newLocalMachinePath; //Field offset: 0x18
	private static X509Stores _userStore; //Field offset: 0x20
	private static X509Stores _machineStore; //Field offset: 0x28
	private static X509Stores _newUserStore; //Field offset: 0x30
	private static X509Stores _newMachineStore; //Field offset: 0x38

	public static X509Stores CurrentUser
	{
		 get { } //Length: 180
	}

	internal static string CurrentUserPath
	{
		internal get { } //Length: 280
	}

	public static X509CertificateCollection IntermediateCACertificates
	{
		 get { } //Length: 156
	}

	public static ArrayList IntermediateCACrls
	{
		 get { } //Length: 180
	}

	public static X509Stores LocalMachine
	{
		 get { } //Length: 180
	}

	internal static string LocalMachinePath
	{
		internal get { } //Length: 272
	}

	public static X509Stores NewCurrentUser
	{
		 get { } //Length: 184
	}

	internal static string NewCurrentUserPath
	{
		internal get { } //Length: 272
	}

	public static X509Stores NewLocalMachine
	{
		 get { } //Length: 184
	}

	internal static string NewLocalMachinePath
	{
		internal get { } //Length: 272
	}

	public static ArrayList TrustedRootCACrls
	{
		 get { } //Length: 180
	}

	public static X509CertificateCollection TrustedRootCertificates
	{
		 get { } //Length: 156
	}

	public static X509CertificateCollection UntrustedCertificates
	{
		 get { } //Length: 156
	}

	private X509StoreManager() { }

	public static X509Stores get_CurrentUser() { }

	internal static string get_CurrentUserPath() { }

	public static X509CertificateCollection get_IntermediateCACertificates() { }

	public static ArrayList get_IntermediateCACrls() { }

	public static X509Stores get_LocalMachine() { }

	internal static string get_LocalMachinePath() { }

	public static X509Stores get_NewCurrentUser() { }

	internal static string get_NewCurrentUserPath() { }

	public static X509Stores get_NewLocalMachine() { }

	internal static string get_NewLocalMachinePath() { }

	public static ArrayList get_TrustedRootCACrls() { }

	public static X509CertificateCollection get_TrustedRootCertificates() { }

	public static X509CertificateCollection get_UntrustedCertificates() { }

}


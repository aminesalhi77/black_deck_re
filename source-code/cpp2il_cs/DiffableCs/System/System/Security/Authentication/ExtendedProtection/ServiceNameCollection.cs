namespace System.Security.Authentication.ExtendedProtection;

public class ServiceNameCollection : ReadOnlyCollectionBase
{

	public ServiceNameCollection(ICollection items) { }

	private static void AddIfNew(ArrayList newServiceNames, string serviceName) { }

	internal static bool Contains(string searchServiceName, ICollection serviceNames) { }

	internal static bool Match(string serviceName1, string serviceName2) { }

	internal static string NormalizeServiceName(string inputServiceName) { }

}


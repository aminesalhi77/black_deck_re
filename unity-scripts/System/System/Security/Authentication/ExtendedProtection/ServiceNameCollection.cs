using System.Collections;

namespace System.Security.Authentication.ExtendedProtection;

[Serializable]
public class ServiceNameCollection : ReadOnlyCollectionBase
{
	public ServiceNameCollection(ICollection items)
	{
	}

	private static void AddIfNew(ArrayList newServiceNames, string serviceName)
	{
	}

	internal static bool Contains(string searchServiceName, ICollection serviceNames)
	{
		return false;
	}

	internal static string NormalizeServiceName(string inputServiceName)
	{
		return null;
	}

	internal static bool Match(string serviceName1, string serviceName2)
	{
		return false;
	}
}

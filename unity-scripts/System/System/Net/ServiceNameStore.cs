using System.Collections.Generic;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net;

internal class ServiceNameStore
{
	private List<string> serviceNames;

	private ServiceNameCollection serviceNameCollection;

	public ServiceNameCollection ServiceNames => null;

	private bool AddSingleServiceName(string spn)
	{
		return false;
	}

	public bool Add(string uriPrefix)
	{
		return false;
	}

	public bool Remove(string uriPrefix)
	{
		return false;
	}

	private bool Contains(string newServiceName)
	{
		return false;
	}

	public void Clear()
	{
	}

	private string ExtractHostname(string uriPrefix, bool allowInvalidUriStrings)
	{
		return null;
	}

	public string BuildSimpleServiceName(string uriPrefix)
	{
		return null;
	}

	public string[] BuildServiceNames(string uriPrefix)
	{
		return null;
	}
}

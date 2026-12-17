namespace System.Net;

internal class ServiceNameStore
{
	private List<String> serviceNames; //Field offset: 0x10
	private ServiceNameCollection serviceNameCollection; //Field offset: 0x18

	public ServiceNameCollection ServiceNames
	{
		 get { } //Length: 132
	}

	public ServiceNameStore() { }

	public bool Add(string uriPrefix) { }

	private bool AddSingleServiceName(string spn) { }

	public String[] BuildServiceNames(string uriPrefix) { }

	public string BuildSimpleServiceName(string uriPrefix) { }

	public void Clear() { }

	private bool Contains(string newServiceName) { }

	private string ExtractHostname(string uriPrefix, bool allowInvalidUriStrings) { }

	public ServiceNameCollection get_ServiceNames() { }

	public bool Remove(string uriPrefix) { }

}


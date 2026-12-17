namespace SRDebugger.Services;

[NullableContext(1)]
public interface ISystemInformationService
{

	public void Add(InfoEntry info, string category = "Default") { }

	public Dictionary<String, Dictionary`2<String, Object>> CreateReport(bool includePrivate = false) { }

	public IEnumerable<String> GetCategories() { }

	public IList<InfoEntry> GetInfo(string category) { }

}


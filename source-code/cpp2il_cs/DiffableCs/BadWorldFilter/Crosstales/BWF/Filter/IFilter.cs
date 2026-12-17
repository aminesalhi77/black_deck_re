namespace Crosstales.BWF.Filter;

[NullableContext(1)]
public interface IFilter
{

	public bool isReady
	{
		 get { } //Length: 0
	}

	public List<Source> Sources
	{
		 get { } //Length: 0
	}

	public bool Contains(string text, String[] sourceNames) { }

	public bool get_isReady() { }

	public List<Source> get_Sources() { }

	public List<String> GetAll(string text, String[] sourceNames) { }

	public string Mark(string text, bool replace = false, string prefix = "<b><color=red>", string postfix = "</color></b>", String[] sourceNames) { }

	public string ReplaceAll(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public string Unmark(string text, string prefix = "<b><color=red>", string postfix = "</color></b>") { }

}


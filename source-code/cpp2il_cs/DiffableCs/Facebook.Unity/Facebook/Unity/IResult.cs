namespace Facebook.Unity;

public interface IResult
{

	public string Error
	{
		 get { } //Length: 0
	}

	public IDictionary<String, Object> ResultDictionary
	{
		 get { } //Length: 0
	}

	public string get_Error() { }

	public IDictionary<String, Object> get_ResultDictionary() { }

}


namespace Facebook.Unity;

internal interface IInternalResult : IResult
{

	public string CallbackId
	{
		 get { } //Length: 0
	}

	public string get_CallbackId() { }

}


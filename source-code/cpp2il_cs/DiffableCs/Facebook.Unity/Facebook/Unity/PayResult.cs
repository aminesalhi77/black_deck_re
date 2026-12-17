namespace Facebook.Unity;

internal class PayResult : ResultBase, IPayResult, IResult
{

	public override long ErrorCode
	{
		 get { } //Length: 60
	}

	internal PayResult(ResultContainer resultContainer) { }

	public override long get_ErrorCode() { }

	public virtual string ToString() { }

}


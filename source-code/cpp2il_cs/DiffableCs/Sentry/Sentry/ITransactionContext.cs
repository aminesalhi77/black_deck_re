namespace Sentry;

[NullableContext(1)]
public interface ITransactionContext : ITraceContext
{

	public string Name
	{
		 get { } //Length: 0
	}

	public TransactionNameSource NameSource
	{
		 get { } //Length: 0
	}

	public string get_Name() { }

	public TransactionNameSource get_NameSource() { }

}


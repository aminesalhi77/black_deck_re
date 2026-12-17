namespace System.Threading.Tasks;

public class UnobservedTaskExceptionEventArgs : EventArgs
{
	private AggregateException m_exception; //Field offset: 0x10
	internal bool m_observed; //Field offset: 0x18

	public AggregateException Exception
	{
		 get { } //Length: 8
	}

	public UnobservedTaskExceptionEventArgs(AggregateException exception) { }

	public AggregateException get_Exception() { }

}


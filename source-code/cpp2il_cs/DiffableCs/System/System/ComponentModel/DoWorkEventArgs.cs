namespace System.ComponentModel;

public class DoWorkEventArgs : CancelEventArgs
{
	private object result; //Field offset: 0x18
	private object argument; //Field offset: 0x20

	[SRDescription("Argument passed into the worker handler from BackgroundWorker.RunWorkerAsync.")]
	public object Argument
	{
		 get { } //Length: 8
	}

	[SRDescription("Result from the worker function.")]
	public object Result
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DoWorkEventArgs(object argument) { }

	public object get_Argument() { }

	public object get_Result() { }

	public void set_Result(object value) { }

}


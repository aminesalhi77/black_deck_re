namespace System.ComponentModel;

[DefaultEvent("DoWork")]
public class BackgroundWorker : Component
{
	private bool _canCancelWorker; //Field offset: 0x28
	private bool _workerReportsProgress; //Field offset: 0x29
	private bool _cancellationPending; //Field offset: 0x2A
	private bool _isRunning; //Field offset: 0x2B
	private AsyncOperation _asyncOperation; //Field offset: 0x30
	private readonly SendOrPostCallback _operationCompleted; //Field offset: 0x38
	private readonly SendOrPostCallback _progressReporter; //Field offset: 0x40
	[CompilerGenerated]
	private DoWorkEventHandler DoWork; //Field offset: 0x48
	[CompilerGenerated]
	private ProgressChangedEventHandler ProgressChanged; //Field offset: 0x50
	[CompilerGenerated]
	private RunWorkerCompletedEventHandler RunWorkerCompleted; //Field offset: 0x58

	public event DoWorkEventHandler DoWork
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event ProgressChangedEventHandler ProgressChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event RunWorkerCompletedEventHandler RunWorkerCompleted
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public bool CancellationPending
	{
		 get { } //Length: 8
	}

	public bool IsBusy
	{
		 get { } //Length: 8
	}

	public bool WorkerReportsProgress
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public bool WorkerSupportsCancellation
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public BackgroundWorker() { }

	[CompilerGenerated]
	private void <RunWorkerAsync>b__27_0(object arg) { }

	[CompilerGenerated]
	public void add_DoWork(DoWorkEventHandler value) { }

	[CompilerGenerated]
	public void add_ProgressChanged(ProgressChangedEventHandler value) { }

	[CompilerGenerated]
	public void add_RunWorkerCompleted(RunWorkerCompletedEventHandler value) { }

	private void AsyncOperationCompleted(object arg) { }

	public void CancelAsync() { }

	protected virtual void Dispose(bool disposing) { }

	public bool get_CancellationPending() { }

	public bool get_IsBusy() { }

	public bool get_WorkerReportsProgress() { }

	public bool get_WorkerSupportsCancellation() { }

	protected override void OnDoWork(DoWorkEventArgs e) { }

	protected override void OnProgressChanged(ProgressChangedEventArgs e) { }

	protected override void OnRunWorkerCompleted(RunWorkerCompletedEventArgs e) { }

	private void ProgressReporter(object arg) { }

	[CompilerGenerated]
	public void remove_DoWork(DoWorkEventHandler value) { }

	[CompilerGenerated]
	public void remove_ProgressChanged(ProgressChangedEventHandler value) { }

	[CompilerGenerated]
	public void remove_RunWorkerCompleted(RunWorkerCompletedEventHandler value) { }

	public void ReportProgress(int percentProgress, object userState) { }

	public void ReportProgress(int percentProgress) { }

	public void RunWorkerAsync(object argument) { }

	public void RunWorkerAsync() { }

	public void set_WorkerReportsProgress(bool value) { }

	public void set_WorkerSupportsCancellation(bool value) { }

	private void WorkerThreadStart(object argument) { }

}


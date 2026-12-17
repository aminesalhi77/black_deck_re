using System.ComponentModel;
using System.IO;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace System.Diagnostics;

[DefaultProperty("StartInfo")]
[DefaultEvent("Exited")]
[MonitoringDescription("Provides access to local and remote processes, enabling starting and stopping of local processes.")]
public class Process : Component
{
	private enum StreamReadMode
	{
		undefined = 0,
		syncMode = 1,
		asyncMode = 2
	}

	private enum State
	{
		HaveId = 1,
		IsLocal = 2,
		IsNt = 4,
		HaveProcessInfo = 8,
		Exited = 16,
		Associated = 32,
		IsWin2k = 64,
		HaveNtProcessInfo = 12
	}

	private struct ProcInfo
	{
		public IntPtr process_handle;

		public int pid;

		public string[] envVariables;

		public string UserName;

		public string Domain;

		public IntPtr Password;

		public bool LoadUserProfile;
	}

	private bool haveProcessId;

	private int processId;

	private bool haveProcessHandle;

	private SafeProcessHandle m_processHandle;

	private bool isRemoteMachine;

	private string machineName;

	private int m_processAccess;

	private ProcessThreadCollection threads;

	private ProcessModuleCollection modules;

	private bool haveWorkingSetLimits;

	private bool havePriorityClass;

	private ProcessStartInfo startInfo;

	private bool watchForExit;

	private bool watchingForExit;

	private EventHandler onExited;

	private bool exited;

	private int exitCode;

	private bool signaled;

	private bool haveExitTime;

	private bool raisedOnExited;

	private RegisteredWaitHandle registeredWaitHandle;

	private WaitHandle waitHandle;

	private ISynchronizeInvoke synchronizingObject;

	private StreamReader standardOutput;

	private StreamWriter standardInput;

	private StreamReader standardError;

	private bool disposed;

	private StreamReadMode outputStreamReadMode;

	private StreamReadMode errorStreamReadMode;

	private StreamReadMode inputStreamReadMode;

	internal AsyncStreamReader output;

	internal AsyncStreamReader error;

	private string process_name;

	[MonitoringDescription("Indicates if the process component is associated with a real process.")]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	private bool Associated => false;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[MonitoringDescription("Indicates if the associated process has been terminated.")]
	public bool HasExited => false;

	[MonitoringDescription("Returns the native handle for this process.   The handle is only available if the process was started using this component.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public IntPtr Handle => (IntPtr)0;

	[MonitoringDescription("The unique identifier for the process.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public int Id => 0;

	[MonitoringDescription("Specifies information used to start a process.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	public ProcessStartInfo StartInfo
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[MonitoringDescription("The time at which the process was started.")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public DateTime StartTime => default;

	[Browsable(false)]
	[DefaultValue(null)]
	[MonitoringDescription("The object used to marshal the event handler calls issued as a result of a Process exit.")]
	public ISynchronizeInvoke SynchronizingObject => null;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[MonitoringDescription("The name of this process.")]
	public string ProcessName => null;

	private static bool IsWindows => false;

	public Process()
	{
	}

	private Process(string machineName, bool isRemoteMachine, int processId, ProcessInfo processInfo)
	{
	}

	private ProcessThreadTimes GetProcessTimes()
	{
		return null;
	}

	private void ReleaseProcessHandle(SafeProcessHandle handle)
	{
	}

	private void CompletionCallback(object context, bool wasSignaled)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public void Close()
	{
	}

	private void EnsureState(State state)
	{
	}

	private void EnsureWatchingForExit()
	{
	}

	public static Process GetCurrentProcess()
	{
		return null;
	}

	protected void OnExited()
	{
	}

	private SafeProcessHandle GetProcessHandle(int access, bool throwIfExited)
	{
		return null;
	}

	private SafeProcessHandle GetProcessHandle(int access)
	{
		return null;
	}

	private SafeProcessHandle OpenProcessHandle(int access)
	{
		return null;
	}

	public void Refresh()
	{
	}

	private void SetProcessHandle(SafeProcessHandle processHandle)
	{
	}

	private void SetProcessId(int processId)
	{
	}

	public bool Start()
	{
		return false;
	}

	private void StopWatchingForExit()
	{
	}

	public override string ToString()
	{
		return null;
	}

	private static string ProcessName_icall(IntPtr handle)
	{
		return null;
	}

	private static string ProcessName_internal(SafeProcessHandle handle)
	{
		return null;
	}

	private static bool ShellExecuteEx_internal(ProcessStartInfo startInfo, ref ProcInfo procInfo)
	{
		return false;
	}

	private static bool CreateProcess_internal(ProcessStartInfo startInfo, IntPtr stdin, IntPtr stdout, IntPtr stderr, ref ProcInfo procInfo)
	{
		return false;
	}

	private bool StartWithShellExecuteEx(ProcessStartInfo startInfo)
	{
		return false;
	}

	private static void CreatePipe(out IntPtr read, out IntPtr write, bool writeDirection)
	{
		read = default;
		write = default;
	}

	private bool StartWithCreateProcess(ProcessStartInfo startInfo)
	{
		return false;
	}

	private static void FillUserInfo(ProcessStartInfo startInfo, ref ProcInfo procInfo)
	{
	}

	private void RaiseOnExited()
	{
	}
}

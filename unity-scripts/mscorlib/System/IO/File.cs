using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO;

public static class File
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInternalReadAllTextAsync_003Ed__67 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public string path;

		public Encoding encoding;

		public CancellationToken cancellationToken;

		private char[] _003Cbuffer_003E5__2;

		private StreamReader _003Csr_003E5__3;

		private StringBuilder _003Csb_003E5__4;

		private ConfiguredValueTaskAwaitable<int>.ConfiguredValueTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInternalWriteAllTextAsync_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string contents;

		public StreamWriter sw;

		public CancellationToken cancellationToken;

		private char[] _003Cbuffer_003E5__2;

		private int _003Ccount_003E5__3;

		private int _003Cindex_003E5__4;

		private int _003CbatchSize_003E5__5;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static Encoding s_UTF8NoBOM;

	private static Encoding UTF8NoBOM => null;

	public static StreamReader OpenText(string path)
	{
		return null;
	}

	public static void Copy(string sourceFileName, string destFileName)
	{
	}

	public static void Copy(string sourceFileName, string destFileName, bool overwrite)
	{
	}

	public static FileStream Create(string path)
	{
		return null;
	}

	public static FileStream Create(string path, int bufferSize)
	{
		return null;
	}

	public static void Delete(string path)
	{
	}

	public static bool Exists(string path)
	{
		return false;
	}

	public static FileStream Open(string path, FileMode mode)
	{
		return null;
	}

	public static FileStream Open(string path, FileMode mode, FileAccess access, FileShare share)
	{
		return null;
	}

	public static DateTime GetLastWriteTimeUtc(string path)
	{
		return default;
	}

	public static FileAttributes GetAttributes(string path)
	{
		return (FileAttributes)0;
	}

	public static FileStream OpenRead(string path)
	{
		return null;
	}

	public static FileStream OpenWrite(string path)
	{
		return null;
	}

	public static string ReadAllText(string path)
	{
		return null;
	}

	private static string InternalReadAllText(string path, Encoding encoding)
	{
		return null;
	}

	public static void WriteAllText(string path, string contents)
	{
	}

	public static byte[] ReadAllBytes(string path)
	{
		return null;
	}

	private static byte[] ReadAllBytesUnknownLength(FileStream fs)
	{
		return null;
	}

	public static void WriteAllBytes(string path, byte[] bytes)
	{
	}

	private static void InternalWriteAllBytes(string path, byte[] bytes)
	{
	}

	public static void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName)
	{
	}

	public static void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors)
	{
	}

	public static void Move(string sourceFileName, string destFileName)
	{
	}

	private static StreamReader AsyncStreamReader(string path, Encoding encoding)
	{
		return null;
	}

	private static StreamWriter AsyncStreamWriter(string path, Encoding encoding, bool append)
	{
		return null;
	}

	public static Task<string> ReadAllTextAsync(string path, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public static Task<string> ReadAllTextAsync(string path, Encoding encoding, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CInternalReadAllTextAsync_003Ed__67))]
	private static Task<string> InternalReadAllTextAsync(string path, Encoding encoding, CancellationToken cancellationToken)
	{
		return null;
	}

	public static Task WriteAllTextAsync(string path, string contents, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	public static Task WriteAllTextAsync(string path, string contents, Encoding encoding, CancellationToken cancellationToken = default(CancellationToken))
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CInternalWriteAllTextAsync_003Ed__81))]
	private static Task InternalWriteAllTextAsync(StreamWriter sw, string contents, CancellationToken cancellationToken)
	{
		return null;
	}
}

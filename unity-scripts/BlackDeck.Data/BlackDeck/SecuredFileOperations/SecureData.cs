using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.SecuredFileOperations;

public struct SecureData
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CObscureAndWrite_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string destinationPath;

		public string notObscured;

		public CancellationToken token;

		private SecureData _003CobscuredData_003E5__2;

		private string _003CfinalDestination_003E5__3;

		private string _003CtempPath_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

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
	private struct _003CRead_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<SecureData> _003C_003Et__builder;

		public string filePath;

		public CancellationToken token;

		private SecuredFileInfo _003CfileInfo_003E5__2;

		private UniTask<string>.Awaiter _003C_003Eu__1;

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
	private struct _003CRead_003Ed__9<T> : IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public string filePath;

		public CancellationToken token;

		private UniTask<SecureData>.Awaiter _003C_003Eu__1;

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
	private struct _003CWriteBin_003Ed__13<T> : IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string filePath;

		public T obj;

		private FileStream _003Cfile_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private TaskAwaiter _003C_003Eu__1;

		private ValueTaskAwaiter _003C_003Eu__2;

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
	private struct _003CWriteCryptoBin_003Ed__14<T> : IAsyncStateMachine where T : notnull
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string filePath;

		public bool isTempFile;

		public T obj;

		private string _003CfileName_003E5__2;

		private Aes _003CaesAlg_003E5__3;

		private ICryptoTransform _003Cencryptor_003E5__4;

		private string _003CdataFilePath_003E5__5;

		private FileStream _003CfileStream_003E5__6;

		private CryptoStream _003CcryptoStream_003E5__7;

		private object _003C_003E7__wrap7;

		private int _003C_003E7__wrap8;

		private object _003C_003E7__wrap9;

		private int _003C_003E7__wrap10;

		private TaskAwaiter _003C_003Eu__1;

		private ValueTaskAwaiter _003C_003Eu__2;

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

	public const string BIN_EXT = ".bin";

	public SecuredFileInfo FileInfo;

	public string NotObscured;

	public string Obscured;

	private string Md5OfNotObscured;

	private string ObscuredKey;

	private static SecureData FromNotObscured(string destinationPath, string notObscured)
	{
		return default;
	}

	public static UniTask ObscureAndWrite<T>(string destinationPath, T obj, CancellationToken token) where T : notnull
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CObscureAndWrite_003Ed__8))]
	private static UniTask ObscureAndWrite(string destinationPath, string notObscured, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRead_003Ed__9<>))]
	public static UniTask<T> Read<T>(string filePath, CancellationToken token) where T : notnull
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRead_003Ed__10))]
	private static UniTask<SecureData> Read(string filePath, CancellationToken token)
	{
		return default;
	}

	private static T? ReadBin<T>(string filePath)
	{
		return default;
	}

	private static T? ReadCryptoBin<T>(string filePath)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWriteBin_003Ed__13<>))]
	private static UniTask WriteBin<T>(string filePath, T obj) where T : notnull
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWriteCryptoBin_003Ed__14<>))]
	private static UniTask WriteCryptoBin<T>(string filePath, T obj, bool isTempFile) where T : notnull
	{
		return default;
	}

	private static void SaveAes(string fileName, Aes aes)
	{
	}

	private static Aes LoadAes(string fileName)
	{
		return null;
	}

	private static SecureData FromObscured(SecuredFileInfo fileInfo, string obscured)
	{
		return default;
	}

	private string GenerateDebugData(bool withFileInfo)
	{
		return null;
	}

	private void SetPrefsKeys(bool andSave)
	{
	}
}

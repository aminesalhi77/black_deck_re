using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CodeStage.AntiCheat.Genuine.CodeHash;

public class CodeHashGenerator : ICodeHashGenerator
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCalculationAwaiter_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public CodeHashGenerator _003C_003E4__this;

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

	[CompilerGenerated]
	private static HashGeneratorResultHandler m_HashGenerated;

	private BaseWorker currentWorker;

	private static CodeHashGenerator _getOrCreateInstance;

	private static CodeHashGenerator GetOrCreateInstance => null;

	public bool IsBusy => false;

	public static event HashGeneratorResultHandler HashGenerated
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static bool IsTargetPlatformCompatible()
	{
		return false;
	}

	public static CodeHashGenerator AddToSceneOrGetExisting()
	{
		return null;
	}

	public static ICodeHashGenerator Generate(CancellationToken token)
	{
		return null;
	}

	internal static FileFilter[] GetFileFiltersAndroid(bool il2Cpp)
	{
		return null;
	}

	internal static FileFilter[] GetFileFiltersStandaloneWindows(bool il2Cpp)
	{
		return null;
	}

	ICodeHashGenerator ICodeHashGenerator.Generate(CancellationToken token)
	{
		return null;
	}

	private ICodeHashGenerator GenerateInternal(CancellationToken token)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CCalculationAwaiter_003Ed__16))]
	private UniTaskVoid CalculationAwaiter(CancellationToken token)
	{
		return default;
	}
}

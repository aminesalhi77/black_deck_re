using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace BlackDeck.Features;

public class LocalTrophyRoadConfigProvider : ITrophyRoadConfigProvider
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetTrophyRoadConfigAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IConfigTrophyRoad> _003C_003Et__builder;

		private AsyncOperationHandle<IConfigTrophyRoad> _003Cop_003E5__2;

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

	private const string LocalTrophyRoadTextConfig = "LocalTrophyRoadTextConfig";

	private IConfig _config;

	private ILocalization _localization;

	private IFeatureLiveOps _featureLiveOps;

	public LocalTrophyRoadConfigProvider(IConfig config, ILocalization localization)
	{
	}

	public List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetTrophyRoadConfigAsync_003Ed__6))]
	public UniTask<IConfigTrophyRoad> GetTrophyRoadConfigAsync(string trophyRoadId)
	{
		return default;
	}

	public IConfigLiveOpsEvent GetEventConfig(string trophyRoadId)
	{
		return null;
	}

	public int GetRank(IDataPlayer playerData)
	{
		return 0;
	}

	public string Localize(string localizationKey)
	{
		return null;
	}

	public string Localize(string localizationKey, params object[] args)
	{
		return null;
	}
}

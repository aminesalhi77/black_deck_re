using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace BlackDeck.Features;

public class LocalSeasonConfigProvider : ISeasonConfigProvider
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGetSeasonConfigAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IConfigSeason> _003C_003Et__builder;

		private AsyncOperationHandle<IConfigSeason> _003Cop_003E5__2;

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

	private const string LocalSeasonTextConfig = "LocalSeasonTextConfig";

	private readonly IConfig _config;

	private readonly IFeatureLiveOps _featureLiveOps;

	private readonly DataFeatureSeason _dataFeatureSeason;

	private readonly Dictionary<string, List<IConfigLiveOpsEvent>> _seasonIdToSeasonEvents;

	public LocalSeasonConfigProvider(IConfig config, DataFeatureSeason dataFeatureSeason)
	{
	}

	public List<IConfigLiveOpsEvent> GetSeasonConfigs()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetSeasonConfigAsync_003Ed__7))]
	public UniTask<IConfigSeason> GetSeasonConfigAsync(string seasonId)
	{
		return default;
	}

	public IReadOnlyList<IConfigLiveOpsEvent> GetSeasonEventsConfigsByType(string seasonId, ConfigEnums.LiveOpsEventType eventType)
	{
		return null;
	}

	public IConfigLiveOpsEvent GetSeasonConfig(string seasonId)
	{
		return null;
	}

	private void InitIdToSeasonEventsDictionary()
	{
	}

	public IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek)
	{
		return null;
	}

	public IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId)
	{
		return null;
	}

	public IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek)
	{
		return null;
	}

	private IReadOnlyList<IConfigCard> GetCards(string[] cardIds, int currentWeek, ISeasonCardSchedule schedule)
	{
		return null;
	}
}

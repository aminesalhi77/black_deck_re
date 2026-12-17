using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.Feature;

public static class FeatureIAPUtils
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpdatePaymentStatistics_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<NetworkInventoryItem> inventory;

		public IData data;

		public CancellationToken token;

		private UniTask<SetStatisticsValueRequest>.Awaiter _003C_003Eu__1;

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

	public static int GetSumDepoLastDays(IReadOnlyDictionary<int, long> activeDays, List<NetworkInventoryItem> items, int daysCount)
	{
		return 0;
	}

	private static DateTime ActiveDayStart(DateTime activeDate)
	{
		return default;
	}

	private static DateTime ActiveDayEnd(DateTime activeDay)
	{
		return default;
	}

	private static DateTime FromServerToLocal(long milliseconds)
	{
		return default;
	}

	public static int GetActiveDaysFromSincePurchase(IReadOnlyDictionary<int, long> activeDays, List<NetworkInventoryItem> items)
	{
		return 0;
	}

	public static IFormatProvider GetNumberFormatInfoByIsoCurrencyCode(string isoCurrencyCode, SystemLanguage language)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CUpdatePaymentStatistics_003Ed__6))]
	public static UniTask UpdatePaymentStatistics(IData data, IReadOnlyList<NetworkInventoryItem> inventory, CancellationToken token)
	{
		return default;
	}

	public static IDataPurchase GetCurrentPurchase(string productId, IInAppProductsConfig inAppProductsConfig)
	{
		return null;
	}

	public static string? GetPlacement()
	{
		return null;
	}

	private static IFormatProvider GetNumberFormatInfoByCultureInfo(CultureInfo cultureInfo, string isoCurrencyCode)
	{
		return null;
	}
}

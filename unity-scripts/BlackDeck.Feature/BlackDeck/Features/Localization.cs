using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace BlackDeck.Features;

public class Localization : ILocalization
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CLocalizationLoad_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Localization _003C_003E4__this;

		public string bundleName;

		public CancellationToken token;

		private AsyncOperationHandle<StringTable> _003CasyncOperationHandle_003E5__2;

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

	private TableReference _localizationTable;

	private LocalizationSheet _builtInLocalizationSheet;

	[CompilerGenerated]
	private Action m_LocalizationChanged;

	private readonly Dictionary<string, Dictionary<string, ILocalizationLanguageData>> _dictionary;

	private readonly ILogger? _logger;

	private StringTable? _stringTable;

	public string Language
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event Action LocalizationChanged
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

	public Localization(TableReference localizationTable, LocalizationSheet builtInLocalizationSheet)
	{
	}

	private void OverrideSystemLanguage(string language, bool notify)
	{
	}

	private void AutoLanguage()
	{
	}

	[AsyncStateMachine(typeof(_003CLocalizationLoad_003Ed__14))]
	public UniTask LocalizationLoad(string bundleName, CancellationToken token)
	{
		return default;
	}

	public bool IsHaveLocalize(string keys)
	{
		return false;
	}

	public string Localize(string localizationKey)
	{
		return null;
	}

	public string Localize(string localizationKey, params object[] args)
	{
		return null;
	}

	private void OnDestroy()
	{
	}

	public void LocalizationRelease()
	{
	}

	public LocalizationValidationResult ValidateSimple(IEnumerable<string> keys)
	{
		return null;
	}

	public void InitBuiltInLocalization()
	{
	}

	private void AddLocalizationSheet(ILocalizationSheet localizationSheet)
	{
	}
}

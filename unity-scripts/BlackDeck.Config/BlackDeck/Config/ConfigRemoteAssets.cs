using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "RemoteAssetsConfig", menuName = "ScriptableObject/Configs/RemoteAssetsConfig")]
[JsonObject]
public class ConfigRemoteAssets : BaseConfig, IConfigRemoteAssets, IEnumerable<(string, string)>, IEnumerable
{
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__5 : IEnumerator<(string, string)>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private (string local, string remote) _003C_003E2__current;

		public ConfigRemoteAssets _003C_003E4__this;

		private Dictionary<string, string>.Enumerator _003C_003E7__wrap1;

		(string, string) IEnumerator<(string, string)>.Current
		{
			[DebuggerHidden]
			get
			{
				return System_002ECollections_002EGeneric_002EIEnumerator_003C_0028System_002EStringlocal_002CSystem_002EStringremote_0029_003E_002Eget_Current();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetEnumerator_003Ed__5(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		private (string, string) System_002ECollections_002EGeneric_002EIEnumerator_003C_0028System_002EStringlocal_002CSystem_002EStringremote_0029_003E_002Eget_Current()
		{
			return default;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	private AssetLocalLink[] localLinkMap;

	private Dictionary<string, string> _localLinkMap;

	private Dictionary<string, string> LocalLinkMap => null;

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__5))]
	public IEnumerator<(string, string)> GetEnumerator()
	{
		return null;
	}

	public bool TryGetSpriteMock(string key, out string value)
	{
		value = null;
		return false;
	}
}

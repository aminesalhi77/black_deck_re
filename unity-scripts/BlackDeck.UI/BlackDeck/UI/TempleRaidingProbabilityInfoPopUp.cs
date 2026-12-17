using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class TempleRaidingProbabilityInfoPopUp : RulesPopUp
{
	[CompilerGenerated]
	private sealed class _003CTablesEnumerator_003Ed__8 : IEnumerator<RectTransform>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private RectTransform _003C_003E2__current;

		public TempleRaidingProbabilityInfoPopUp _003C_003E4__this;

		private RectTransform[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		RectTransform IEnumerator<RectTransform>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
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
		public _003CTablesEnumerator_003Ed__8(int _003C_003E1__state)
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

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private readonly List<GameObject> _items;

	[SerializeField]
	[Space]
	private RectTransform[] tables;

	[SerializeField]
	private TempleRaidingProbabilityRow rowPrefab;

	[SerializeField]
	private RectTransform ProbabilityBlock;

	private string _lootPackageId;

	private float _width;

	protected override void OnOpen()
	{
	}

	public void SetProbabilityData(string lootPackageId)
	{
	}

	[IteratorStateMachine(typeof(_003CTablesEnumerator_003Ed__8))]
	private IEnumerator<RectTransform> TablesEnumerator()
	{
		return null;
	}

	private void UpdateSize()
	{
	}
}

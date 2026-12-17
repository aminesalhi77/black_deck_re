using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TempleRaidingField : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public Vector2Int position;

		public TempleRaidingField _003C_003E4__this;

		internal bool _003CDestroyCell_003Eb__2(TempleRaidingCell x)
		{
			return false;
		}

		internal bool _003CDestroyCell_003Eb__3()
		{
			return false;
		}

		internal bool _003CDestroyCell_003Eb__1()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDestroyCell_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Vector2Int position;

		public TempleRaidingField _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass38_0 _003C_003E8__1;

		private TempleRaidingItem _003Citem_003E5__2;

		private TempleRaidingItem.ItemState _003Cstate_003E5__3;

		private DataRequestTempleRaidingDestroyCell _003Crequest_003E5__4;

		private UniTask<DataRequestTempleRaidingDestroyCell>.Awaiter _003C_003Eu__1;

		private TempleRaidingRandomLoot _003CrandomLootItem_003E5__5;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private sealed class _003CGetCells_003Ed__41 : IEnumerable<Vector2Int>, IEnumerable, IEnumerator<Vector2Int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Vector2Int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private RectInt rect;

		public RectInt _003C_003E3__rect;

		private int _003Ci_003E5__2;

		private int _003Cj_003E5__3;

		Vector2Int IEnumerator<Vector2Int>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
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
		public _003CGetCells_003Ed__41(int _003C_003E1__state)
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

		[DebuggerHidden]
		IEnumerator<Vector2Int> IEnumerable<Vector2Int>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private readonly List<TempleRaidingCell> _cellsPool;

	private readonly Stack<TempleRaidingPickEffect> _pickEffectsPool;

	private readonly List<TempleRaidingRandomLoot> _randomLoots;

	[CompilerGenerated]
	private Action<TempleRaidingItem>? m_OnCollect;

	[SerializeField]
	private TempleRaidingCell cellPrefab;

	[SerializeField]
	private Vector2 cellSize;

	[SerializeField]
	private RectTransform cellContainer;

	[SerializeField]
	private RectTransform itemContainer;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private Image fieldBackground;

	[SerializeField]
	private RectTransform topLayer;

	[Space]
	[SerializeField]
	private TempleRaidingRandomLoot randomLoot;

	[SerializeField]
	private TempleRaidingPickEffect pickEffect;

	private string _eventId;

	private TempleRaidingItem[,] _itemsField;

	private bool[,] _field;

	private RectTransform _rectTransform;

	private ConfigEnums.ResourceType _currency;

	private IConfigTempleRaiding _config;

	private bool _isDestroyInProgress;

	private bool _isRewardEffectInProgress;

	private ICollection<TempleRaidingItem>? _items;

	public int Stage { get; private set; }

	public RectTransform ItemContainer => null;

	public CanvasGroup CanvasGroup => null;

	public event Action<TempleRaidingItem>? OnCollect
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

	public void Setup(string eventId, IConfigTempleRaiding config, int stage, IEnumerable<bool> field, ICollection<TempleRaidingItem> items)
	{
	}

	public TempleRaidingCell GetCell(Vector2Int position)
	{
		return null;
	}

	public bool IsFinish()
	{
		return false;
	}

	public int GetUnlockedStonesCount()
	{
		return 0;
	}

	public void ShowTransitionTooltip()
	{
	}

	private void DestroyCell(Vector2Int position)
	{
	}

	[AsyncStateMachine(typeof(_003CDestroyCell_003Ed__38))]
	private UniTask DestroyCell(Vector2Int position, CancellationToken token)
	{
		return default;
	}

	private void OnCellClick(TempleRaidingCell cell)
	{
	}

	private TempleRaidingItem.ItemState GetState(IEnumerable<Vector2Int> cells)
	{
		return TempleRaidingItem.ItemState.Invisible;
	}

	[IteratorStateMachine(typeof(_003CGetCells_003Ed__41))]
	private IEnumerable<Vector2Int> GetCells(RectInt rect)
	{
		return null;
	}

	private TempleRaidingPickEffect GetPickEffect()
	{
		return null;
	}

	private TempleRaidingRandomLoot GetRandomLootItem()
	{
		return null;
	}
}

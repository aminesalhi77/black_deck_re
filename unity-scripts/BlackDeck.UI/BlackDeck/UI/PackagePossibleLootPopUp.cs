using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class PackagePossibleLootPopUp : BaseWindowWithData<LeaguePossibleLootPopUpData>, IGuildWindow
{
	private class SetInfo
	{
		public int MinRank;

		public int MaxRank;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public PackagePossibleLootPopUp _003C_003E4__this;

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

	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private TMP_Text description;

	[SerializeField]
	private DownloadImage image;

	[SerializeField]
	private GameObject additionalIconState;

	[SerializeField]
	private DownloadImage additionalIcon;

	[SerializeField]
	private Transform lootParent;

	[SerializeField]
	private ParticleSystem particleSystem;

	[SerializeField]
	private EffectScroll scroll;

	private IFeaturePackage _featurePackage;

	private IFeatureRewards _featureRewards;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private readonly List<PackagePossibleLoot> _lootItems;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__16))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	private void GenerateLoot(ILootPackage lootPackage, string poolTag)
	{
	}
}

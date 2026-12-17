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

public class PackageLootPanel : PoolElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public PackageLootPanel _003C_003E4__this;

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
	private TMP_Text description;

	[SerializeField]
	private DownloadImage image;

	[SerializeField]
	private Transform lootParent;

	[SerializeField]
	private EffectScroll scroll;

	[SerializeField]
	private ParticleSystem particleSystem;

	private IAssets _assets;

	private CancellationToken _token;

	private IFeaturePackage _featurePackage;

	private readonly List<IPoolElement> _lootItems;

	private const float LargeImageScaleFactor = 1.36f;

	private const float SmallImageScaleFactor = 1.7f;

	private const float LargeImageSizeThreshold = 512f;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void Setup(IReadOnlyList<IDataModelItem> loot, string icon, string descriptionText, ParticleSystem.MinMaxGradient color, bool needAnimation)
	{
	}

	private void SetupLoot(IReadOnlyList<IDataModelItem> loot, bool needAnimation)
	{
	}

	public void UpdateLoot(IReadOnlyList<IDataModelItem> loot, bool needAnimation)
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__17))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	private void SetupImage(string packageId)
	{
	}

	private void UpdateImageScale()
	{
	}

	private void ResetParticleSystem()
	{
	}
}

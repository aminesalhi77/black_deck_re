using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public abstract class BaseLootPopUp : BaseWindowWithData<BaseLootPopUpData>
{
	private class SetInfo
	{
		public int MinRank;

		public int MaxRank;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetupAsync_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public BaseLootPopUp _003C_003E4__this;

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

	[Space]
	[Header("General")]
	[SerializeField]
	protected GameItemLabel label;

	[SerializeField]
	protected GameObject itemPanelState;

	[SerializeField]
	protected GameObject packagePanelState;

	[SerializeField]
	protected GameObject cardPanelState;

	[SerializeField]
	[Space]
	[Header("Package panel")]
	protected TMP_Text description;

	[SerializeField]
	protected Image shadowImage;

	[SerializeField]
	protected Image image;

	[SerializeField]
	protected Transform lootParent;

	[SerializeField]
	protected EffectScroll scroll;

	[SerializeField]
	protected ParticleSystem packageParticle;

	[SerializeField]
	[Header("Item panel")]
	[Space]
	protected GameItem gameItem;

	[SerializeField]
	protected ParticleSystem itemParticle;

	[Space]
	[Header("Card panel")]
	[SerializeField]
	protected TMP_Text cardName;

	[SerializeField]
	protected Image cardImage;

	[SerializeField]
	protected PanelCardRarity cardRarity;

	[SerializeField]
	protected RectTransform starsRect;

	[SerializeField]
	protected ParticleSystem cardParticle;

	protected ILocalization _localization;

	protected IAssets _assets;

	protected IUI _ui;

	protected ILootPackages _lootPackages;

	protected IModuleConfigCards _cards;

	protected IConfigMain _configMain;

	protected CancellationToken _token;

	private IFeatureRewards _featureRewards;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IFeaturePackage _featurePackage;

	private readonly List<PackagePossibleLoot> _lootItems;

	private CardStarController? _cardStarController;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SetupItemPanel(IDataModelItem lootItem)
	{
	}

	private void SetupPackagePanel(ILootPackage lootPackage)
	{
	}

	private void SetupCardPanel(IConfigCard card)
	{
	}

	protected void SetupState(IDataModelItem lootItem)
	{
	}

	protected void SetupState(ILootPackage lootPackage)
	{
	}

	protected void SetupState(IConfigCard card)
	{
	}

	protected void SetupParticles(ParticleSystem particle, ParticleSystem.MinMaxGradient color)
	{
	}

	private void ResetParticles()
	{
	}

	private void GenerateLoot(ILootPackage lootPackage, string poolTag)
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__43))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	private void SetupStars(int rarity)
	{
	}
}

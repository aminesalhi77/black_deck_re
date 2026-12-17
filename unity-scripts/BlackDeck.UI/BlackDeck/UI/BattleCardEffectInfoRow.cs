using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleCardEffectInfoRow : PoolElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSetStrikethrough_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleCardEffectInfoRow _003C_003E4__this;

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

	private int CARD_INFO_POP_UP_LIMIT;

	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private DownloadImage cardSquareImage;

	[SerializeField]
	private DownloadImage equipmentImage;

	[SerializeField]
	private BattleCardEffectIcon effectIcon;

	[SerializeField]
	private GameObject sourceButton;

	[SerializeField]
	private TMP_Text label;

	[SerializeField]
	private RectTransform strikethrough;

	[SerializeField]
	private Graphic strikethroughGraphics;

	[SerializeField]
	private Image foilImage;

	private IBattleCardEffectUIData _data;

	private IFeatureBattle _featureBattle;

	private IFeatureGods _featureGods;

	private IFeatureCardInfo _featureCardInfo;

	public override void OnCreate()
	{
	}

	public void Setup(IBattleCardEffectUIData data)
	{
	}

	public override void ResetElement()
	{
	}

	public void ShowCardInfo()
	{
	}

	private void ShowCardInfoPopUp()
	{
	}

	private void SetupLabel()
	{
	}

	private void HideCardInfoPopUps()
	{
	}

	[AsyncStateMachine(typeof(_003CSetStrikethrough_003Ed__21))]
	private UniTask SetStrikethrough()
	{
		return default;
	}

	private TMP_CharacterInfo GetCharInfoBefore(TMP_TextInfo textInfo, char referenceChar)
	{
		return default;
	}

	private void SetStrikeLabel(string strikeLocalizationKey, Color strikeColor)
	{
	}
}

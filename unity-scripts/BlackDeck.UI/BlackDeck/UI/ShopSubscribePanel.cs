using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ShopSubscribePanel : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSubscribeButtonClick_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public ShopSubscribePanel _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private List<GameObject> selectOneButton;

	[SerializeField]
	private List<GameObject> selectTwoButton;

	[SerializeField]
	private TMP_Text firstPriceButton;

	[SerializeField]
	private TMP_Text twoPriceButton;

	[SerializeField]
	private TMP_Text labelText;

	[Space]
	[SerializeField]
	private GameObject selector;

	private IConfigSubscription _configSubscription;

	private IFeatureIAP _featureIAP;

	private IFeatureSubscribe _featureSubscribe;

	public bool IsOne { get; private set; }

	public bool IsAvailable { get; private set; }

	public bool IsActive { get; private set; }

	public void Setup(IConfigSubscription configSubscription)
	{
	}

	public void SetAvailable(bool value)
	{
	}

	public void SetActive(bool value)
	{
	}

	public void SetSelectOption(int value)
	{
	}

	public void FirstButtonClick()
	{
	}

	public void TwoButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003CSubscribeButtonClick_003Ed__27))]
	public void SubscribeButtonClick()
	{
	}

	private void ButtonStateChanged()
	{
	}
}

using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace BlackDeck.TMProAddressable;

internal class TMProAddressable : MonoBehaviour, ITMProAddressable, IModule
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitRemoteFont_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TMProAddressable _003C_003E4__this;

		public AssetReferenceT<TMP_FontAsset> font;

		public CancellationToken token;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitRemoteFontSprite_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TMProAddressable _003C_003E4__this;

		public AssetReferenceT<TMP_SpriteAsset> fontSprite;

		public CancellationToken token;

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
	private TMP_Settings settings;

	private TMP_SpriteAsset _defaultSpriteAsset;

	private TMP_FontAsset _defaultFontAsset;

	private List<TMP_SpriteCharacter> _mockCharacters;

	private bool _isRemoteFontSprite;

	private AsyncOperationHandle<TMP_SpriteAsset> _spriteAssetHandle;

	private AsyncOperationHandle<TMP_FontAsset> _fontAssetHandle;

	private TMP_SpriteAsset DefaultSpriteAsset => null;

	private TMP_FontAsset DefaultFontAsset => null;

	public int Order => 0;

	private void Awake()
	{
	}

	public void InitLocalMock(bool force = false)
	{
	}

	public void RemoveLocalMock()
	{
	}

	[AsyncStateMachine(typeof(_003CInitRemoteFontSprite_003Ed__16))]
	public UniTask InitRemoteFontSprite(AssetReferenceT<TMP_SpriteAsset> fontSprite, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CInitRemoteFont_003Ed__17))]
	public UniTask InitRemoteFont(AssetReferenceT<TMP_FontAsset> font, CancellationToken token)
	{
		return default;
	}

	public bool HasCharacters(string text)
	{
		return false;
	}

	private void OnDestroy()
	{
	}

	private void ClearSpriteCharacterTable()
	{
	}

	private TMP_SpriteAsset GetDefaultSpriteAsset()
	{
		return null;
	}

	private TMP_FontAsset GetDefaultFontAsset()
	{
		return null;
	}

	private TMP_Settings GetSettings()
	{
		return null;
	}
}

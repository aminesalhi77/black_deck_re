using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Features;

[UsedImplicitly]
public class FeatureCollection : IFeatureCollection, IModuleInitialize, IModule, IModuleUpdate, IModuleLateUpdate, IModuleOnApplicationPause2, IModuleOnApplicationResume, IModuleDestroy
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnApplicationResume_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureCollection _003C_003E4__this;

		public CancellationToken token;

		private List<IFeature>.Enumerator _003C_003E7__wrap1;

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

	private bool _isInitialized;

	[CompilerGenerated]
	private Action m__onInitialized;

	[CompilerGenerated]
	private Action<IFeature> m__onFeatureAdded;

	private readonly List<IFeature> _featuresList;

	private readonly Dictionary<Type, IFeature> _featuresCache;

	public IReadOnlyList<IFeature> FeaturesList => null;

	public int Order => 0;

	public event Action OnInitialized
	{
		add
		{
		}
		remove
		{
		}
	}

	private event Action _onInitialized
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

	private event Action<IFeature> _onFeatureAdded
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

	public T GetFeature<T>() where T : notnull, IFeature
	{
		return default;
	}

	public UniTask<T> GetFeatureAsync<T>() where T : IFeature
	{
		return default;
	}

	private void AddFeature(IFeature feature)
	{
	}

	public void OnInitialize()
	{
	}

	public void OnLateUpdate()
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	[AsyncStateMachine(typeof(_003COnApplicationResume_003Ed__21))]
	public UniTask OnApplicationResume(CancellationToken token)
	{
		return default;
	}

	public void OnApplicationPause()
	{
	}

	public void OnDestroy()
	{
	}
}

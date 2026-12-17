using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using BlackDeck;
using BlackDeck.Analytics;
using BlackDeck.Config;
using BlackDeck.Data;
using BlackDeck.Network;
using BlackDeck.Sound;
using BlackDeck.UI;
using CodeStage.AntiCheat.ObscuredTypes;
using Core5;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Nakama;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sentry;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.U2D;
using UnityEngine.UI;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
public static class ShellUtils
{
	public static bool OpenFolder(string dir)
	{
		throw null;
	}
}
public interface IConfigFuseCard
{
	string Id { get; }

	string CardId { get; }

	ConfigEnums.FuseType FusionType { get; }

	string MainFusion { get; }

	int FusionLimit { get; }

	DateTime StartTime { get; }

	DateTime EndTime { get; }

	int MinActiveDay { get; }

	IReadOnlyList<IConfigFuseResources> Slots { get; }
}
public interface IConfigFuseResources
{
	string CardId { get; }

	int Level { get; }

	int Rank { get; }

	int Ascension { get; }
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace UnityEngine.UI
{
	public class CenterFixedImage : Image
	{
		private float borderWidth;

		private const float UV_OFFSET = 0.001f;

		private Sprite ActiveSprite
		{
			get
			{
				throw null;
			}
		}

		protected override void OnPopulateMesh(VertexHelper toFill)
		{
			throw null;
		}

		private void GenerateSpriteWithBorders(VertexHelper vh)
		{
			throw null;
		}

		private Vector4 GetDrawingDimensions(bool shouldPreserveAspect)
		{
			throw null;
		}

		private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize)
		{
			throw null;
		}

		public CenterFixedImage()
		{
			throw null;
		}
	}
	public class ReverseGridLayoutGroup : GridLayoutGroup
	{
		protected ReverseGridLayoutGroup()
		{
			throw null;
		}

		public override void SetLayoutVertical()
		{
			throw null;
		}
	}
	public class TopFixedImage : Image
	{
		private float borderBottom;

		private const float UV_OFFSET = 0.001f;

		private Sprite ActiveSprite
		{
			get
			{
				throw null;
			}
		}

		protected override void OnPopulateMesh(VertexHelper toFill)
		{
			throw null;
		}

		private void GenerateSpriteWithBorders(VertexHelper vh)
		{
			throw null;
		}

		private Vector4 GetDrawingDimensions(bool shouldPreserveAspect)
		{
			throw null;
		}

		private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize)
		{
			throw null;
		}

		public TopFixedImage()
		{
			throw null;
		}
	}
}
namespace BlackDeck
{
	public struct BigNumber : IComparable
	{
		private readonly BigInteger _value;

		private static List<string> _units;

		private static readonly NumberFormatInfo NumberFormat;

		public static void Setup(IReadOnlyList<string> units)
		{
			throw null;
		}

		public BigNumber(int value)
		{
			throw null;
		}

		public BigNumber(float value)
		{
			throw null;
		}

		public BigNumber(double value)
		{
			throw null;
		}

		public BigNumber(BigInteger value)
		{
			throw null;
		}

		public static implicit operator BigNumber(int value)
		{
			throw null;
		}

		public static implicit operator BigNumber(float value)
		{
			throw null;
		}

		public static implicit operator BigNumber(double value)
		{
			throw null;
		}

		public static implicit operator BigNumber(BigInteger value)
		{
			throw null;
		}

		public static explicit operator double(BigNumber value)
		{
			throw null;
		}

		public static BigNumber operator +(BigNumber value)
		{
			throw null;
		}

		public static BigNumber operator ++(BigNumber value)
		{
			throw null;
		}

		public static BigNumber operator +(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static BigNumber operator +(BigNumber value1, int value2)
		{
			throw null;
		}

		public static BigNumber operator +(BigNumber value1, float value2)
		{
			throw null;
		}

		public static BigNumber operator +(BigNumber value1, double value2)
		{
			throw null;
		}

		public static BigNumber operator -(BigNumber value)
		{
			throw null;
		}

		public static BigNumber operator --(BigNumber value)
		{
			throw null;
		}

		public static BigNumber operator -(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static BigNumber operator -(BigNumber value1, int value2)
		{
			throw null;
		}

		public static BigNumber operator -(BigNumber value1, float value2)
		{
			throw null;
		}

		public static BigNumber operator -(BigNumber value1, double value2)
		{
			throw null;
		}

		public static BigNumber operator *(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static BigNumber operator *(BigNumber left, int right)
		{
			throw null;
		}

		public static BigNumber operator *(BigNumber left, float right)
		{
			throw null;
		}

		public static BigNumber operator *(BigNumber left, double right)
		{
			throw null;
		}

		public static BigNumber operator /(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static BigNumber operator /(BigNumber left, int right)
		{
			throw null;
		}

		public static BigNumber operator /(BigNumber left, float right)
		{
			throw null;
		}

		public static BigNumber operator /(BigNumber left, double right)
		{
			throw null;
		}

		public static BigNumber operator %(BigNumber left, int right)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		private bool Equals(BigInteger other)
		{
			throw null;
		}

		private bool Equals(BigNumber other)
		{
			throw null;
		}

		public override int GetHashCode()
		{
			throw null;
		}

		public int CompareTo(object obj)
		{
			throw null;
		}

		private int CompareTo(BigInteger other)
		{
			throw null;
		}

		private int CompareTo(BigNumber other)
		{
			throw null;
		}

		public static bool operator ==(BigNumber value1, BigNumber value2)
		{
			throw null;
		}

		public static bool operator !=(BigNumber value1, BigNumber value2)
		{
			throw null;
		}

		public static bool operator <(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static bool operator >(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static bool operator <=(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static bool operator >=(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static bool operator <(BigNumber value1, int value2)
		{
			throw null;
		}

		public static bool operator >(BigNumber value1, int value2)
		{
			throw null;
		}

		public static bool operator <=(BigNumber value1, int value2)
		{
			throw null;
		}

		public static bool operator >=(BigNumber value1, int value2)
		{
			throw null;
		}

		public static bool operator ==(BigNumber value1, int value2)
		{
			throw null;
		}

		public static bool operator !=(BigNumber value1, int value2)
		{
			throw null;
		}

		public static bool operator <(BigNumber value1, float value2)
		{
			throw null;
		}

		public static bool operator >(BigNumber value1, float value2)
		{
			throw null;
		}

		public static bool operator <=(BigNumber value1, float value2)
		{
			throw null;
		}

		public static bool operator >=(BigNumber value1, float value2)
		{
			throw null;
		}

		public static bool operator ==(BigNumber value1, float value2)
		{
			throw null;
		}

		public static bool operator !=(BigNumber value1, float value2)
		{
			throw null;
		}

		public static bool operator <(BigNumber value1, double value2)
		{
			throw null;
		}

		public static bool operator >(BigNumber value1, double value2)
		{
			throw null;
		}

		public static bool operator <=(BigNumber value1, double value2)
		{
			throw null;
		}

		public static bool operator >=(BigNumber value1, double value2)
		{
			throw null;
		}

		public static bool operator ==(BigNumber value1, double value2)
		{
			throw null;
		}

		public static bool operator !=(BigNumber value1, double value2)
		{
			throw null;
		}

		public static BigNumber Abs(BigNumber value)
		{
			throw null;
		}

		public static BigNumber Max(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static BigNumber Min(BigNumber left, BigNumber right)
		{
			throw null;
		}

		public static BigNumber Clamp(BigNumber value, BigNumber min, BigNumber max)
		{
			throw null;
		}

		public string ToFormatNumber()
		{
			throw null;
		}

		public string ToFormatNumberShort()
		{
			throw null;
		}

		public string ToFormatAnalytics()
		{
			throw null;
		}

		public double ToDouble()
		{
			throw null;
		}

		public int ToInt32()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		static BigNumber()
		{
			throw null;
		}
	}
	public static class Constants
	{
		public const string AddressableDynamicUrl = "http://dynamic_url";
	}
	public interface IEditorModule : IModule
	{
		void ResetLiveOpsLeaderboard(string liveOpsId);
	}
	public interface IDataEventBase : IEventBase
	{
	}
	public interface IEventBase
	{
	}
	public static class EventManager
	{
		private static readonly Dictionary<Type, List<Action<IEventBase>>> DataEventMap;

		private static readonly Dictionary<Type, List<Action>> EventMap;

		private static void GetListeners<T>(T eventBase, ref List<Action<IEventBase>> listeners) where T : IEventBase
		{
			throw null;
		}

		private static void GetListeners<T>(T eventBase, ref List<Action> listeners) where T : IEventBase
		{
			throw null;
		}

		public static void AddListener<T>(Action<IEventBase> listener) where T : IEventBase
		{
			throw null;
		}

		public static void AddListener<T>(Action listener) where T : IEventBase
		{
			throw null;
		}

		public static void RemoveListener<T>(Action<IEventBase> listener) where T : IEventBase
		{
			throw null;
		}

		public static void RemoveListener<T>(Action listener) where T : IEventBase
		{
			throw null;
		}

		public static void Dispatch<T>(T eventBase, bool logs = true) where T : IEventBase
		{
			throw null;
		}

		public static void Reset()
		{
			throw null;
		}

		static EventManager()
		{
			throw null;
		}
	}
	public class MainThreadDispatcher : MonoBehaviour
	{
		private static readonly Queue<Action> _queue;

		private static readonly object _lock;

		public static int ThreadId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private void Awake()
		{
			throw null;
		}

		public static void Enqueue(Action action)
		{
			throw null;
		}

		private void Update()
		{
			throw null;
		}

		public MainThreadDispatcher()
		{
			throw null;
		}

		static MainThreadDispatcher()
		{
			throw null;
		}
	}
	public static class CameraExtensions
	{
		public static Vector3 CanvasToWorldPoint(Camera camera, Vector3 position)
		{
			throw null;
		}
	}
	public static class ColorExtensions
	{
		public static Color SetAlfa(Color color, float newAlfa)
		{
			throw null;
		}
	}
	public static class CryptoExtensions
	{
		private static readonly SHA1 Sha1;

		private static readonly MD5 Md5;

		public static string Md5HashHex(string str)
		{
			throw null;
		}

		public static string SHA1HashHex(string str)
		{
			throw null;
		}

		public static string DeEncrypt(string hash, string key)
		{
			throw null;
		}

		static CryptoExtensions()
		{
			throw null;
		}
	}
	public static class EnumExtensions
	{
		public static ConfigEnums.LootMode ToLootMode(string value)
		{
			throw null;
		}

		public static ConfigEnums.ResourceType ToResourceType(string value)
		{
			throw null;
		}

		public static ConfigEnums.SoundName ToSound(ConfigEnums.CardParticleEffectsType effectsType)
		{
			throw null;
		}

		public static bool IsSuppressEffect(ConfigEnums.AbilityType abilityType)
		{
			throw null;
		}

		public static ConfigEnums.ParticleArrowType ToParticleArrowType(ConfigEnums.AbilityType value, bool isAttack = false)
		{
			throw null;
		}

		public static ConfigEnums.CardParticleEffectsType ToCardParticleEffects(ConfigEnums.AbilityType value, bool distribute = false)
		{
			throw null;
		}

		public static int ToCardCount(ConfigEnums.AttackPattern value)
		{
			throw null;
		}
	}
	public static class GameExtensions
	{
		private sealed class <SelectEquipments>d__4 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IDataModelItem <>2__current;

			private int <>l__initialThreadId;

			private IEnumerable<IDataModelItem> items;

			public IEnumerable<IDataModelItem> <>3__items;

			private IEnumerator<IDataModelItem> <>7__wrap1;

			IDataModelItem IEnumerator<IDataModelItem>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <SelectEquipments>d__4(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IDataModelItem> IEnumerable<IDataModelItem>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private sealed class <SelectEquipmentsByRarity>d__5 : IEnumerable<IDataModelItem>, IEnumerable, IEnumerator<IDataModelItem>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IDataModelItem <>2__current;

			private int <>l__initialThreadId;

			private IEnumerable<IDataModelItem> items;

			public IEnumerable<IDataModelItem> <>3__items;

			private EquipmentRarity rarity;

			public EquipmentRarity <>3__rarity;

			private IEnumerator<IDataModelItem> <>7__wrap1;

			IDataModelItem IEnumerator<IDataModelItem>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <SelectEquipmentsByRarity>d__5(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IDataModelItem> IEnumerable<IDataModelItem>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		public static List<string> NormalizeTags(IEnumerable<string> tags, IBattleCard owner, IBattleCard source)
		{
			throw null;
		}

		public static IReadOnlyList<IAbilitiesTargetTags> NormalizeTags(IReadOnlyList<IAbilitiesTargetTags> abilitiesTargetTags, IBattleCard owner, IBattleCard source)
		{
			throw null;
		}

		public static bool IsContain(IDataModelItem item, ConfigEnums.GameItemType type)
		{
			throw null;
		}

		public static int GetItemsAmount(IEnumerable<IDataModelItem> items, ConfigEnums.GameItemType type)
		{
			throw null;
		}

		public static IEnumerable<IDataModelItem> SelectEquipments(IEnumerable<IDataModelItem> items)
		{
			throw null;
		}

		public static IEnumerable<IDataModelItem> SelectEquipmentsByRarity(IEnumerable<IDataModelItem> items, EquipmentRarity rarity)
		{
			throw null;
		}
	}
	public static class GraphicRaycasterExtensions
	{
		public static void SetBlockingMask(GraphicRaycaster graphicRaycaster, int maskLayer)
		{
			throw null;
		}
	}
	public static class IntExtensions
	{
		public static string ToBigNumberFormat(int number)
		{
			throw null;
		}
	}
	public static class ListExtensions
	{
		private static readonly System.Random Rnd;

		public static void ShuffleList<T>(List<T> array)
		{
			throw null;
		}

		public static IReadOnlyList<T> ShuffleList<T>(IReadOnlyList<T> array)
		{
			throw null;
		}

		public static int IndexOf<T>(IReadOnlyList<T> self, T elementToFind)
		{
			throw null;
		}

		public static int IndexOf<T>(IEnumerable<T> obj, T value)
		{
			throw null;
		}

		public static int IndexOf<T>(IEnumerable<T> obj, T value, IEqualityComparer<T> comparer)
		{
			throw null;
		}

		public static int IndexOf<T>(IEnumerable<T> obj, Func<T, bool> match)
		{
			throw null;
		}

		public static int IndexOf<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TKey key)
		{
			throw null;
		}

		static ListExtensions()
		{
			throw null;
		}
	}
	[Serializable]
	public struct ListVector2
	{
		public List<Vector2> vectors;
	}
	public static class StringExtensions
	{
		public static string ToString(int value, ConfigEnums.ColorType colorType)
		{
			throw null;
		}

		public static string CreateMD5(string input)
		{
			throw null;
		}

		public static BigInteger GetBigIntegerHash(string input)
		{
			throw null;
		}

		public static void CopyBuffer(string input)
		{
			throw null;
		}

		public static string Truncate(string value, int maxLength)
		{
			throw null;
		}

		public static string ToRed(string value)
		{
			throw null;
		}

		public static string ToGreen(string value)
		{
			throw null;
		}

		public static string ToYellow(string value)
		{
			throw null;
		}

		public static string ToCyan(string value)
		{
			throw null;
		}

		public static string ToColor(string value, Color color)
		{
			throw null;
		}

		public static string ToColor(string value, string color)
		{
			throw null;
		}
	}
	public static class TaskExtensions
	{
		private sealed class <WhenEach>d__2<T> : IAsyncEnumerable<WhenEachResult<T>>, IAsyncEnumerator<WhenEachResult<T>>, IAsyncDisposable, IValueTaskSource<bool>, IValueTaskSource, IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncIteratorMethodBuilder <>t__builder;

			public ManualResetValueTaskSourceCore<bool> <>v__promiseOfValueOrEnd;

			private WhenEachResult<T> <>2__current;

			private bool <>w__disposeMode;

			private CancellationTokenSource <>x__combinedTokens;

			private int <>l__initialThreadId;

			private IEnumerable<Task<T>> tasks;

			public IEnumerable<Task<T>> <>3__tasks;

			private CancellationToken cancellationToken;

			public CancellationToken <>3__cancellationToken;

			private List<Task<T>> <pending>5__2;

			private ConfiguredTaskAwaitable<Task<T>>.ConfiguredTaskAwaiter <>u__1;

			private ConfiguredTaskAwaitable<T>.ConfiguredTaskAwaiter <>u__2;

			WhenEachResult<T> IAsyncEnumerator<WhenEachResult<T>>.Current
			{
				get
				{
					throw null;
				}
			}

			public <WhenEach>d__2(int <>1__state)
			{
				throw null;
			}

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}

			IAsyncEnumerator<WhenEachResult<T>> IAsyncEnumerable<WhenEachResult<T>>.GetAsyncEnumerator(CancellationToken cancellationToken)
			{
				throw null;
			}

			ValueTask<bool> IAsyncEnumerator<WhenEachResult<T>>.MoveNextAsync()
			{
				throw null;
			}

			bool IValueTaskSource<bool>.GetResult(short token)
			{
				throw null;
			}

			ValueTaskSourceStatus IValueTaskSource<bool>.GetStatus(short token)
			{
				throw null;
			}

			void IValueTaskSource<bool>.OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
			{
				throw null;
			}

			void IValueTaskSource.GetResult(short token)
			{
				throw null;
			}

			ValueTaskSourceStatus IValueTaskSource.GetStatus(short token)
			{
				throw null;
			}

			void IValueTaskSource.OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
			{
				throw null;
			}

			ValueTask IAsyncDisposable.DisposeAsync()
			{
				throw null;
			}
		}

		public static void Forget(Task task)
		{
			throw null;
		}

		public static IAsyncEnumerable<WhenEachResult<T>> WhenEach<T>(Task<T>[] tasks)
		{
			throw null;
		}

		public static IAsyncEnumerable<WhenEachResult<T>> WhenEach<T>(IEnumerable<Task<T>> tasks, CancellationToken cancellationToken = default(CancellationToken))
		{
			throw null;
		}
	}
	public struct WhenEachResult<T>
	{
		public T Result
		{
			get
			{
				throw null;
			}
		}

		public Exception Exception
		{
			get
			{
				throw null;
			}
		}

		public bool IsCompletedSuccessfully
		{
			get
			{
				throw null;
			}
		}

		public bool IsFaulted
		{
			get
			{
				throw null;
			}
		}

		public WhenEachResult(T result)
		{
			throw null;
		}

		public WhenEachResult(Exception exception)
		{
			throw null;
		}

		public void TryThrow()
		{
			throw null;
		}

		public T GetResult()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}
	}
	public static class TransformExtensions
	{
		private static Vector3[] _cornersRect;

		private static Rect _screen;

		private static Vector3[] _corners;

		private static Vector3 _center;

		public static Transform FindChildByRecursion(Transform parent, string name)
		{
			throw null;
		}

		public static string GetPath(Transform obj)
		{
			throw null;
		}

		public static Canvas GetRootCanvas(RectTransform rect)
		{
			throw null;
		}

		public static Rect GetRealRect(RectTransform rectTransform)
		{
			throw null;
		}

		public static bool IsFullyVisible(RectTransform rectTransform, Camera camera = null)
		{
			throw null;
		}

		public static bool IsVisible(RectTransform rectTransform, Camera camera = null)
		{
			throw null;
		}

		private static int CountCornersVisibleFrom(RectTransform rectTransform, Camera camera = null)
		{
			throw null;
		}
	}
	public static class TweeningExtensions
	{
		[StructLayout((LayoutKind)3)]
		private struct <AsyncWaitForCompletion>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public Tween t;

			public CancellationToken token;

			private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static TweenerCore<Color, Color, ColorOptions> Fade(Image target, float endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<float, float, FloatOptions> Fade(CanvasGroup target, float endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Color, Color, ColorOptions> Fade(Graphic target, float endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> Scale(Transform target, float endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> Scale(Transform target, Vector3 endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> Move(Transform target, Vector3 endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> LocalMove(Transform target, Vector3 endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> AnchorPosY(RectTransform target, float endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> LocalMoveY(Transform target, float endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> Rotate(Transform target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Quaternion, Vector3, QuaternionOptions> LocalRotate(Transform target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> ShakeRotation(Transform target, float duration, float strength = 90f, int vibrato = 10, float randomness = 90f, bool fadeOut = true, bool ignoreZAxis = false, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> ShakePosition(Transform target, float duration, float strength = 1f, int vibrato = 10, float randomness = 90f, TweenCallback action = null, bool ignoreZAxis = true, bool fadeOut = true, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<float, float, FloatOptions> Float(Material target, float endValue, string property, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<float, float, FloatOptions> Value(Slider target, float endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static TweenerCore<float, float, FloatOptions> Float(DOGetter<float> getter, DOSetter<float> setter, float endValue, float duration, TweenCallback action = null, bool animation = true)
		{
			throw null;
		}

		public static Tween DelayedCall(float delay, TweenCallback callback, bool ignoreTimeScale)
		{
			throw null;
		}

		public static bool IsTweenActive(Tween tween)
		{
			throw null;
		}

		public static void TryKill(Tween tween)
		{
			throw null;
		}

		public static UniTask AsyncWaitForCompletion(Tween t, CancellationToken token)
		{
			throw null;
		}
	}
	public static class UIExtensions
	{
		private static readonly Vector3[] Corners;

		public static void SetVisible(CanvasGroup canvasGroup, bool isVisible)
		{
			throw null;
		}

		public static void SetAlfa(Graphic graphic, float newAlfa)
		{
			throw null;
		}

		public static Tween SetFade(CanvasGroup canvasGroup, bool isVisible, float duration, Action onComplete = null)
		{
			throw null;
		}

		public static void SetLayoutText(TMP_Text elementText, string text)
		{
			throw null;
		}

		public static void ScrollToTop(ScrollRect scrollRect)
		{
			throw null;
		}

		public static void ScrollToBottom(ScrollRect scrollRect)
		{
			throw null;
		}

		public static void ScrollToLeft(ScrollRect scrollRect)
		{
			throw null;
		}

		public static void ScrollToRight(ScrollRect scrollRect)
		{
			throw null;
		}

		public static Bounds TransformBoundsTo(RectTransform source, Transform target)
		{
			throw null;
		}

		public static float NormalizeScrollDistance(ScrollRect scrollRect, int axis, float distance)
		{
			throw null;
		}

		public static Vector2 GetPosition(RectTransform target)
		{
			throw null;
		}

		public static void ScrollToCenter(ScrollRect scrollRect, RectTransform target)
		{
			throw null;
		}

		public static void ScrollToCenter(ScrollRect scrollRect, Vector2 position)
		{
			throw null;
		}

		public static void ScrollShift(ScrollRect scrollRect, float shift)
		{
			throw null;
		}

		public static Tween ScrollToCenterAnimation(ScrollRect scrollRect, Vector2 position, float time, Action onComplete = null)
		{
			throw null;
		}

		public static Tween ScrollFromBottomToTargetAnimation(ScrollRect scrollRect, Vector2 targetPosition, float time = 0.5f, Action onComplete = null)
		{
			throw null;
		}

		public static bool IsTapObjects(List<GameObject> targets)
		{
			throw null;
		}

		public static bool IsInsideTap(List<GameObject> targets)
		{
			throw null;
		}

		public static void SetAlpha(Image targets, float value)
		{
			throw null;
		}

		public static void SetPositionInScreen(RectTransform rect, RectTransform parentButton, float offsetButton = 20f, float offsetScreen = 20f)
		{
			throw null;
		}

		public static Vector3[] GetRelativeCorners(RectTransform sourceRect, Canvas sourceCanvas, Canvas targetCanvas)
		{
			throw null;
		}

		public static void GetWorldCornersIgnoringLocalScale(RectTransform rectTransform, Vector3[] fourCornersArray)
		{
			throw null;
		}

		static UIExtensions()
		{
			throw null;
		}

		internal static Camera <GetRelativeCorners>g__SourceCanvasWorldCamera|21_0(Canvas canvas)
		{
			throw null;
		}
	}
	public static class UniTaskExtensions
	{
		[StructLayout((LayoutKind)3)]
		private struct <TrackExecutionTime>d__0<T> : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<T> <>t__builder;

			public string stepName;

			public UniTask<T> task;

			public CancellationToken token;

			private float <startTime>5__2;

			private ITransactionTracer <tracer>5__3;

			private UniTask<T>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TrackExecutionTime>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string stepName;

			public UniTask task;

			public CancellationToken token;

			private float <startTime>5__2;

			private ITransactionTracer <tracer>5__3;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static UniTask<T> TrackExecutionTime<T>(UniTask<T> task, string stepName, CancellationToken token)
		{
			throw null;
		}

		public static UniTask TrackExecutionTime(UniTask task, string stepName, CancellationToken token)
		{
			throw null;
		}
	}
	public interface IModuleAppQuit : IModule
	{
		void OnApplicationQuit();
	}
	public interface IModuleDestroy
	{
		void OnDestroy();
	}
	public interface IModuleFixedUpdate : IModule
	{
		void OnFixedUpdate(float deltaTime);
	}
	public interface IModuleInitialize : IModule
	{
		void OnInitialize();
	}
	public interface IModuleLateUpdate : IModule
	{
		void OnLateUpdate();
	}
	public interface IModuleOnApplicationPause2 : IModule
	{
		void OnApplicationPause();
	}
	public interface IModuleOnApplicationResume : IModule
	{
		UniTask OnApplicationResume(CancellationToken token);
	}
	public interface IModuleUpdate : IModule
	{
		void OnUpdate(float deltaTime);
	}
	public delegate void DelegateString(string message);
	public interface ILogger
	{
		DelegateString ZLogInformation { get; }

		DelegateString ZLogDebug { get; }

		DelegateString ZLogError { get; }

		DelegateString ZLogWarning { get; }
	}
	public sealed class Logger : ILogger
	{
		public string Type
		{
			get
			{
				throw null;
			}
		}

		public string Category
		{
			get
			{
				throw null;
			}
		}

		private IFeatureSentry _featureSentry
		{
			get
			{
				throw null;
			}
		}

		DelegateString ILogger.ZLogDebug
		{
			get
			{
				throw null;
			}
		}

		DelegateString ILogger.ZLogInformation
		{
			get
			{
				throw null;
			}
		}

		DelegateString ILogger.ZLogWarning
		{
			get
			{
				throw null;
			}
		}

		DelegateString ILogger.ZLogError
		{
			get
			{
				throw null;
			}
		}

		public Logger(string category, string type)
		{
			throw null;
		}

		[MethodImpl((MethodImplOptions)256)]
		private string Format(string format)
		{
			throw null;
		}

		[MethodImpl((MethodImplOptions)256)]
		private void WriteDebug(string message)
		{
			throw null;
		}

		[MethodImpl((MethodImplOptions)256)]
		private void WriteInformation(string message)
		{
			throw null;
		}

		private void TrySendLog(string message, string line)
		{
			throw null;
		}

		[MethodImpl((MethodImplOptions)256)]
		private void WriteWarning(string message)
		{
			throw null;
		}

		[MethodImpl((MethodImplOptions)256)]
		private void WriteError(string message)
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class Log : MonoBehaviour
	{
		[StructLayout((LayoutKind)3)]
		private struct <LoopSaveLogs>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private List<string>.Enumerator <>7__wrap1;

			private TaskAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static readonly ILogger DefaultLogger;

		public const string CATEGORY_DATA = "Data";

		public const string CATEGORY_CONFIG = "Config";

		public const string CATEGORY_NETWORK = "Network";

		public const string CATEGORY_HTTP = "Http";

		public const string CATEGORY_UI = "UI";

		public const string CATEGORY_APP = "App";

		public const string CATEGORY_IAP = "IAP";

		public const string CATEGORY_ADS = "Ads";

		public const string CATEGORY_ANALYTICS = "Analytics";

		public const string CATEGORY_NOTIFICATIONS = "Notifications";

		public const string CATEGORY_PERFORMANCE = "Perf";

		public const string CATEGORY_EVENTS = "Events";

		public const string CATEGORY_CREATE_MANAGER = "CreateManager";

		public const string CATEGORY_TUTORIAL = "Tutorial";

		public const string CATEGORY_SUPPORT = "Support";

		public const string CATEGORY_FEATURE = "Feature";

		public const string CATEGORY_LOCALIZATION = "Localization";

		private static readonly string LogsPath;

		private static string _filePath;

		private static FileStream _fileStream;

		private static StreamWriter _streamWriter;

		private static CancellationTokenSource _cancellationTokenSource;

		private static readonly List<string> Lines;

		private static readonly List<string> LinesForSave;

		public static void Write(string line)
		{
			throw null;
		}

		static Log()
		{
			throw null;
		}

		public static void Cancel()
		{
			throw null;
		}

		public static void Initialize()
		{
			throw null;
		}

		private static Task LoopSaveLogs(CancellationToken cancellationToken)
		{
			throw null;
		}

		public static void LogsClear()
		{
			throw null;
		}

		public static void LogsShare()
		{
			throw null;
		}

		public static ILogger GetLogger()
		{
			throw null;
		}

		public static ILogger GetLogger(string categoryName, string typeName)
		{
			throw null;
		}

		public static ILogger GetLogger<T>(string categoryName)
		{
			throw null;
		}

		public Log()
		{
			throw null;
		}
	}
	public class Module : MonoBehaviour, IModule
	{
		private sealed class <>c__DisplayClass193_0
		{
			public bool waitForConfig;

			public <>c__DisplayClass193_0()
			{
				throw null;
			}

			internal void <RemoteConfigUpdate>b__0()
			{
				throw null;
			}
		}

		private sealed class <>c__DisplayClass194_0
		{
			public bool waitForConfig;

			public <>c__DisplayClass194_0()
			{
				throw null;
			}

			internal void <RemoteConfigMigrate>b__0()
			{
				throw null;
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <InitRemoteConfig>d__197 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			private SayKitRemoteConfig <configPrevious>5__2;

			private UniTask<SayKitRemoteConfig>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <InitRemoteConfigCached>d__196 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask<SayKitRemoteConfig>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Initialize>d__138 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public Module <>4__this;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <MigrateRemoteConfig>d__195 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string sourceVersion;

			public CancellationToken cancellationToken;

			private UniTask<SayKitRemoteConfig>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ObserveLoadingComplete>d__168 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnApplicationStateChanged>d__162 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public bool isPause;

			public Module <>4__this;

			public CancellationToken token;

			private int <index>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <OnRemoteConfigUpdated>d__156 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private IFeatureApplication <featureApplication>5__2;

			private UniTask<SayKitRemoteConfig>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RemoteConfigMigrate>d__194 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> <>t__builder;

			public string sourceVersion;

			public CancellationToken cancellationToken;

			private <>c__DisplayClass194_0 <>8__1;

			private Action <handler>5__2;

			private UniTask.Awaiter <>u__1;

			private UniTask<SayKitRemoteConfig>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RemoteConfigUpdate>d__193 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> <>t__builder;

			public CancellationToken cancellationToken;

			private <>c__DisplayClass193_0 <>8__1;

			private Action <handler>5__2;

			private UniTask.Awaiter <>u__1;

			private UniTask<SayKitRemoteConfig>.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RestartModules>d__177 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <TryCheckProfileAsync>d__157 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public CancellationToken token;

			private IFeatureApplication <featureApplication>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string CACHED_CONFIG_KEY = "CACHED_VERSIONS";

		private List<AssetReferenceGameObject> modulesRef;

		private static List<IModule> _modules;

		private static GameObject _gameObject;

		private static CancellationTokenSource _cancellationTokenSource;

		public static ILocalization Localization;

		private static string _sessionId;

		private static bool isTestMode;

		private static string _playerIdCached;

		private static string _sessionIdCached;

		private static IDictionary<string, VersionConfig> _versionsCache;

		private static IDictionary<int, VersionConfig> _versionsByIdCache;

		private static IReadOnlyList<VersionConfig> _versions;

		private static readonly List<FieldInfo> Fields;

		private static Action m_OnInitialized;

		private static bool _isPause;

		private static Action m_OnLoaded;

		public const BackendType SwitchBackendType = BackendType.Production;

		private bool isResumeInProgress;

		private readonly List<AsyncOperationHandle<GameObject>> _handles;

		private const string _PREFS_LAST_SESSION = "LAST_SESSION";

		public static SayKitRemoteConfig RemoteConfig;

		private static SayKitRemoteConfig _cachedRemoteConfig;

		private static float? _timePreviousUpdate;

		private static Action<SayKitRemoteConfig> m_RemoteConfigUpdated;

		public static CancellationToken Token
		{
			get
			{
				throw null;
			}
		}

		public static IConfig Config
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static IRemoteConfigOverwrite RemoteConfigOverwrite
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static IFeatureCollection Features
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static INetwork Network
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static ISound Sound
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static IUI UI
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static IAssets Assets
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static ITMProAddressable TMPAddressable
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static IData Data
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static ITime Time
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static IAnalytics Analytics
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static INotification Notification
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static bool IsTestMode
		{
			get
			{
				throw null;
			}
		}

		public static string SessionId
		{
			get
			{
				throw null;
			}
		}

		public static int Frame
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static string PlayerId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static string DeviceId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static string PlayerIdCached
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public static string SessionIdCached
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public static ConfigEnums.GameMode GameMode
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static int TechGroup
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static string Idfa
		{
			get
			{
				throw null;
			}
		}

		public static bool IsBanned
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static string ServerVersion
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static IReadOnlyList<VersionConfig> Versions
		{
			get
			{
				throw null;
			}
		}

		public static bool IsInitialize
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static bool IsPause
		{
			get
			{
				throw null;
			}
		}

		public static bool HasFocus
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static bool IsLoadingComplete
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static int ABGroup
		{
			get
			{
				throw null;
			}
		}

		public static bool IsCopyDataToStage
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public static BackendType BackendType
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Order
		{
			get
			{
				throw null;
			}
		}

		public static int ConfigIDStart
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public static int ConfigIDCurrent
		{
			get
			{
				throw null;
			}
		}

		public static event Action OnInitialized
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public static event Action OnLoaded
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public static event Action<SayKitRemoteConfig> RemoteConfigUpdated
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public static void SetLocalizationProvider(ILocalization localization)
		{
			throw null;
		}

		public static void SetServerVersion(string version)
		{
			throw null;
		}

		public static void SetVersions(List<VersionConfig> versions)
		{
			throw null;
		}

		public static int GetVersionId(string version)
		{
			throw null;
		}

		public static string GetVersion(int versionId)
		{
			throw null;
		}

		public static void SetPlayerId(string playerId, bool isBanned)
		{
			throw null;
		}

		public static void SetDeviceID(string deviceId)
		{
			throw null;
		}

		public static void SetGameplay(ConfigEnums.GameMode gameMode)
		{
			throw null;
		}

		public static void Reset()
		{
			throw null;
		}

		private void Awake()
		{
			throw null;
		}

		private void Start()
		{
			throw null;
		}

		private UniTask Initialize()
		{
			throw null;
		}

		private void OnDestroy()
		{
			throw null;
		}

		public static string GetFullVersion()
		{
			throw null;
		}

		public static bool IsSayKitRewardedAvailable(string place)
		{
			throw null;
		}

		public static bool IsSayKitRewardedPlacementAvailable(string place)
		{
			throw null;
		}

		public static void SayKitShowRewarded(string place, Action<bool> onCloseCallback)
		{
			throw null;
		}

		public static bool IsSayKitInterstitialAvailable(string place)
		{
			throw null;
		}

		public static void SayKitShowInterstitial(string place, Action onCloseCallback)
		{
			throw null;
		}

		public static string GetUserCountry()
		{
			throw null;
		}

		public static UniTask OnRemoteConfigUpdated()
		{
			throw null;
		}

		private static UniTask TryCheckProfileAsync(CancellationToken token)
		{
			throw null;
		}

		private void Update()
		{
			throw null;
		}

		private void FixedUpdate()
		{
			throw null;
		}

		private void LateUpdate()
		{
			throw null;
		}

		private UniTask OnApplicationStateChanged(bool isPause, CancellationToken token)
		{
			throw null;
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			throw null;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			throw null;
		}

		private void OnApplicationQuit()
		{
			throw null;
		}

		private void InstantiateModules()
		{
			throw null;
		}

		private UniTask ObserveLoadingComplete()
		{
			throw null;
		}

		private static void ModuleRegister(IModule module)
		{
			throw null;
		}

		public static void ModuleUnregister(IModule module)
		{
			throw null;
		}

		private static void CreateModules()
		{
			throw null;
		}

		private static void InitializeModules()
		{
			throw null;
		}

		private static void NewSession()
		{
			throw null;
		}

		public static void AntiCheatDetected()
		{
			throw null;
		}

		public static void TokenCancel()
		{
			throw null;
		}

		public static UniTask RestartModules()
		{
			throw null;
		}

		public static void ResumeApplication()
		{
			throw null;
		}

		private static UniTask<SayKitRemoteConfig> RemoteConfigUpdate(CancellationToken cancellationToken)
		{
			throw null;
		}

		private static UniTask<SayKitRemoteConfig> RemoteConfigMigrate(string sourceVersion, CancellationToken cancellationToken)
		{
			throw null;
		}

		public static UniTask MigrateRemoteConfig(string sourceVersion, CancellationToken cancellationToken)
		{
			throw null;
		}

		public static UniTask InitRemoteConfigCached(CancellationToken cancellationToken)
		{
			throw null;
		}

		public static UniTask<bool> InitRemoteConfig()
		{
			throw null;
		}

		public static void SetExperimentsDeviceId(string deviceId)
		{
			throw null;
		}

		public Module()
		{
			throw null;
		}

		static Module()
		{
			throw null;
		}
	}
	[Serializable]
	public class UploadData
	{
		public string value;

		public UploadData()
		{
			throw null;
		}
	}
	[Serializable]
	public class UploadDataInt
	{
		public int value;

		public UploadDataInt()
		{
			throw null;
		}
	}
	[Serializable]
	public class BundlesConfig
	{
		public Version version;

		private List<Bundle> bundles;

		private string SerializeVersionField
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Bundle GetBundle(int abGroup)
		{
			throw null;
		}

		public BundlesConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class Bundle
	{
		public string name;

		public int size;

		public string hash;

		public int abGroup;

		public string DistributorName
		{
			get
			{
				throw null;
			}
		}

		public string Key
		{
			get
			{
				throw null;
			}
		}

		public override string ToString()
		{
			throw null;
		}

		public Hash128 GetHash()
		{
			throw null;
		}

		public Bundle()
		{
			throw null;
		}
	}
	public interface IRemoteConfigOverwrite : IModule
	{
		string OverwriteIdPrefsKey { get; }

		IEnumerable<string> ConfigsName { get; }

		string GetOverwriteId(int index);

		void Apply(SayKitRemoteConfig remoteConfig);
	}
	[Serializable]
	public class MailConfig
	{
		public string supportMail;

		public string subjectSupportMail;

		public List<MailLetterConfig> letters;

		public List<MailLetterConfig> loadingLetters;

		public List<string> disabledLetters;

		public bool IsMailConfigValid()
		{
			throw null;
		}

		public MailConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class MailLetterConfig : ScriptableObject
	{
		public string id;

		public string text;

		public string title;

		public string type;

		public string user_ids;

		public float duration;

		public string start_date;

		public string end_date;

		public string migration_version;

		public string migration_versions;

		public string versions;

		public string versions_condition;

		public bool is_inactive;

		public bool is_banned;

		public string action;

		public string button;

		public int ltv;

		public string segment;

		public string platform;

		public string picture;

		public bool has_discord_invite;

		public List<MailLootConfig> loot;

		public string title_en;

		public string title_ru;

		public string title_de;

		public string title_fr;

		public string title_es;

		public string title_it;

		public string title_pt;

		public string title_ja;

		public string title_zh;

		public string title_ko;

		public string title_uk;

		public string text_en;

		public string text_ru;

		public string text_de;

		public string text_fr;

		public string text_es;

		public string text_it;

		public string text_pt;

		public string text_ja;

		public string text_zh;

		public string text_ko;

		public string text_uk;

		public string button_en;

		public string button_ru;

		public string button_de;

		public string button_fr;

		public string button_es;

		public string button_it;

		public string button_pt;

		public string button_ja;

		public string button_zh;

		public string button_ko;

		public string button_uk;

		public MailLetterConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class MailLootConfig : IDataLootConfig, ISerializationCallbackReceiver
	{
		public int limit;

		public ConfigEnums.LootMode mode;

		public string parameterA;

		public int parameterB;

		public int parameterC;

		private ObscuredInt _obscuredLimit;

		private ObscuredInt _obscuredMode;

		private ObscuredString _obscuredParameterA;

		private ObscuredInt _obscuredParameterB;

		private ObscuredInt _obscuredParameterC;

		public int Limit
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.LootMode Mode
		{
			get
			{
				throw null;
			}
		}

		public string ParameterA
		{
			get
			{
				throw null;
			}
		}

		public int ParameterB
		{
			get
			{
				throw null;
			}
		}

		public int ParameterC
		{
			get
			{
				throw null;
			}
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		internal void OnAfterDeserialize(StreamingContext context)
		{
			throw null;
		}

		public MailLootConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class SayKitSettingsConfig
	{
		public int IsActive;

		public int IsBetaTest;

		public string CodeVersion;

		public bool IsHelpshiftEnabled;

		public bool CompressOnServerMigrate;

		public bool DelayOnResume;

		public int DelayOnResumeDuration;

		public bool IsStepByStepLoading;

		public bool IsCrateAllPoolAtStart;

		public bool UseNakamaSubscriptions;

		public bool LocalDataJsonFormat;

		public bool IsWriteLocalDataViaTempFile;

		public bool IsWaitInitArenaOnLoad;

		public string SentryDns;

		public string TapjoyKey;

		public List<string> TapjoyPlacements;

		public string TapjoyCurrencyId;

		public int TapjoyExchange;

		public int BundlesTryCount;

		public int BundlesTryDelay;

		public int BundlesTimeout;

		public int GuildInfoCooldownMinutes;

		public int RemoteAssetsTimeOut;

		public int RemoteAssetsTryCount;

		public int RemoteAssetsTryDelay;

		public int RemoteAssetsLongTimeout;

		public bool IsDontWaitRemoteAssets;

		public int GetServerTimeTimeOut;

		public bool EnableOperations;

		public bool UseX2SpeedByDefault;

		public bool IsSentryEnabled;

		public bool CanPurchaseChipsViaGems;

		public bool Use3dChipInSummonWindow;

		public bool IsProtoConfigs;

		public bool IsExternalPaymentService;

		public int IapInitTryCount;

		public bool IapInitIgnoreError;

		public string MarketUrl;

		public SayKitSettingsConfig()
		{
			throw null;
		}

		public bool CheckProtoConfigs()
		{
			throw null;
		}
	}
	[Serializable]
	public class SayKitNetworkConfig
	{
		public string CdnEndpoint;

		public NetworkMode NetworkMode;

		public long SyncDelayOnTopLiveops;

		public bool PlayfabRequestCompression;

		public int PlayFabRequestDelay;

		public string NakamaScheme;

		public string NakamaServerKey;

		public string NakamaServerAddress;

		public int NakamaServerPort;

		public int NakamaRequestDelay;

		public int NakamaTimeout;

		public int NakamaRetryDelay;

		public int NakamaRetryCount;

		public bool NakamaWebSocketAlternative;

		public int NakamaWebSocketKeepAlive;

		public int NakamaWebSocketSendTimeout;

		public int NakamaWebSocketMessageSize;

		public bool NakamaHttpClient;

		public bool NakamaAdvanceAdapter;

		public bool NakamaHttpClientUseCompression;

		public bool NakamaSecure;

		public List<int> LogGroups;

		public bool NakamaAgressiveRetry;

		public int NakamaSocketRetry;

		public int NakamaSocketRetryCount;

		public string TimeURL;

		public string ConfigsGetStartupURL;

		public int ConfigsGetStartupRetryLimit;

		public int ConfigsGetStartupCooldown;

		public int NakamaMailLimitPerRequest;

		public int NakamaMailTimeLimit;

		public int NakamaServerTimeDelay;

		public bool IsSkippingRequestsEnabled;

		public string NakamaGrpcServerURL;

		public bool IsNakamaGrpc;

		public string LoadBalancerURL;

		public bool IsLoadBalancer;

		public string ExcludedRetryRpcRequests;

		public bool GrpcSetup;

		public int GrpcConnectTimeoutSeconds;

		public int GrpcPoolIdleSeconds;

		public int GrpcHttp2KeepAliveIntervalSeconds;

		public int GrpcHttp2KeepAliveTimeoutSeconds;

		public bool GrpcHttp2KeepAliveWhileIdle;

		public ulong GrpcMaxIdlePerHost;

		public ulong GrpcHttp2InitialMaxSendStreams;

		public bool GrpcHttp2AdaptiveWindow;

		public bool PipeSetup;

		public bool PipeReaderShedulerInline;

		public bool PipeWriterShedulerInline;

		public int PipePauseWriterThreshold;

		public int PipeResumeWriterThreshold;

		public bool PipeUseSynchronizationContext;

		public SayKitNetworkConfig()
		{
			throw null;
		}
	}
	public enum SayKitRemoteConfigType
	{
		Unknown,
		Resources,
		Cache,
		Remote
	}
	[Serializable]
	public class SayKitRemoteConfig
	{
		[StructLayout((LayoutKind)3)]
		private struct <GetJsonFromPersistent>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<string> <>t__builder;

			public CancellationToken cancellationToken;

			private TaskAwaiter<string> <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <GetJsonFromResources>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<string> <>t__builder;

			public CancellationToken cancellationToken;

			private UniTask<UnityEngine.Object>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Load>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> <>t__builder;

			public SayKitGameConfig config;

			public BackendType backendType;

			private int <updateTime>5__2;

			private int <variation>5__3;

			private int <abTest>5__4;

			private int <miniGame>5__5;

			private string <settingsJson>5__6;

			private string <networkJson>5__7;

			private string <mailJson>5__8;

			private string <abTagsJson>5__9;

			private SayKitSettingsConfig <settings>5__10;

			private SayKitNetworkConfig <network>5__11;

			private MailConfig <mail>5__12;

			private string[] <abTags>5__13;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <LoadLocal>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<SayKitRemoteConfig> <>t__builder;

			public CancellationToken cancellationToken;

			public BackendType backendType;

			private SayKitRemoteConfigType <type>5__2;

			private int <updateTime>5__3;

			private int <variation>5__4;

			private int <abTest>5__5;

			private int <miniGame>5__6;

			private string <settingsJson>5__7;

			private string <networkJson>5__8;

			private string <mailJson>5__9;

			private string <jsonAbTags>5__10;

			private SayKitSettingsConfig <settings>5__11;

			private SayKitNetworkConfig <network>5__12;

			private MailConfig <mail>5__13;

			private string[] <abTags>5__14;

			private UniTask<string>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public readonly SayKitRemoteConfigType Type;

		public int UpdateTime;

		public int Variation;

		private int abTest;

		private int miniGame;

		private string[] abTags;

		private SayKitSettingsConfig settings;

		private MailConfig mail;

		private SayKitNetworkConfig network;

		private readonly string _jsonSettings;

		private readonly string _jsonMail;

		private readonly string _jsonNetwork;

		private readonly string _jsonAbTags;

		public int ABTest
		{
			get
			{
				throw null;
			}
		}

		public int MiniGame
		{
			get
			{
				throw null;
			}
		}

		public string[] ABTags
		{
			get
			{
				throw null;
			}
		}

		public SayKitSettingsConfig Settings
		{
			get
			{
				throw null;
			}
		}

		public MailConfig Mail
		{
			get
			{
				throw null;
			}
		}

		public SayKitNetworkConfig Network
		{
			get
			{
				throw null;
			}
		}

		private static int GetABTest(SayKitGameConfig config, BackendType backendType)
		{
			throw null;
		}

		private static int GetUpdateTime(JObject config)
		{
			throw null;
		}

		private static int GetVariation(JObject config)
		{
			throw null;
		}

		private static int GetABTest(JObject config, BackendType backendType)
		{
			throw null;
		}

		private static int GetMiniGame(SayKitGameConfig config, BackendType backendType)
		{
			throw null;
		}

		private static int GetMiniGame(JObject config, BackendType backendType)
		{
			throw null;
		}

		private static string GetSettings(SayKitGameConfig config, BackendType backendType)
		{
			throw null;
		}

		private static string GetSettings(JObject config, BackendType backendType)
		{
			throw null;
		}

		private static string GetMail(SayKitGameConfig config, BackendType backendType)
		{
			throw null;
		}

		private static string GetMail(JObject config, BackendType backendType)
		{
			throw null;
		}

		private static string GetAbTags(SayKitGameConfig config, BackendType backendType)
		{
			throw null;
		}

		private static string GetAbTags(JObject config, BackendType backendType)
		{
			throw null;
		}

		private static string GetNetwork(SayKitGameConfig config, BackendType backendType)
		{
			throw null;
		}

		private static string GetNetwork(JObject config, BackendType backendType)
		{
			throw null;
		}

		private static UniTask<string> GetJsonFromResources(CancellationToken cancellationToken)
		{
			throw null;
		}

		private static UniTask<string> GetJsonFromPersistent(CancellationToken cancellationToken)
		{
			throw null;
		}

		private SayKitRemoteConfig(SayKitRemoteConfigType type, int updateTime, int variation, int abGroup, int miniGame, SayKitSettingsConfig settings, string jsonSettings, SayKitNetworkConfig network, string[] abTags, string jsonNetwork, MailConfig mail, string jsonMail, string jsonABTags)
		{
			throw null;
		}

		public static bool Compare(SayKitRemoteConfig config0, SayKitRemoteConfig config1)
		{
			throw null;
		}

		public static UniTask<SayKitRemoteConfig> LoadLocal(BackendType backendType, CancellationToken cancellationToken)
		{
			throw null;
		}

		public static UniTask<SayKitRemoteConfig> Load(SayKitGameConfig config, BackendType backendType)
		{
			throw null;
		}
	}
	[Serializable]
	public class VersionConfig
	{
		public int versionId;

		public string version;

		public bool active;

		private Version _versionData;

		public Version VersionData
		{
			get
			{
				throw null;
			}
		}

		public VersionConfig()
		{
			throw null;
		}
	}
	public interface ITMProAddressable : IModule
	{
		void InitLocalMock(bool force = false);

		UniTask InitRemoteFontSprite(AssetReferenceT<TMP_SpriteAsset> fontSprite, CancellationToken token);

		UniTask InitRemoteFont(AssetReferenceT<TMP_FontAsset> font, CancellationToken token);

		void RemoveLocalMock();

		bool HasCharacters(string text);
	}
	public static class AddressableUtils
	{
		[StructLayout((LayoutKind)3)]
		private struct <ClearDependencyCache>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public string key;

			public string cacheKey;

			public CancellationToken token;

			private string <playerPrefsKey>5__2;

			private UniTask<bool>.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <ClearDependencyCache>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<bool> <>t__builder;

			public string key;

			public CancellationToken token;

			private AsyncOperationHandle<bool> <asyncOperationClearCache>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static string EDITOR_BUNDLE_NAME;

		public static UniTask ClearDependencyCache(string key, string cacheKey, CancellationToken token)
		{
			throw null;
		}

		public static UniTask<bool> ClearDependencyCache(string key, CancellationToken token)
		{
			throw null;
		}

		static AddressableUtils()
		{
			throw null;
		}
	}
	public class CardTagAttribute : PropertyAttribute
	{
		public CardTagAttribute()
		{
			throw null;
		}
	}
	public class DateTimePickerAttribute : PropertyAttribute
	{
		public DateTimePickerAttribute()
		{
			throw null;
		}
	}
	public class FromCsvAttribute : Attribute
	{
		public string FieldName;

		public FromCsvAttribute(string fieldName)
		{
			throw null;
		}

		public FromCsvAttribute()
		{
			throw null;
		}
	}
	public class SpriteNameAttribute : PropertyAttribute
	{
		public enum IconsType
		{
			Ability,
			Tribe
		}

		public string Filter
		{
			get
			{
				throw null;
			}
		}

		public SpriteNameAttribute()
		{
			throw null;
		}

		public SpriteNameAttribute(IconsType type)
		{
			throw null;
		}

		private string GetFilter(IconsType type)
		{
			throw null;
		}
	}
	public static class ColorUtils
	{
		public static string ToHtmlStringRGB(Color color)
		{
			throw null;
		}

		public static string Format(string fmt, object[] args)
		{
			throw null;
		}
	}
	public class CompositeReadOnlyCollection<T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
	{
		private sealed class <GetEnumerator>d__4 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private T <>2__current;

			public CompositeReadOnlyCollection<T> <>4__this;

			private IReadOnlyCollection<T>[] <>7__wrap1;

			private int <>7__wrap2;

			private IEnumerator<T> <>7__wrap3;

			T IEnumerator<T>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetEnumerator>d__4(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}
		}

		private readonly IReadOnlyCollection<T>[] _collections;

		public int Count
		{
			get
			{
				throw null;
			}
		}

		public CompositeReadOnlyCollection(IReadOnlyCollection<T>[] collections)
		{
			throw null;
		}

		public IEnumerator<T> GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}
	public static class CsvParser
	{
		internal abstract class MemberInfoCsv
		{
			internal readonly string CsvFieldName;

			internal readonly MemberType Type;

			public Type FieldType
			{
				get
				{
					throw null;
				}
			}

			public abstract string FieldName { get; }

			protected MemberInfoCsv(Type type, string csvFieldName)
			{
				throw null;
			}

			public void SetValue(object obj, string value)
			{
				throw null;
			}

			public abstract string GetValue(object obj);

			protected abstract void IntSetValue(object obj, object value);

			protected string IntGetValue(object value)
			{
				throw null;
			}
		}

		internal class FieldInfoCsv : MemberInfoCsv
		{
			private readonly FieldInfo _field;

			public override string FieldName
			{
				get
				{
					throw null;
				}
			}

			public FieldInfoCsv(FieldInfo p, string csvFieldName)
			{
				throw null;
			}

			public override string GetValue(object obj)
			{
				throw null;
			}

			protected override void IntSetValue(object obj, object value)
			{
				throw null;
			}
		}

		internal class PropertyInfoCsv : MemberInfoCsv
		{
			private readonly PropertyInfo _field;

			public override string FieldName
			{
				get
				{
					throw null;
				}
			}

			public PropertyInfoCsv(PropertyInfo p, string csvFieldName)
			{
				throw null;
			}

			public override string GetValue(object obj)
			{
				throw null;
			}

			protected override void IntSetValue(object obj, object value)
			{
				throw null;
			}
		}

		internal enum MemberType
		{
			None,
			String,
			Int,
			Float,
			Boolean,
			ArrayInt,
			ArrayString,
			Color,
			DateTime,
			Enum
		}

		private static readonly List<int> TempList;

		private static Dictionary<Type, MemberInfoCsv[]> _cache;

		private static readonly char[] StringSeparator;

		private static readonly char[] ParamsSeparator;

		private static readonly char[] Params2Separator;

		public static bool ReadFromCsv<T>(T saveTo, CsvReader reader, int line, SheetScheme sheetScheme) where T : class
		{
			throw null;
		}

		public static bool ReadFromCsv<T>(T saveTo, CsvReader reader, int line) where T : class
		{
			throw null;
		}

		public static string WriteToCsv<T>(T obj, bool withHeader)
		{
			throw null;
		}

		public static int StringToInt(string value)
		{
			throw null;
		}

		public static float StringToFloat(string value)
		{
			throw null;
		}

		public static int[] StringToArrayInt(string value)
		{
			throw null;
		}

		public static string[] StringToArrayString(string value)
		{
			throw null;
		}

		public static string[][] StringTo2DArrayString(string value)
		{
			throw null;
		}

		public static Dictionary<string, string> StringToDictionary(string value)
		{
			throw null;
		}

		public static int FindLine(string text, string find)
		{
			throw null;
		}

		private static string ArrayIntToString(int[] ar)
		{
			throw null;
		}

		private static string ArrayStringToString(string[] ar)
		{
			throw null;
		}

		private static MemberInfoCsv[] GetFields(Type type)
		{
			throw null;
		}

		static CsvParser()
		{
			throw null;
		}
	}
	public static class StringExt
	{
		private sealed class <GetSplit>d__0 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			private string s;

			public string <>3__s;

			private char c;

			public char <>3__c;

			private int <l>5__2;

			private int <j>5__3;

			string IEnumerator<string>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetSplit>d__0(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		public static IEnumerable<string> GetSplit(string s, char c)
		{
			throw null;
		}
	}
	public class CsvReader
	{
		private class Lines
		{
			private int _index;

			private readonly string[] _lines;

			public int Current
			{
				get
				{
					throw null;
				}
			}

			public Lines(string[] lines)
			{
				throw null;
			}

			public string ReadLine()
			{
				throw null;
			}

			public void GotoPreviousLine()
			{
				throw null;
			}
		}

		private const char DefaultSeparator = ',';

		private readonly List<string[]> _content;

		private readonly Dictionary<string, int> _headerIndex;

		private StringBuilder _tmpStringBuilder;

		public string[] Header
		{
			get
			{
				throw null;
			}
		}

		public int Count
		{
			get
			{
				throw null;
			}
		}

		public int Offset
		{
			get
			{
				throw null;
			}
		}

		public CsvReader(string text, string headerContain = null, char separator = ',')
		{
			throw null;
		}

		public CsvReader(string[] lines, string headerContain = null, char separator = ',')
		{
			throw null;
		}

		public string[] GetLine(int line)
		{
			throw null;
		}

		public void GetLine(int line, Dictionary<string, string> output)
		{
			throw null;
		}

		public void GetLine(int line, List<string> output)
		{
			throw null;
		}

		public string GetCell(int column, int line)
		{
			throw null;
		}

		public string GetValueString(int line, string name)
		{
			throw null;
		}

		public string GetValueString(int line, string name, out int index)
		{
			throw null;
		}

		public string GetValueStringTrim(int line, string name)
		{
			throw null;
		}

		public bool GetValueBoolean(int line, string name)
		{
			throw null;
		}

		public int GetValueInt(int line, string name)
		{
			throw null;
		}

		public float GetValueFloat(int line, string name)
		{
			throw null;
		}

		public string GetJoinedLine(int line, char separator = ',')
		{
			throw null;
		}

		public string GetAsCsv(int line, char separator = ',')
		{
			throw null;
		}

		private bool SplitLine(Lines reader, char separatorChar, List<string> output)
		{
			throw null;
		}

		private string JoinLine(string[] row, char separator = ',')
		{
			throw null;
		}
	}
	public abstract class SheetScheme
	{
		private readonly Dictionary<string, int> _propertyIndex;

		public string SheetName
		{
			get
			{
				throw null;
			}
		}

		public Type ObjectType
		{
			get
			{
				throw null;
			}
		}

		public Dictionary<string, int> PropertyIndex
		{
			get
			{
				throw null;
			}
		}

		public Vector2Int? Size
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int Offest
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		internal SheetScheme(Type objectType, string sheetName)
		{
			throw null;
		}

		internal void SetPropertyIndex(string fieldName, int index, int line)
		{
			throw null;
		}

		internal void AddLine(int line)
		{
			throw null;
		}
	}
	public class SheetScheme<T> : SheetScheme
	{
		public SheetScheme(string sheetName)
		{
			throw null;
		}
	}
	public static class StringToEnumConverter
	{
		private static readonly Dictionary<Type, Dictionary<string, object>> Cache;

		public static T StringToEnum<T>(string value)
		{
			throw null;
		}

		public static object StringToEnum(Type enumType, string value)
		{
			throw null;
		}

		private static Dictionary<string, object> CreateCache(Type enumType)
		{
			throw null;
		}

		static StringToEnumConverter()
		{
			throw null;
		}
	}
	public static class EnumParser<T> where T : Enum
	{
		private static T[] ValueArray;

		private static Dictionary<string, T> ValuesDict;

		public static T[] GetValues()
		{
			throw null;
		}

		public static T GetValue(string name)
		{
			throw null;
		}

		public static bool TryGetValue(string name, out T value)
		{
			throw null;
		}

		private static void InitializeMap()
		{
			throw null;
		}
	}
	public class EnumStringMap<T> where T : Enum
	{
		private readonly Dictionary<string, T> _enumsMap;

		public IReadOnlyDictionary<string, T> Map
		{
			get
			{
				throw null;
			}
		}

		public EnumStringMap()
		{
			throw null;
		}
	}
	public class FileCache
	{
		public struct Settings
		{
			public string AesKeyPrefsPrefix;

			public string AesIvPrefsPrefix;

			public string MainDirectory;
		}

		private readonly Settings _settings;

		public FileCache(Settings settings)
		{
			throw null;
		}

		public Stream OpenCryptoWrite(string fileName, string hash)
		{
			throw null;
		}

		public Stream OpenWrite(string fileName, string hash)
		{
			throw null;
		}

		public Stream OpenCryptoRead(string fileName, string hash)
		{
			throw null;
		}

		public Stream OpenRead(string fileName, string hash)
		{
			throw null;
		}

		public bool HasFile(string fileName, string hash)
		{
			throw null;
		}

		public void Clear(IEnumerable<string> excludeHashes)
		{
			throw null;
		}

		private void SaveAes(string prefsKey, Aes aes)
		{
			throw null;
		}

		private Aes LoadAes(string prefsKey)
		{
			throw null;
		}

		private string GetFilePath(string fileName, string hash)
		{
			throw null;
		}

		private string GetFilePrefsKey(string fileName, string hash)
		{
			throw null;
		}
	}
	public class ObscuredConverter : ObscuredConverterBase
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw null;
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public ObscuredConverter()
		{
			throw null;
		}
	}
	public abstract class ObscuredConverterBase : JsonConverter
	{
		private static HashSet<Type> _canConvert;

		public override bool CanConvert(Type objectType)
		{
			throw null;
		}

		protected ObscuredConverterBase()
		{
			throw null;
		}
	}
	public static class MonoBehaviourValidator
	{
		public static void Validate<T>(T component) where T : MonoBehaviour
		{
			throw null;
		}
	}
	[Serializable]
	public class SerializableDateTimeUtc : ISerializationCallbackReceiver
	{
		private const string Format = "yyyy-MM-ddTHH:mm:ss";

		public DateTime Value;

		private string text;

		public SerializableDateTimeUtc()
		{
			throw null;
		}

		public SerializableDateTimeUtc(DateTime value)
		{
			throw null;
		}

		public SerializableDateTimeUtc(string value)
		{
			throw null;
		}

		public static implicit operator SerializableDateTimeUtc(DateTime value)
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		private void Set(DateTime value)
		{
			throw null;
		}
	}
	[Serializable]
	public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		private List<TKey> keyData;

		private List<TValue> valueData;

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			throw null;
		}

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			throw null;
		}

		public SerializableDictionary()
		{
			throw null;
		}
	}
	[Serializable]
	public class SerializedList<T>
	{
		public List<T> Items;

		public SerializedList()
		{
			throw null;
		}
	}
	public static class DebugX
	{
		public static void DrawRect(Rect rect, Color color, float duration = 0f)
		{
			throw null;
		}

		public static void DrawRect(Vector2 min, Vector2 max, Color color, float duration = 0f)
		{
			throw null;
		}

		public static void DrawGrid(Rect rect, Color color, float step = 1f, float duration = 0f)
		{
			throw null;
		}

		public static void DrawCross(Vector2 pos, Color color, float duration = 0f, float size = 0.2f)
		{
			throw null;
		}

		public static void DrawLine(Vector2 p1, Vector2 p2, Color color, float duration = 0f)
		{
			throw null;
		}

		public static void DrawTriangle(Vector2 p1, Vector2 p2, Vector2 p3, Color color, float duration = 0f)
		{
			throw null;
		}

		private static void DrawEllipse(Vector3 pos, float radiusX, float radiusY, int segments, Color color, float duration = 0f)
		{
			throw null;
		}

		public static void DrawGizmosRect(Rect rect)
		{
			throw null;
		}

		public static void DrawString(string text, Vector3 worldPos, Color? textColor = null, float duration = 0f)
		{
			throw null;
		}

		public static void ClearConsoleLog()
		{
			throw null;
		}
	}
	public static class Utils
	{
		private sealed class <Yield>d__41<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			private T item;

			public T <>3__item;

			T IEnumerator<T>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <Yield>d__41(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private static readonly JsonSerializer Serializer;

		public static readonly JsonSerializerSettings Settings;

		public static readonly JsonSerializerSettings SettingsNoConveters;

		private static readonly JsonSerializerSettings SettingsFormatting;

		private static readonly JsonSerializerSettings SettingsWithDefaults;

		private static readonly JsonSerializerSettings SettingsFormattingWithDefaults;

		public static string AppPlatform
		{
			get
			{
				throw null;
			}
		}

		public static long Timestamp
		{
			get
			{
				throw null;
			}
		}

		public static long TimestampMilliseconds
		{
			get
			{
				throw null;
			}
		}

		public static Type FindType(Type baseType)
		{
			throw null;
		}

		public static int GuidToNumber(Guid guid, int minValue, int maxValue)
		{
			throw null;
		}

		public static List<Type> FindTypes(Type baseType)
		{
			throw null;
		}

		public static string GeneratePlayerName(string playerId)
		{
			throw null;
		}

		public static string GetNameFromUniq(string uniqName)
		{
			throw null;
		}

		public static DateTime CalculateDateTime(long milliseconds)
		{
			throw null;
		}

		public static long CalculateTimestamp(DateTime time)
		{
			throw null;
		}

		public static ConfigEnums.DayOfWeek ConvertDayOfWeek(DayOfWeek dayOfWeek)
		{
			throw null;
		}

		private static List<JsonConverter> SearchConverters(string name)
		{
			throw null;
		}

		static Utils()
		{
			throw null;
		}

		public static T ToObject<T>(JToken token)
		{
			throw null;
		}

		public static JToken ToJToken([In] ref object obj)
		{
			throw null;
		}

		public static JToken ToJToken(string data)
		{
			throw null;
		}

		public static void Populate<T>(string json, T data) where T : class
		{
			throw null;
		}

		public static object Deserialize(string json, bool format = false, bool defaults = false)
		{
			throw null;
		}

		public static object Deserialize(string json, Type type, bool format = false, bool defaults = false)
		{
			throw null;
		}

		public static T DeserializeRaw<T>(string json, IReadOnlyList<JsonConverter> converters)
		{
			throw null;
		}

		public static T DeserializeNoConverters<T>(string json)
		{
			throw null;
		}

		public static T Deserialize<T>(string json, bool format = false, bool defaults = false)
		{
			throw null;
		}

		public static string Serialize<T>([In] ref T obj, bool format = false, bool defaults = false)
		{
			throw null;
		}

		public static string Zip(string dataString)
		{
			throw null;
		}

		public static string Unzip(string dataCompressed)
		{
			throw null;
		}

		public static MemoryStream CompressStream(byte[] data)
		{
			throw null;
		}

		public static MemoryStream DecompressStream(byte[] data)
		{
			throw null;
		}

		public static IReadOnlyList<T> GetEnumValues<T>(T[] excludeValues)
		{
			throw null;
		}

		public static string ToCamelCase(string source, bool firstUpper)
		{
			throw null;
		}

		private static T[] RemoteAt<T>(T[] data, int index)
		{
			throw null;
		}

		public static List<T> GetAllPublicConstantValues<T>(Type type)
		{
			throw null;
		}

		public static bool IsValidTime(DateTime time)
		{
			throw null;
		}

		public static IEnumerable<T> Yield<T>(T item)
		{
			throw null;
		}
	}
	[Serializable]
	public enum AnalyticsEventType
	{
		CurrencyAccrual,
		InAppPurchase
	}
	[Serializable]
	public enum AnalyticsCurrency
	{
		Coin,
		Gem,
		SummonChip,
		RegularSummonChip,
		EpicHeroSummonChip,
		EliteSummonChip,
		Soulstone,
		GreatSoustone,
		Experience,
		Stamina,
		Necropolis,
		Desert,
		FarLands,
		StormMountains,
		Wasteland,
		Outsiders,
		GreatForest,
		LostCoast,
		Kalam,
		Swamplands,
		UnitCommon,
		UnitUncommon,
		UnitRare,
		UnitEpic,
		UnitLegendary,
		HeroRare,
		HeroEpic,
		HeroLegendary,
		CommonSummonChip,
		ArenaStamina,
		Ingredient,
		BattleItem,
		TowerStamina,
		HeroCommon,
		HeroUncommon,
		SkipTicket,
		XPBrewHero,
		XPBrewMelee,
		XPBrewRanged,
		XPBrewFlying,
		XPBrewMagic,
		FoodR1,
		FoodR2,
		FoodR3,
		FoodR4,
		FoodR5,
		SoulstoneNeutralT1,
		SoulstoneNeutralT2,
		SoulstoneNeutralT3,
		SoulstoneMeleeT1,
		SoulstoneMeleeT2,
		SoulstoneMeleeT3,
		SoulstoneRangedT1,
		SoulstoneRangedT2,
		SoulstoneRangedT3,
		SoulstoneFlyingT1,
		SoulstoneFlyingT2,
		SoulstoneFlyingT3,
		SoulstoneMagicT1,
		SoulstoneMagicT2,
		SoulstoneMagicT3,
		RareSkillTome,
		EpicSkillTome,
		LegendarySkillTome,
		XPBoost,
		NftSummonChip,
		StaminaRefill,
		SoulstoneHeroT1,
		SoulstoneHeroT2,
		SoulstoneHeroT3,
		DisableInterstitialAds,
		PremiumSummonChip,
		HeroSummonChip,
		ArenaBronzeMedal,
		ArenaSilverMedal,
		ArenaGoldMedal,
		Essence,
		ArenaRefill,
		AdTicket,
		SummonShard,
		SummonShardRed,
		GuildBossEnergy,
		RestoreGuildBossEnergy,
		GuildCoin,
		GuildExp,
		GuildWarEnergy,
		Pickaxe,
		SummonPumpkin,
		GodCard,
		AltarCard,
		GodShard,
		AltarShard,
		GodsSummonChip,
		GodsXP,
		AltarsXP,
		SummonXmasSock,
		ClassPoint,
		CardLevelPoint,
		StarDust,
		XPBrew,
		SunShard,
		GloryToken,
		SoftCurrency,
		RareFiber,
		EpicFiber,
		LegendaryFiber,
		ResetCardSkinToken,
		DungeonsAllEnergy,
		DungeonsFactionEnergy,
		FactionCoinBronze,
		FactionCoinSilver,
		FactionCoinGold,
		None
	}
	public enum BattleResult
	{
		Win = 1,
		Loose = 0,
		Leave = 2
	}
	public static class AnalyticsPopUpAction
	{
		public const string Cancel = "cancel";

		public const string Close = "close";

		public const string Next = "next";

		public const string Back = "back";

		public const string PlayMinigame = "play_minigame";

		public const string Leaderboard = "leaderboard";

		public const string Tournament = "tournament";

		public const string Event = "event";

		public const string Summon = "summon";

		public const string Claim = "claim";

		public const string Discord = "discord";

		public const string Info = "info";

		public const string HowToPlay = "how_to_play";

		public const string DeleteAccount = "delete_account";
	}
	public static class AnalyticsButtonAction
	{
		public const string ArenaInfo = "arena_info";

		public const string FbConnect = "fb_connect";

		public const string Support = "support";

		public const string Discord = "discord";

		public const string DeleteAccount = "delete_account";

		public const string WithdrawConsent = "withdraw_consent";

		public const string PrivacyPolicy = "privacy_policy";

		public const string TermsOfService = "terms_of_service";

		public const string CancelSubscription = "cancel_subscription";

		public const string LanguageSettings = "language_settings";

		public const string GpgConnect = "gpg_connect";

		public const string AppleSignIn = "apple_sign_in";

		public const string RestorePurchases = "restore_purchases";

		public const string AutoGrindingBtn = "btn_auto_grinding";

		public const string BattlePassRewardsBtn = "btn_battlepass_rewards";

		public const string DiamondSubscriptionBtn = "btn_diamond_subscription";

		public const string ExternalStoreBtn = "btn_external_store";

		public const string AppStoreBtn = "btn_app_store";

		public static string GetTabId(string tabId)
		{
			throw null;
		}

		public static string GetSubscriptionId(string subscriptionId)
		{
			throw null;
		}
	}
	public static class AnalyticsPopUpName
	{
		public const string DeleteAccount = "delete_account_pop_up";

		public const string ArenaClaimSeasonRewardPopUp = "arena_claim_season_reward_pop_up";
	}
	public enum GuildJoinType
	{
		None,
		AutoJoin,
		Recommended,
		JoinRequest,
		GuildCreate,
		FilterSearch,
		GuildsUnlock
	}
	public enum GuildChangeStatsType
	{
		None,
		GuildJoin,
		GuildLeave,
		GuildKick,
		GuildInfoChange,
		GuildAcceptJoinRequest,
		GuildLevelUp
	}
	public enum GuildShopChangedType
	{
		None,
		WeeklyUpdate,
		NewSlotsOpened,
		SlotPurchase,
		FreeSlotRefresh
	}
	public enum GuildShopSlotLockType
	{
		None,
		LevelLock,
		PurchaseLimit
	}
	public enum GuildWarRewardType
	{
		None,
		Daily,
		Season
	}
	public enum GuildLoseChampionStatusType
	{
		None,
		LeaveGuild,
		OtherPlayer,
		Ban
	}
	public enum BattleEventType
	{
		Start,
		Win,
		Exit
	}
	public enum GodsCardUpdateType
	{
		None,
		LevelUp,
		Promote
	}
	public static class ArenaRefreshType
	{
		public const string Initialization = "initialization";

		public const string BattleWin = "battle_win";

		public const string BattleLose = "battle_lose";

		public const string ListExpired = "list_expired";

		public const string NewLeague = "new_league";

		public const string NewSeason = "new_season";

		public const string ManualFree = "manual_free";

		public const string ManualPaid = "manual_paid";

		public const string LeagueLeaderboard = "league_leaderboard";

		public const string Cheat = "cheat";
	}
	public static class AnalyticsEventSource
	{
		private static string _offerwall;

		public const string Cheat = "Cheat";

		public const string UpdateProfile = "UpdateProfile";

		public const string OnCampaignFinish = "OnCampaignFinish";

		public const string OnArenaBattleFinish = "OnArenaBattleFinish";

		public const string FinishEventBattle = "FinishEventBattle";

		public const string OnTowerCheckpointCleared = "TowerReward";

		public const string LevelUp = "LevelUp";

		public const string CardLevelUp = "CardLevelUp";

		public const string ClaimMissionReward = "ClaimMissionReward";

		public const string ClaimLiveOpsMilestoneReward = "ClaimLiveOpsMilestoneReward";

		public const string ClaimDailyReward = "ClaimDailyReward";

		public const string MissionsReset = "MissionsReset";

		public const string Summon = "Summon";

		public const string SummonLiveOps = "SummonLiveOps";

		public const string SummonGods = "SummonGods";

		public const string IAPOffer = "IAPOffer";

		public const string GemPack = "GemPack";

		public const string CoinPack = "CoinPack";

		public const string PurchaseStamina = "PurchaseStamina";

		public const string PurchaseArenaStamina = "PurchaseArenaStamina";

		public const string BuyOffer = "BuyOffer";

		public const string StaminaUpdate = "ResourceUpdate";

		public const string FreeDailyChip = "FreeDailyChip";

		public const string Purchase = "Purchase";

		public const string CampaignStart = "CampaignStart";

		public const string StartEventBattle = "StartEventBattle";

		public const string StartTowerBattle = "StartTowerBattle";

		public const string DataPurchaseTowerStaminaRequestHandler = "DataPurchaseTowerStaminaRequestHandler";

		public const string Revive = "Revive";

		public const string UpgradeCard = "UpgradeCard";

		public const string EvolveCard = "EvolveCard";

		public const string CardAbilityUpgrade = "CardAbilityUpgrade";

		public const string ConvertCard = "ConvertCard";

		public const string CardConverter = "CardConverter";

		public const string ConvertResource = "ConvertResource";

		public const string PurchaseSlot = "PurchaseSlot";

		public const string StartCraftBI = "StartCraftBI";

		public const string SkipCraftBI = "SkipCraftBI";

		public const string StopCraftBI = "StopCraftBI";

		public const string UpdateCraft = "UpdateCraft";

		public const string BuyBI = "BuyBI";

		public const string ArenaStart = "ArenaStart";

		public const string MissionsOpen = "MissionsOpen";

		public const string SkipBattleCampaign = "SkipBattleCampaign";

		public const string SkipBattleDungeon = "SkipBattleDungeon";

		public const string PurchaseSkipTicket = "PurchaseSkipTicket";

		public const string UnequipEquipment = "UnequipEquipment";

		public const string LevelUpEquipment = "LevelUpEquipment";

		public const string SellEquipments = "SellEquipments";

		public const string LuckyBoard = "LuckyBoard";

		public const string AutoBattle = "AutoBattle";

		public const string StartDungeonsBattle = "StartDungeonsBattle";

		public const string WinDungeonsBattle = "WinDungeonsBattle";

		public const string OnDungeonFinish = "OnDungeonFinish";

		public const string DungeonEnergyDailyRefresh = "DungeonDailyRefresh";

		public const string TownHall = "TownHall";

		public const string RefreshEnemies = "RefreshEnemies";

		public const string GemMine = "GemMine";

		public const string SparringPit = "SparringPit";

		public const string RefreshMarket = "RefreshMarket";

		public const string PurchaseMarketItem = "PurchaseMarketItem";

		public const string ArenaRefill = "ArenaRefill";

		public const string Fusion = "Fusion";

		public const string FragmentSummon = "FragmentSummon";

		public const string ClaimCardReward = "ClaimCardReward";

		public const string MiniGameComplete = "MiniGameComplete";

		public const string Mail = "Mail";

		public const string ClaimMail = "claim";

		public const string OnBattlePuzzleFinish = "minigame";

		public const string RewardedVideo = "rewarded_video";

		public const string AdTicket = "ad_skip_ticket";

		public const string Campaign = "Campaign";

		public const string Dungeon = "Dungeon";

		public const string CampaignAutogrind = "Campaign_autogrind";

		public const string DungeonAutogrind = "Dungeon_autogrind";

		public const string UnlockDungeon = "UnlockDungeon";

		public const string GemShop = "GemShop";

		public const string ActivityReward = "ActivityReward";

		public const string DailyMilestone = "daily_milestone";

		public const string MixSoulsSourceFormat = "mix_souls_{0}";

		public const string DailySkipTicket = "dailySkipTicket";

		public const string DailySkipTicketSubscriptionBonus = "dailySkipTicketSubscriptionBonus";

		public const string DailyAdTicketSubscriptionBonus = "dailyAdTicketSubscriptionBonus";

		public const string ChangeName = "ChangeName";

		public const string ChangeGuildName = "ChangeGuildName";

		public const string MakeFoil = "MakeFoil";

		public const string Essence = "Essence";

		public const string UpgradeCardFoil = "UpgradeCardFoil";

		public const string ResetCardFoil = "ResetCardFoil";

		public const string Migration = "Migration";

		public const string GuildCreate = "GuildCreate";

		public const string GuildFragmentsOfflineHelpClaim = "GuildFragmentsOfflineHelpClaim";

		public const string GuildFragmentsOnlineHelpReceive = "GuildFragmentsOnlineHelpReceive";

		public const string GuildFragmentsSend = "GuildFragmentsSend";

		public const string GuildFragmentsHelpReward = "GuildFragmentsHelpReward";

		public const string GuildFragmentsHelpRequestSpeedUp = "GuildFragmentsHelpRequestSpeedUp";

		public const string GuildLevelUp = "GuildLevelUp";

		public const string GuildShop = "GuildShop";

		public const string GuildQuest = "guild_quest";

		public const string GuildBoss = "guild_boss";

		public const string AdTicketSourceFormat = "AdTicket_{0}";

		public const string WheelOfFortune = "WheelOfFortune";

		public const string TempleRaiding = "TempleRaiding";

		public const string GuildBossChestClaim = "GuildBossChestClaim";

		public const string GuildBossBattleStart = "GuildBossBattleStart";

		public const string GuildBossChanged = "guild_boss_changed";

		public const string GuildWarChanged = "guild_war_changed";

		public const string Offerwall = "Offerwall";

		public const string BattlePass = "BattlePass";

		public const string BattlePassFreeReward = "free_reward";

		public const string BattlePassDefaultReward = "default_reward";

		public const string BattlePassPremiumReward = "premium_reward";

		public const string BattlePassExpPurchase = "battle_pass_xp_purchase";

		public const string GrowthFundCampaign = "GrowthFund_Campaign";

		public const string GrowthFundRank = "GrowthFund_Rank";

		public const string GrowthFundTower = "GrowthFund_Tower";

		public const string TrophyRoad = "TrophyRoad";

		public const string Season = "Season";

		public const string GuildWarBattleStart = "GuildWarBattleStart";

		public const string GuildWarDailyMvpDefenceLoot = "GuildWarDailyMvpDefenceLoot";

		public const string GuildWarDailyMvpAttackLoot = "GuildWarDailyMvpAttackLoot";

		public const string GuildWarDailyLoot = "GuildWarDailyLoot";

		public const string GuildWarWeeklyLoot = "GuildWarWeeklyLoot";

		public const string GodsLevelUp = "GodsLevelUp";

		public const string GodsPromote = "GodsPromote";

		public const string TraitsLevelUp = "TraitsLevelUp";

		public const string CardLevelCapUpgrade = "CardLevelCapUpgrade";

		public const string Tutorial = "Tutorial";

		public const string CardClassUpgrade = "CardClassUpgrade";

		public const string CardSkinUpgrade = "CardSkinUpgrade";

		public const string CardSkinReset = "CardSkinReset";
	}
	public class ExceptionWithCustomStackTrace : Exception
	{
		private string unityStackTrace;

		public override string StackTrace
		{
			get
			{
				throw null;
			}
		}

		public ExceptionWithCustomStackTrace(string message, string stackTrace)
		{
			throw null;
		}

		public ExceptionWithCustomStackTrace(string message, Exception originalException)
		{
			throw null;
		}
	}
	public interface IDataAnalyticsEventCustom : IDataEventBase, IEventBase
	{
		bool NeedUpdateUserContext { get; set; }

		AnalyticsEventType EventType { get; set; }

		SourceData Source { get; set; }

		AnalyticsCurrency Currency { get; set; }

		int Amount { get; set; }

		int TotalAmount { get; set; }

		string CurrencyName { get; set; }

		string AccrualType { get; set; }

		Dictionary<string, IReadOnlyList<IDeckCard>> AddedCards { get; }

		IDeckChanged DeckChanged { get; set; }

		IReadOnlyList<IDataModelEquipment> Equipments { get; }

		IFragmentSummonLoot FragmentSummonLoot { get; }
	}
	public interface IDeckChanged
	{
		string DeckID { get; set; }

		bool IsActive { get; }

		DeckCardEquipUnEquip State { get; set; }

		string CardId { get; set; }

		string PrevDeckPower { get; set; }
	}
	public interface IFragmentSummonLoot
	{
		bool IsIncome { get; set; }

		int Count { get; set; }

		int All { get; set; }

		string CardId { get; set; }
	}
	public interface IConfigDownloadGroup
	{
		string Tag { get; }

		bool IsNotDownload { get; }

		int Priority { get; }

		string Language { get; }

		int OpenRank { get; }

		IReadOnlyList<AssetReferenceT<SpriteAtlas>> Atlases { get; }

		AssetReferenceT<TMP_SpriteAsset> FontSprite { get; }

		AssetReferenceT<TMP_FontAsset> Font { get; }
	}
	public interface IConfigDownloadManager
	{
		HashSet<string> GetTags(string language);

		IReadOnlyList<string> GetDynamicTags(string language);

		IReadOnlyList<string> GetMustAwaitTags(int currentRank, string language);

		int GetPriority(string tag);

		(IReadOnlyList<AssetReferenceT<SpriteAtlas>>, AssetReferenceT<TMP_SpriteAsset>, AssetReferenceT<TMP_FontAsset>) GetReferences(string tag);

		void ReleaseAtlases();
	}
	public interface IAssets : IModule
	{
		Sprite ErrorSprite { get; }

		bool RemoteAssetsEnable { get; set; }

		IConfigDownloadManager DownloadManager { get; }

		event Action<string> OnDownloadComplete;

		Sprite GetSprite(string spriteName);

		string GetAvatar(int index);

		string GetAvatar(string index);

		Material GetMaterials(ConfigEnums.MaterialType type);

		void UnloadResource(string path);

		UniTask<Sprite> LoadResource(string path);

		UniTask InstantiatePoolElementsAsync(CancellationToken token);

		UniTask InitPoolElementsAsync(CancellationToken token);

		IPoolElement Get(string poolTag);

		T Get<T>(string poolTag) where T : IPoolElement;

		IPoolElement Get(string poolTag, Vector3 position);

		T Get<T>(string poolTag, Vector3 position) where T : IPoolElement;

		IPoolElement Get(string poolTag, Transform parent);

		T Get<T>(string poolTag, Transform parent) where T : IPoolElement;

		(T, TF) TryGet<T, TF>(string poolTag, Transform parent) where T : IPoolElement where TF : IPoolElement;

		(T, TF) TryGet<T, TF>(string poolTag, Transform parent, Vector3 localPosition) where T : IPoolElement where TF : IPoolElement;

		IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition);

		T Get<T>(string poolTag, Transform parent, Vector3 localPosition) where T : IPoolElement;

		IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale);

		T Get<T>(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale) where T : IPoolElement;

		IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion);

		T Get<T>(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion) where T : IPoolElement;

		T GetStatic<T>(string poolTag) where T : MonoBehaviour;

		void Release(IPoolElement poolElement);

		void Release((IPoolElement, IPoolElement) poolElement);

		void Release<T>(IList<T> list, bool isClearList = true) where T : IPoolElement;

		UniTask InitRemoteAtlases(IReadOnlyList<AssetReferenceT<SpriteAtlas>> atlases, CancellationToken token);

		IEnumerable<T> GetAllActiveElements<T>() where T : IPoolElement;

		void Clear();
	}
	public interface ITextureData
	{
		Texture2D GetTexture { get; }

		Sprite GetSprite { get; }

		void Destroy();
	}
	public interface IResourceData
	{
		UnityEngine.Object Object { get; set; }

		int RefCount { get; set; }
	}
	public interface ICreatable
	{
		bool IsCreate { get; }

		void OnCreate();
	}
	public interface IPoolElement
	{
		public enum LoadGroup
		{
			OnCall,
			OnStart
		}

		public enum RemoteGroup
		{
			None,
			Static,
			Dynamic
		}

		string PoolTag { get; set; }

		string PoolTagFallback { get; set; }

		int PoolCount { get; set; }

		LoadGroup Group { get; set; }

		RemoteGroup RemoteOption { get; set; }

		Transform Transform { get; }

		void OnReturnToPool();

		void OnGetInPool();
	}
	public class PoolIgnoreAttribute : Attribute
	{
		public PoolIgnoreAttribute()
		{
			throw null;
		}
	}
	public static class PoolTags
	{
		public const string ErrorPanel = "ErrorPanel";

		public const string Arrows = "Arrows";

		public const string CardFX = "CardFX";

		public const string SeasonParticlesFallback = "SeasonParticlesFallback";

		public const string Summon3dChipEnvironment_SeasonSummonChip_1 = "Summon3dChipEnvironment_SeasonSummonChip_1";

		public const string Summon3dChipEnvironment_SeasonSummonChip_2 = "Summon3dChipEnvironment_SeasonSummonChip_2";

		public const string CardWithEffects_Mutaspora_Default = "CardWithEffects_Mutaspora_Default";

		public const string CardWithEffects_Mycelium_guardian_Default = "CardWithEffects_Mycelium_guardian_Default";

		public const string CardWithEffects_Sporestriker_Default = "CardWithEffects_Sporestriker_Default";

		public const string CardWithEffects_Darkfire_sage_Default = "CardWithEffects_Darkfire_sage_Default";

		public const string CardWithEffects_Flame_ritualist_Default = "CardWithEffects_Flame_ritualist_Default";

		public const string CardWithEffects_Jeweled_tortoise_Default = "CardWithEffects_Jeweled_tortoise_Default";

		public const string AltarAnimationCard_1 = "AltarAnimationCard_1";

		public const string AltarAnimationCard_2 = "AltarAnimationCard_2";

		public const string GodAnimationCard_Aqua = "GodAnimationCard_Aqua";

		public const string GodAnimationCard_Eslin = "GodAnimationCard_Eslin";

		public const string GodAnimationCard_EternalDawn = "GodAnimationCard_EternalDawn";

		public const string GodAnimationCard_Gaia = "GodAnimationCard_Gaia";

		public const string GodAnimationCard_IskJem = "GodAnimationCard_IskJem";

		public const string GodAnimationCard_Kalam = "GodAnimationCard_Kalam";

		public const string GodAnimationCard_Khaas = "GodAnimationCard_Khaas";

		public const string GodAnimationCard_Marok = "GodAnimationCard_Marok";

		public const string GodAnimationCard_Nameless = "GodAnimationCard_Nameless";

		public const string GodAnimationCard_Omuxumo = "GodAnimationCard_Omuxumo";

		public const string GodAnimationCard_Ptoraos = "GodAnimationCard_Ptoraos";

		public const string GodAnimationCard_Rhiza = "GodAnimationCard_Rhiza";

		public const string GodAnimationCard_Thaa = "GodAnimationCard_Thaa";

		public const string GodAnimationCard_Torgin = "GodAnimationCard_Torgin";

		public const string Season1_Particles = "Season1_Particles";

		public const string Season2_Particles = "Season2_Particles";

		public const string Summon3dChipEnvironment_SeasonSummonChip_3 = "Summon3dChipEnvironment_SeasonSummonChip_3";

		public const string CardWithEffects_Bloodweaver_Default = "CardWithEffects_Bloodweaver_Default";

		public const string CardWithEffects_Crypt_crawler_Default = "CardWithEffects_Crypt_crawler_Default";

		public const string CardWithEffects_Necrocharger_Default = "CardWithEffects_Necrocharger_Default";

		public const string Season3_Particles = "Season3_Particles";

		public const string AccountAlertWindow = "AccountAlertWindow";

		public const string AccountLoginButtonWindow = "AccountLoginButtonWindow";

		public const string AccountLoginWindow = "AccountLoginWindow";

		public const string AccountSelectionWindow = "AccountSelectionWindow";

		public const string AccountUserPanel = "AccountUserPanel";

		public const string ArenaLeagueEndLootPopUp = "ArenaLeagueEndLootPopUp";

		public const string ArenaPreBattleWindow = "ArenaPreBattleWindow";

		public const string ArenaRulesPopUp = "ArenaRulesPopUp";

		public const string ArenaWindow = "ArenaWindow";

		public const string ArenaEnemyBattleElement = "ArenaEnemyBattleElement";

		public const string ArenaEnemyLeaderElement = "ArenaEnemyLeaderElement";

		public const string ArenaEnemyLogElement = "ArenaEnemyLogElement";

		public const string ArenaEnemyPreBattleElement = "ArenaEnemyPreBattleElement";

		public const string ArenaLeagueElement = "ArenaLeagueElement";

		public const string ArenaProgressItem = "ArenaProgressItem";

		public const string ArenaProgressPoint = "ArenaProgressPoint";

		public const string LeagueProgressPoint = "LeagueProgressPoint";

		public const string LeagueUnlockedPopUp = "LeagueUnlockedPopUp";

		public const string LootItemTop100 = "LootItemTop100";

		public const string PackagePossibleLootTop100 = "PackagePossibleLootTop100";

		public const string PlayerInfoPopUp = "PlayerInfoPopUp";

		public const string VersusPopUp = "VersusPopUp";

		public const string ArtifactInfoPopUp = "ArtifactInfoPopUp";

		public const string ArtifactsWindow = "ArtifactsWindow";

		public const string ArtifactAutoUpgradePopUp = "ArtifactAutoUpgradePopUp";

		public const string ArtifactUpgradeStatsPopUp = "ArtifactUpgradeStatsPopUp";

		public const string ArtifactUpgradeWindow = "ArtifactUpgradeWindow";

		public const string ArtifactCard = "ArtifactCard";

		public const string IconTab = "IconTab";

		public const string SetContent = "SetContent";

		public const string SetInfo = "SetInfo";

		public const string SetInfoIcon = "SetInfoIcon";

		public const string SetItemSlot = "SetItemSlot";

		public const string SetTitle = "SetTitle";

		public const string SellPopUp = "SellPopUp";

		public const string SetsInfoPopUp = "SetsInfoPopUp";

		public const string AutoGrindingResultWindow = "AutoGrindingResultWindow";

		public const string AutoGrindingSettingWindow = "AutoGrindingSettingWindow";

		public const string AutoGrindingStateWindow = "AutoGrindingStateWindow";

		public const string NoPassSkipTicketsWindow = "NoPassSkipTicketsWindow";

		public const string UpgradeCardAfterBattleUI = "UpgradeCardAfterBattleUI";

		public const string PanelStars = "PanelStars";

		public const string GameItemCard = "GameItemCard";

		public const string LootItem = "LootItem";

		public const string LootLinePanel = "LootLinePanel";

		public const string TableCell = "TableCell";

		public const string BattleWindow = "BattleWindow";

		public const string BossWindow = "BossWindow";

		public const string BattleCardBaseUI = "BattleCardBaseUI";

		public const string CardDamageEffectsUI = "CardDamageEffectsUI";

		public const string TowerRewardItem = "TowerRewardItem";

		public const string AltarAnimationCardFallback = "AltarAnimationCardFallback";

		public const string AltarBattleCard = "AltarBattleCard";

		public const string AltarVersusBattleCard = "AltarVersusBattleCard";

		public const string GodBattleCard = "GodBattleCard";

		public const string ProgressFill = "ProgressFill";

		public const string GodAnimationCardFallback = "GodAnimationCardFallback";

		public const string GodsBattleWindow = "GodsBattleWindow";

		public const string GuildBossAnimationCard_1 = "GuildBossAnimationCard_1";

		public const string GuildBossAnimationCard_2 = "GuildBossAnimationCard_2";

		public const string GuildBossCard = "GuildBossCard";

		public const string GuildBossMinion = "GuildBossMinion";

		public const string GuildBossLabelWindow = "GuildBossLabelWindow";

		public const string GuildBossWindow = "GuildBossWindow";

		public const string TowerCheckpointWindow = "TowerCheckpointWindow";

		public const string TowerRewardWindow = "TowerRewardWindow";

		public const string BattlePassBuyLevelsPopUp = "BattlePassBuyLevelsPopUp";

		public const string BattlePassInfoPopUp = "BattlePassInfoPopUp";

		public const string BattlePassLootPopUp = "BattlePassLootPopUp";

		public const string BattlePassWindow = "BattlePassWindow";

		public const string BattlePassLevelElement = "BattlePassLevelElement";

		public const string BattlePassRewardItem = "BattlePassRewardItem";

		public const string CardAlertWindow = "CardAlertWindow";

		public const string CardCurrentWarAlertWindow = "CardCurrentWarAlertWindow";

		public const string CardBigIconPopUp = "CardBigIconPopUp";

		public const string CardInfoPopUp = "CardInfoPopUp";

		public const string CodexCardsInfoPopup = "CodexCardsInfoPopup";

		public const string BattleCardEffectInfoRow = "BattleCardEffectInfoRow";

		public const string BattleCardEffectTitleRow = "BattleCardEffectTitleRow";

		public const string CardInfoPanel = "CardInfoPanel";

		public const string GodsCardInfoPanel = "GodsCardInfoPanel";

		public const string SkillSlot = "SkillSlot";

		public const string GodBigIconPopUp = "GodBigIconPopUp";

		public const string SkillInfoPopUp = "SkillInfoPopUp";

		public const string CardTotalStatsInfoPopUp = "CardTotalStatsInfoPopUp";

		public const string GodsStatsInfoPopUp = "GodsStatsInfoPopUp";

		public const string CardSkinAssignPopUp = "CardSkinAssignPopUp";

		public const string CardSkinInfoPopUp = "CardSkinInfoPopUp";

		public const string CardSkinLevelsInfoPopUp = "CardSkinLevelsInfoPopUp";

		public const string CardSkinResetPopUp = "CardSkinResetPopUp";

		public const string CardSkinSacrificePopUp = "CardSkinSacrificePopUp";

		public const string CardSkinsInspectPopUp = "CardSkinsInspectPopUp";

		public const string CardSkinsWindow = "CardSkinsWindow";

		public const string CardSkinInspectPanel = "CardSkinInspectPanel";

		public const string CardSkinItem = "CardSkinItem";

		public const string CardSkinItemMilestoneLoot = "CardSkinItemMilestoneLoot";

		public const string CardSkinLevelInfoItem = "CardSkinLevelInfoItem";

		public const string CardSkinPanel = "CardSkinPanel";

		public const string CardSkinSacrificeItem = "CardSkinSacrificeItem";

		public const string ChapterUnlockWindow = "ChapterUnlockWindow";

		public const string CheatArenaPreBattleWindow = "CheatArenaPreBattleWindow";

		public const string CheatStageInfoWindow = "CheatStageInfoWindow";

		public const string CardsListCheatWindow = "CardsListCheatWindow";

		public const string GuildWarCheatWindow = "GuildWarCheatWindow";

		public const string CheatGuildWarInfo = "CheatGuildWarInfo";

		public const string CheatOffer = "CheatOffer";

		public const string GodsCardsCheatWindow = "GodsCardsCheatWindow";

		public const string ListCheatWindow = "ListCheatWindow";

		public const string CloudElement = "CloudElement";

		public const string CodexCard = "CodexCard";

		public const string CodexCardCategoryHeader = "CodexCardCategoryHeader";

		public const string CodexCardGrid = "CodexCardGrid";

		public const string CodexCardsWindow = "CodexCardsWindow";

		public const string CodexFraction = "CodexFraction";

		public const string CodexWindow = "CodexWindow";

		public const string CodexProgressPoint = "CodexProgressPoint";

		public const string ConverterSelectedPanelElement = "ConverterSelectedPanelElement";

		public const string AscensionWindow = "AscensionWindow";

		public const string SoulMixerPopUp = "SoulMixerPopUp";

		public const string CardConverterWindow = "CardConverterWindow";

		public const string CardEvolveWindow = "CardEvolveWindow";

		public const string CardLevelUpWindow = "CardLevelUpWindow";

		public const string CardSkillUpgradeWindow = "CardSkillUpgradeWindow";

		public const string CardTraitifyWindow = "CardTraitifyWindow";

		public const string CardUpgradedWindow = "CardUpgradedWindow";

		public const string FlyingCard = "FlyingCard";

		public const string FlyingSoul = "FlyingSoul";

		public const string SkillUpgradePanel = "SkillUpgradePanel";

		public const string SkillUpgradeParamPanel = "SkillUpgradeParamPanel";

		public const string SkillUpgradeSlot = "SkillUpgradeSlot";

		public const string DeckBuilderWindow = "DeckBuilderWindow";

		public const string Card = "Card";

		public const string DeckPanel = "DeckPanel";

		public const string DeckPreBattlePanel = "DeckPreBattlePanel";

		public const string FastSacrificeSettingsPopUp = "FastSacrificeSettingsPopUp";

		public const string SelectedPanelCard = "SelectedPanelCard";

		public const string SelectedPanelElement = "SelectedPanelElement";

		public const string SkillMiniSlot = "SkillMiniSlot";

		public const string AltarPanel = "AltarPanel";

		public const string GodsLevelUpWindow = "GodsLevelUpWindow";

		public const string GodsPromoteWindow = "GodsPromoteWindow";

		public const string GodCard = "GodCard";

		public const string GodCardPreBattle = "GodCardPreBattle";

		public const string TraitifyInfoLevelItem = "TraitifyInfoLevelItem";

		public const string TraitifyInfoPopUp = "TraitifyInfoPopUp";

		public const string TraitifyWindow = "TraitifyWindow";

		public const string DungeonHubWindow = "DungeonHubWindow";

		public const string DungeonNoEnergyPopUp = "DungeonNoEnergyPopUp";

		public const string DungeonHubPanel = "DungeonHubPanel";

		public const string FactionDungeonRulesPopUp = "FactionDungeonRulesPopUp";

		public const string FactionDungeonUnlockedPopUp = "FactionDungeonUnlockedPopUp";

		public const string FeatureUnlockWindow = "FeatureUnlockWindow";

		public const string AdTicket = "AdTicket";

		public const string CardLevelPoint = "CardLevelPoint";

		public const string ClassPoint = "ClassPoint";

		public const string Coin = "Coin";

		public const string Essence = "Essence";

		public const string FlyWindow = "FlyWindow";

		public const string Food = "Food";

		public const string Gem = "Gem";

		public const string Stamina = "Stamina";

		public const string StaminaArena = "StaminaArena";

		public const string FoilCardInfoLevelItem = "FoilCardInfoLevelItem";

		public const string FoilCardInfoPopUp = "FoilCardInfoPopUp";

		public const string FoilCardResetPopUp = "FoilCardResetPopUp";

		public const string FoilCardWindow = "FoilCardWindow";

		public const string CardRequirementsWindow = "CardRequirementsWindow";

		public const string CardShard = "CardShard";

		public const string FuseCardBaseUI = "FuseCardBaseUI";

		public const string ForgeWindow = "ForgeWindow";

		public const string FragmentInfoChanceItem = "FragmentInfoChanceItem";

		public const string FragmentSummonCardsGridPanel = "FragmentSummonCardsGridPanel";

		public const string FragmentSummonCard = "FragmentSummonCard";

		public const string GodsPreBattleWindow = "GodsPreBattleWindow";

		public const string GodsSummonCard = "GodsSummonCard";

		public const string GodsSummonDropRatesPopUp = "GodsSummonDropRatesPopUp";

		public const string GodsSummoningGatesWindow = "GodsSummoningGatesWindow";

		public const string GodsSummoningResultWindow = "GodsSummoningResultWindow";

		public const string GodsSummonWindow = "GodsSummonWindow";

		public const string ConfirmGuildNamePopUp = "ConfirmGuildNamePopUp";

		public const string GuildPanel = "GuildPanel";

		public const string GuildPlayerInfo = "GuildPlayerInfo";

		public const string IconElement = "IconElement";

		public const string BossDefeatedWindow = "BossDefeatedWindow";

		public const string DamagePlayerInfo = "DamagePlayerInfo";

		public const string GuildBossChest = "GuildBossChest";

		public const string GuildBossInfoCard = "GuildBossInfoCard";

		public const string GuildBossLootItem = "GuildBossLootItem";

		public const string GuildBossRewardPanel = "GuildBossRewardPanel";

		public const string ProgressLineChest = "ProgressLineChest";

		public const string SkillPanel = "SkillPanel";

		public const string GuildBossBigIconPopUp = "GuildBossBigIconPopUp";

		public const string GuildBossCantEnterPopUp = "GuildBossCantEnterPopUp";

		public const string GuildBossChestClaimedPopUp = "GuildBossChestClaimedPopUp";

		public const string GuildBossDifficultyListWindow = "GuildBossDifficultyListWindow";

		public const string GuildBossInfoPopUp = "GuildBossInfoPopUp";

		public const string GuildBossMapWindow = "GuildBossMapWindow";

		public const string GuildBossPreBattleWindow = "GuildBossPreBattleWindow";

		public const string GuildBossResultsWindow = "GuildBossResultsWindow";

		public const string GuildBossRewardListPopUp = "GuildBossRewardListPopUp";

		public const string GuildBossRulesPopUp = "GuildBossRulesPopUp";

		public const string GuildBossTopDamagePopUp = "GuildBossTopDamagePopUp";

		public const string GuildBossUnlockedPopUp = "GuildBossUnlockedPopUp";

		public const string BadInfoPanel = "BadInfoPanel";

		public const string GoodInfoPanel = "GoodInfoPanel";

		public const string InfoPanel = "InfoPanel";

		public const string JoinRequestPanel = "JoinRequestPanel";

		public const string MessageElement = "MessageElement";

		public const string MessagePanel = "MessagePanel";

		public const string NewMessagesLabelPanel = "NewMessagesLabelPanel";

		public const string RequestFragmentsMessagePanel = "RequestFragmentsMessagePanel";

		public const string YouMessagePanel = "YouMessagePanel";

		public const string GuildChatWindow = "GuildChatWindow";

		public const string GuildCreateEditPopUp = "GuildCreateEditPopUp";

		public const string GuildFeaturesInfoPopUp = "GuildFeaturesInfoPopUp";

		public const string CardFragmentItem = "CardFragmentItem";

		public const string DonationInfoItem = "DonationInfoItem";

		public const string FragmentsReceivedPopUp = "FragmentsReceivedPopUp";

		public const string SelectCardFragmentPopUp = "SelectCardFragmentPopUp";

		public const string SpeedUpHelpRequestPopUp = "SpeedUpHelpRequestPopUp";

		public const string GuildInfoPopUp = "GuildInfoPopUp";

		public const string GuildLevelFeatureItem = "GuildLevelFeatureItem";

		public const string GuildLevelLootItem = "GuildLevelLootItem";

		public const string GuildLevelPanel = "GuildLevelPanel";

		public const string GuildLevelPopUp = "GuildLevelPopUp";

		public const string GuildLevelUpFeatureItem = "GuildLevelUpFeatureItem";

		public const string GuildLevelUpWindow = "GuildLevelUpWindow";

		public const string GuildListWindow = "GuildListWindow";

		public const string GuildLobbyWindow = "GuildLobbyWindow";

		public const string GuildMessagePopUp = "GuildMessagePopUp";

		public const string GuildQuestsWindow = "GuildQuestsWindow";

		public const string GuildRemoveMessagePopUp = "GuildRemoveMessagePopUp";

		public const string GuildSearchPopUp = "GuildSearchPopUp";

		public const string GuildShopConfirmPurchasePopUp = "GuildShopConfirmPurchasePopUp";

		public const string GuildShopElement = "GuildShopElement";

		public const string GuildShopWindow = "GuildShopWindow";

		public const string GuildsUnlockedPopUp = "GuildsUnlockedPopUp";

		public const string GuildWarBastionCard = "GuildWarBastionCard";

		public const string GuildWarBastionDefensePlayerInfo = "GuildWarBastionDefensePlayerInfo";

		public const string GuildWarBastionGodCard = "GuildWarBastionGodCard";

		public const string GuildWarBastionNextDefensePlayerInfo = "GuildWarBastionNextDefensePlayerInfo";

		public const string GuildWarBastionOffensePlayerInfo = "GuildWarBastionOffensePlayerInfo";

		public const string GuildWarBastionPastDefensePlayerInfo = "GuildWarBastionPastDefensePlayerInfo";

		public const string GuildWarBastionPastOffensePlayerInfo = "GuildWarBastionPastOffensePlayerInfo";

		public const string GuildWarBastionDefensePopUp = "GuildWarBastionDefensePopUp";

		public const string GuildWarBastionNextDefensePopUp = "GuildWarBastionNextDefensePopUp";

		public const string GuildWarBastionOffensePopUp = "GuildWarBastionOffensePopUp";

		public const string GuildWarBastionPastDefensePopUp = "GuildWarBastionPastDefensePopUp";

		public const string GuildWarBastionPastOffensePopUp = "GuildWarBastionPastOffensePopUp";

		public const string ChampionInfoPopUp = "ChampionInfoPopUp";

		public const string DefenseOffenseWindow = "DefenseOffenseWindow";

		public const string GuildWarChampionUserPanel = "GuildWarChampionUserPanel";

		public const string GuildWarLogPanel = "GuildWarLogPanel";

		public const string GuildWarLootItem = "GuildWarLootItem";

		public const string GuildWarResultPanel = "GuildWarResultPanel";

		public const string GuildWarTopWarriorPlayerInfo = "GuildWarTopWarriorPlayerInfo";

		public const string GuildWarTrophiesWeeklyRuleItem = "GuildWarTrophiesWeeklyRuleItem";

		public const string GuildWarVictoryDefeatCard = "GuildWarVictoryDefeatCard";

		public const string GuildPastWarsResultPopUp = "GuildPastWarsResultPopUp";

		public const string GuildWarApplyDeckPopUp = "GuildWarApplyDeckPopUp";

		public const string GuildWarCantEnterPopUp = "GuildWarCantEnterPopUp";

		public const string GuildWarChampionsPopUp = "GuildWarChampionsPopUp";

		public const string GuildWarGodPreBattleWindow = "GuildWarGodPreBattleWindow";

		public const string GuildWarGodVictoryDefeatWindow = "GuildWarGodVictoryDefeatWindow";

		public const string GuildWarInfoPopUp = "GuildWarInfoPopUp";

		public const string GuildWarLeagueChangedPopUp = "GuildWarLeagueChangedPopUp";

		public const string GuildWarLogPopUp = "GuildWarLogPopUp";

		public const string GuildWarManageDecksWindow = "GuildWarManageDecksWindow";

		public const string GuildWarPositionsCapturedPopUp = "GuildWarPositionsCapturedPopUp";

		public const string GuildWarPreBattleWindow = "GuildWarPreBattleWindow";

		public const string GuildWarRemoveChampionPopUp = "GuildWarRemoveChampionPopUp";

		public const string GuildWarResultPopUp = "GuildWarResultPopUp";

		public const string GuildWarsWindow = "GuildWarsWindow";

		public const string GuildWarTopWarriorsPopUp = "GuildWarTopWarriorsPopUp";

		public const string GuildWarVictoryDefeatWindow = "GuildWarVictoryDefeatWindow";

		public const string GuildWarLeaderboardItem = "GuildWarLeaderboardItem";

		public const string GuildWarLeaderboardPanel = "GuildWarLeaderboardPanel";

		public const string GuildWarLeaderboardWindow = "GuildWarLeaderboardWindow";

		public const string NextWarDefenseWindow = "NextWarDefenseWindow";

		public const string GuildWarWeeklyResultWindow = "GuildWarWeeklyResultWindow";

		public const string DemotePopUp = "DemotePopUp";

		public const string GuildCreatedPopUp = "GuildCreatedPopUp";

		public const string GuildJoinedPopUp = "GuildJoinedPopUp";

		public const string KickedPopUp = "KickedPopUp";

		public const string KickPopUp = "KickPopUp";

		public const string LeavePopUp = "LeavePopUp";

		public const string PromotePopUp = "PromotePopUp";

		public const string RoleChangedPopUp = "RoleChangedPopUp";

		public const string TransferLeadershipPopUp = "TransferLeadershipPopUp";

		public const string JoinRequestPopUp = "JoinRequestPopUp";

		public const string DropInfoPopUp = "DropInfoPopUp";

		public const string DropInfoTextPopUp = "DropInfoTextPopUp";

		public const string DropItem = "DropItem";

		public const string LevelSelectLootType = "LevelSelectLootType";

		public const string LevelSelectLootBar = "LevelSelectLootBar";

		public const string LevelSelectLootSmall = "LevelSelectLootSmall";

		public const string StagePanelCampaign = "StagePanelCampaign";

		public const string StagePanelDungeon = "StagePanelDungeon";

		public const string LevelSelectWindow = "LevelSelectWindow";

		public const string LiveOpsItemPanel = "LiveOpsItemPanel";

		public const string LiveOpsLeaderboardLootItem = "LiveOpsLeaderboardLootItem";

		public const string LiveOpsLeaderboardReward = "LiveOpsLeaderboardReward";

		public const string LiveOpsMilestonePoint = "LiveOpsMilestonePoint";

		public const string LiveOpsPlayerInfo = "LiveOpsPlayerInfo";

		public const string LiveOpsEndedPopUp = "LiveOpsEndedPopUp";

		public const string LiveOpsInfoWindow = "LiveOpsInfoWindow";

		public const string LiveOpsRulesPopUp = "LiveOpsRulesPopUp";

		public const string LiveOpsStartedPopUp = "LiveOpsStartedPopUp";

		public const string LiveOpsWindow = "LiveOpsWindow";

		public const string LiveOpsPanelButton = "LiveOpsPanelButton";

		public const string LiveOpsRegularPanel = "LiveOpsRegularPanel";

		public const string LiveOpsSeasonPanel = "LiveOpsSeasonPanel";

		public const string LiveOpsBigRuleItemUI = "LiveOpsBigRuleItemUI";

		public const string LiveOpsLittleRuleItemUI = "LiveOpsLittleRuleItemUI";

		public const string LiveOpsMergedRuleItemUI = "LiveOpsMergedRuleItemUI";

		public const string LiveOpsRuleGrid = "LiveOpsRuleGrid";

		public const string LiveOpsRuleTableGrid = "LiveOpsRuleTableGrid";

		public const string LiveOpsRuleVerticalGrid = "LiveOpsRuleVerticalGrid";

		public const string LiveOpsSmallRuleItemUI = "LiveOpsSmallRuleItemUI";

		public const string LiveOpsTinyRuleItemUI = "LiveOpsTinyRuleItemUI";

		public const string SeasonCardItem = "SeasonCardItem";

		public const string Level_1 = "Level_1";

		public const string Level_2 = "Level_2";

		public const string Level_3 = "Level_3";

		public const string Level_4 = "Level_4";

		public const string Level_5 = "Level_5";

		public const string Level_6 = "Level_6";

		public const string Level_7 = "Level_7";

		public const string Level_8 = "Level_8";

		public const string Level_9 = "Level_9";

		public const string Level_10 = "Level_10";

		public const string Level_11 = "Level_11";

		public const string Level_12 = "Level_12";

		public const string Level_13 = "Level_13";

		public const string Level_14 = "Level_14";

		public const string Level_15 = "Level_15";

		public const string Level_16 = "Level_16";

		public const string Level_17 = "Level_17";

		public const string Level_18 = "Level_18";

		public const string Level_19 = "Level_19";

		public const string Level_20 = "Level_20";

		public const string TempleRaidingDoor = "TempleRaidingDoor";

		public const string TempleRaiding_1x2 = "TempleRaiding_1x2";

		public const string TempleRaiding_1x3 = "TempleRaiding_1x3";

		public const string TempleRaiding_1x4 = "TempleRaiding_1x4";

		public const string TempleRaiding_2x1 = "TempleRaiding_2x1";

		public const string TempleRaiding_2x2 = "TempleRaiding_2x2";

		public const string TempleRaiding_2x3 = "TempleRaiding_2x3";

		public const string TempleRaiding_3x1 = "TempleRaiding_3x1";

		public const string TempleRaiding_3x2 = "TempleRaiding_3x2";

		public const string TempleRaiding_3x3 = "TempleRaiding_3x3";

		public const string TempleRaiding_4x1 = "TempleRaiding_4x1";

		public const string TempleRaidingProgressItem = "TempleRaidingProgressItem";

		public const string TempleRaidingRulesPopUp = "TempleRaidingRulesPopUp";

		public const string TempleRaidingWindow = "TempleRaidingWindow";

		public const string LoadingWindow = "LoadingWindow";

		public const string CardLootPanel = "CardLootPanel";

		public const string ItemLootPanel = "ItemLootPanel";

		public const string PackageLootPanel = "PackageLootPanel";

		public const string PossibleLootPanel = "PossibleLootPanel";

		public const string LuckyBoardPopUp = "LuckyBoardPopUp";

		public const string LetterPanel = "LetterPanel";

		public const string LetterRewardBigItem = "LetterRewardBigItem";

		public const string LetterRewardItem = "LetterRewardItem";

		public const string LetterPopUp = "LetterPopUp";

		public const string MailWindow = "MailWindow";

		public const string MapDot = "MapDot";

		public const string MapDotStage = "MapDotStage";

		public const string MapPart = "MapPart";

		public const string MapWindow = "MapWindow";

		public const string UnlockDungeonWindow = "UnlockDungeonWindow";

		public const string LootItemMarket = "LootItemMarket";

		public const string MarketSlotPanel = "MarketSlotPanel";

		public const string MarketWindow = "MarketWindow";

		public const string MainMenuOfferItem = "MainMenuOfferItem";

		public const string MainMenuWindows = "MainMenuWindows";

		public const string BattlePuzzlePopup = "BattlePuzzlePopup";

		public const string StarChestRewardPoint = "StarChestRewardPoint";

		public const string BattleStepMiniGame = "BattleStepMiniGame";

		public const string CardMiniGame = "CardMiniGame";

		public const string CommonLootMiniGame = "CommonLootMiniGame";

		public const string TutorialFingerMiniGame = "TutorialFingerMiniGame";

		public const string WindowDefeatMiniGame = "WindowDefeatMiniGame";

		public const string WindowMahjongMiniGame = "WindowMahjongMiniGame";

		public const string WindowMiniGame = "WindowMiniGame";

		public const string WindowVictoryMiniGame = "WindowVictoryMiniGame";

		public const string ChallengesWindow = "ChallengesWindow";

		public const string MissionMilestonePoint = "MissionMilestonePoint";

		public const string MissionPanel = "MissionPanel";

		public const string MissionRewardItem = "MissionRewardItem";

		public const string MissionRewardPopUp = "MissionRewardPopUp";

		public const string MissionsWindow = "MissionsWindow";

		public const string QuestsWindow = "QuestsWindow";

		public const string NotEnoughWindows = "NotEnoughWindows";

		public const string NotificationWindow = "NotificationWindow";

		public const string CalendarOfferPopUp = "CalendarOfferPopUp";

		public const string CalendarDayPanel = "CalendarDayPanel";

		public const string CalendarOfferItem = "CalendarOfferItem";

		public const string CalendarOfferPanel = "CalendarOfferPanel";

		public const string ChainOfferPanel = "ChainOfferPanel";

		public const string ColorOfferItem = "ColorOfferItem";

		public const string DoubleOfferPanel = "DoubleOfferPanel";

		public const string DubleOfferItem = "DubleOfferItem";

		public const string MoneyBoxOfferPanel = "MoneyBoxOfferPanel";

		public const string MultiOfferPanel = "MultiOfferPanel";

		public const string NoAdsOfferPanel = "NoAdsOfferPanel";

		public const string OfferDynamicPanel = "OfferDynamicPanel";

		public const string OfferItem = "OfferItem";

		public const string OfferPanel = "OfferPanel";

		public const string ProgressButton = "ProgressButton";

		public const string GrowthFundItem = "GrowthFundItem";

		public const string GrowthFundItemSquare = "GrowthFundItemSquare";

		public const string GrowthFundOfferPanel = "GrowthFundOfferPanel";

		public const string GrowthFundOfferShortPanel = "GrowthFundOfferShortPanel";

		public const string GrowthFundRewardItem = "GrowthFundRewardItem";

		public const string MoneyBoxPopUp = "MoneyBoxPopUp";

		public const string OfferPopUp = "OfferPopUp";

		public const string OfferWallRewardPopUp = "OfferWallRewardPopUp";

		public const string ProgressionOfferItem = "ProgressionOfferItem";

		public const string ProgressionOfferPanel = "ProgressionOfferPanel";

		public const string SelectAttributesPopUp = "SelectAttributesPopUp";

		public const string WelcomeOfferItem = "WelcomeOfferItem";

		public const string WelcomeOfferPopUp = "WelcomeOfferPopUp";

		public const string AutoCloseInfoWindow = "AutoCloseInfoWindow";

		public const string ImageElement = "ImageElement";

		public const string GemMinePopUp = "GemMinePopUp";

		public const string UpgradeGemMinePopUp = "UpgradeGemMinePopUp";

		public const string SelectCard = "SelectCard";

		public const string SparringPitSlot = "SparringPitSlot";

		public const string SelectCardPopUp = "SelectCardPopUp";

		public const string SparringPitWindow = "SparringPitWindow";

		public const string UpgradeSlotPopUp = "UpgradeSlotPopUp";

		public const string ConfirmPurchasePopUp = "ConfirmPurchasePopUp";

		public const string EquipmentLootItem = "EquipmentLootItem";

		public const string PackagePossibleLoot = "PackagePossibleLoot";

		public const string InfoPopUp = "InfoPopUp";

		public const string LootGroupInfoPopUp = "LootGroupInfoPopUp";

		public const string LootInfoWindow = "LootInfoWindow";

		public const string PackageDropRatePopUp = "PackageDropRatePopUp";

		public const string PackageInfoPopUp = "PackageInfoPopUp";

		public const string PackagePossibleLootPopUp = "PackagePossibleLootPopUp";

		public const string SelectorPaymentServicePopUp = "SelectorPaymentServicePopUp";

		public const string SpeedTimerInfoPopUp = "SpeedTimerInfoPopUp";

		public const string WarningPopUp = "WarningPopUp";

		public const string ConfirmNamePopup = "ConfirmNamePopup";

		public const string AccountAvatar = "AccountAvatar";

		public const string AccountAvatarsGroup = "AccountAvatarsGroup";

		public const string ProgressItem = "ProgressItem";

		public const string ProfilePopUp = "ProfilePopUp";

		public const string RankUpWindow = "RankUpWindow";

		public const string ActivityRewardsPopUp = "ActivityRewardsPopUp";

		public const string ClaimRewardsPopUp = "ClaimRewardsPopUp";

		public const string DailyRewardsPopUp = "DailyRewardsPopUp";

		public const string BlockTabButton = "BlockTabButton";

		public const string DailyRewardItem = "DailyRewardItem";

		public const string SeasonNewWeekWindow = "SeasonNewWeekWindow";

		public const string SeasonPromoWindow = "SeasonPromoWindow";

		public const string SeasonRulesPopUp = "SeasonRulesPopUp";

		public const string LanguageSelectionPopUp = "LanguageSelectionPopUp";

		public const string SettingsPopUp = "SettingsPopUp";

		public const string ConditionItem = "ConditionItem";

		public const string ShopElement = "ShopElement";

		public const string ShopElementItem = "ShopElementItem";

		public const string ShopGameItem = "ShopGameItem";

		public const string ShopPanel = "ShopPanel";

		public const string ShopWindow = "ShopWindow";

		public const string CardSkinOfferPanel = "CardSkinOfferPanel";

		public const string CardSkinsFilterPopUp = "CardSkinsFilterPopUp";

		public const string CardSkinShopDynamicView = "CardSkinShopDynamicView";

		public const string SkinOfferItem = "SkinOfferItem";

		public const string SubscriptionSelectorPopUp = "SubscriptionSelectorPopUp";

		public const string UniversalShopWindow = "UniversalShopWindow";

		public const string StageInfoCard = "StageInfoCard";

		public const string StageInfoWindow = "StageInfoWindow";

		public const string SubscribeDisableInfo = "SubscribeDisableInfo";

		public const string SubscribeEnableInfo = "SubscribeEnableInfo";

		public const string FeaturedCard = "FeaturedCard";

		public const string Summon3dChipEnvironment_Elite = "Summon3dChipEnvironment_Elite";

		public const string Summon3dChipEnvironment_Hero = "Summon3dChipEnvironment_Hero";

		public const string Summon3dChipEnvironment_Premium = "Summon3dChipEnvironment_Premium";

		public const string Summon3dChipEnvironment_Regular = "Summon3dChipEnvironment_Regular";

		public const string SummonCard = "SummonCard";

		public const string SummonDropRateCardUI = "SummonDropRateCardUI";

		public const string SummonDropRateContent = "SummonDropRateContent";

		public const string SummonDropRateTitle = "SummonDropRateTitle";

		public const string SummonGuaranteedCounterItem = "SummonGuaranteedCounterItem";

		public const string SummonGuaranteedInfoPopUp = "SummonGuaranteedInfoPopUp";

		public const string SummonChip3dWindow = "SummonChip3dWindow";

		public const string SummonDropRatesPopUp = "SummonDropRatesPopUp";

		public const string SummoningGatesWindow = "SummoningGatesWindow";

		public const string SummoningResultWindow = "SummoningResultWindow";

		public const string SummonNotEnoughPopUp = "SummonNotEnoughPopUp";

		public const string SummonWindow = "SummonWindow";

		public const string SpecialCardInfoWindow = "SpecialCardInfoWindow";

		public const string TowerDot = "TowerDot";

		public const string TowerFirstFloor = "TowerFirstFloor";

		public const string TowerFloor = "TowerFloor";

		public const string TowerFloorLine = "TowerFloorLine";

		public const string TowerNewEventWindows = "TowerNewEventWindows";

		public const string TowerWindow = "TowerWindow";

		public const string TownHallRulesPopUp = "TownHallRulesPopUp";

		public const string TownHallWindow = "TownHallWindow";

		public const string TransitionAdsTooltipItem = "TransitionAdsTooltipItem";

		public const string TransitionConverterTooltipItem = "TransitionConverterTooltipItem";

		public const string TransitionLockTooltipItem = "TransitionLockTooltipItem";

		public const string TransitionTooltipItem = "TransitionTooltipItem";

		public const string TransitionTooltipsWindow = "TransitionTooltipsWindow";

		public const string TrophyRoadLevelPanel = "TrophyRoadLevelPanel";

		public const string TrophyRoadRewardItem = "TrophyRoadRewardItem";

		public const string TrophyRoadLootPopUp = "TrophyRoadLootPopUp";

		public const string TrophyRoadRewardPopUp = "TrophyRoadRewardPopUp";

		public const string TrophyRoadWindow = "TrophyRoadWindow";

		public const string TutorialArrow = "TutorialArrow";

		public const string TutorialFinger = "TutorialFinger";

		public const string TutorialInfo = "TutorialInfo";

		public const string TutorialTapInfo = "TutorialTapInfo";

		public const string TutorialWindow = "TutorialWindow";

		public const string ArenaVictoryDefeatWindow = "ArenaVictoryDefeatWindow";

		public const string BeStronger = "BeStronger";

		public const string CardUIUpgradeArtifactsItem = "CardUIUpgradeArtifactsItem";

		public const string CampaignVictoryDefeatWindow = "CampaignVictoryDefeatWindow";

		public const string DungeonVictoryDefeatWindow = "DungeonVictoryDefeatWindow";

		public const string AdButton = "AdButton";

		public const string UpgradeBattleResultCard = "UpgradeBattleResultCard";

		public const string TowerVictoryWindow = "TowerVictoryWindow";

		public const string WarningErrorPopUp = "WarningErrorPopUp";

		public const string WheelOfFortunePopUp = "WheelOfFortunePopUp";

		public const string WheelOfFortuneProbabilityInfoPopUp = "WheelOfFortuneProbabilityInfoPopUp";

		public const string XPBoostPopUp = "XPBoostPopUp";

		public const string XPBoostDisableInfo = "XPBoostDisableInfo";

		public const string XPBoostEnableInfo = "XPBoostEnableInfo";
	}
	public interface IBattleCard
	{
		IDeckCard DeckCard { get; }

		IBattleCardState State { get; }

		IConfigCard Config { get; }

		string BattleCardIDStr { get; }

		int BattleCardID { get; }

		int SlotID { get; }

		IBattleLogics BattleLogics { get; }

		void CardTransformation(IBattleCardEffect effect, IConfigAbilityTransformation transformationConfig);

		bool IsMatchesTag(string targetTag);

		bool IsMatchesTags(IReadOnlyList<IAbilitiesTargetTags> targetTags);

		bool IsMatchesTags(List<string> where, IReadOnlyList<IAbilitiesTargetTags> targetTags);

		string GetEffectName();
	}
	public interface IBattleCardState
	{
		ConfigEnums.AttackTypes AttackTypeModified { get; }

		BigNumber DeckPower { get; }

		BigNumber StrengthMax { get; }

		BigNumber StrengthCurrent { get; }

		BigNumber ReceivedDamage { get; }

		BigNumber CausedDamage { get; }

		ConfigEnums.BattleCardStateType StateType { get; }

		IReadOnlyList<IBattleCardEffect> TransformativeEffects { get; }

		IReadOnlyList<IBattleCardEffect> SuppressedEffects { get; }

		int ResurrectTurnUi { get; }

		bool IsReady { get; }

		bool IsDead { get; }

		bool IsCanAttack { get; }

		bool HasBossShield { get; }

		bool HasBossShieldEffect { get; }

		bool HasPhaseOut { get; }

		bool HasGodPhaseOut { get; }

		bool HasShield { get; }

		bool HasPiercing { get; }

		bool HasFocus { get; }

		bool HasTrample { get; }

		bool HasRogueDagger { get; }

		bool IsPriorityTarget { get; }

		bool HasStealth { get; }

		bool IsCanBeResurrected { get; }

		bool IsEvasion { get; }

		IConfigAbilityModifyAttackPattern ModifyAttackEffect { get; }

		BigNumber StrengthModified { get; }

		BigNumber TakenDamage { get; }

		BigNumber BuffPower { get; }

		BigNumber Evasion { get; }

		bool IsVisualEffectsInProgress { get; }

		bool IsSummonInProgress { get; }

		bool IsRogueMark { get; }

		IBattleCard LastAttackedCard { get; set; }

		IBattleCard LastAttackingCard { get; set; }

		IBattleCard LastAttackedTarget { get; set; }

		void SetupBalance(BigNumber balance);

		void Setup(BigNumber powerStart, BigNumber powerMax);

		void Setup(IBattleCardState state);

		void Setup(IConfigCard config, BigNumber deckPower, BigNumber powerStart, BigNumber causedDamage = default(BigNumber));

		void AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source);

		IBattleCardAbilityBase AddAbility(IConfigAbilityBase abilityConfig, IBattleCard owner, IBattleCard source, IBattleCardEffect effectDistribute);

		void ClearAbility();

		List<string> GetTags();

		bool IsWorkingAbility(IBattleCardAbilityBase ability);

		IReadOnlyList<IBattleCardEffect> GetEffects();

		IReadOnlyList<IBattleCardEffect> GetEffectByType(ConfigEnums.AbilityType type);

		ConfigEnums.BattleCardEffectBoostType IsAbilityHaveModifier(IBattleCardAbilityBase ability);

		IReadOnlyList<IBattleCardAbilityBase> GetAbilities();

		IReadOnlyList<IBattleCardAbilityBase> GetAbilitiesByType(ConfigEnums.AbilityType type);

		bool TryGetDistributedAbility(IBattleCardEffect effect, out IBattleCardAbilityBase ability);

		void SetStateType(ConfigEnums.BattleCardStateType state, bool waitCounter = false, bool force = false);

		void ForceWaitCounterApply(int count = 1);

		bool IsActiveStealthFX();

		BigNumber GetStatsValue(ConfigEnums.AbilityStatsType statsType, bool startValue = false);

		BigNumber MaxHeal(BigNumber value);

		BigNumber MaxDamage(BigNumber value);

		BigNumber GetBalance(BigNumber damage, BigNumber oppositeMinHp);

		void EffectTurnCompleted(ConfigEnums.AbilityDurationType durationType);

		void TurnCompleted();

		void CheckResurrect();

		void CheckPhaseOut(ConfigEnums.AbilityPhaseOutType phaseOutType);

		void UpdateCardState(bool executeTrigger = false);

		void AddEffect(IBattleCardEffect effect, out bool isBlock);

		IBattleCardDamageInfo AddEffects(List<IBattleCardEffect> effects);

		BigNumber ApplyEffect(IBattleCardEffect effect, bool triggerInvoke = true);

		void UpdateUI();

		void UseAbilityFX();

		void EnableRogueMark(bool isEnabled);

		bool IsSecondWindAvailable();

		UniTask Dead(bool delay = true, bool exile = false, bool stealth = false, bool shakeUI = true);

		void AddReceivedDamage(BigNumber damage);

		void AddCausedDamage(BigNumber damage);

		void AddTransformativeEffect(IBattleCardEffect effect);
	}
	public interface IBattleCardEffect : IBattleDataCardEffect
	{
		ConfigEnums.AbilityType Type { get; }

		ConfigEnums.AbilityPhaseOutType PhaseOutType { get; }

		ConfigEnums.AbilityType SuppressType { get; }

		ConfigEnums.AbilityDurationType DurationType { get; }

		Guid Guid { get; }

		new List<string> Tags { get; }

		IBattleCard Owner { get; }

		IBattleCard Target { get; }

		IBattleCard Source { get; }

		IDeckCard SourceOrigin { get; }

		IDeckCard TargetOrigin { get; }

		IBattleCardAbilityBase Ability { get; }

		ConfigEnums.AbilityTriggerType TriggerType { get; }

		IReadOnlyList<IBattleCard> TriggerCards { get; }

		bool IsPause { get; }

		int Turn { get; }

		int Duration { get; }

		bool RemoveOnDeath { get; }

		int Parameter { get; set; }

		BigNumber Value { get; }

		bool StaticValue { get; }

		void RemoveValue();

		void UpdateEffectCapValue(BigNumber effectCap, BigNumber newEffectValue);

		void ForceUpdateDuration(int duration);

		void UpdateValue();

		void ForceUpdateValue(BigNumber value);

		void PauseEffect(bool isPause);

		void TurnCompleted();

		bool EffectIsEnded();

		bool IsShockableEffect();

		void SetSuppressType(ConfigEnums.AbilityType suppressType);
	}
	public interface IBattleCardDamageInfo
	{
		BigNumber Value { get; }

		bool IsEvasion { get; }

		bool IsBlock { get; }

		bool IsParry { get; }

		bool IsCritical { get; }

		bool IsTankArmor { get; }
	}
	public interface IBattleCardAbilityBase
	{
		IBattleCard Owner { get; }

		IBattleCard Source { get; }

		IConfigAbilityBase Config { get; }

		List<string> Tags { get; }

		Guid Guid { get; }

		int Turns { get; }

		ConfigEnums.AbilityType AbilityType { get; }

		IReadOnlyList<ConfigEnums.AbilityTriggerType> TriggerType { get; }

		IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards);

		bool CheckLimit();

		int GetCurrentLimit();

		void NextTurn();

		void Usage();

		void TargetUsageError();

		void ResetTurns();

		void ValidateTurns();

		void ChangeTurns(int amount);

		bool CheckChanceOnTrigger();
	}
	public interface IBattleLogics
	{
		CancellationTokenSource CancellationToken { get; }

		bool IsPauseMove { set; }

		bool StopEveryTurn { set; }

		IBattleLogicsAI AI { get; }

		IBattleLogicsFields Fields { get; }

		IBattleLogicsDelivery Delivery { get; }

		IBattleLogicsTrigger Trigger { get; }

		IBattleLogicsUtils Utils { get; }

		IBattleLogicsAutoplay Autoplay { get; }

		IBattleLogs BattleLogs { get; }

		IFeatureCampaign FeatureCampaign { get; }

		IFeatureTutorial FeatureTutorial { get; }

		IFeatureBattle FeatureBattle { get; }

		IFeatureCardCollection FeatureCardCollection { get; }

		IFeatureCardInfo FeatureCardInfo { get; }

		IFeatureApplication FeatureApplication { get; }

		ConfigEnums.GameMode GameMode { get; }

		int BattleCardID { get; }

		bool GameStarted { get; }

		int GameFinished { get; }

		int TurnNumber { get; }

		int TurnNumberAutoplay { get; }

		int AllTurnNumber { get; }

		int AllyTurnNumber { get; }

		bool IsLeave { get; }

		bool MoveAvailable { get; }

		bool StaticTriggerRepeat { get; set; }

		int DeadCardInProgress { get; set; }

		ConfigEnums.BattleTeamType CurrentTeamTurnFirst { get; }

		ConfigEnums.BattleTeamType CurrentTeamTurnSecond { get; }

		IReadOnlyList<IBattleCard> StartCardsAlly { get; }

		IReadOnlyList<IBattleCard> StartCardsEnemy { get; }

		bool IsBothTeamControl { get; }

		bool IsAttackAnimation { get; set; }

		bool BlockGiveCardsAlly { get; set; }

		bool BlockGiveCardsEnemy { get; set; }

		event Action OnTurnStarted;

		void StartBattle(bool randomTeamFirst = false);

		void Reset(bool isDispose = false);

		bool InProgressGivesCards();

		bool InProgressBaseAttack();

		UniTask<bool> WaitDeliveryEffectInProgress();

		UniTask<bool> Wait(bool delay = true);

		UniTask<bool> Delay(int millisecondsDelay, bool ignoreTimeScale = false);

		UniTask<bool> WaitWhile(Func<bool> predicate);

		UniTask<bool> WaitForEndOfFrame();

		UniTaskVoid StartMove(IBattleCard attackCard, IBattleCard targetCard);

		UniTaskVoid TryContinueFight();

		UniTaskVoid LeaveGame();

		UniTask AdResurrect(IBattleCard card, RectTransform rectTransform);

		UniTask ExecuteTriggerTurnGodsAlly(IBattleCard targetCard);

		bool IsGodsRestart();

		bool IsValidRogueDaggerTarget(IBattleCard card);
	}
	public interface IBattleLogicsDelivery
	{
		void Reset();

		UniTask DeliveryEffectStart(List<IBattleCardEffect> effects);

		void DeliveryChainDamageEffect(List<IBattleCardEffect> cardEffects, IBattleCard fxStartPosCard = null);

		UniTask<bool> StartMove(IBattleCard attackCard, IBattleCard targetCard);

		void AddEffect(IBattleCard targetCard, IBattleCard ownerCard, List<IBattleCardEffect> effects, bool isRetaliate = false);
	}
	public interface IBattleLogicsTrigger
	{
		void ExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType);

		void ExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType);

		List<IBattleCardEffect> PreExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType);

		List<IBattleCardEffect> PreExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType);

		void ExecuteTriggerOnStatic(IBattleCard targetCard = null);

		void ExecuteTriggerOnSpawn(IBattleCard targetCard);

		void ExecuteTriggerOnStartBattle();

		void ExecuteTriggerOnCardDamage(IBattleCard targetCard, IBattleCardEffect effect, BigNumber overFlowValue);

		UniTask ExecuteTriggerOnCardParry(IBattleCard targetCard, IBattleCardEffect effect, BigNumber triggerValue);

		void ExecuteTriggerOnShieldBreak(IBattleCard targetCard, bool isPenetrated);

		void ExecuteTriggerOnTransformation(IBattleCard targetCard);

		void ExecuteTriggerOnPhaseIn(IBattleCard targetCard);

		void ExecuteTriggerOnCardDeath(IBattleCard targetCard, IReadOnlyList<IBattleCardEffect> effects, bool exile, ref bool deadTriggerExecuted);

		void ExecuteTriggerOnCreate(IBattleCard targetCard);

		void ExecuteTriggerOnTrigger(IBattleCardEffect effect);

		void ExecuteTriggerOnDistribute(IBattleCardAbilityBase ability);

		void ExecuteTriggerOnReincarnate(IBattleCard targetCard);

		void ExecuteUpdateCardsState(IBattleCard removeCard);

		void ExecuteChainDamage(IBattleCard attackCard, IBattleCard targetCard, bool isFirst, IBattleCardEffect previousEffect);
	}
	public interface IBattleLogicsFields
	{
		IReadOnlyList<IBattleCard> GetAlliesCards { get; }

		IReadOnlyList<IBattleCard> GetEnemiesCards { get; }

		IConfigGuildBoss GuildBoss { get; set; }

		IConfigGuildBossDifficulty GuildBossDifficulty { get; set; }

		IBattleCard GuildBossCard { get; }

		long GuildBossDamage { get; }

		long GuildBossStartDamage { get; }

		IBattleCard EnemyAltar { get; }

		IBattleCard AllyAltar { get; }

		int EnemyAltarHP { get; }

		int AllyAltarHP { get; }

		int EnemyAltarStartFullHp { get; }

		int EnemyAltarStartHp { get; }

		int AllyAltarStartHP { get; }

		int AllyAltarResultHP { get; }

		int GetCardsInDeckCount(ConfigEnums.BattleTeamType team);

		int GetNotReadyCardsCount();

		int GetFreePositionCount(ConfigEnums.BattleTeamType team);

		IReadOnlyList<IBattleCard> GetAllCardsOnDesk();

		IReadOnlyList<IBattleCard> GetCardsOnDesk(ConfigEnums.BattleTeamType team);

		IReadOnlyList<IBattleCard> GetCardsInDeck(ConfigEnums.BattleTeamType team);

		IReadOnlyList<IBattleCard> GetRemainingCard(ConfigEnums.BattleTeamType team);

		IReadOnlyList<IBattleCard> GetCardsOnCache(ConfigEnums.BattleTeamType team);

		IReadOnlyDictionary<string, IBattleCard> GetCardsStarted(ConfigEnums.BattleTeamType team);

		IReadOnlyList<IBattleCard> GetKilledCards(ConfigEnums.BattleTeamType team);

		IReadOnlyList<IBattleCard> GetCardsByAttackPattern(IBattleCard attackCard, IBattleCard targetCard);

		IReadOnlyList<IBattleCard> GetCardsByAttackPattern(ConfigEnums.AttackPattern attackPattern, IBattleCard targetCard, int targetsCount);

		int GetMaxPossibleAttackedCards(IBattleCard attackCard);

		ConfigEnums.BattleTeamType SwapTeam(ConfigEnums.BattleTeamType team);

		List<IBattleCard> GetTargets(IBattleCardAbilityBase ability, List<IBattleCard> targets, bool isTrigger);

		void AddCards(IReadOnlyList<IDeckCard> cards, ConfigEnums.BattleTeamType team);

		IReadOnlyList<IBattleCard> GenerateSpecialCards(IReadOnlyList<IDeckCard> cards);

		void DestroySpecialCard(IBattleCard card);

		void ChangeControl(IBattleCard battleCard, Vector3 startPosition);

		void ChangeControl(IBattleCard source, Vector3 sourcePosition, IBattleCard target, Vector3 targetPosition);

		UniTask Summoning(IBattleCardEffect effect, ConfigEnums.BattleTeamType teamType);

		void ClearPosition(IBattleCard card);

		void ClearDeck(ConfigEnums.BattleTeamType team);

		void HideAdResurrectCard();

		bool TryPlaceAdResurrectCard(float delay);

		void CardResurrect(IBattleCard battleCard);

		UniTask<bool> GiveCardGuildBoss(IBattleCard battleCard, bool isForceOnDeskState = false);

		bool TryAddGuildBossDamage(IBattleCard card, BigNumber damage);

		int GetGuildBossAbilityStep();

		int GetGuildBossAbilityCooldown();

		bool IsCardSquare(IBattleCard card);

		IReadOnlyList<IBattleCard> GetGuildBossCards();

		int GetAltarTakenDamage(ConfigEnums.BattleTeamType teamType);

		int GetGodsAbilityStep(ConfigEnums.BattleTeamType teamType);

		void ValidateGodsAbilityStepAlly();

		void ResetGodsAbilityStep(ConfigEnums.BattleTeamType teamType, ConfigEnums.AbilityTriggerType triggerType);

		int GetGodsAbilityCooldown(ConfigEnums.BattleTeamType teamType);

		void ChangeGodsAbilityCooldown(ConfigEnums.BattleTeamType teamType, int amount);

		bool IsGodsAbilityAvailable(ConfigEnums.BattleTeamType teamType);

		void TryAddGodsDamage(IBattleCard card, BigNumber damage, bool isRetaliate = false);

		void HealAltar(ConfigEnums.BattleTeamType teamType, int heal);

		void AllyAltarHPNull();
	}
	public interface IBattleLogicsUtils
	{
		string SummonedTag { get; }

		string TransformedTag { get; }

		string HealthyTag { get; }

		string DamagedTag { get; }

		string SkipBossShieldCheckTag { get; }

		string SkipStealthCheckTag { get; }

		string SummonForAllyTag { get; }

		string SummonForEnemyTag { get; }

		string DyingTag { get; }

		string IgnoreBossShieldTag { get; }

		string PreserveOnReincarnateTag { get; }

		string ReincarnatingTag { get; }

		string GuildBossEnrageEffectTag { get; }

		int MinCriticalDamagePercent { get; }

		bool IsNeedRetaliate(IBattleCard attackCard, IBattleCard targetCard);

		bool IsNeedCombineEffect(ConfigEnums.AbilityType type);

		bool IsNeedDeliveryEffect(ConfigEnums.AbilityType type);

		(ConfigEnums.AttackPattern, int) GetAttackPatternAndTargetCount(IBattleCard attackCard);

		bool IsMatchesTag(List<string> where, string targetTag);

		bool IsMatchesTags(List<string> where, IReadOnlyList<IAbilitiesTargetTags> targetTags);
	}
	public interface IBattleLogicsAI
	{
		IDataAI ConfigBot { get; set; }

		IDataAI ConfigPlayer { get; set; }

		IBattleMoveResult BestMove { get; }

		IReadOnlyList<IBattleMoveResult> AllMoves { get; }

		void CalculateMoves(ConfigEnums.BattleTeamType team, int turnNumber);
	}
	public interface IBattleLogicsAutoplay
	{
		bool AutoPlayEnable { get; }

		event Action OnBattleSpeedChanged;

		void SetStateAutoplayButton(bool state, bool animation = true, bool sendAnalytics = true);

		void StopAutoplay();

		void BlockAutoplay();

		void OnAutoplayButtonClick();

		void OnXSpeedButtonClick();

		int GetBattleSpeed();

		int GetDisplayableSpeed();

		void Reset();

		void CancelAutoplay();

		void RestorePlayerSettings();
	}
	public interface IBattleMoveResult
	{
		IBattleCard AttackCard { get; }

		IBattleCard TargetCard { get; }

		BigNumber Result { get; }

		BigNumber AttackBalanceDiff { get; }

		BigNumber AttackBalanceResult { get; }

		BigNumber TargetBalanceDiff { get; }

		BigNumber TargetBalanceResult { get; }
	}
	public interface IBattleLogs
	{
		bool BossInLevel { get; set; }

		BigNumber StartDeckPowerAlly { get; set; }

		BigNumber StartDeckPowerEnemy { get; set; }

		int AllyDeckCardsCount { get; }

		int AllyDeckEquipedCardsCount { get; }

		int AllyDeckEquipAmount { get; }

		double AllyDeckBasePower { get; }

		double AllyDeckNonEquipPower { get; }

		void AddStartGuildBossCards(IReadOnlyList<IBattleCard> startCards);

		void AddGuildBossCard(IBattleCard card);

		void SetTurnEntered(IBattleCard inCard, ConfigEnums.BattleTeamType team, int turn);

		void OnCardApplyEffect(IBattleCardEffect effect);

		void OnCardAttack(IBattleCard attackCard, IBattleCard defendCard);

		void OnCardDead(IBattleCard card, int turnNumber);

		void OnCardRevived(IBattleCard card);

		IReadOnlyList<IBattleDataDeadResult> GetDeadEnemyCards();

		IReadOnlyList<IBattleCardEffect> GetCardsAppliedEffects();

		JObject GetCardsDeckObject(ConfigEnums.BattleTeamType battleTeamType);

		Dictionary<string, object> GenerateBattleLog(IReadOnlyList<IBattleCard> friendsCards, IReadOnlyList<IBattleCard> enemiesCards);

		bool HaveDeadCards(ConfigEnums.BattleTeamType teamType);

		int FoilCards(ConfigEnums.BattleTeamType teamType);

		int MinimumCardLevel(ConfigEnums.BattleTeamType teamType);
	}
	public interface IBattleStats
	{
		int TurnEntered { get; }

		int Attacked { get; }

		int WasAttacked { get; }

		bool CardWasDead { get; }

		int TurnWhenDied { get; }
	}
	public static class ConfigConst
	{
		public static class ShopPacks
		{
			public const string RestoreStaminaId = "Restore_Stamina";

			public const string RestoreStaminaBigId = "Restore_Stamina_x10";

			public const string ArenaStaminaId = "ArenaStamina";

			public const string EliteFreeChip = "Elite_free_chip";

			public const string RegularFreeChip = "Regular_free_chip";

			public const string EliteToken3 = "EliteToken3";

			public const string HeroToken2 = "HeroToken2";

			public const string Coins1 = "Coins_1";

			public const string Gems1 = "Gems_1";

			public const string RareTome = "Rare_Tome";

			public const string EpicTome = "Epic_Tome";

			public const string LegendaryTome = "Legendary_Tome";

			public const string XPBoost1Day = "XPBoost_1Day";

			public const string EssencePack1 = "Essence_Pack_1";

			public const string PickaxeCategory = "Pickaxe";

			public const string GodSummon = "God_Summon_Inapp";

			public const string SkipTicketsShopPack = "SkipTicketsShopPack";

			public const string SkipTicketsBigShopPack = "SkipTicketsBigShopPack";

			public const string StarDust = "StarDust_Mix";
		}

		public static class AdPlaces
		{
			public const string PlaceSummon = "RegularSummon";

			public const string PlaceResultSummon = "RegularSummonResult";

			public const string PlaceStaminaRefill = "StaminaRefill";

			public const string PlaceArenaStaminaRefill = "ArenaStaminaRefill";

			public const string PlaceClaimQuestLoot = "ClaimQuestLoot";

			public const string PlaceNotEnoughResources = "NotEnoughResources";

			public const string PlaceRedeal = "Redeal";

			public const string PlaceTempleRaiding = "TempleRaiding";

			public const string PlaceEliteFreeChipTimer = "EliteFreeChipTimer";

			public const string PlaceSparringPitTimer = "SparringPitTimer";

			public const string PlaceTreasureTowerTimer = "TreasureTowerTimer";

			public const string PlaceActivityRewardsTimer = "ActivityRewardsTimer";

			public const string PlaceBattleResurrectCard = "ReviveCard";

			public const string PlaceLuckyBoard = "LuckyBoard";

			public const string PlaceBattlePass = "BattlePass";

			public const string PlaceCampaignReviveCard = "CampaignReviveCard";
		}

		public const string RankConst = "Rank";

		public const string StatConst = "Stat";

		public const string OfferDailyFreePack = "offer_daily_free_pack";

		public const string ShopMainId = "ShopPacks";

		public const string ShopArenaId = "ArenaShop";

		public const string ShopFactionDungeonsId = "FactionDungeonShop";

		public const string ShopCardSkins = "CardSkinsShop";

		public const string DungeonFactionsHub = "factions";

		public const string DungeonFactionsAll = "factions_all";

		public const string TutorialStage12Tower = "TutorialStage12_Tower";

		public const string TutorialStage30DungeonFactions = "TutorialStage30_DungeonFactions";

		public const string TutorialGuildWarStage1Gods = "TutorialGuildWarStage1_1_Gods";

		public const string TutorialGuildWarStage5AutoChampions = "TutorialGuildWarStage5_AutoChampions";
	}
	public interface IModuleConfigCards
	{
		IReadOnlyList<IConfigCard> GetCardsConfigs { get; }

		IConfigCard GetCardData(string id);

		IConfigCard GetCardDataByLowerId(string id);

		IConfigCard GetTowerSpecialUnitCardData(string id);

		IConfigCard GetTransformationCardData(string id);

		bool IsShowSpecialCardInfo(IConfigCard configCard);

		bool IsHideUI(IConfigCard configCard);
	}
	public interface IAssetBundles
	{
	}
	public interface IAutoConfigurable
	{
		void UpdateConfig(bool strict);
	}
	public interface IAutoValidatable
	{
	}
	public interface IBuildContext
	{
		IEnumerable<string> AllLocalSprites { get; }

		IEnumerable<string> AllRemoteSprites { get; }

		IReadOnlyList<ScriptableObject> AllConfigs { get; }

		bool IsSpriteExist(string spriteName);

		bool IsRemoteSpriteExist(string spriteName);

		bool IsLocalSpriteExist(string spriteName);
	}
	public interface IConfig : IModule
	{
		bool IsInitialize { get; }

		IConfigData Data { get; }

		IConfigCampaign Campaign { get; }

		IConfigDungeons Dungeons { get; }

		IConfigMissions Missions { get; }

		IModuleConfigCards Cards { get; }

		IReadOnlyList<IConfigTutorialStage> TutorialStages { get; }

		IConfigMain Main { get; }

		IConfigAI AI { get; }

		IConfigDailyRewards DailyRewards { get; }

		IConfigActivityRewards ActivityRewards { get; }

		IConfigDailyEvents Events { get; }

		IConfigLoot Loot { get; }

		IConfigOffersData Offers { get; }

		IConfigPVP PVP { get; }

		IConfigShopPacks ShopPacks { get; }

		IConfigSummon Summon { get; }

		IConfigCardUpgrade CardUpgrade { get; }

		IConfigGodsUpgrade GodsUpgrade { get; }

		IConfigGodsUpgrade AltarsUpgrade { get; }

		IConfigConverter Converter { get; }

		IConfigDataSegments SegmentsConfig { get; }

		IModuleConfigCreator Creator { get; }

		IConfigEquipment ConfigEquipment { get; }

		ILootPackages LootPackages { get; }

		IConfigRankLocks RankLocks { get; }

		IConfigLoreViewRewards LoreViewRewards { get; }

		IConfigMiniGames MiniGames { get; }

		IConfigGodsSummon GodsSummon { get; }

		IConfigLiveOps LiveOpsConfig { get; }

		IConfigAdRewards AdRewards { get; }

		IConfigAdInterstitial AdInterstitial { get; }

		IConfigFoil ConfigFoil { get; }

		IConfigGuilds ConfigGuilds { get; }

		IConfigGuildDonationLimits ConfigGuildDonationLimits { get; }

		IConfigGuildShop ConfigGuildShop { get; }

		IConfigGuildLevel ConfigGuildLevel { get; }

		IConfigGuildWar DefaultConfigGuildWar { get; }

		IConfigGameData GameData { get; }

		IConfigAbilities Abilities { get; }

		IConfigMarket Market { get; }

		IConfigTags Tags { get; }

		IConfigTribes Tribes { get; }

		IConfigTownHall TownHall { get; }

		IConfigFusion Fuse { get; }

		IPassiveIncomeBuildingsConfig PassiveIncomeBuildings { get; }

		IConfigNotifications ConfigNotifications { get; }

		IFragmentSummonConfig FragmentSummon { get; }

		IConfigCards Heroes { get; }

		IConfigCards Units { get; }

		IConfigCards GodCards { get; }

		IConfigCards AltarCards { get; }

		IConfigTextInputValidator ConfigTextInputValidator { get; }

		IConfigWheelOfFortune WheelOfFortune { get; }

		IConfigRemoteAssets RemoteAssets { get; }

		IConfigSubscribe SubscribeData { get; }

		IConfigLuckyBoard LuckyBoard { get; }

		IConfigAvatars Avatars { get; }

		IConfigCompensations Compensations { get; }

		IConfigGods Gods { get; }

		IConfigTraits Traits { get; }

		IConfigSoftCurrency SoftCurrency { get; }

		ICodeContainerJint CodeContainerJint { get; }

		IConfigDecks ConfigDecks { get; }

		IConfigCardSkins CardSkins { get; }

		bool IsLoad { get; }

		event Action OnInitialized;

		void Initialize(IConfigGlobal globalConfig, Func<bool> isLoad);

		UniTask Initialize(IDictionary<string, Entity> entityData);

		IConfigGuildWar GetConfigGuildWar(string shard);

		int CalculateRewardOrder(IDataModelItem item);
	}
	public interface IConfigServer
	{
		JToken GetServerJson();
	}
	public interface IConfigTags
	{
		IReadOnlyList<string> CardTags { get; }
	}
	public interface IMinigameLogs
	{
		MiniGameMode GameMode { get; }

		int StepCounter { get; }

		JObject CreateLogObject();
	}
	public interface IModuleConfigCreator
	{
		ITowerCardID TowerCardID(string cardId, int level, int cagedLevel);

		IAbilitiesTargetTags AbilitiesTargetTags(List<string> tags);
	}
	public class Language
	{
		public const string All = "All";

		public const string English = "English";

		public const string Russian = "Russian";

		public const string German = "German";

		public const string French = "French";

		public const string Spanish = "Spanish";

		public const string Italian = "Italian";

		public const string Portuguese = "Portuguese";

		public const string Japanese = "Japanese";

		public const string Chinese = "Chinese";

		public const string Korean = "Korean";

		public const string Ukrainian = "Ukrainian";

		public static string[] AllLanguages;

		public static string FromSayKitLangToBlackDeck(SayKitLanguage lang)
		{
			throw null;
		}

		public static string LanguageCodeForPlayFab(string gameLanguage)
		{
			throw null;
		}

		public static string LanguageCodeForNakama(string gameLanguage)
		{
			throw null;
		}

		public static string LanguageCodeNakamaToBlackDeck(string languageCode)
		{
			throw null;
		}

		public static string LocTableToOurLanguageFormat(string locTableLang)
		{
			throw null;
		}

		public static string UnityLocaleToBlackDeckLocale(Locale loc)
		{
			throw null;
		}

		public static Locale BlackDeckLocaleToUnityLocale(string lang, ILocalesProvider availableLocales)
		{
			throw null;
		}

		public Language()
		{
			throw null;
		}

		static Language()
		{
			throw null;
		}
	}
	public interface IAbilityPhaseOutObject : IConfigAbilityBase
	{
		ConfigEnums.AbilityPhaseOutType PhaseOutType { get; }
	}
	public interface IConfigAbilities
	{
		IConfigCardAbility FoilAbilityConfig { get; }

		IConfigAbilityBase GetSpecialAbilitiesByName(ConfigEnums.SpecialAbilities abilityName);

		IConfigCardAbility GetClassAbilityConfig(ConfigEnums.CardClassType classType, ConfigEnums.RarityType rarityType);
	}
	public interface IConfigAbilityBase
	{
		IReadOnlyList<string> Tags { get; }

		string SelfIcon { get; }

		string AfflictedIcon { get; }

		string StatusIcon { get; }

		ConfigEnums.AbilityRarityType AbilityRarityType { get; }

		string LocalizationKey { get; }

		IReadOnlyList<IPropertyLocalizationKey> PropertyLocalizationKeys { get; }

		string ShortLocalizationKey { get; }

		string EffectLocalizationKey { get; }

		float CustomValue { get; }

		float PowerPoints { get; }

		float Balance { get; }

		bool UseStrength { get; }

		IReadOnlyList<ConfigEnums.AbilityTriggerType> TriggerType { get; }

		int TargetCount { get; }

		ConfigEnums.AbilityTargetType TargetType { get; }

		ConfigEnums.AbilityTargetFilterType TargetFilterType { get; }

		ConfigEnums.AbilityTargetPriorityMode TargetPriorityMode { get; }

		IReadOnlyList<IAbilitiesTargetTags> TargetTags { get; }

		bool CalculateTurnsBeforeGiftCards { get; }

		int Turns { get; }

		int Limit { get; }

		int LimitTriggersPerTurn { get; }

		int LimitPerTurn { get; }

		int TargetLimit { get; }

		int Duration { get; }

		bool RemoveOnDeath { get; }

		float ChanceOfTrigger { get; }

		bool UseAccuracy { get; }

		bool CheckChanceOnTrigger { get; }

		ConfigEnums.AbilityDurationType DurationType { get; }

		float Value { get; }

		bool StaticValue { get; }

		ConfigEnums.AbilityValueType ValueType { get; }

		bool ExtraSuppressCheck { get; }

		bool MirrorToOpposingSide { get; }

		bool IncreaseLimitWithoutTarget { get; }

		ConfigEnums.AbilityEffectQualityType EffectQuality { get; }

		string Name { get; }

		int ID { get; }

		ConfigEnums.AbilityType AbilityType { get; }

		string NameLocKey { get; }

		string ChangedProperty { get; set; }

		float GetValueForCardPropertyType(CardPropertyType type);

		string GetPropertyLocKey(string key);

		BigNumber GetEffectValue(BigNumber strength);
	}
	public interface IAbilitiesTargetTags
	{
		List<string> Tags { get; }
	}
	public interface IAbilitiesWeightTags
	{
		int Weight { get; }

		List<string> Tags { get; }
	}
	public interface IAbilitiesObjects
	{
		int Level { get; }

		int Ascension { get; }

		IReadOnlyList<IConfigAbilityBase> Abilities { get; }

		string ID { get; }
	}
	public interface IConfigAbilityChainDamage
	{
		int MaxBounces { get; }
	}
	public interface IConfigAbilityDestroy
	{
		bool Exile { get; }

		ConfigEnums.CardParticleEffectsType AbilityFxType { get; }
	}
	public interface IConfigAbilityDispel
	{
		IReadOnlyList<IAbilitiesTargetTags> DispelTargetTags { get; }

		bool IsShowFX { get; }
	}
	public interface IConfigAbilityDistribute
	{
		IReadOnlyList<IConfigAbilityBase> Abilities { get; }
	}
	public interface IConfigAbilityIdle
	{
		bool CanAttack { get; }

		bool ShowUI { get; }
	}
	public interface IConfigAbilityModifyAttackPattern
	{
		int AdditionalTargets { get; }
	}
	public interface IConfigAbilityModifyDuration
	{
		IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags { get; }
	}
	public interface IConfigAbilityModifyValue
	{
		IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags { get; }
	}
	public interface IConfigAbilityResist
	{
		IReadOnlyList<IAbilitiesTargetTags> ResistTargetTags { get; }
	}
	public interface IConfigAbilityChargeAltar
	{
		bool IsNegativeValue { get; }
	}
	public interface IConfigAbilityModifyAltarDamage
	{
		bool IsNegativeValue { get; }
	}
	public interface IConfigAbilityHeal
	{
		bool IsSkipMaxHealthCheck { get; }
	}
	public interface IConfigAbilityLimitEffectValue
	{
		IReadOnlyList<IAbilitiesTargetTags> LimitTargetTags { get; }
	}
	public interface IConfigAbilityResurrection
	{
		int ResurrectionTurns { get; }
	}
	public interface IConfigAbilityStatBuff
	{
		ConfigEnums.AbilityStatsType StatsType { get; }
	}
	public interface IConfigAbilityStatDebuff
	{
		ConfigEnums.AbilityStatsType StatsType { get; }
	}
	public interface IConfigAbilityStatEffect
	{
		ConfigEnums.AbilityStatsType StatsType { get; }
	}
	public interface IConfigAbilityTankArmor
	{
		float ArmorChance { get; }
	}
	public interface IConfigAbilitySummoning
	{
		ConfigEnums.AbilitySummonSource SummonSource { get; }

		IConfigCard SummonCard { get; }

		int SummonCount { get; }

		bool OpponentSide { get; }

		bool AllowDeck { get; }

		ConfigEnums.AbilitySkillsInheritSource SkillsInheritSource { get; }
	}
	public interface IConfigAbilityChangeControl
	{
		bool Exchange { get; }

		bool AllowDeck { get; }
	}
	public interface IConfigAbilitySuppress
	{
		IReadOnlyList<IAbilitiesTargetTags> SuppressTargetTags { get; }

		bool IsShowFX { get; }
	}
	public interface IConfigAbilityTransformation
	{
		ConfigEnums.TransformMode TransformInto { get; }

		IConfigCard TransformationCard { get; }

		ConfigEnums.AbilitySkillsInheritSource SkillsInheritSource { get; }

		bool InheritEffects { get; }

		bool InheritDamage { get; }
	}
	public interface IConfigAbilityNone
	{
		bool IsResolveImmediately { get; }
	}
	public interface IConfigAbilityTrigger
	{
		IReadOnlyList<IAbilitiesWeightTags> WeightTags { get; }
	}
	public interface IPropertyLocalizationKey
	{
		CardPropertyType Property { get; }

		string Key { get; }

		string LeftValue { get; }

		string RightValue { get; }
	}
	public interface IConfigCardAbility
	{
		IReadOnlyList<IAbilitiesObjects> Abilities { get; }
	}
	public interface IConfigAdInterstitial
	{
		IConfigAdInterstitialPlace GetPlace(string placeId);
	}
	public interface IConfigAdInterstitialPlace
	{
		string PlaceId { get; }

		bool IsActive { get; }
	}
	public interface IConfigAdRewards
	{
		IReadOnlyList<IConfigAdRewardsBattleRewardCategory> BattleRewardCategories { get; }

		IConfigAdRewardsPlace GetPlace(string placeId);

		IConfigAdRewardsBattleRewardCategory GetCategory(string category);

		IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoots(string placeId, string category);

		bool HasPlace(string placeId);
	}
	public interface IConfigAdRewardsBattleRewardCategory
	{
		string Category { get; }

		int MaxDailyRewards { get; }

		int MaxConsecutiveRewards { get; }

		int Cooldown { get; }

		int SkipCooldown { get; }
	}
	public interface IConfigAdRewardsBattleRewardLoot
	{
		string PlaceId { get; }

		string Category { get; }

		string Tag { get; }

		IDataLootConfig Loot { get; }
	}
	public interface IConfigAdRewardsPlace
	{
		string PlaceId { get; }

		bool IsActive { get; }

		int VideoCount { get; }

		int RewardParam { get; }

		int ExtraParam { get; }
	}
	public interface IAntiCheatConfig
	{
	}
	public interface IAntiCheatIntervalConfig
	{
	}
	public enum AvatarGroupType
	{
		Free,
		BetaTest,
		Subscriptions,
		Other,
		CardSkins
	}
	public interface IAvatarConfig
	{
		int Id { get; }

		DateTime UnlockTime { get; }

		bool IsAvailable(DateTime current);
	}
	public interface IAvatarGroup
	{
		AvatarGroupType GroupType { get; }

		string GroupName { get; }

		IReadOnlyList<IAvatarConfig> AvatarConfigs { get; }

		IReadOnlyList<int> AvatarIds { get; }
	}
	public interface IConfigAvatars
	{
		IReadOnlyList<IAvatarGroup> AvatarGroups { get; }
	}
	public interface IConfigBeta
	{
	}
	public interface IConfigCampaign
	{
		bool OnlyNextVictoryBtn { get; }

		IReadOnlyList<IDataLootStages> Items { get; }

		IReadOnlyList<IConfigCampaignChapter> GetChapters { get; }

		IReadOnlyList<Vector2> GetChaptersPositions { get; }

		IReadOnlyList<ListVector2> GetDotsPositions { get; }

		int Difficulty { get; }

		IConfigCampaignChapter GetChapter(int num);

		IConfigCampaignStage GetStageData(int id, int difficult = -1);

		IConfigCampaignStage GetStage(int episodeNum, int id, int difficult = -1);

		IReadOnlyList<IConfigCampaignStage> GetStages(int difficult = -1);

		int DifficultyByStage(IConfigCampaignStage stage);

		void Init();
	}
	public interface ICampaignStages
	{
		IReadOnlyList<IConfigCampaignStage> GetStages { get; }
	}
	public interface IConfigDungeons : IConfigCampaign
	{
		bool IsDungeonFactionsLocked { get; }

		IReadOnlyList<IDungeonConfig> DungeonsData { get; }

		IReadOnlyList<IDungeonConfig> GetDungeonData { get; }

		new IReadOnlyList<IConfigDungeonChapter> GetChapters { get; }

		new void Init();

		IConfigCampaignStage GetStageData(int id);

		IDungeonConfig GetDungeonDataById(string id);

		IConfigCampaignStage GetStage(int episodeNum, int id);

		IReadOnlyList<IConfigCampaignStage> GetStages();

		new IConfigDungeonChapter GetChapter(int num);
	}
	public interface IConfigCampaignChapter
	{
		bool Complete { get; }

		string Background { get; }

		string ImageID { get; }

		string ChapterBannerID { get; }

		IReadOnlyList<int> GetLevelsID { get; }
	}
	public interface IConfigCampaignStage
	{
		int StageID { get; }

		bool RandomPosition { get; }

		IReadOnlyList<IStageCardsConfig> StageCards { get; }

		float PowerDifferenceExponent { get; }

		int CardsForStars2 { get; }

		int CardsForStars3 { get; }
	}
	public interface IConfigAscension
	{
		float StrengthMultiplier { get; }

		float AccuracyModifier { get; }

		float SpellBlockModifier { get; }

		float CritChanceModifier { get; }

		float CritDamageModifier { get; }

		float AntiCritChanceModifier { get; }

		float AntiCritDamageModifier { get; }
	}
	public interface IConfigCard
	{
		bool Complete { get; }

		string CardName { get; }

		string CardImage { get; }

		string CardImageUrl { get; }

		ConfigEnums.FractionType FractionType { get; }

		ConfigEnums.RarityType RarityType { get; }

		ConfigEnums.CardTypes CardType { get; }

		ConfigEnums.AttackTypes AttackType { get; }

		int AttackTargetCount { get; }

		ConfigEnums.AttackPattern AttackPattern { get; }

		ConfigEnums.CardClassType ClassType { get; }

		int PowerPoints { get; }

		int Strength { get; }

		float StrengthMod { get; }

		float Accuracy { get; }

		float SpellBlock { get; }

		float CriticalChance { get; }

		float CriticalDamage { get; }

		float AntiCriticalChance { get; }

		float AntiCriticalDamage { get; }

		int MaxResurrectionCount { get; }

		string GetLocalizedName { get; }

		IReadOnlyList<string> Tags { get; }

		IReadOnlyList<IAbilitiesObjects> AttackAbility { get; }

		IReadOnlyList<IAbilitiesObjects> PassiveAbility1 { get; }

		IReadOnlyList<IAbilitiesObjects> PassiveAbility2 { get; }

		IReadOnlyList<IAbilitiesObjects> LeaderAbility { get; }

		IReadOnlyList<IConfigAscension> AscensionInfo { get; }

		DateTime UnlockTime { get; }

		string Sources { get; }

		bool IsNew(DateTime currentTime);

		bool IsAvailable(DateTime currentTime);

		IReadOnlyList<IAbilitiesObjects> GetAbilitiesBySlot(ConfigEnums.AbilitySlot slot, IConfig config);

		IAbilitiesObjects GetAbilitiesByLevel(IReadOnlyList<IAbilitiesObjects> abilitiesObjects, int level, int ascension);
	}
	public interface IConfigCards
	{
		IReadOnlyList<IConfigCard> GetCardsConfigs { get; }
	}
	public interface IConfigCardSkin
	{
		string SkinId { get; }

		string CardId { get; }

		string SpriteId { get; }

		int AvatarId { get; }

		DateTime UnlockTime { get; }

		ConfigEnums.RarityType RarityType { get; }

		IReadOnlyList<IConfigCardSkinStatLevel> StatLevels { get; }
	}
	public interface IConfigCardSkins
	{
		IReadOnlyList<IConfigCardSkin> Skins { get; }

		IReadOnlyList<IConfigCardSkinUpgradeLevel> RareUpgradeLevels { get; }

		IReadOnlyList<IConfigCardSkinUpgradeLevel> EpicUpgradeLevels { get; }

		IReadOnlyList<IConfigCardSkinUpgradeLevel> LegendaryUpgradeLevels { get; }

		string RareSkinColorHex { get; }

		string EpicSkinColorHex { get; }

		string LegendarySkinColorHex { get; }

		ConfigEnums.ResourceType ResetResourceType { get; }

		int ResetResourcePrice { get; }

		int ResourceConversionRate { get; }

		bool IsCardSkinsLocked { get; }

		int AvatarSkinUnlockLevel { get; }
	}
	public interface IConfigCardSkinStatLevel
	{
		int Level { get; }

		ConfigEnums.AbilityStatsType PrimaryStatType { get; }

		float PrimaryStatValue { get; }

		ConfigEnums.AbilityStatsType BonusStatType { get; }

		float BonusStatValue { get; }
	}
	public interface IConfigCardSkinUpgradeLevel
	{
		int Level { get; }

		int Price { get; }

		ConfigEnums.ResourceType ResourceType { get; }
	}
	public interface ICodeContainerJint
	{
		string Code { get; }
	}
	public interface IConfigCompensation
	{
		string LetterId { get; }

		DateTime? StartDate { get; }

		DateTime? EndDate { get; }

		IConfigCompensationGlobal GlobalCompensation { get; }

		IReadOnlyList<IConfigCompensationCard> CardCompensations { get; }

		IReadOnlyList<IConfigCompensationSetBonus> SetBonusCompensations { get; }

		IReadOnlyList<IConfigCompensationArtifact> ArtifactCompensations { get; }
	}
	public interface IConfigCompensationArtifact : IConfigCompensationBase
	{
		string SetId { get; }

		int CountForCompensation { get; }

		bool IsEquipped { get; }
	}
	public interface IConfigCompensationBase
	{
		IReadOnlyList<IDataLootConfig> Loot { get; }

		float Ltv { get; }
	}
	public interface IConfigCompensationCard : IConfigCompensationBase
	{
		string CardId { get; }

		IReadOnlyList<IConfigCompensationCardSkill> SkillCompensations { get; }
	}
	public interface IConfigCompensationCardSkill : IConfigCompensationBase
	{
		ConfigEnums.AbilitySlot SkillSlot { get; }

		bool ResetSkill { get; }
	}
	public interface IConfigCompensationGlobal : IConfigCompensationBase
	{
		int MinRank { get; }
	}
	public interface IConfigCompensations
	{
		IReadOnlyList<IConfigCompensation> Compensations { get; }
	}
	public interface IConfigCompensationSetBonus : IConfigCompensationBase
	{
		string SetId { get; }
	}
	public interface IConfigConverter
	{
		string ShardFoodCategory { get; }

		IReadOnlyList<ObscuredInt> RarityToSunShardsAmounts { get; }

		IReadOnlyList<ObscuredInt> RarityToSunShardsPrices { get; }

		IReadOnlyList<IConfigConverterItem> Items { get; }
	}
	public interface IConfigConverterItem
	{
		string Id { get; }

		string Category { get; }

		ConfigEnums.ResourceType InputResource { get; }

		int InputAmount { get; }

		ConfigEnums.ResourceType OutputResource { get; }

		int OutputAmount { get; }
	}
	public interface IAdConfig
	{
		int AfterBattleButtonsDelayMilliseconds { get; }

		int RedealHideAutoplayDelayMilliseconds { get; }

		int AdResurrectAutoplayDelayMilliseconds { get; }

		float AdResurrectMaxCardPowerRatio { get; }
	}
	public interface IArenaPresetConfig
	{
		int PresetBattlesCount { get; }

		IReadOnlyList<string> PresetDecksJson { get; }
	}
	public interface IConfigFightAnimationData
	{
		float SpeedForward_M { get; }

		float SpeedBack_M { get; }

		float ScaleForward_M { get; }

		float ScaleBack_M { get; }

		Ease EaseForward_M { get; }

		Ease EaseBack_M { get; }

		float Speed_R { get; }

		Ease Ease_R { get; }

		float Scale_R { get; }

		float ScaleTimeForward_R { get; }

		float ScaleTimeBack_R { get; }

		float ScaleDelay_R { get; }

		float ScaleTarget { get; }

		float ScaleTimeTarget { get; }

		float ShakeTimeTarget { get; }

		float ShakePowerTarget { get; }

		int ShakeVibrateTarget { get; }

		float ShakeDurationUI { get; }

		float ShakeStrengthUI { get; }

		int ShakeVibrateUI { get; }

		float GuildBossShakeDurationUI { get; }

		float GuildBossShakeStrengthUI { get; }

		int GuildBossShakeVibrateUI { get; }

		float GuildBossShakeRandomnessUI { get; }
	}
	public interface IConfigActivityRewards
	{
		IReadOnlyList<IActivityRewardConfig> Rewards { get; }
	}
	public interface IConfigAI
	{
		IDataAI GetDataAI(ConfigEnums.GameMode mode, bool isBot, string dungeonId = "");

		IDataAI CreateDataAI(ConfigEnums.AIMode mode, float difficulty, float perfectChance, float errorChance);
	}
	public interface IConfigDailyEvents
	{
		int TowerFirstConst { get; }

		int TowerSecondConst { get; }

		IReadOnlyList<IUnitsBucket> TowerBuckets { get; }

		IReadOnlyList<IEventTowerFloor> TowerFloors { get; }

		IReadOnlyList<IEventTowerCheckPoint> TowerCheckPoints { get; }

		IEventTowerFloor TowerLastFloorEndless { get; }
	}
	public interface IConfigDailyRewards
	{
		int LineDays { get; }

		int BlockDays { get; }

		IReadOnlyList<IDataLoot> Rewards { get; }
	}
	public interface IConfigData
	{
		IReadOnlyList<IDataPlayerRank> RanksData { get; }

		IReadOnlyList<IDataDeckDefault> DefaultDeck { get; }

		IReadOnlyList<IDataResource> ResourceData { get; }

		int DefaultLevelOpen { get; }

		IReadOnlyList<string> DefaultCardIds { get; }

		int GetExpToRank(int rank);

		int GetExpSumToRank(int rank);

		int ClampExpToRank(int exp, out int reachedRank);

		int GetRank(int rank, int exp);

		int GetResourceStartValue(ConfigEnums.ResourceType type);

		IInAppProductsConfig CreateInAppProductsConfig();

		bool IsExternalShopAvailable(string productId, out IDataLootConfig bonus);
	}
	public interface IConfigDataSegments
	{
		IReadOnlyList<IDataSegment> Segments { get; }
	}
	public interface IDataSegment
	{
		string ID { get; }

		IReadOnlyList<IDataSegmentConditionsGroup> Groups { get; }

		IReadOnlyList<ISegmentAction> OnSegmetnEnterActions { get; }

		IReadOnlyList<ISegmentAction> OnSegmetnLeftActions { get; }

		bool IsPaymentSegment { get; }
	}
	public interface IDataSegmentConditionsGroup
	{
		IReadOnlyList<IDataSegmentCondition> Conditionsions { get; }
	}
	public interface IDataSegmentCondition
	{
		string Statistic { get; }

		ConfigEnums.ConditionCompare Operation { get; }

		string Value { get; }
	}
	public enum ESegmentActionType
	{
		ScheduleStatisticReset,
		AddOfferWeightModifier,
		RemoveOfferWeightModifier,
		ScheduleOffer,
		CancelScheduledOffer,
		RemoveOffer,
		ScheduleStatisticAdd,
		ScheduleStatisticSet,
		ClearRemoveOffer,
		BlockOfferGroup,
		CancelBlockOfferGroup,
		ScheduleAllOffers
	}
	public interface ISegmentAction
	{
		ESegmentActionType ActionType { get; }

		string ModifierID { get; }

		string OfferName { get; }

		float WeightModifier { get; }

		int Delay { get; }

		string TriggerID { get; }

		string Statistic { get; }

		int StatisticValue { get; }

		string OfferGroup { get; }
	}
	public interface IConfigFusion
	{
		IReadOnlyList<IConfigFuseCard> ConfigFuseCards { get; }

		IConfigFuseCard Get(string id);

		IReadOnlyList<IConfigFuseCard> GetAllMainFuses();

		IReadOnlyList<IConfigFuseCard> GetSubFuses(string id);

		bool HaseFuseWithId(string id);

		IConfigFuseResources GetResources(string fuseId, int slotIndex);
	}
	public interface IConfigGameData
	{
		IConfigFightAnimationData FightAnimationDataConfig { get; }

		IAdConfig AdConfig { get; }

		IArenaPresetConfig ArenaPresetConfig { get; }
	}
	public interface IConfigGodsUpgrade
	{
		int GetStrength(string cardName, int rank, int level);

		int GetAbilityLevel(string cardName, int rank, ConfigEnums.AbilitySlot slot);

		int GetPromotePrice(int rank);

		int GetPromoteReward(int rank);

		int GetLevelUpPrice(int level);

		int GetLevelUpReward(int rank);

		float GetGlobalStrengthMultipl(int level);

		IEnumerable<int> GetAbilityRanks(string cardName, ConfigEnums.AbilitySlot slot);
	}
	public interface IConfigLoot
	{
		IReadOnlyList<IGameItemGroup> Groups { get; }

		IGameItemGroup GetGroup(string groupId);
	}
	public interface IConfigLoreViewRewards
	{
		ILoreViewRewardConfig GetRewardAtRank(int rank);
	}
	public interface IConfigMain
	{
		int DeckSyncDelay { get; }

		bool ActiveOnPay { get; }

		bool ActiveOnLink { get; }

		bool ActiveOnArena { get; }

		IReadOnlyList<string> Units { get; }

		IReadOnlyList<ConfigEnums.ResourceType> PossibleLootArena { get; }

		IReadOnlyList<ConfigEnums.ResourceType> PossibleLootDungeons { get; }

		IReadOnlyList<string> PossibleLootDungeonsCustom { get; }

		IReadOnlyList<string> PossibleLootTowerCustom { get; }

		bool UseLegacyGetProfileLogic { get; }

		int ChangeNamePrice { get; }

		int MinNameCharacters { get; }

		int MaxNameCharacters { get; }

		int MaxStaminaArena { get; }

		int RegenerationSkipTicketsCount { get; }

		float XPBoostProc { get; }

		int StartCoins { get; }

		int SkipCraftGems { get; }

		float TowerCloseDelay { get; }

		float TowerSkipDelay { get; }

		float MaxDynamicPowerShift { get; }

		float StrengthMultiplier { get; }

		float StrengthMultiplierEpic { get; }

		float StrengthMultiplierLegendary { get; }

		bool StaminaCanOverflow { get; }

		int StaminaRegenBaseValue { get; }

		int StaminaArenaRegenBaseValue { get; }

		int FreeCommonChipRegenBaseValue { get; }

		int TowerStaminaRegenBaseValue { get; }

		int ArenaFreeRefreshBaseValue { get; }

		int FortuneSpinRefreshBaseValue { get; }

		int MaxUnitsSlots { get; }

		int MaxHeroesSlots { get; }

		int AutoplayAvailableStartChapter { get; }

		int ActiveDaysHistoryLength { get; }

		float ModifierA { get; }

		float ModifierB { get; }

		float ModifierC { get; }

		float EvolutionRatio { get; }

		string SupportMail { get; }

		string SubjectMail { get; }

		IDataPrice TowerPriceData { get; }

		Color MissionOpenColor { get; }

		Color MissionCompleteColor { get; }

		Color MissionPreview { get; }

		IReadOnlyList<Color> RarityColors { get; }

		ConfigEnums.CardInfoPage CodexWindow { get; }

		ConfigEnums.CardInfoPage SummonWindow { get; }

		ConfigEnums.CardInfoPage LiveOpsRewardWindow { get; }

		ConfigEnums.CardInfoPage OfferWindow { get; }

		ConfigEnums.CardInfoPage FragmentWindow { get; }

		ConfigEnums.CardInfoPage PossibleLoot { get; }

		ConfigEnums.CardInfoPage ReceivedLoot { get; }

		ConfigEnums.CardInfoPage SummonResult { get; }

		ConfigEnums.CardInfoPage GuildWindow { get; }

		int MaxDungeonsAllEnergy { get; }

		int MaxDungeonsFactionEnergy { get; }

		IDataRedirect RedirectData(ConfigEnums.RedirectZone zone);

		Color GetColor(ConfigEnums.ColorType colorType);

		Color GetSkillColor(ConfigEnums.AbilityRarityType abilityRarityType);

		DateTime GetGroupUpdateTime(string tag);
	}
	public interface IConfigMarket
	{
		int GetRefreshPrice { get; }

		int GetRefreshTimeMinutes { get; }

		IReadOnlyList<IConfigMarketSlot> MarketSlotsConfigs { get; }

		IReadOnlyList<IConfigMarketGeneration> MarketGenerationConfigs { get; }

		IReadOnlyList<IConfigMarketPriceSelector> PriceSelectorConfigs { get; }

		IConfigMarketGeneration GetGenerationMinMaxSlot(int slot, Dictionary<string, int> generatedLoot, IReadOnlyDictionary<string, int> buyCap);

		int GetPrice(string priceSelector);
	}
	public interface IConfigOffersData
	{
		int PopUpShowCooldownMinutes { get; }

		int XpBoostPopupShowCooldownMinutes { get; }

		int ShowFirstPopUps { get; }

		int ShowSecondPopUps { get; }

		int ShowAfterPopUps { get; }

		int ShowMainMenuOffers { get; }

		int ShowGuildLobbyOffers { get; }

		IReadOnlyList<IOfferConfig> OffersItemsConfigs { get; }

		bool IsConfig(string id);

		bool IsConfigFromTriggerId(string triggerId);

		IOfferConfig GetConfig(string id);

		IOfferConfig GetConfigByProductId(string id);

		IReadOnlyList<IOfferConfig> GetEventOffers();

		string GetOfferIdByProductId(string productId);

		void Initialize();
	}
	public interface IConfigArenaLeagueDp
	{
		DataTypes.Leagues League { get; }

		int[] DeckPower { get; }

		int[] Cups { get; }

		int DailyLossesCount { get; }
	}
	public interface IConfigArenaLeague
	{
		DataTypes.Leagues League { get; }

		int Cups { get; }

		int PlayerSpeed { get; }

		int PlayerShift { get; }

		int PlayerCurveMultiplier { get; }

		int MinRatingChange { get; }

		float WinMult { get; }

		int DeckBonus { get; }

		int EnemiesCount { get; }

		int RankSearchStep { get; }

		IReadOnlyList<IDataLootConfig> RewardWin { get; }

		string MissionPrefix { get; }

		string LootPackageRanking { get; }

		string LootPackageTop100 { get; }

		string NameKey { get; }

		float MinRatingIncrementHard { get; }

		float MaxRatingIncrementHard { get; }

		float MinDPIncrementHard { get; }

		float MaxDPIncrementHard { get; }

		float RatingStepHard { get; }

		float DPStepHard { get; }

		float MinRatingIncrementMedium { get; }

		float MaxRatingIncrementMedium { get; }

		float MinDPMedium { get; }

		float MaxDPMedium { get; }

		float RatingStepMedium { get; }

		float DPStepMedium { get; }

		float MinRatingDecrementEasy { get; }

		float MaxRatingDecrementEasy { get; }

		float MinDPEasy { get; }

		float MaxDPEasy { get; }

		float RatingStepEasy { get; }

		float DPStepEasy { get; }
	}
	public interface IConfigPVP
	{
		float MinPowerMultiplier { get; }

		float MaxPowerMultiplier { get; }

		float LowerShiftLimit { get; }

		float UpperShiftLimit { get; }

		int EnemyIdsBufferCount { get; }

		int RatingBottomLine { get; }

		IReadOnlyList<int> LeaguePoints { get; }

		IReadOnlyList<IConfigArenaLeague> Leagues { get; }

		IReadOnlyList<IConfigArenaLeagueDp> ArenaLeagueDps { get; }

		IReadOnlyList<int> LeaguesLevel { get; }

		IReadOnlyList<double> LeaguesPower { get; }

		IReadOnlyList<string> UserNames { get; }

		IReadOnlyList<int> LeaguesRating { get; }

		IReadOnlyList<IPVPFakeCardRarities> FakeCardRarities { get; }

		IReadOnlyList<string> FakeSets { get; }

		float FakeLevelRandomFactor { get; }

		int FakeEquipmentLevelValue { get; }

		float FakeEquipmentLevelFactor { get; }

		float FakeEquipmentRarityFactor { get; }

		float FakeEquipmentRankFactor { get; }

		IDataLoots LeaguesLoot { get; }

		int StartCups { get; }

		int DurationRanking { get; }

		int RefreshHistoryCount { get; }

		int RefreshCost { get; }

		int LeagueLastCount { get; }

		int DailyLossesCount { get; }

		int MaxLogsCount { get; }

		float GenerateBotBasePower { get; }

		float GenerateBotTransitionValue { get; }

		float FirstMult { get; }

		float SecondMult { get; }

		int ArenaRankingUpdateHours { get; }

		float EnemiesRefreshDelay { get; }

		bool SeparateRanking { get; }

		int SeparateRankingSeconds { get; }

		string MatchmakingStart { get; }

		int MatchmakingCount { get; }

		IConfigArenaLeague GetLeague(DataTypes.Leagues league);

		string GetArenaSeasonChest(DataTypes.Leagues league);

		DataTypes.Leagues GetLeague(int cups);
	}
	public interface IConfigRankLocks
	{
		IRankLock[] Locks { get; }

		DateTime NewbieUnlockDate { get; }

		bool IsDeepLinkingEnabled { get; }

		IRankLock Get(ConfigEnums.LockFeature feature);
	}
	public enum LockMode
	{
		Unknown,
		Rank,
		Stage
	}
	public interface IRankLock
	{
		ConfigEnums.LockFeature LockFeature { get; }

		int Rank { get; }

		int Stage { get; }

		int VisibleRank { get; }

		int VisibleStage { get; }

		LockMode Mode { get; set; }

		bool IsShowWindow { get; }

		bool IsShowAtRankUpWindow { get; }

		bool IsCheckBanned { get; }

		string Image { get; }

		string Label { get; }

		string Description { get; }

		string PopUpTag { get; }
	}
	public interface IConfigShopPacks
	{
		IReadOnlyCollection<IConfigShop> AllShops { get; }

		IEnumerable<IConfigShopPack> GetPacks(string shopId = null);

		IConfigShopPack Get(string id);

		IConfigShop GetShop(string id);

		string GetIdForProductId(string productId);

		IConfigShop GetShopByPackId(string shopPackId);
	}
	public interface IConfigSummon
	{
		IReadOnlyList<IDataSummonPanelConfig> SummonPanelConfigs { get; }

		IReadOnlyList<IDataSummonPanel> SummonPanels { get; }

		void InitSummonPanelConfigs(IDataSummonPanel summonPanel, IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards);

		IDataSummonEvent GetSummonEvent(string id);

		IEnumerable<ConfigEnums.SummonRarityType> GetGuaranteedSummonRarity(string summonType);
	}
	public interface IConfigCardUpgrade
	{
		IReadOnlyList<int> CardMaxLevel { get; }

		IReadOnlyList<ILevelExpList> CardLevelExp { get; }

		IReadOnlyList<int> LevelUpSacrificeExp { get; }

		IReadOnlyList<float> LevelUpSacrificeExpMultByLevel { get; }

		IReadOnlyList<IAscensionPrice> AscensionPrices { get; }

		IReadOnlyList<ISoulCraftPrice> SoulCraftPrices { get; }

		int GetBrewIndex { get; }

		IReadOnlyList<ObscuredInt> LevelUpSacrificePrices { get; }

		IReadOnlyList<ObscuredInt> EvolveSacrificePrices { get; }

		IReadOnlyList<ObscuredInt> AbilityUpgradeSacrificePrices { get; }

		int CardBaseMaxLevel(IConfigTownHallCardLevelsCap capConfig);

		int GetCardMaxLevel(int rank, ConfigEnums.RarityType rarityType, IConfigTownHallCardLevelsCap capConfig);

		int GetCardLevelExp(int level, int rank);

		void GetCardLevelByExp(int exp, int rank, int maxLevel, out int level, out int excessExp);

		void GetCardLevelByExpClampToMaxLevel(int exp, int rank, int maxLevel, ConfigEnums.RarityType rarityType, IConfigTownHallCardLevelsCap capConfig, out int level, out int excessExp);

		int GetEvolveClassPointsBonus(ConfigEnums.RarityType rarityType, int rank);
	}
	public interface ILevelExpList
	{
		IReadOnlyList<int> Values { get; }
	}
	public interface IAscensionPrice
	{
		ConfigEnums.AttackTypes AttackType { get; }

		bool IsHero { get; }

		ConfigEnums.RarityType Rarity { get; }

		int Ascension { get; }

		IReadOnlyList<IResourcePrice> PriceItems { get; }
	}
	public interface ISoulCraftPrice
	{
		ConfigEnums.ResourceType TargetResourceType { get; }

		int Price { get; }
	}
	public interface IEvolveClassPointsBonus
	{
		ConfigEnums.RarityType RarityType { get; }

		int GetBonus(int rank);
	}
	public interface IInAppPrices
	{
		string Id { get; }

		float Price { get; }
	}
	public interface IInAppProductsConfig : IConfigServer
	{
		IReadOnlyList<IInAppPrices> InAppPricesList { get; }

		IEnumerable<string> SubscriptionProductsId { get; }

		bool IsSubscriptionProduct(string productId);
	}
	public interface ILootPackages
	{
		IReadOnlyList<ILootPackage> LootPackageConfigs { get; }

		ILootPackage Get(string id);
	}
	public interface IConfigDecks
	{
		bool IsGodDeckFull { get; }
	}
	public interface IConfigDungeonChapter : IConfigCampaignChapter
	{
		string Id { get; }

		string MapIconId { get; }

		Color MapIconColor { get; }

		string HubId { get; }

		IReadOnlyList<string> CardTags { get; }

		ConfigEnums.ResourceType Energy { get; }
	}
	public interface IConfigEquipment
	{
		IConfigsSetEquipment SetEquipmentConfig { get; }

		IConfigEquipmentPrimaryStatGeneration EquipmentPrimaryStatGenerationConfig { get; }

		IConfigEquipmentSecondaryStatGeneration EquipmentSecondaryStatGenerationConfigs { get; }

		IConfigItemGenerationDefinitions ItemGenerationDefinitionsConfig { get; }

		IConfigItemGenerationWeights ItemGenerationWeights { get; }

		IConfigEquipmentTable EquipmentTableConfig { get; }

		int MaxSlots { get; }

		IReadOnlyList<string> NotStackTags { get; }

		IReadOnlyList<string> NotHeroTags { get; }

		IReadOnlyList<int> UpgradeOptionsLockByRank { get; }

		IEquipmentRarityConfig GetRarityConfig(EquipmentRarity rarity);

		IConfigEquipmentLockSlot GetLockSlotInfo(EquipmentSlot slot);
	}
	public interface IConfigEquipmentPrimaryStatGeneration
	{
		float GetValue(int rank, int level, EquipmentSlot slot, EquipmentAttributeType attributeType);
	}
	public interface IConfigEquipmentSecondaryStatGeneration
	{
		float GetValue(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, int attributeLevel, IGameRandom random);

		int GetLevel(EquipmentRarity rarity, int level, int index, EquipmentSlot slot);
	}
	public interface IConfigEquipmentTable
	{
		int GetSellPrice(IDataModelEquipment equipment);

		int GetBuyPrice(IDataModelEquipment equipment);

		int GetPriceLevelUp(IDataModelEquipment equipment);

		int GetRandomWeightsValue(int level, IGameRandom random);

		int GetAttributeLevelByRarity(EquipmentRarity rarity, int number);
	}
	public interface IConfigItemGenerationDefinitions
	{
		IReadOnlyList<IConfigItemGenerationDefinition> ItemGenerationDefinitionConfig { get; }

		IConfigItemGenerationDefinition Get(string id);
	}
	public interface IConfigItemGenerationWeights
	{
		IReadOnlyList<IConfigItemGenerationWeight> ItemGenerationWeight { get; }

		IReadOnlyList<IConfigItemGenerationWeight> Get(string id, ConfigEnums.WeightItemType type);
	}
	public interface IConfigRandomMultiplier
	{
		EquipmentAttributeType AttributeType { get; }

		float Min { get; }

		float Max { get; }
	}
	public interface IConfigSetEquipmentAutoEquipTag
	{
		string Tag { get; }

		float Weight { get; }
	}
	public interface IConfigSetEquipment
	{
		string Id { get; }

		string IconName { get; }

		string TextIconName { get; }

		Color IconColor { get; }

		ConfigEnums.FractionType Fraction { get; }

		string NameLocKey { get; }

		string DescriptionLocKey { get; }

		int CountToBonus { get; }

		IReadOnlyList<IConfigEquipmentEffect> Effects { get; }

		IReadOnlyList<IConfigAbilityBase> Abilities { get; }

		float AutoEquipWeight { get; }

		IReadOnlyList<IConfigSetEquipmentAutoEquipTag> AutoEquipTags { get; }

		IReadOnlyList<IConfigEquipmentElement> EquipmentElement { get; }

		IConfigEquipmentElement GetEquipmentElementConfig(EquipmentSlot slot);
	}
	public interface IConfigsSetEquipment
	{
		IReadOnlyList<IConfigSetEquipment> SetEquipmentConfigs { get; }

		IConfigSetEquipment Get(string setId);
	}
	public interface IConfigFoil
	{
		ConfigEnums.ResourceType EssenceResourceType { get; }

		string EssenceShopPackCategory { get; }

		IReadOnlyList<IConfigFoilLevel> ConfigFoilLevels { get; }

		int MaxFoilLevel { get; }

		IConfigFoilLevel GetFoilLevelConfigByLevel(int foilLevel);

		bool IsMaxFoilLevel(int foilLevel);

		int CalculateReturnEssenceAmount(ConfigEnums.RarityType rarityType, int foilLevel);
	}
	public interface IConfigFoilLevel
	{
		int FoilLevel { get; }

		float Power { get; }

		float CriticalChance { get; }

		float CriticalDamage { get; }

		int GetFoilLevelPrice(ConfigEnums.RarityType rarityType);
	}
	public interface IFragmentSummonCardConfig
	{
		string CardId { get; }

		int Rank { get; }

		int ShardPrice { get; }

		string ShardSources { get; }

		bool IsEmptyShardSources { get; }

		int Limit { get; }

		int InRarityPool { get; }

		int Tradable { get; }
	}
	public interface IFragmentSummonConfig
	{
		IReadOnlyList<IFragmentSummonCardConfig> FragmentSummon { get; }

		IReadOnlyList<int> RanksList { get; }

		string UniversalShardSources { get; }

		IFragmentSummonCardConfig Get(string cardId);
	}
	public interface IConfigEnemyGods
	{
		IReadOnlyList<IStageCardsConfig> EnemyCards { get; }
	}
	public interface IConfigGods
	{
		IReadOnlyList<IConfigEnemyGods> EnemyGods { get; }

		IReadOnlyList<IFragmentSummonCardConfig> Fragments { get; }

		IConfigAbilityBase OutAbility { get; }

		bool IsTestFight { get; }

		bool IsPreviewInfoButton { get; }
	}
	public interface IConfigGodsSummon
	{
		IConfigGodsSummonMain Main { get; }

		IReadOnlyList<IConfigGodsSummonDropType> DropTypes { get; }

		IReadOnlyList<IConfigGodsSummonItem> ExistItems { get; }

		IReadOnlyList<IConfigGodsSummonItem> NotExistItems { get; }

		IConfigGodsSummonItem GetRandomItem(IReadOnlyList<IConfigGodsSummonItem> items, IReadOnlyList<string> topPowerIds, IGameRandom gameRandom);

		int GetRandomAmountFromItem(IConfigGodsSummonItem item, IGameRandom gameRandom);

		IReadOnlyList<(int, float)> GetWeightsRate(IReadOnlyList<IConfigGodsSummonWeight> weights);
	}
	public interface IConfigGodsSummonDropType
	{
		ConfigEnums.CardTypes Type { get; }

		int TopX { get; }

		int DropWeight { get; }

		IReadOnlyList<IConfigGodsSummonWeight> Weights { get; }
	}
	public interface IConfigGodsSummonItem
	{
		string Id { get; }

		int DropWeight { get; }

		IReadOnlyList<IConfigGodsSummonWeight> Weights { get; }
	}
	public interface IConfigGodsSummonMain
	{
		float TopDropFactor { get; }

		int OverheadExp { get; }

		int GemPrice1 { get; }

		int GemPrice10 { get; }
	}
	public interface IConfigGodsSummonWeight
	{
		int Amount { get; }

		int Weight { get; }
	}
	public interface IConfigGuildBoss
	{
		ConfigEnums.GuildBossType BossType { get; }

		string BigIcon { get; }

		string Banner { get; }

		string Back { get; }

		IReadOnlyList<IConfigGuildBossDifficulty> Difficulties { get; }

		DateTime StartTime { get; }

		int ActiveMinutes { get; }

		int DisableMinutes { get; }

		string NameLocKey { get; }

		string DescriptionLocKey { get; }

		IConfigGuildBossDifficulty GetGuildBossDifficulty(ConfigEnums.GuildBossDifficulty guildBossDifficulty);
	}
	public interface IConfigGuildBossCard
	{
		IStageCardsConfig Card { get; }

		int Weight { get; }

		int Limit { get; }
	}
	public interface IConfigGuildBossDifficulty
	{
		IStageCardsConfig BossCard { get; }

		ConfigEnums.GuildBossDifficulty Difficulty { get; }

		int BossHp { get; }

		string CardPoolTag { get; }

		Color Color { get; }

		IReadOnlyList<IConfigGuildBossCard> Cards { get; }

		IConfigGuildBossReward Reward { get; }

		IConfigGuildBossCard GetRandomCard(IReadOnlyList<string> cardNames);
	}
	public interface IConfigGuildBosses
	{
		IReadOnlyList<IConfigGuildBoss> GuildBosses { get; }

		int EnergyCost { get; }

		int EnergyCup { get; }

		int EnergyRegenBaseValue { get; }

		IConfigGuildBoss GetGuildBoss(ConfigEnums.GuildBossType guildBossType);

		IDataCardUpgradeAfterBattleConfig GetUpgradeAfterBattle(ConfigEnums.GuildBossDifficulty difficulty);
	}
	public interface IConfigGuildBossReward
	{
		int ScoreMin { get; }

		string ChestMin { get; }

		int ScoreNormal { get; }

		string ChestNormal { get; }

		int ScoreGood { get; }

		string ChestGood { get; }

		int ScoreMax { get; }

		string ChestMax { get; }

		IReadOnlyList<int> Scores { get; }

		IReadOnlyList<string> Chests { get; }

		string GetChest(long score);
	}
	public interface IConfigGuildWar
	{
		IConfigGuildWarMain Main { get; }

		IReadOnlyList<IConfigGuildWarLeague> Leagues { get; }

		IReadOnlyList<IConfigGuildWarReward> Rewards { get; }

		IReadOnlyList<IConfigGuildWarMapLocation> Locations { get; }

		Color WinColor { get; }

		Color LossColor { get; }

		Color DrawColor { get; }

		string WinColorHex { get; }

		string LossColorHex { get; }

		int TotalDaysInSeason { get; }

		int MaxSeasonsCount { get; }

		int MinDaysForSeasonReward { get; }

		int EnergyCost { get; }

		int MvpPlacesCount { get; }

		bool IsForceTwoDecks { get; }

		bool IsLockPreviousWeekTab { get; }

		int MaxAttacksCount { get; }

		string GetLeagueSpriteName(ConfigEnums.GuildWarLeague league);

		IReadOnlyList<IDataLootConfig> GetGuildDailyLootConfig(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType);

		IReadOnlyList<IDataLootConfig> GetGuildDailyMvpLootConfig(ConfigEnums.GuildWarLeague league, bool isAttack, int position);

		IReadOnlyList<IConfigGuildWarReward> GetGuildWeeklyRewardConfig(ConfigEnums.GuildWarLeague league);

		IReadOnlyList<IDataLootConfig> GetGuildWeeklyLootConfig(ConfigEnums.GuildWarLeague league, int position);

		IConfigGuildWarLeague GetLeagueConfig(ConfigEnums.GuildWarLeague league);

		IReadOnlyList<IConfigGuildWarReward> GetMvpRewardConfig(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType);

		IConfigGuildWarMapLocation GetMapLocation(ConfigEnums.GuildWarPosition position);
	}
	public interface IConfigGuildWarLeague
	{
		ConfigEnums.GuildWarLeague League { get; }

		int GuildCount { get; }

		int PromotionCount { get; }

		int DemotionCount { get; }

		int PointsMultiplier { get; }
	}
	public interface IConfigGuildWarMain
	{
		DateTime WarCycleTime { get; }

		DateTime WarStartTime { get; }

		DateTime WarEndTime { get; }

		DateTime LeaderboardUpdateTime { get; }

		DateTime DailyRewardUpdateTime { get; }

		int Champions { get; }

		int MinChampsForWar { get; }

		int AttackCooldown { get; }

		int SlotPoints { get; }
	}
	public interface IConfigGuildWarMapLocation
	{
		ConfigEnums.GuildWarPosition Position { get; }

		int CaptureBonus { get; }

		int DefenseSlots { get; }

		bool IsGods { get; }

		IReadOnlyList<IReadOnlyList<ConfigEnums.GuildWarPosition>> Prerequisites { get; }
	}
	public interface IConfigGuildWarReward
	{
		ConfigEnums.GuildWarReward Reward { get; }

		ConfigEnums.GuildWarLeague League { get; }

		int MinPosition { get; }

		int MaxPosition { get; }

		IReadOnlyList<IDataLootConfig> Loot { get; }
	}
	public interface IConfigGuildDonation
	{
		int LimitChapter { get; }

		int RequestLimit { get; }

		int DonationLimit { get; }

		IReadOnlyList<IDataLootConfig> Loot { get; }
	}
	public interface IConfigGuildDonationLimits
	{
		int GetDonationHelpLimit(ConfigEnums.RarityType rarityType, int campaingChapter);

		int GetDonationRequestLimit(ConfigEnums.RarityType rarityType, int campaingChapter);

		IReadOnlyList<IDataLootConfig> GetDonationLoot(ConfigEnums.RarityType rarityType, int campaingChapter);
	}
	public interface IConfigGuildLevel
	{
		IReadOnlyList<IConfigGuildLevelData> ConfigGuildLevelDatas { get; }

		int GetGuildLevel(int currentExp);

		int GetCurrentLevelExp(int currentLevel);

		bool IsMaxGuildLevel(int currentLevel);

		int GetNextLevelExp(int currentLevel);

		int GetMaxExp();
	}
	public interface IConfigGuildLevelData
	{
		int GuildLevel { get; }

		int Exp { get; }

		IReadOnlyList<IDataLootConfig> Rewards { get; }
	}
	public interface IConfigGuilds
	{
		int MaxGuildMembers { get; }

		int CreateGuildCostGem { get; }

		int IconBackCount { get; }

		int IconFrontCount { get; }

		int NameMaxCharacters { get; }

		int NameMinCharacters { get; }

		int ChangeGuildNamePrice { get; }

		int DescriptionMaxCharacters { get; }

		int JoinMessageMaxCharacters { get; }

		int AnnouncementMaxCharacters { get; }

		int ChatMaxCharacters { get; }

		int AnnouncementCooldown { get; }

		int JoinRejectBanDuration { get; }

		int KillBanDuration { get; }

		int ChatMessageLimit { get; }

		int GuildSearchLimit { get; }

		int GuildEditDelay { get; }

		int JoinRequestTimeout { get; }

		int FragmentsHelpRequestCooldown { get; }

		int FragmentsHelpSpeedUpPrice { get; }

		ConfigEnums.ResourceType FragmentsHelpSpeedUpResourceType { get; }

		int FragmentsHelpRequestTimeout { get; }

		int FragmentsHelpRequestTimeoutMilliseconds { get; }

		TimeSpan LegendarySundayStartTime { get; }

		TimeSpan LegendarySundayEndTime { get; }

		DayOfWeek LegendarySundayStartDay { get; }

		DayOfWeek LegendarySundayEndDay { get; }

		IConfigGuildLevel ConfigGuildLevel { get; }

		IConfigGuildShop ConfigGuildShop { get; }

		IConfigGuildDonationLimits ConfigGuildDonationLimits { get; }

		IConfigGuildBosses GuildBosses { get; }

		IConfigGuildWar ConfigGuildWarDefault { get; }

		bool CheckRoleAction(GuildRole role, ConfigEnums.GuildRoleAction roleAction);

		bool IsLegendarySundayDay(DayOfWeek currentDay);

		IConfigGuildWar GetConfigGuildWar(string shard);

		bool IsGuildWarShardDisable(string shard);
	}
	public interface IConfigGuildShop
	{
		IReadOnlyList<IConfigGuildShopSlot> ShopSlots { get; }

		int GetShopSlotsCountByLevel(int guildLevel);
	}
	public interface IConfigGuildShopSlot
	{
		string SlotId { get; }

		int GuildLevel { get; }

		int Limit { get; }

		int Price { get; }

		ConfigEnums.ResourceType PayResourceType { get; }

		bool IsFree { get; }

		int FreeSlotCooldown { get; }

		IDataLootConfig LootConfig { get; }

		Color GlowColor { get; }

		bool IsHighlight { get; }

		int PositionOrder { get; }
	}
	public interface IConfigGlobal
	{
		bool Complete { get; }

		IConfigMain Main { get; }

		IConfigData Data { get; }

		IConfigTags ConfigTags { get; }

		IConfigTribes ConfigTribes { get; }

		IConfigAI AI { get; }

		IConfigDailyRewards DailyRewards { get; }

		IConfigActivityRewards ActivityRewards { get; }

		IConfigDailyEvents DailyEvents { get; }

		IConfigLoot Loot { get; }

		IConfigOffersData OffersData { get; }

		IConfigPVP PVP { get; }

		IConfigShopPacks ShopPacks { get; }

		IConfigSummon Summon { get; }

		IConfigCardUpgrade CardUpgrade { get; }

		IConfigDataSegments SegmentsConfig { get; }

		IConfigEquipment ConfigEquipment { get; }

		ILootPackages LootPackages { get; }

		IConfigRankLocks RankLocks { get; }

		IConfigMiniGames MiniGames { get; }

		IConfigGodsSummon GodsSummon { get; }

		IConfigCards Bosses { get; }

		IConfigCards Heroes { get; }

		IConfigCards Units { get; }

		IConfigCards Transformations { get; }

		IConfigCards CampaignSpecialUnits { get; }

		IConfigCards TowerSpecialUnits { get; }

		IConfigCards GodCards { get; }

		IConfigCards AltarCards { get; }

		IConfigAbilities Abilities { get; }

		IConfigCampaign Campaign { get; }

		IConfigDungeons Dungeons { get; }

		IConfigMissions MissionsConfigs { get; }

		IReadOnlyList<IConfigTutorialStage> TutorialStages { get; }

		IConfigGameData GameData { get; }

		IConfigTownHall TownHall { get; }

		IPassiveIncomeBuildingsConfig PassiveIncomeBuildings { get; }

		IConfigMarket Market { get; }

		IConfigNotifications ConfigNotifications { get; }

		IFragmentSummonConfig FragmentSummon { get; }

		IConfigFusion Fuse { get; }

		IConfigLoreViewRewards LoreViewRewards { get; }

		IConfigLiveOps LiveOpsConfig { get; }

		IConfigAdRewards AdRewards { get; }

		IConfigAdInterstitial AdInterstitial { get; }

		IAntiCheatConfig AntiCheatConfig { get; }

		IAntiCheatIntervalConfig AntiCheatIntervalConfig { get; }

		IConfigFoil ConfigFoil { get; }

		IConfigGuilds ConfigGuilds { get; }

		IConfigDecks ConfigDecks { get; }

		IConfigBeta ConfigBeta { get; }

		IConfigTextInputValidator ConfigTextInputValidator { get; }

		IConfigWheelOfFortune WheelOfFortune { get; }

		IConfigRemoteAssets RemoteAssets { get; }

		IConfigSubscribe Subscriptions { get; }

		IConfigLuckyBoard LuckyBoard { get; }

		IConfigAvatars Avatars { get; }

		IConfigCompensations Compensations { get; }

		IConfigGods Gods { get; }

		IConfigGodsUpgrade GodsUpgrade { get; }

		IConfigGodsUpgrade AltarsUpgrade { get; }

		IConfigTraits Traits { get; }

		IConfigConverter Converter { get; }

		IConfigSoftCurrency SoftCurrency { get; }

		ICodeContainerJint CodeContainerJint { get; }

		IConfigCardSkins CardSkins { get; }
	}
	public interface IConfigLuckyBoard
	{
		IReadOnlyList<int> BestRewardSlots { get; }
	}
	public interface IConfigShop
	{
		string Id { get; }

		string Background { get; }

		string Banner { get; }

		string Icon { get; }

		int RefreshTime { get; }

		IReadOnlyList<IConfigShopPack> Packs { get; }

		IReadOnlyList<ConfigEnums.ResourceType> TopPanelResources { get; }

		bool IsFindButtonEnabled { get; }

		string FindButtonIcon { get; }

		ConfigEnums.ResourceType FindButtonResourceType { get; }
	}
	public interface IConfigLiveOps
	{
		string RegularGroupId { get; }

		IReadOnlyList<IConfigLiveOpsEvent> LiveOps { get; }

		IReadOnlyList<IConfigLiveOpsGroup> Groups { get; }

		int CalculatingMinutes { get; }

		void Initialize(IDataPlayer playerData);

		IConfigLiveOpsEvent GetLiveOps(string eventId);

		IConfigMission GetMission(string missionId);

		IConfigMission GetMission(int index);

		IConfigLiveOpsGroup GetLiveOpsGroup(string eventId);

		IReadOnlyList<string> GetLiveOpsIdsByGroupId(string groupId);

		bool IsValidLiveOpsVersion(string subId, int version);

		void OverrideEventsDateTime(IEnumerable<string> eventIds, SerializableDateTimeUtc dateTime, int duration);

		IEnumerable<string> GetLiveOpsIdsByGroup(string groupId);
	}
	public interface IConfigLiveOpsBattlePass
	{
		Color BackgroundColor { get; }

		string DefaultOfferId { get; }

		string PremiumOfferId { get; }

		int LevelExp { get; }

		int FirstBonusLevel { get; }

		int BonusLevelRepeat { get; }

		long AdsCooldown { get; }

		int AdsViewExp { get; }

		int LevelUnlockPrice { get; }

		int LevelsUnlockPrice5 { get; }

		int LevelsUnlockPrice10 { get; }

		string TournamentId { get; }

		int TournamentUnlockLevel { get; }

		bool IsAnyPassTournament { get; }

		bool IsDefaultTournament { get; }

		bool IsPremiumTournament { get; }

		string GetTournamentRulesKey();
	}
	public interface IConfigLiveOpsBotsTable
	{
		int StartBotsPointsValue { get; }

		Vector2 StartValueCorrection { get; }

		Vector2 ScreenOpenCorrection { get; }

		float GroupFillingStartPercent { get; }

		int GroupFillingTime { get; }

		int LeaderBoardRefreshTime { get; }

		List<int> PointsValues { get; }

		List<int> PointsWeights { get; }
	}
	public interface IConfigLiveOpsEvent
	{
		string EventId { get; }

		bool IsActive { get; }

		ConfigEnums.LiveOpsEventType EventType { get; }

		string GroupId { get; }

		bool IsTournament { get; }

		bool IsGodsEvent { get; }

		bool IsNewbieEvent { get; }

		IReadOnlyList<IConfigRulesTableRow> RulesTable { get; }

		IReadOnlyList<IConfigLiveOpsLeaderboard> Leaderboard { get; }

		IReadOnlyList<IConfigMission> Missions { get; }

		IConfigLiveOpsSummon SummonConfig { get; }

		IConfigLiveOpsBattlePass BattlePassConfig { get; }

		IConfigLiveOpsBotsTable BotsTableConfig { get; }

		IDataLootConfig Loot { get; }

		IConfigTempleRaiding TempleRaiding { get; }

		IConfigShop Shop { get; }

		IConfigTrophyRoad TrophyRoad { get; }

		IConfigSeason Season { get; }

		DateTime AnnouncementTime { get; }

		DateTime StartTime { get; }

		DateTime EndTime { get; }

		DateTime CalculatingResultsTime { get; }

		DateTime PostLeaderboardTime { get; }

		string LocalizationKey { get; }

		string ListImage { get; }

		string PopupImage { get; }

		string EventIcon { get; }

		string EventPointsIcon { get; }

		string SummonType { get; }

		int MinActiveDay { get; }

		int MinRank { get; }

		int MinStage { get; }

		int MinDeckPower { get; }

		bool Exist6StarsCard { get; }

		DataTypes.Leagues MinArenaLeague { get; }

		int LeaderboardSize { get; }

		Color BackListImageColor { get; }

		int Counter { get; }

		float Multiplier { get; }

		string EventCurrencyCategory { get; }

		ConfigEnums.ResourceType EventCurrencyResourceType { get; }

		string SubId { get; }

		int Version { get; }

		string ShopEventId { get; }

		string SoftCurrency { get; }

		List<string> PopUpBlockingEventIds { get; }

		bool IsPopUpBlocked(IConfigLiveOps configLiveOps);

		void SetLiveOpsStartEndTime(string startTime, string endTime, int duration);

		IConfigMission GetMission(string missionId);
	}
	public interface IConfigLiveOpsGroup
	{
		string GroupId { get; }

		string GroupPanelTag { get; }

		string BackgroundImage { get; }

		string TabButtonImage { get; }

		string IconName { get; }

		int Priority { get; }

		bool NeedShowSingleButton { get; }

		IReadOnlyList<ConfigEnums.LiveOpsEventType> BlockAlertsTypes { get; }
	}
	public interface IConfigLiveOpsLeaderboard
	{
		int MinPosition { get; }

		int MaxPosition { get; }

		IReadOnlyList<IDataLootConfig> Loot { get; }
	}
	public interface IConfigLiveOpsSummon
	{
		string SpacialTileBackground { get; }

		string SpacialIcon { get; }

		string SpacialBackground { get; }

		ConfigEnums.ResourceType SummonResource { get; }

		string FeaturedSoftCurrency { get; }

		string FeaturedCurrencyCategory { get; }

		int FeaturedCurrencyPrice { get; }

		string Chip3DName { get; }

		string GoPlaces { get; }

		IDataSummonPanelConfig SummonPanelConfig { get; }

		IDataSummonPanel GetSummonPanel(IModuleConfigCards configCards);

		bool HasCard(string cardId);
	}
	public interface IConfigRulesTableRow
	{
		ConfigEnums.RulesRowType RowType { get; }

		string TitleColumnText { get; }

		string MergedTitleColumnImageText { get; }

		IReadOnlyList<string> Columns { get; }
	}
	public interface IConfigSeason
	{
		string[] RelatedEvents { get; }

		string[] NewCards { get; }

		string[] OldPromoCards { get; }

		string[] HubPromoCards { get; }

		ISeasonCardSchedule SeasonCardSchedule { get; }

		string BackgroundImage { get; }

		string ParticlesTag { get; }

		Color BackLightColor { get; }

		void SetCardsAvailability(ISeasonCardSchedule schedule);
	}
	public interface IConfigTrophyRoad
	{
		Color BackgroundColor { get; }

		Color MainColor { get; }

		Color ExtraColor1 { get; }

		Color ExtraColor2 { get; }

		Color HubPanelColor { get; }

		Color HubPatternColor { get; }

		Color HubLightColor { get; }

		Color HubParticleColor { get; }

		string ProgressSoftCurrencyId { get; }

		int HoursToCollectRewards { get; }

		ILootPackage BonusLootConfig { get; }

		int[] SpecialRewards { get; }
	}
	public interface ISeasonCardSchedule
	{
		SerializableDictionary<string, SerializedList<int>> CardIdToWeeksMap { get; }

		int? GetClosestWeekForCard(string cardId, int currentWeek);
	}
	public interface IConfigTempleRaiding
	{
		string ShopCategory { get; }

		string CurrencyCategory { get; }

		ConfigEnums.ResourceType Currency { get; }

		IReadOnlyList<IConfigTempleRaidingStage> Stages { get; }

		string RandomLootPackage { get; }

		float RandomLootDropRate { get; }

		int StartCurrencyValue { get; }

		ConfigEnums.ResourceType CompensationCurrency { get; }

		float CompensationRate { get; }
	}
	public interface IConfigTempleRaidingStage
	{
		string DoorId { get; }

		Vector2Int FieldSize { get; }

		string LootPackage { get; }

		Color BackgroundColor { get; }
	}
	[Serializable]
	public class AutoCreateResource
	{
		public ConfigEnums.ResourceType type;

		public int count;

		public AutoCreateResource()
		{
			throw null;
		}
	}
	public enum ConfigSource
	{
		ScriptableObjects,
		ProtoBin
	}
	public class LoginSettings : ScriptableObject
	{
		private BackendType backendType;

		public ConfigEnums.LoginProviderType authType;

		public string authToken;

		public bool isTestDevAndStageSwitch;

		public bool isLocalConfigs;

		public ConfigSource localConfigSource;

		public string localConfigPath;

		public bool ignoreBundleValidation;

		private bool antiCheatImmuneNewUser;

		private bool isUseFakeConfigSettings;

		private int fakeConfigID;

		private string[] fakeAbTags;

		public bool OverrideNetworkMode;

		public NetworkMode NetworkMode;

		public bool OverrideNakamaSettings;

		public string NakamaScheme;

		public string NakamaServerKey;

		public string NakamaServerAddress;

		public int NakamaServerPort;

		public bool NakamaSecure;

		public bool autoCreate;

		public int rankMin;

		public int rankMax;

		public int cupsMin;

		public int cupsMax;

		public AutoCreateResource[] resource;

		public bool isSaveRequestsResult;

		public bool isLoadRequestsResult;

		public static bool IsUseFakeConfigSettings
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public static string[] FakeAbTags
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsUseFakeConfigIDInternal
		{
			get
			{
				throw null;
			}
		}

		public static int FakeConfigID
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int FakeConfigIDInternal
		{
			get
			{
				throw null;
			}
		}

		public LoginSettings()
		{
			throw null;
		}
	}
	public interface IConfigMarketGeneration
	{
		string Id { get; }

		int MinSLot { get; }

		int MaxSlot { get; }

		int Weight { get; }

		bool IsUnique { get; }

		string PriceSelector { get; }

		int MonthlyCap { get; }

		IReadOnlyList<IDataLootConfig> Loot { get; }

		int GenerationCup { get; }
	}
	public interface IConfigMarketPriceSelector
	{
		string Id { get; }

		IReadOnlyList<IConfigMarketPriceWeight> PriceInfo { get; }
	}
	public interface IConfigMarketPriceWeight
	{
		int Price { get; }

		int Weight { get; }
	}
	public interface IConfigMarketSlot
	{
		ConfigEnums.ResourceType ResourceType { get; }

		int Price { get; }
	}
	public interface IConfigRefreshMarket
	{
		int Cooldown { get; }

		int Price { get; }
	}
	public interface IConfigBattlePuzzle
	{
		int StarAmount { get; }

		IConfigMiniGame ConfigMiniGame { get; }
	}
	public interface IConfigMiniGames
	{
		bool IsActive { get; }

		int WithoutTutorialFingerPuzzleLevel { get; }

		IConfigMiniGame ConfigLoadingMiniGameClassic { get; }

		IConfigMiniGame ConfigLoadingMiniGameMahjong { get; }

		IReadOnlyList<IConfigBattlePuzzle> ConfigBattlePuzzles { get; }
	}
	public interface IConfigCardMiniGame
	{
		string CardImage { get; }

		int CardPower { get; }

		IReadOnlyList<IConfigLootMiniGame> Loots { get; }
	}
	public interface IConfigLootFactorMiniGame
	{
		LootFactorType FactorType { get; }

		int FactorValue { get; }
	}
	public enum LootFactorType
	{
		Multiply = 1,
		Divide,
		Add,
		Subtract
	}
	public interface IConfigLootMiniGame
	{
		string LootImage { get; }

		string TransformationImage { get; }

		IConfigLootFactorMiniGame LootFactor { get; }
	}
	public interface IConfigMiniGame
	{
		MiniGameMode Mode { get; }

		bool Closable { get; }

		IConfigCardMiniGame AllyCard { get; }

		IReadOnlyList<IConfigStepMiniGame> Steps { get; }

		IReadOnlyList<IDataLootConfig> Reward { get; }
	}
	public interface IConfigStepMiniGame
	{
		IReadOnlyList<IConfigCardMiniGame> Enemies { get; }
	}
	public enum MiniGameMode
	{
		Unknown,
		Classic,
		Mahjong
	}
	public interface IConfigMission
	{
		string Id { get; }

		int Index { get; }

		string Title { get; }

		string Icon { get; }

		int Tier { get; }

		int Rank { get; }

		string Go { get; }

		IReadOnlyList<string> EventsId { get; }

		bool Countable { get; }

		DataTypes.MissionType Type { get; }

		MissionTrigger Trigger { get; }

		int TargetValue { get; }

		string Group { get; }

		IReadOnlyList<IDataLootConfig> Loot { get; }

		IReadOnlyList<IConfigMissionCondition> Conditions { get; }

		int BlockerMissionIndex { get; }

		bool IsMatch(MissionTrigger trigger, DataMissionConditions checkConditions);
	}
	public interface IConfigMissionCondition
	{
		string Key { get; }

		string StringValue { get; }
	}
	public interface IConfigMissions
	{
		IReadOnlyList<IConfigMission> Missions { get; }

		IConfigMission GetMission(string missionId);

		IConfigMission GetMission(int index);

		IConfigMission GetMissionPrevious(IConfigMission mission);

		IEnumerable<IConfigMission> GetMissions(Func<IConfigMission, bool> predicate);
	}
	public static class MissionConditionKeys
	{
		public const string League = "league";

		public const string GameMode = "game_mode";

		public const string AutoBattle = "auto_battle";

		public const string Win = "win";

		public const string NoLosses = "no_losses";

		public const string Rarity = "rarity";

		public const string SkinRarity = "skin_rarity";

		public const string AttackType = "attack_type";

		public const string CardType = "card_type";

		public const string Summon = "summon";

		public const string SacrificeTarget = "sacrifice_target";

		public const string Level = "level";

		public const string Success = "success";

		public const string Rank = "rank";

		public const string Set = "set";

		public const string Slot = "slot";

		public const string Stage = "stage";

		public const string MaxStage = "max_stage";

		public const string Chapter = "chapter";

		public const string Difficulty = "difficulty";

		public const string MinDeckLevel = "min_deck_level";

		public const string Win3Stars = "win_3_stars";

		public const string Ascension = "ascension";

		public const string DungeonId = "dungeon_id";

		public const string UsedTome = "used_tome";

		public const string InBattle = "in_battle";

		public const string CardSacrifice = "card_sacrifice";

		public const string XpBrew = "xp_brew";

		public const string TotalOfSet = "total_of_set";

		public const string MinLevelOfSet = "min_level_of_set";

		public const string MinLevelOfItems = "min_level_of_items";

		public const string TotalOfItems = "total_of_items";

		public const string MinRankOfSet = "min_rank_of_set";

		public const string MinRarityOfSet = "min_rarity_of_set";

		public const string MinRankOfItems = "min_rank_of_items";

		public const string MinRarityOfItems = "min_rarity_of_items";

		public const string XpBrewType = "xp_brew_type";

		public const string FromDungeon = "from_dungeon";

		public const string SoulStoneType = "soulstone_type";

		public const string SoulStoneTier = "soulstone_tier";

		public const string MaxTurn = "max_turn";

		public const string MedalType = "medal_type";

		public const string Faction = "faction";

		public const string Result = "result";

		public const string Kills = "kills";

		public const string FusionId = "fusion_id";

		public const string LootType = "loot_type";

		public const string TotalOfRank1Plus = "total_of_rank1+";

		public const string TotalOfRank2Plus = "total_of_rank2+";

		public const string TotalOfRank3Plus = "total_of_rank3+";

		public const string TotalOfRank4Plus = "total_of_rank4+";

		public const string TotalOfRank5Plus = "total_of_rank5+";

		public const string TotalOfRank6Plus = "total_of_rank6+";

		public const string TotalOfRankOfAddedCardPlus = "total_of_rank_of_added_card+";

		public const string TotalOfAttackTypeAndRankOfAddedCardPlus = "total_of_attack_type_and_rank_of_added_card+";

		public const string EventId = "event_id";

		public const string SparringPit = "sparring_pit";

		public const string IsNewCard = "is_new_card";

		public const string SoftCurrencyId = "soft_currency_id";

		public const string Foil_1_Cards = "foil_1_cards";

		public const string FoilLevel = "foil_level";

		public const string EffectTag = "effect_tag";

		public const string IsEnemy = "is_enemy";

		public const string TargetTag = "target_tag";

		public const string SourceTag = "source_tag";

		public const string CardTag = "card_tag";

		public const string GuildBossId = "guild_boss_id";

		public const string MaxFloor = "max_floor";

		public const string ActiveDay = "active_day";

		public const string Trait = "trait";

		public const string Class = "class";

		public const string SkinCount = "skin_count";

		public const string SkinLevelSum = "skin_level_sum";
	}
	public interface IConfigNotification
	{
		ConfigEnums.NotificationType NotificationType { get; }

		string LocalizeKey { get; }

		int Param { get; }

		ConfigEnums.NotificationMorningAddiction MorningAddiction { get; }

		ConfigEnums.LockFeature LockFeature { get; }
	}
	public interface IConfigNotifications
	{
		IReadOnlyList<IConfigNotification> MorningNotifications { get; }

		IReadOnlyList<IConfigNotification> EveningNotifications { get; }

		IReadOnlyList<IConfigNotification> TimerNotifications { get; }

		IEnumerable<IConfigNotification> AllNotifications { get; }
	}
	public interface IGemMineLevel
	{
		int UpgradePrice { get; }

		int ResourceCap { get; }

		double GetRegenTime();
	}
	public interface IPassiveIncomeBuilding
	{
		ConfigEnums.BuildingType Type { get; }

		int SlotCount { get; }
	}
	public interface ISparringPitLevel
	{
		int UpgradePrice { get; }

		int GetSpeedByRank(int rank);

		double GetRegenTime(int rank);
	}
	public interface IPassiveIncomeBuildingsConfig
	{
		IReadOnlyList<IPassiveIncomeBuilding> PassiveIncomeBuildings { get; }

		IReadOnlyList<IGemMineLevel> GemMineLevels { get; }

		IReadOnlyList<ISparringPitLevel> SparringPitLevels { get; }

		bool IsGemMineDisabled { get; }
	}
	public interface IConfigRemoteAssets : IEnumerable<(string, string)>, IEnumerable
	{
		bool TryGetSpriteMock(string key, out string value);
	}
	public interface IConfigSoftCurrency
	{
		bool HasSoftCurrency(string softCurrency);

		bool IsHidden(string softCurrency);

		IEnumerable<PlaceOfReceipt> PlacesOfReceipt(string softCurrency);

		bool IsSoftCurrencyExpire(string softCurrency, DateTime currentTime, out ResourceExchange resourceExchange);

		bool TryGetResourceExchange(string softCurrency, out ResourceExchange resourceExchange);
	}
	[Serializable]
	public struct ResourceExchange
	{
		public ConfigEnums.ResourceType resourceType;

		public int exchangeRate;
	}
	public enum PlaceOfReceipt
	{
		Campaign,
		Dungeons,
		Arena,
		Tower,
		Quests,
		Missions,
		Challenges,
		LiveOps,
		BattlePass
	}
	public interface IConfigSubscribe
	{
		IReadOnlyList<IConfigSubscription> Subscriptions { get; }

		bool TryGetSubscriptionById(string subscriptionId, out IConfigSubscription configSubscription);
	}
	public interface IConfigSubscription
	{
		string Id { get; }

		int Priority { get; }

		string Icon { get; }

		string PurchaseOption1 { get; }

		string PurchaseOption2 { get; }

		bool IsInstantBattles { get; }

		bool IsExclusiveAvatar { get; }

		bool IsPremiumLabel { get; }

		int SkipTicketsPerDay { get; }

		int AdTicketsPerDay { get; }

		int FreeChipFactor { get; }

		float CoinsBoost { get; }

		float XpBoost { get; }

		float GuildCoinBoost { get; }

		float FragmentRequestsBoost { get; }

		float StaminaRegenerationBoost { get; }
	}
	public interface IConfigTownHall
	{
		IReadOnlyList<IConfigTownHallFaction> ConfigTownHalls { get; }

		bool IsCardClassLocked { get; }

		bool IsCardLevelCapLocked { get; }

		bool IsCardTraitLocked { get; }

		ConfigEnums.ResourceType CardClassUpgradeResourceType { get; }

		int MaxCardClassLevel { get; }

		IConfigTownHallCardLevelsCap TownHallCardLevelsCapConfig { get; }

		IReadOnlyList<IConfigTownHallCardLevelCap> TownHallCardLevelCapConfigs { get; }

		ConfigEnums.ResourceType CardLevelCapUpgradeResourceType { get; }

		IConfigTownHallFaction GetFactionConfigByLevel(int level);

		IConfigTownHallCardClass GetCardClassConfigByLevel(int level);

		int GetCardLevelUpgradeCount(int cardLevelPoints, int currentLevel);

		IConfigTownHallCardLevelCap GetCardLevelCapConfigByLevel(int level);
	}
	public interface IConfigTownHallCardClass
	{
		int ClassStrengthBonus { get; }

		int ClassPointsPrice { get; }
	}
	public interface IConfigTownHallCardLevelCap
	{
		int CardBonusLevel { get; }

		int LevelPointsPrice { get; }
	}
	public interface IConfigTownHallCardLevelsCap
	{
		int EpicCardMaxBonusLevel { get; }

		int LegendaryCardMaxBonusLevel { get; }
	}
	public interface IConfigTownHallFaction
	{
		int Strength { get; }

		int Cost { get; }

		ConfigEnums.ResourceType ResourceType { get; }
	}
	public interface IConfigTraitLevel
	{
		int StrengthBonus { get; }

		int LevelPoints { get; }

		int ClassPoints { get; }

		int CardRank { get; }

		int CardsCount { get; }

		int CoinPrice { get; }

		int StarDustPrice { get; }

		int Level { get; }

		int AntiCritChance { get; }

		int AntiCritDamage { get; }
	}
	public interface IConfigTraits
	{
		bool IsSupportTraits(IConfigCard card);

		IConfigTraitLevel GetTraitConfig(IConfigCard card, int traitLevelIndex);

		IReadOnlyList<IConfigTraitLevel> GetTraitConfigs(IConfigCard card);

		int TraitLevelMax(IConfigCard card);
	}
	public interface IConfigTribes
	{
		string LocalizationPrefix { get; }

		IReadOnlyList<ITribe> AllTribes { get; }

		bool TryGetTribe(string tag, out ITribe tribe);

		bool TryGetTribe(IEnumerable<string> tags, out ITribe tribe);
	}
	public interface ITribe
	{
		int TribeId { get; }

		string Tag { get; }

		string Icon { get; }
	}
	public interface IConfigTutorialBase
	{
		string Name { get; }

		string Id { get; }

		void Init();
	}
	public interface IConfigTutorialCustomLogic
	{
	}
	public interface IConfigTutorialStageBattleTurn
	{
		int Turn { get; }

		int SlotSelected { get; }

		int SlotAttacked { get; }
	}
	public interface IConfigTutorialStage : IConfigTutorialBase
	{
		IReadOnlyList<IConfigTutorialStep> Steps { get; }

		IReadOnlyList<IConfigTutorialStep> StepsStart { get; }

		IConfigTutorialStep StepSave { get; }

		IReadOnlyList<IDataLootConfig> StageResultLoot { get; }

		IConfigCampaignStage StageSettings { get; }

		int StageResultLevel { get; }

		IReadOnlyList<IConfigTutorialStageBattleTurn> StageTurns { get; }

		ConfigEnums.OverrideCardItemId OverrideCardItemId { get; }

		bool IsMain { get; }

		bool IsGuild { get; }

		ConfigEnums.GuildRoleAction GuildRoleAction { get; }
	}
	public interface IConfigTutorialItem
	{
		string ID { get; }

		bool AutoPosition { get; }

		ConfigEnums.TutorialArrowType ArrowType { get; }

		ConfigEnums.TutorialArrowDirection ArrowDirection { get; }

		Vector2 ArrowPosition { get; }

		string InfoText { get; }

		Vector2 InfoPosition { get; }

		bool CanInteract { get; }

		bool PressToComplete { get; }

		bool MayBeMissing { get; }
	}
	public interface IConfigTutorialStep : IConfigTutorialBase
	{
		TutorialPlace ConditionPlace { get; }

		TutorialPhase ConditionPhase { get; }

		ConfigEnums.LockFeature LockFeature { get; }

		ConfigEnums.GameMode ConditionGameMode { get; }

		int ConditionBattleTurn { get; }

		int ConditionStage { get; }

		int ConditionRank { get; }

		int ConditionLastStage { get; }

		string ConditionClaimMission { get; }

		string ConditionNotClaimedMission { get; }

		string ConditionNotCompleteMission { get; }

		IConditionTutorialCard ConditionExistCard { get; }

		IConditionTutorialCards ConditionCards { get; }

		IReadOnlyList<string> ConditionAutoEquipDecks { get; }

		bool ConditionCheckIsBanned { get; }

		bool ConditionIsHaveGuild { get; }

		bool ConditionIsAvailableGuildWars { get; }

		ConfigEnums.GuildRoleAction ConditionGuildRole { get; }

		bool ConditionIsChampion { get; }

		bool ConditionIsCurrentWarChampion { get; }

		bool ConditionIsCheckAutoChampions { get; }

		TutorialStepCustomCondition CustomConditionType { get; }

		float ShowDelay { get; }

		RenderMode CanvasMode { get; }

		IReadOnlyList<IConfigTutorialItem> Items { get; }

		string InfoText { get; }

		Vector2 InfoPosition { get; }

		string TooltipText { get; }

		Vector2 TooltipPosition { get; }

		Vector3 ScaleOverride { get; }

		bool BattlePause { get; }

		float BattlePauseDelay { get; }

		IConfigTutorialCustomLogic CustomLogic { get; }

		bool PressToComplete { get; }

		TutorialPlace ConditionCompletePlace { get; }

		TutorialPhase ConditionCompletePhase { get; }

		IConfigTutorialStep ConditionNotSkipStep { get; }

		int SkipStep { get; }

		bool LongTapEnabled { get; }

		bool SkipInNoItems { get; }

		bool CompleteAllIfNotError { get; }

		bool ResetAll { get; }
	}
	public interface IConditionTutorialCard
	{
		string Id { get; }

		bool NotMaxLvl { get; }

		bool NotMaxAttackAbility { get; }
	}
	public interface IConditionTutorialCards
	{
		ConfigEnums.RarityType RarityAny { get; }

		int AscendAll { get; }

		int HeroCount { get; }
	}
	public interface IConfigWheelOfFortune
	{
		IReadOnlyList<IConfigWheelOfFortuneItem> GoldRewards { get; }

		IReadOnlyList<IConfigWheelOfFortuneItem> SilverRewards { get; }

		int GoldSpinPrice { get; }

		int[] FirstSilverRewards { get; }

		int[] FirstGoldRewards { get; }
	}
	public interface IConfigWheelOfFortuneItem : IDataLootConfig
	{
		int Weight { get; }
	}
	public interface IDungeonConfig
	{
		string Id { get; }

		int RankUnlock { get; }

		int InitialUnlock { get; }

		int UnlockGems { get; }

		int UnlockPeriod { get; }

		IReadOnlyList<IDataLootStage> DungeonParams { get; }

		string Icon { get; }

		string Image { get; }

		string Name { get; }

		string Description { get; }

		IReadOnlyList<IDungeonDurationCycle> DurationCycles { get; }
	}
	public interface IDungeonDurationCycle
	{
		DateTime StartDate { get; }

		int Cycle { get; }

		int Duration { get; }

		DateTime CycleStart(DateTime now);

		(DateTime, DateTime) GetDataCycle(DateTime now);
	}
	public interface IConfigEquipmentEffect
	{
		EquipmentAttributeType Type { get; }

		int Value { get; }
	}
	public interface IConfigEquipmentElement
	{
		EquipmentSlot Slot { get; }

		string IconName { get; }

		string NameKey { get; }
	}
	public interface IConfigEquipmentLockSlot
	{
		EquipmentSlot SlotType { get; }

		ConfigEnums.LockSlotType LockSlotType { get; }

		int Value { get; }
	}
	public interface IConfigEquipmentPrimaryStat : IConfigEquipmentSecondaryStat, IEquipmentSlotConfig
	{
		int Level { get; }
	}
	public interface IConfigEquipmentSecondaryStat : IEquipmentSlotConfig
	{
		int Rank { get; }

		EquipmentAttributeType AttributeType { get; }

		float Value { get; }
	}
	public interface IConfigEquipmentSecondaryStatLevel : IEquipmentSlotConfig
	{
		EquipmentRarity Rarity { get; }

		int Level { get; }

		int Index { get; }

		int AttributeLevel { get; }
	}
	public interface IConfigItemGenerationDefinition
	{
		string Id { get; }

		string SlotKey { get; }

		string SetIdKey { get; }

		string RarityKey { get; }

		string RankKey { get; }

		string PrimaryStatKey { get; }

		IReadOnlyList<string> Stats { get; }
	}
	public interface IConfigItemGenerationWeight
	{
		string Id { get; }

		ConfigEnums.WeightItemType Type { get; }

		ConfigEnums.WeightFilterType FilterType { get; }

		string Filter { get; }

		IReadOnlyList<IWeight> Weights { get; }

		string GetRandomValue(List<string> ignoreValue, IGameRandom random);
	}
	public interface IWeight
	{
		string Type { get; }

		int Value { get; }
	}
	public interface IEquipmentRarityConfig
	{
		Color MainColor { get; }

		Color BackGroundColor { get; }
	}
	public interface IEquipmentSlotConfig
	{
		bool IsEquipment { get; }

		EquipmentSlot Slot { get; }
	}
	public interface IActivityRewardConfig
	{
		int Minutes { get; }

		IDataLootConfig Reward { get; }
	}
	public interface IBundle
	{
		string Name { get; }

		int Size { get; }

		string Hash { get; }

		int AbGroup { get; }
	}
	public interface IBundles
	{
		string Id { get; }

		IReadOnlyList<IBundle> Bundle { get; }

		IReadOnlyList<string> RemoveBundle { get; }
	}
	public interface IConfigStatisticCondition
	{
		string Key { get; }

		int TargetValue { get; }

		ConfigEnums.ConditionCompare Condition { get; }

		bool Check(int value);
	}
	public interface IDailyEventConfig
	{
		string EventID { get; }

		int UnlockAtRank { get; }

		string StartDate { get; }

		int CycleHrs { get; }

		int DurationHrs { get; }

		int Priority { get; }

		bool ShowInactive { get; }

		string LocalizeKey { get; }

		string EventBannerImageID { get; }

		string BackgroundInGameImageID { get; }

		Color SubtitleBackColor { get; }

		IReadOnlyList<string> AvailableCardTags { get; }

		IReadOnlyList<ConfigEnums.ResourceType> EventIcons { get; }

		IReadOnlyList<IListDeckCardWrapper> EnemyCards { get; }

		IReadOnlyList<IDataLootEvent> Loot { get; }

		IReadOnlyList<int> RecommendPower { get; }
	}
	public interface IDataAI
	{
		ConfigEnums.AIMode Mode { get; }

		float Level { get; }

		float PerfectChance { get; }

		float ErrorChance { get; }

		float RangedMultiplier { get; }

		float Aggressiveness { get; }
	}
	public interface IDataDeckDefault
	{
		string DeckId { get; }

		IReadOnlyList<string> StartCards { get; }

		string LeaderId { get; }
	}
	public interface IDataLoot
	{
		IReadOnlyList<IDataLootConfig> Loot { get; }
	}
	public interface IDataLoots
	{
		IReadOnlyList<IDataLoot> Loot { get; }
	}
	public interface IDataLootStage : IDataLoot
	{
		int StaminaCost { get; }

		IDataCardUpgradeAfterBattleConfig CardUpgradeAfterBattle { get; }
	}
	public interface IDataLootEvent : IDataLootStage, IDataLoot
	{
		int VisibleLootCount { get; }
	}
	public interface IDataLootStages
	{
		IReadOnlyList<IDataLootStage> Loots { get; }
	}
	public interface IDataLootConfig
	{
		int Limit { get; }

		ConfigEnums.LootMode Mode { get; }

		string ParameterA { get; }

		int ParameterB { get; }

		int ParameterC { get; }
	}
	public interface IDataCardUpgradeAfterBattleConfig
	{
		int WinExp { get; }

		int LooseExp { get; }
	}
	public interface IGameItemWeight
	{
		float Weight { get; }

		IDataLootConfig Item { get; }

		void SetWeight(float newWeight);
	}
	public interface IGameItemGroup
	{
		string GroupID { get; }

		ConfigEnums.LootGroupType GroupType { get; }

		bool IsFragmentSummonGroup { get; }

		IReadOnlyList<IGameItemWeight> Items { get; }

		IEnumerable<IDataLootConfig> GetLootItems(IGameRandom random, int groupRandValue = -1);

		bool IsContainsCardSkin(string cardSkinId);
	}
	public interface IDataModelTowerLoot
	{
		IReadOnlyList<IDataModelItem> GetGoldReward { get; }

		IReadOnlyList<IDataModelItem> GetChestReward { get; }

		IReadOnlyList<IDataModelItem> GetChestFinalReward { get; }

		IReadOnlyList<IDataModelItem> GetCheckPointReward { get; }
	}
	public interface IDataMoneyBox
	{
		string Id { get; }

		int StartValue { get; }

		int Capacity { get; }

		float CampaignReward { get; }

		float TowerReward { get; }

		float DungeonReward { get; }

		float ArenaReward { get; }
	}
	public interface IDataPlayerRank
	{
		int Stamina { get; }

		int StaminaRefill { get; }

		int Exp { get; }

		int ExpSum { get; }

		IDataLootConfig ProgressReward { get; }

		IReadOnlyList<IDataLootConfig> Rewards { get; }
	}
	public interface IDataPrice
	{
		string ID { get; }

		ConfigEnums.PurchasedCurrency Currency { get; }

		string Price { get; }

		ConfigEnums.PurchasedProduct Product { get; }

		string Amount { get; }

		string Other { get; }

		IReadOnlyList<int> PriceList { get; }

		int GetPriceWithShift(IReadOnlyDictionary<string, int> shifts);
	}
	public interface IDataRedirect
	{
		ConfigEnums.RedirectZone RedirectZone { get; }

		IReadOnlyList<ConfigEnums.RedirectType> RedirectTypes { get; }
	}
	public interface IDataResource
	{
		ConfigEnums.ResourceType ResourceType { get; }

		int Count { get; }
	}
	public interface IDataSheet
	{
		string Name { get; }

		string TableID { get; }

		string ContentsSheetID { get; }
	}
	public interface IDataSprite
	{
		string ID { get; }

		int Index { get; }
	}
	public interface IDataSummonPanelConfig
	{
		string Name { get; }

		IReadOnlyList<IDataSummonItem> Items { get; }

		int Price { get; }

		int Price10 { get; }
	}
	public interface IDataSummonItem
	{
		ConfigEnums.SummonRarityType Rarity { get; }

		IReadOnlyList<ISummonIndex> IndexWeights { get; }

		float FirstCycleMultiplier { get; }

		float WeightsSum { get; }

		IReadOnlyList<string> Cards { get; }

		int GetFirstCycleIndex(IGameRandom random);

		int GetRandomIndex(IGameRandom random);

		float GetChance();
	}
	public interface ISummonIndex
	{
		float Weight { get; }

		int Index { get; }
	}
	public interface IDataSummonCard
	{
		ConfigEnums.SummonRarityType Rarity { get; }

		IReadOnlyList<IConfigCard> Cards { get; }
	}
	public interface IDataSummonPanel
	{
		string NamePanel { get; }

		Color BackgroundColor { get; }

		Color ShadowColor { get; }

		Color ImageShadowColor { get; }

		ConfigEnums.TimerStyleType TimerStyleType { get; }

		IReadOnlyList<IDataSummonCard> SummonCards { get; }
	}
	public interface IDataSummonEvent
	{
		string ID { get; }

		string AbsStartDateStr { get; }

		int CycleHrs { get; }

		int DurationHrs { get; }

		string LocalizeKeyName { get; }

		string BannerImageID { get; }

		Color DescriptionColor { get; }

		IReadOnlyList<IDataSummonCard> SummonCard { get; }

		IReadOnlyList<IDataSummonItem> SummonWeights { get; }

		IDataPrice PriceX1 { get; }

		IDataPrice PriceX10 { get; }

		IReadOnlyList<double> GroupChances { get; }

		IReadOnlyList<string> GroupChancesID { get; }
	}
	public interface IDataSummonEventProgress
	{
		string ID { get; }

		DateTime EndTime { get; }

		bool IsActive { get; }

		void SetEndTime(DateTime value);

		void SetState(bool value);
	}
	public interface IEventTowerCheckPoint
	{
		int FromFloor { get; }

		int ToFloor { get; }

		int CagedUnitLevel { get; }

		int MonolithHealProgress { get; }

		int MonolithHealFinal { get; }

		int MonolithBuff { get; }

		int MonolithFire { get; }

		int MonolithPoison { get; }

		IReadOnlyList<IDataLootConfig> GoldReward { get; }

		IReadOnlyList<IDataLootConfig> ChestReward { get; }

		IReadOnlyList<IDataLootConfig> ChestFinalReward { get; }

		IReadOnlyList<IDataLootConfig> CheckPointReward { get; }
	}
	public interface IEventTowerFloor
	{
		int MinBucket { get; }

		int MaxBucket { get; }

		int UnitLevel { get; }
	}
	public interface IItemCraftingMaterials
	{
		int Count { get; set; }

		ConfigEnums.ResourceType CraftingMaterial { get; set; }
	}
	public interface IListDeckCardWrapper
	{
		IReadOnlyList<IDataModelCard> Cards { get; }
	}
	public interface ILootPackage
	{
		string Id { get; }

		string Name { get; }

		string Description { get; }

		string Icon { get; }

		string AdditionalIcon { get; }

		int SortPriority { get; }

		Color Color { get; }

		ConfigEnums.LootGroupType GroupMode { get; }

		IGameItemGroup GameItemGroup { get; }
	}
	public interface ILoreViewRewardConfig
	{
		int Rank { get; }

		IReadOnlyList<IDataLootConfig> Loot { get; }
	}
	public interface IOfferConfig : IShopItemConfig
	{
		string Suffix { get; }

		DataTypes.OfferType Type { get; }

		DataTypes.OfferDisplayArea DisplayArea { get; }

		int Priority { get; }

		string TriggerBy { get; }

		string Segment { get; }

		float Weight { get; }

		int InStock { get; }

		DataTypes.CurrencyType PriceType { get; }

		int ResourcePrice { get; }

		float DiscountValue { get; }

		DataTypes.DurationMode DurationMode { get; }

		int Duration { get; }

		DateTime StartTime { get; }

		DateTime EndTime { get; }

		string CooldownGroup { get; }

		int Cooldown { get; }

		string MenuIconBack { get; }

		string MenuIcon { get; }

		bool MenuGodFragment { get; }

		string Image { get; }

		string HeaderImage { get; }

		Color Color1 { get; }

		Color Color2 { get; }

		string Format { get; }

		bool ShowPopup { get; }

		string OfferGroup { get; }

		bool HeadOffer { get; }

		int OfferPosition { get; }

		ConfigEnums.ResourceType ResourceType { get; }

		IReadOnlyList<IDataLootConfig> Items { get; }

		string LocalizationKey { get; }

		string TitleKey { get; }

		string TitleDescriptionKey { get; }

		string ShortNameKey { get; }

		bool NotLimitedInTime { get; }

		bool IsFlash { get; }

		bool IsDailyCircle { get; }

		bool IsCalendar { get; }

		bool IsComplex { get; }

		bool IsEventCalendarOffer { get; }

		bool IsBattlePassOffer { get; }
	}
	public interface IPVPFakeCardRarities
	{
		int DeckPower { get; }

		IReadOnlyList<IPVPFakeCardRarity> Rarities { get; }
	}
	public interface IPVPFakeCardRarity
	{
		ConfigEnums.RarityType Rarity { get; }

		int Weight { get; }
	}
	public interface IResourceDropValue
	{
		ConfigEnums.ResourceType ResourceType { get; }

		int Value { get; }
	}
	public interface IResourcePrice
	{
		ConfigEnums.ResourceType ResourceType { get; }

		int ResourceAmount { get; }

		IResourcePrice ConvertType(ConfigEnums.ResourceType newType, float amountMultiplier = 1f);
	}
	public interface IShopItemConfig
	{
		string Id { get; }

		string ProductId { get; }
	}
	public class SubscriptionShopItemConfig : IShopItemConfig
	{
		public string Id
		{
			get
			{
				throw null;
			}
		}

		public string ProductId
		{
			get
			{
				throw null;
			}
		}

		public SubscriptionShopItemConfig(string id, string productId)
		{
			throw null;
		}
	}
	public interface IStageCardsConfig
	{
		string Name { get; }

		int Level { get; }

		int Count { get; }

		int Rank { get; }

		int Ascension { get; }

		int AccuracyModifier { get; }

		int SpellBlockModifier { get; }

		int CriticalChanceModifier { get; }

		int CriticalDamageModifier { get; }

		int AntiCriticalChanceModifier { get; }

		int AntiCriticalDamageModifier { get; }

		bool IsLeader { get; }

		int GodDeckPosition { get; }
	}
	public interface ITowerCardID
	{
		string CardID { get; }

		int Level { get; }

		int CagedLevel { get; }

		void SetLevel(int level);

		void SetCagedLevel(int cagedLevel);
	}
	public interface IUnitsBucket
	{
		int BucketShift { get; }

		string CardId { get; }
	}
	public interface IVersionConfig
	{
		string AppVersion { get; }

		string ConfigVersion { get; }
	}
	[Serializable]
	public class ResourceCount
	{
		public ConfigEnums.ResourceType resource;

		public int count;

		public ResourceCount()
		{
			throw null;
		}
	}
	public interface IConfigShopPack : IShopItemConfig
	{
		ConfigEnums.ShopTabs Tab { get; }

		string Category { get; }

		int OpenRank { get; }

		ConfigEnums.ShopStockLimitType StockLimitType { get; }

		int Stock { get; }

		int CoolDown { get; }

		int Price { get; }

		string TagSprite { get; }

		string LootPackageId { get; }

		IGameItemGroup GameItemGroup { get; }

		int Profit { get; }

		ConfigEnums.ResourceType ResourceType { get; }

		string SoftCurrency { get; }

		int Discount { get; }

		ConfigEnums.ShopPriceType PriceType { get; }

		IEnumerable<IConfigStatisticCondition> Conditions { get; }
	}
	public static class SummonExtensions
	{
		private sealed class <GetCards>d__0 : IEnumerable<IConfigCard>, IEnumerable, IEnumerator<IConfigCard>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IConfigCard <>2__current;

			private int <>l__initialThreadId;

			private IEnumerable<IDataSummonCard> summonCards;

			public IEnumerable<IDataSummonCard> <>3__summonCards;

			private DateTime currentTime;

			public DateTime <>3__currentTime;

			private IEnumerator<IDataSummonCard> <>7__wrap1;

			private IEnumerator<IConfigCard> <>7__wrap2;

			IConfigCard IEnumerator<IConfigCard>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetCards>d__0(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			private void <>m__Finally2()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IConfigCard> IEnumerable<IConfigCard>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private sealed class <GetCards>d__1 : IEnumerable<IConfigCard>, IEnumerable, IEnumerator<IConfigCard>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IConfigCard <>2__current;

			private int <>l__initialThreadId;

			private IEnumerable<IDataSummonCard> summonCards;

			public IEnumerable<IDataSummonCard> <>3__summonCards;

			private ConfigEnums.SummonRarityType rarity;

			public ConfigEnums.SummonRarityType <>3__rarity;

			private DateTime currentTime;

			public DateTime <>3__currentTime;

			private IEnumerator<IDataSummonCard> <>7__wrap1;

			private IEnumerator<IConfigCard> <>7__wrap2;

			IConfigCard IEnumerator<IConfigCard>.Current
			{
				get
				{
					throw null;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					throw null;
				}
			}

			public <GetCards>d__1(int <>1__state)
			{
				throw null;
			}

			void IDisposable.Dispose()
			{
				throw null;
			}

			private bool MoveNext()
			{
				throw null;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				throw null;
			}

			private void <>m__Finally2()
			{
				throw null;
			}

			void IEnumerator.Reset()
			{
				throw null;
			}

			IEnumerator<IConfigCard> IEnumerable<IConfigCard>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		public static IEnumerable<IConfigCard> GetCards(IEnumerable<IDataSummonCard> summonCards, DateTime currentTime)
		{
			throw null;
		}

		public static IEnumerable<IConfigCard> GetCards(IEnumerable<IDataSummonCard> summonCards, ConfigEnums.SummonRarityType rarity, DateTime currentTime)
		{
			throw null;
		}
	}
	public class SummonGodShardItem : ISummonItem
	{
		public readonly IConfigCard ConfigCard;

		public readonly int CurrentAmount;

		public readonly int ReceivedAmount;

		public readonly int ProgressAmount;

		public readonly bool IsUnlocked;

		public readonly bool IsUpgrade;

		public SummonGodShardItem(IConfigCard configCard, int currentAmount, int receivedAmount, int progressAmount, bool isUnlocked, bool isUpgrade)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}
	}
	public class SummonResourceItem : ISummonItem
	{
		public readonly ConfigEnums.ResourceType ResourceType;

		public readonly int Amount;

		public SummonResourceItem(ConfigEnums.ResourceType resourceType, int amount)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}
	}
	public interface ICreateEquipmentManager
	{
		IDataModelEquipment GetEquipmentToLevel(IDataModelEquipment equipment, int toLevel);
	}
	public interface ICreateLootManager
	{
		IReadOnlyList<IDataModelItem> MineRewards(int gemMineCount);

		List<IDataModelItem> GenerateLoot(IEnumerable<IDataLootConfig> lootEntries, int rank, IGameRandom random = null, int limit = -1, bool withChanceLoot = true);

		List<IDataModelItem> GetAllPossibleLoot(IReadOnlyList<IDataLootConfig> lootConfigs, bool limitedLoot, int limit, Dictionary<IDataLootConfig, int> limitOverrides = null);

		List<IDataModelItem> GetAllPossibleLootWithType(IReadOnlyList<IDataLootConfig> lootConfigs, ConfigEnums.GameItemType itemType, bool limitedLoot, int limit);

		IReadOnlyList<IDataModelItem> GetLeagueReward(DataTypes.Leagues league, IGameRandom random);

		IReadOnlyList<IDataModelItem> GetMergeRewards(IReadOnlyList<IDataOfferActive> groupOffers);

		IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards);

		IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards);
	}
	public interface ICreateManager : ICreateEquipmentManager, ICreateResolverManager, ICreateLootManager
	{
		IDataModelProgressCampaign GetLevelProgress();

		IEventTime GetEventTime(DateTime startTime, DateTime endTime);

		void RemoveAllItems(ref IReadOnlyList<IDataModelItem> items, ConfigEnums.GameItemType type);

		List<IDeckCard> GetCardsFromFuseId(string fuseId);

		IReadOnlyList<IDataModelCard> DataCardsLoad(NetworkPlayerDeck deck);

		ITowerCheckpointProgress GetTowerProgress(int startFloor);

		IReadOnlyList<IBattleDataDeadResult> GetBattleDataDeadResults(IReadOnlyList<IBattleDataDeadResult> deadResults);

		IReadOnlyList<IBattleDataCardEffect> GetBattleDataCardEffect(IReadOnlyList<IBattleDataCardEffect> cardEffects);
	}
	public interface ICreateResolverManager
	{
		IReadOnlyList<JsonConverter> GetConverters { get; }
	}
	[Serializable]
	public class Payload
	{
		public string json;

		public string signature;

		public Payload()
		{
			throw null;
		}
	}
	public class ConstData
	{
		public const string DataSaveFolder = "Saves";

		public const string LoadingScene = "LoadingScene";

		public const string MainScene = "MainScene";

		public const string Ascension = "ascension";

		public const string LevelUpCard = "levelup";

		public const string EvolveCard = "evolve";

		public const string TraitLevelUpCard = "trait_levelup";

		public const string ConvertCard = "sunshard_convert";

		public const string FuseCard = "fuse";

		public const string RequestErrorMigrationNotSupport = "Migration not support";

		public const int MaxDeckCount = 5;

		public const string TimeFormat = "yyyy-MM-dd\\THH:mm:ss.fff\\Z";

		public const string TimeFormat2 = "yyyy-MM-dd\\THH:mm:ss.ff\\Z";

		public const int MaxCardRank = 6;

		public const int AbilitySlotCount = 6;

		public const int MaxGodRank = 30;

		public const int MaxGodLevel = 100;

		public const int GodStarCapacity = 6;

		public const int SoulMixSacrificeCount = 10;

		public const int MaxTowerStamina = 1;

		public const int MaxEquipmentLevel = 16;

		public const int MaxEquipmentRank = 6;

		public const int DeckCount = 5;

		public const int DeckCapacity = 8;

		public const int GodDeckCapacity = 5;

		public const int GodDeckMinCount = 5;

		public const int GuildBossDeckCount = 3;

		public const int GuildWarDefendDeckCount = 3;

		public const int GuildWarAttackDeckCount = 3;

		public const int GuildWarGodsAttackDeckCount = 2;

		public const int GuildWarGodsDefendDeckCount = 1;

		public const int AltarSlotIndex = 4;

		public const int ProfileAvatarCount = 16;

		public const int BetaTestAvatarId = 15;

		public const string CardShardStarts = "Shard_";

		public const string GodShardStarts = "GodShard_";

		public const string AltarShardStarts = "AltarShard_";

		public const string CardSkinStarts = "CardSkin_";

		public const string LiveOpsEventScoreStarts = "LiveOpsEventScore_";

		public const string PlayerDefaultName = "Player";

		public const int PlayerDefaultAvatarIndex = 2;

		public const string SummonTypeRegular = "Regular";

		public const string SummonTypeElite = "Elite";

		public const string SummonTypePremium = "Premium";

		public const string SummonTypeHero = "Hero";

		public const string SummonTypeGods = "Gods";

		public const string SummonTypeSeason = "SeasonFeaturedSummon";

		public const string SummonTypeFragment = "Fragment";

		public const string SummonTypeFeatured = "Featured";

		public static readonly string GameItemTypeBattlePassExp;

		public static readonly string GameItemTypeEventScore;

		public static IReadOnlyList<string> SummonTypes;

		public static IReadOnlyDictionary<string, ConfigEnums.SummonRarityType[]> SummonTypesRarities;

		public static IReadOnlyDictionary<string, ConfigEnums.ResourceType> SummonChips;

		public const string ServerRequestKey = "ώαȡǶȻ\u02f6ˠ\u034b\u0327\u032c";

		public const string ServerResponseKey = "JoTc7y3PZtt1n7Xfms4K";

		public static readonly IReadOnlyList<string> RarityTypeLocalizationKey;

		public const string DiscordLink = "https://discord.gg/QyGpVCV5t8";

		public const int Platform = 0;

		public static bool IsTestGods;

		public static int TestGodsDeckIndex;

		public ConstData()
		{
			throw null;
		}

		static ConstData()
		{
			throw null;
		}
	}
	public enum MissionTrigger
	{
		Unknown,
		FightArena,
		FightCampaign,
		FightDungeon,
		DefendArena,
		SummonCard,
		GainCard,
		GainMedal,
		GainStar,
		GainSoulStone,
		GainArtifact,
		UpgradeArtifact,
		UpgradeAbility,
		AscendCard,
		EvolveCard,
		LevelUpCard,
		SacrificeCard,
		EquipCard,
		UseEnergy,
		BuyMarket,
		PromoteLeague,
		CardToDefence,
		BuyGreatHall,
		UseExpBoost,
		DealDamageBoss,
		DailyAll,
		WeeklyAll,
		MonthlyAll,
		DailyAllCollect,
		WeeklyAllCollect,
		MissionAll,
		ChallengeCardAll,
		ChallengeArtifactAll,
		ChallengeArenaAll,
		ChallengeDungeonAll,
		KillUnit,
		FightTower,
		MixSoulsStone,
		FuseCard,
		GainCardInCodex,
		CardUpgradeLiveOps,
		SummonCardLiveOps,
		UpgradeArtifactLiveOps,
		GainArtifactLiveOps,
		CardToDeck,
		EventScore,
		GainCardExp,
		ChangeNickName,
		ChangeAvatar,
		ConnectToSocial,
		AddFavoriteCard,
		RemoveFavoriteCard,
		FoilCard,
		CardInArena,
		CardInCampaign,
		CardInDungeon,
		CardInTower,
		ApplyEffectArena,
		ApplyEffectCampaign,
		ApplyEffectDungeon,
		ApplyEffectTower,
		JoinGuild,
		RequestGuildHelp,
		SendGuildHelp,
		ReceiveGuildHelp,
		GuildDailyAll,
		FightGuildBoss,
		EnterGuildLobby,
		BuyGuildShop,
		BattlePassExp,
		RankUp,
		GainGodsFragment,
		GodsLevelUp,
		GodsRankUp,
		SummonGods,
		GainEssence,
		ActiveDay,
		TraitCard,
		GainSoftCurrency,
		GainSkin,
		LevelUpSkin
	}
	public static class MissionTriggerUtils
	{
		public static MissionTrigger FromString(string type)
		{
			throw null;
		}
	}
	public enum TimersType
	{
		DailyUpdateTime0 = -1,
		DailyUpdateTime3,
		DailyUpdateTime9,
		DailyUpdateTime15,
		DailyUpdateTime21,
		CraftStart,
		WeeklyUpdateTime3,
		MonthlyUpdateTime3,
		GemMine,
		ArenaRankingUpdate,
		XpBoostPopUpCooldown,
		DailyUpdateUtcTime6,
		WeeklyUpdateUtcTime6
	}
	public enum DeckCardEquipUnEquip
	{
		Equip,
		UnEquip
	}
	public enum TutorialStepType
	{
		None,
		StageFirstFight,
		StageSecondFight,
		StageEquipCard,
		StageThirdFightLongTap,
		StageSummon,
		StageEquipSummonCard,
		StageFourFive,
		StageLevelUpHero,
		SmallBossDisclaimer,
		SmallPreStartMissionTutorial,
		SmallMissionTutorial,
		SmallBattleItemTutorialStage1,
		SmallBattleItemTutorialStage2,
		SmallBattleItemTutorialStage3,
		SmallEventsTutorial,
		SmallLongTapTutorial,
		Pvp,
		TowerTutorial,
		TowerChest,
		TowerGold,
		TowerMonolith,
		TowerCage,
		TowerMimic,
		TowerConnected,
		TowerCheckpoint,
		CommonChipCraftTutorial
	}
	public enum EquipmentSlot
	{
		None,
		Sword,
		Helmet,
		Shield,
		Gloves,
		Chest,
		Foot,
		Ring,
		Necklace,
		Banner,
		Foil,
		Count
	}
	public enum EquipmentRarity
	{
		None,
		Common,
		Uncommon,
		Rare,
		Epic,
		Legendary
	}
	public enum EquipmentType
	{
		Melee,
		Ranged,
		Hero
	}
	public enum EquipmentAttributeType
	{
		None,
		StrengthPlus,
		StrengthPercent,
		StrengthPercentMelee,
		StrengthPercentRanged,
		StrengthPercentHero,
		StrengthPercentDesert,
		StrengthPercentFarLands,
		StrengthPercentGreatForest,
		StrengthPercentKalam,
		StrengthPercentLostCoast,
		StrengthPercentNecropolis,
		StrengthPercentOutsiders,
		StrengthPercentStormMountains,
		StrengthPercentSwamplands,
		StrengthPercentWasteland,
		CritChancePlus,
		CritDamagePlus
	}
	public enum AlertType
	{
		None,
		CardsUnits,
		CardsHeroes,
		Summon,
		Tower,
		QuestsDaily,
		QuestsWeakly,
		QuestsMonthly,
		ChallengeCard,
		ChallengeArtifact,
		ChallengeDungeon,
		ChallengeArena,
		Missions,
		ActivityRewards,
		DailyRewards,
		ProgressRewards,
		Shop_RESERVED,
		Shop_RESERVED2,
		ShopTabPacks,
		ShopTabBank,
		ShopTabGems,
		Shop_RESERVED3,
		ShopTabOffers,
		ArenaBattles,
		ArenaLogs,
		ArenaLeagues,
		ArenaNew,
		GemMine,
		SparringPit,
		Market,
		CodexCards,
		TownHall,
		Fuse,
		FragmentSummon,
		Dungeons,
		QuestsNew,
		ChallengesNew,
		Mail,
		LiveOps,
		BattlePuzzle,
		QuestsAchievements,
		Support,
		Guilds,
		WheelOfFortune,
		GuildQuestsDaily,
		GuildShop,
		GuildChat,
		GuildBoss,
		RegularSummon,
		EliteSummon,
		HeroSummon,
		PremiumSummon,
		GuildWarsNewWar,
		GuildWarsNextDefense,
		GuildWarsRewards,
		GrowthFundCampaign,
		GrowthFundRank,
		GrowthFundTower,
		CodexCardsRewards,
		BattlePass,
		GuildChatUnread,
		GodsSummon,
		GodsDeckBuilder,
		GrowthDailyReward,
		BattlePassTournament,
		TownHallFactions,
		TownHallCardClasses,
		TownHallCardLevel,
		CodexProgressRewards,
		FoodConverter,
		DungeonsAllEnergy,
		DungeonsFactionEnergy
	}
	public enum AlertDisplayType
	{
		Numeric,
		Info
	}
	public enum LetterType
	{
		None,
		Mail,
		PriorityMail,
		LootOverflow,
		SayKit,
		EventAnnouncement,
		Dynamic
	}
	public enum LetterState
	{
		None,
		Unread,
		ReadUnclaimed,
		ReadClaimed,
		Deleted
	}
	public enum AntiCheatState
	{
		Valid,
		Mistrust,
		Cheater
	}
	public enum LiveOpsStatus
	{
		None,
		Disabled,
		Announced,
		Started,
		InProgress,
		Finished,
		CalculatingResults
	}
	public enum LiveOpsLockStatus
	{
		Unlock,
		Rank,
		Stage,
		DeckPower,
		ArenaLeague,
		ActiveDay,
		NewbieEvent,
		Exist6StarsCard
	}
	[Serializable]
	public enum GuildRole
	{
		None = -1,
		Leader,
		CoLeader,
		Member,
		JoinRequest
	}
	public enum GuildChatMessageCode
	{
		ChatMessage,
		ChatUpdate,
		ChatRemove
	}
	public enum GuildChatMessageType
	{
		None = 0,
		TextV1 = 1,
		Announcement = 2,
		Help = 3,
		JoinRequest = 4,
		Joined = 5,
		Leaved = 6,
		JoinAccept = 7,
		JoinReject = 8,
		Kicked = 9,
		Promoted = 10,
		Banned = 11,
		Demoted = 12,
		TransferLeadership = 13,
		GuildEditDescription = 14,
		GuildEditIcon = 15,
		GuildEditOpen = 16,
		GuildEditMinRank = 17,
		GuildEditLangTag = 18,
		GuildCreated = 19,
		TextV2 = 20,
		GuildEditName = 21,
		UpdateGuildInfo = 1001,
		UpdateGuildBosses = 1002,
		UpdateGuildWar = 1003,
		UpdateGuildActions = 1004,
		UpdateGuildChampions = 1005
	}
	public enum TextInputType
	{
		ChangeName,
		GuildName,
		GuildDescription,
		GuildJoinRequestMessage,
		GuildAnnouncementMessage,
		GuildChatMessage
	}
	public enum EquipmentViewEnum
	{
		Default,
		Choose,
		RandomFaction,
		RandomAttackType,
		RandomAttackTypeAndFaction
	}
	public enum GuildBossChestRewardType
	{
		None,
		Normal,
		Double
	}
	[StructLayout((LayoutKind)0, Size = 1)]
	public struct AlertTypeComparer : IEqualityComparer<AlertType>
	{
		public bool Equals(AlertType x, AlertType y)
		{
			throw null;
		}

		public int GetHashCode(AlertType obj)
		{
			throw null;
		}
	}
	public class VersionDataException : Exception
	{
		public VersionDataException(string collectionId, string dataVersion)
		{
			throw null;
		}
	}
	public interface IAbilityCard : ICardBase, IResourceItem
	{
		int Rarity { get; }
	}
	public interface ICardBase
	{
		string SpriteName { get; }
	}
	public interface ICardLevelProgress
	{
		int Level { get; }

		int Exp { get; }

		int PrevLevel { get; }

		int PrevExp { get; }

		int AddExp { get; }

		int Damage { get; set; }

		bool IsKilled { get; }

		int PointsFromKill { get; }
	}
	public interface IDeckCard : ICardBase
	{
		IDataModelCard DataDeckCard { get; }

		IConfigCard ConfigCard { get; }

		string Name { get; }

		string CardId { get; }

		int Level { get; }

		int Exp { get; }

		int Rank { get; }

		int Ascension { get; }

		bool IsOld { get; }

		bool IsFoil { get; }

		int FoilLevel { get; }

		string FQTN { get; }

		bool IsLeader { get; }

		bool IsGuildBoss { get; }

		bool InCage { get; }

		bool IsSupportFoil { get; }

		bool IsDead { get; }

		bool IsNotCollected { get; }

		IStageCardsConfig StageCardConfig { get; }

		ConfigEnums.BattleTeamType TeamType { get; }

		IDataModelArenaPlayer ArenaPlayer { get; }

		BigNumber Strength { get; }

		float CriticalChance { get; }

		float CriticalDamage { get; }

		float AntiCriticalChance { get; }

		float AntiCriticalDamage { get; }

		BigNumber Power { get; }

		BigNumber BaseStrength { get; }

		float BaseCriticalChance { get; }

		float BaseCriticalDamage { get; }

		float BaseAntiCriticalChance { get; }

		float BaseAntiCriticalDamage { get; }

		float TraitsAntiCriticalChance { get; }

		float TraitsAntiCriticalDamage { get; }

		BigNumber TraitsStrength { get; }

		BigNumber CardSkinsStrength { get; }

		float CardSkinsCriticalChance { get; }

		float CardSkinsCriticalDamage { get; }

		float CardSkinsAntiCriticalChance { get; }

		float CardSkinsAntiCriticalDamage { get; }

		float SkillsCriticalChance { get; }

		float SkillsCriticalDamage { get; }

		BigNumber ArtifactsStrength { get; }

		float ArtifactsCriticalChance { get; }

		float ArtifactsCriticalDamage { get; }

		double GlobalStrengthMultiply { get; }

		BigNumber TownHallStrength { get; }

		BigNumber ArenaStrength { get; }

		double NonEquipPower { get; }

		IConfigAscension AscensionModifiers { get; }

		ConfigEnums.RarityType RarityType { get; }

		ConfigEnums.CardClassType ClassType { get; }

		int RankBase { get; }

		ConfigEnums.CardTypes CardType { get; }

		string AttackTypeName { get; }

		ConfigEnums.AttackTypes AttackType { get; }

		ConfigEnums.AttackPattern AttackPattern { get; }

		int AttackTargetCount { get; }

		ConfigEnums.FractionType FractionType { get; }

		IReadOnlyList<IConfigAbilityBase> Abilities { get; }

		int MaxLevel { get; }

		bool IsMaxLevel { get; }

		bool IsMaxRank { get; }

		bool IsMaxAscension { get; }

		bool IsMaxFoil { get; }

		IReadOnlyList<string> Effects { get; }

		string EffectName { get; }

		float AbilityPowerPoints { get; }

		float ArtifactSetBonus { get; }

		bool IsGods { get; }

		ITribe Tribe { get; }

		bool IsTrait { get; }

		int TraitLevel { get; }

		bool IsMaxTraitLevel { get; }

		bool IsAbilitiesWithoutAscensionCheck { get; }

		IReadOnlyList<IConfigAbilityBase> GetAbilitiesBySlot(ConfigEnums.AbilitySlot slot);

		IReadOnlyList<IAbilitiesObjects> GetAllAbilitiesBySlot(ConfigEnums.AbilitySlot abilitySlot);

		int GetAbilityLevelBySlot(ConfigEnums.AbilitySlot slot);

		void SetAbilitiesWithoutAscensionCheck();

		string GetSelectedSkinId();

		int GetAttachedCardSkinsCount();

		IReadOnlyList<NetworkPlayerDeckCardSkin> GetAttachedCardSkins();

		void UpdateStats();

		bool HasTag(string tag);
	}
	public interface IEvolveCard : ICardBase, IResourceItem
	{
		int Rarity { get; }
	}
	public interface IExpCard : ICardBase, IResourceItem
	{
	}
	public interface IResourceItem
	{
		ConfigEnums.ResourceType ResourceType { get; }

		string Name { get; }

		int Amount { get; }

		int Selected { get; }

		bool IsMergeResource { get; }

		event Action OnSelectedChanged;

		void AddSelected(int addSelected = 1);

		void Unselect();
	}
	public class DataTypes
	{
		public enum GroupData
		{
			Info,
			Main,
			Levels,
			Missions,
			LiveOps,
			Offers,
			OffersState,
			OffersSegments,
			Cards,
			Equipments,
			Arena,
			ArenaDefend,
			Reward,
			Equipments0,
			Equipments1,
			Equipments2,
			Equipments3,
			Cards0,
			Cards1,
			Cards2,
			Cards3,
			ArenaInfo,
			Traits,
			CardClasses,
			Resources,
			Statistics,
			TownHall,
			ActivityRewards,
			Timers,
			Market,
			FragmentSummon,
			Fuse,
			Mail,
			Tower,
			Shop,
			SparringPit,
			GemMine,
			DeckInfo,
			BattlePuzzle,
			Player,
			Feature,
			Gods,
			GodsDecks,
			Tutorial,
			Subscription,
			BaseDecks,
			Guilds,
			GuildBosses,
			GuildWars,
			GuildFragments,
			GuildShop,
			Campaign,
			Dungeons,
			CardSkins,
			Settings,
			GuildChat,
			IAP,
			Offerwall,
			Notifications,
			Seeds,
			Events
		}

		public enum ServerGroupData
		{
			ArenaProfile,
			LiveOpsServer,
			Settings
		}

		public enum Leagues
		{
			Unknown,
			Bronze1,
			Bronze2,
			Bronze3,
			Silver1,
			Silver2,
			Silver3,
			Gold1,
			Gold2,
			Gold3,
			Crystal
		}

		public enum PlayerDifficulty
		{
			None,
			Easy,
			Medium,
			Hard
		}

		public enum SourceType
		{
			None,
			LoginPopUp,
			MainMenu,
			Shop,
			FirstPopUp,
			MenuPopUp
		}

		public enum CurrencyType
		{
			None,
			Real,
			Coin,
			Gem,
			Free
		}

		public enum OfferType
		{
			None,
			SingleOffer,
			DoubleOffer,
			ChainOffer,
			CalendarOffer,
			MultiOffer,
			LoginCalendarOffer,
			NoAdsOffer,
			MoneyBox,
			DefaultBattlePass,
			PremiumBattlePass,
			CustomBehaviour,
			ProgressionOffer,
			GrowthFundOffer,
			CardSkinOffer
		}

		public enum OfferDisplayArea
		{
			None,
			All,
			MainMenu,
			Campaign,
			Dungeons,
			Arena,
			OnlyDefeatPopUp,
			CampaingVictoryDefeat,
			DungeonsVictoryDefeat,
			ArenaVictoryDefeat,
			TowerVictoryDefeat,
			RankUp,
			GuildLobby,
			MainMenuAndGuildLobby,
			DailyReward
		}

		public enum DurationMode
		{
			None,
			Unlimited,
			Daily,
			Weekly,
			Monthly,
			DailyCircle,
			Timed,
			Absolute,
			Flash
		}

		public enum CardsSortType
		{
			Stars,
			Rarity,
			Level,
			Strength,
			AttackType,
			Ascension,
			Fraction,
			Count
		}

		public enum GodsSortType
		{
			Stars,
			Level,
			Strength,
			AttackType,
			Health,
			Count
		}

		public enum MissionType
		{
			Unknown,
			QuestsDaily,
			QuestsWeakly,
			QuestsMonthly,
			ChallengeCard,
			ChallengeArtifact,
			ChallengeDungeon,
			ChallengeArena,
			Mission,
			MissionMilestone,
			CodexProgress,
			EventReward,
			Event,
			ArenaProgress,
			Achievements,
			GuildQuestsDaily,
			FreeBattlePassReward,
			DefaultBattlePassReward,
			PremiumBattlePassReward,
			GrowthFund
		}

		public enum CardPropertyMultiplierType
		{
			Strength
		}

		public DataTypes()
		{
			throw null;
		}
	}
	public static class DataTypesUtils
	{
		public static bool IsLegacy(DataTypes.GroupData data)
		{
			throw null;
		}

		public static bool IsLegacyForVersion(DataTypes.GroupData data, Version version)
		{
			throw null;
		}

		public static bool CanBeUpdatedFromRemoteAfterGameStart(string data)
		{
			throw null;
		}

		public static bool CanBeChangedLocallyAndRemoteAtTheSameTime(string data)
		{
			throw null;
		}
	}
	public static class MissionTypeUtils
	{
		public static DataTypes.MissionType FromString(string type)
		{
			throw null;
		}

		public static bool IsQuest(DataTypes.MissionType type)
		{
			throw null;
		}

		public static bool IsChallenge(DataTypes.MissionType type)
		{
			throw null;
		}

		public static bool IsEvent(DataTypes.MissionType type)
		{
			throw null;
		}

		public static bool IsMission(DataTypes.MissionType type)
		{
			throw null;
		}

		public static bool IsProgress(DataTypes.MissionType type)
		{
			throw null;
		}

		public static bool IsGuildQuest(DataTypes.MissionType type)
		{
			throw null;
		}
	}
	public interface IDataPurchase : IShopItemConfig
	{
		long Time { get; }

		string OfferId { get; }

		IReadOnlyList<IDataModelItem> Loot { get; }

		bool IsConsumed { get; }

		string PlacementId { get; }
	}
	public interface IConditionallyRefresh
	{
		bool IsRefresh { get; }
	}
	public interface IData : IModule
	{
		IDataPlayer PlayerData { get; }

		ICreateManager CreateManager { get; }

		TimeSpan TimeDelta { get; }

		IDataRequest ActiveRequest { get; }

		Version VersionMigrate { get; set; }

		bool IsLoadFromCache { get; }

		bool IsLoad { get; }

		bool IsFoilMigration1295 { get; }

		void UpdateTimeDelta(NetworkBackendResult result);

		void Reset();

		UniTask<T> Request<T>(T request, CancellationToken token) where T : class, IDataRequest;

		void SaveEnable(bool isEnable);

		bool IsHasData(CollectionType collectionType);

		bool IsNeedMigrate(CollectionType collectionType);

		bool IsNeedCreate(CollectionType collectionType);

		T GetFeature<T>() where T : IDataFeature;

		IReadOnlyDictionary<string, string> CollectionsGetJson(CollectionType collectionType);

		IReadOnlyDictionary<string, ulong> CollectionsGetRevisions(CollectionType collectionType);

		UniTask CollectionsRead(string playerId, string sessionId, CancellationToken cancellationToken);

		UniTask<bool> CollectionsFetch(IReadOnlyDictionary<string, string> data, CancellationToken cancellationToken);

		UniTask CollectionsCreate(CancellationToken cancellationToken, IGameTime time, IGameRandom random);

		UniTask CollectionsLoad(CancellationToken cancellationToken);

		UniTask<bool> CollectionsMigrate(CancellationToken cancellationToken);

		UniTask OnLoadLocal(CancellationToken cancellationToken);

		UniTask OnLoad(string playerId, Dictionary<string, string> collections, IGameTime time, CancellationToken cancellationToken);

		void StartLoops();

		UniTask<HashSet<string>> TryCollectionsChangesCheck();

		UniTask TryCollectionsSave(CancellationToken token);

		void PrepareCollectionsCopyToStage(IGameRandom random, IGameTime time);
	}
	public interface IDataFeature
	{
	}
	public interface IDataModelItem
	{
		ConfigEnums.GameItemType GetItemType { get; }

		ConfigEnums.ResourceType GetResourceType { get; }

		string GetItemID { get; }

		int GetAmount { get; }

		bool HasHero { get; }

		bool HasUnits { get; }

		bool HasEquipments { get; }

		IDataModelEquipment Equipment { get; }

		IPackageGenerateLoot PackageGenerateLoot { get; }

		bool IsLimited { get; }

		int ItemOrder { get; }

		void SetAmount(int newAmount);

		bool CanMerge(IDataModelItem item);

		bool TryMerge(IDataModelItem item);
	}
	public interface IPackageGenerateLoot
	{
		IReadOnlyList<IDataModelItem> Loot { get; }
	}
	public interface IDataOperation
	{
		string Id { get; }

		IReadOnlyDictionary<string, long> Values { get; }
	}
	public interface IDataRequest
	{
		bool IsForced { get; }

		bool Success { get; set; }

		string Error { get; set; }

		bool IsFinished { get; }

		bool IsNeedLogs { get; }

		IDataRequestResult Result { get; }

		string OperationId { get; }

		void InvokeOnComplete();

		void InvokeOnError();

		void SetupSeed(int seed);
	}
	public interface IDataRequest<TRequest, TResult> : IDataRequest where TResult : IDataRequestResult
	{
		new TResult Result { get; set; }

		Action<TRequest> OnComplete { get; set; }

		Action<TRequest> OnError { get; set; }
	}
	public interface IDataRequestResult
	{
		IReadOnlyList<IDataEventBase> Events { get; }
	}
	public interface IEventTime
	{
		DateTime timeEnd { get; set; }

		DateTime timeStart { get; set; }

		TimeSpan timeDiff { get; set; }

		double TimeToEndSeconds();
	}
	public interface IGameRandom
	{
		float Value { get; }

		int Range(int minInclude, int maxExclude);

		float Range(float minInclude, float maxExclude);

		double Next();

		int Next(int maxValue);
	}
	public class SummonCardItem : ISummonItem
	{
		public readonly IConfigCard ConfigCard;

		public SummonCardItem(IConfigCard configCard)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}
	}
	public interface ICommandCompleteEvent : IEventBase
	{
	}
	public interface ICommandErrorEvent : IEventBase
	{
		bool IsMigrationNotSupport { get; }
	}
	public interface IDataEventCardSkinAdded : IDataEventBase, IEventBase
	{
		string SkinId { get; }

		SourceData Source { get; }
	}
	public interface IDataEventCardSkinAssigned : IDataEventBase, IEventBase
	{
		string SkinId { get; }

		string CardId { get; }
	}
	public interface IDataEventCardSkinChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventCardSkinReset : IDataEventBase, IEventBase, IHasSourceData
	{
		IDataModelCard Card { get; }

		string SkinId { get; }

		int Level { get; }

		bool IsSelected { get; }

		IReadOnlyDictionary<ConfigEnums.ResourceType, int> AddResources { get; }

		IReadOnlyDictionary<ConfigEnums.ResourceType, int> RemoveResources { get; }
	}
	public interface IDataEventCardSkinSelected : IDataEventBase, IEventBase
	{
		string CardId { get; }

		string SkinIdBefore { get; }

		string SkinIdAfter { get; }
	}
	public interface IDataEventCardSkinUpgraded : IDataEventBase, IEventBase
	{
		string SkinId { get; }

		string Source { get; }

		string CardId { get; }

		IReadOnlyDictionary<ConfigEnums.ResourceType, int> Price { get; }
	}
	public interface IDataClaimActivityRewardEvent : IDataEventBase, IEventBase
	{
		int Id { get; }
	}
	public interface IDataClaimDailyRewardEvent : IDataEventBase, IEventBase
	{
		int CurrentDay { get; }
	}
	public interface IDataEquipUnEquipEquipmentChanged : IDataEventBase, IEventBase
	{
		IReadOnlyList<IDataModelEquipment> EquipEquipmentID { get; }

		IReadOnlyList<IDataModelEquipment> UnEquipEquipmentID { get; }

		string CardId { get; }

		bool IsDestroy { get; }

		bool IsAll { get; }

		ConfigEnums.EquipUnEquipEquipmentEventSource Source { get; }
	}
	public interface IDataEventAddActiveOffer : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventAdRewardsBattleRewardShowed : IDataEventBase, IEventBase
	{
		IReadOnlyList<IDataModelItem> Rewards { get; }

		IReadOnlyList<IDataModelItem> ApplyRewards { get; }

		string LootTag { get; }
	}
	public interface IDataEventAdRewardShowed : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventAdRewardsNotEnoughShowed : IDataEventBase, IEventBase
	{
		int RefillAmount { get; }
	}
	public interface IDataEventAdRewardsSummonShowed : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventArena : IDataEventBase, IEventBase
	{
		DataTypes.Leagues OldLeague { get; }

		DataTypes.Leagues NewLeague { get; }

		DataTypes.Leagues LeagueDown { get; }

		bool UpdateUI { get; }
	}
	public interface IDataEventArenaGuildArenaPlayerLeave : IDataEventBase, IEventBase
	{
		string PlayerId { get; }
	}
	public interface IDataEventArenaMilestoneCollected : IDataEventBase, IEventBase
	{
		int LostBattles { get; }

		int MilestoneTier { get; }

		bool IsAutoCollect { get; }
	}
	public interface IDataEventArenaRewardClaimed : IDataEventBase, IEventBase
	{
		DataTypes.Leagues League { get; }

		IReadOnlyList<IDataModelItem> Loot { get; }

		bool IsAutoClaim { get; }

		int CrystalLeagueRewardPosition { get; }
	}
	public interface IDataEventArenaSeasonCompleted : IDataEventBase, IEventBase
	{
		DataTypes.Leagues OldLeague { get; }

		DataTypes.Leagues NewLeague { get; }

		int OldCups { get; }

		int NewCups { get; }

		bool IsChest { get; }

		bool RefreshEnemies { get; }

		string LeagueSeasonChestId { get; }

		int Position { get; }
	}
	public interface IDataEventArenaSeasonStarted : IDataEventBase, IEventBase
	{
		DataTypes.Leagues League { get; }

		int Cups { get; }

		string LeagueSeasonChestId { get; }
	}
	public interface IDataEventArenaUpdateGuildInfo : IDataEventBase, IEventBase
	{
		NetworkGuildInfo GuildInfo { get; }
	}
	public interface IDataEventAvatarAdded : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventAvatarChanged : IDataEventBase, IEventBase
	{
		int AvatarIndex { get; }
	}
	public interface IDataEventBattlePassTournamentUpdate : IDataEventBase, IEventBase
	{
		DataBattlePassTournamentUpdateRequest Request { get; }
	}
	public interface IDataEventBattlePassXpReceived : IDataEventBase, IEventBase
	{
		string EventId { get; }
	}
	public interface IDataEventCardAbilityUpgraded : IDataEventBase, IEventBase
	{
		string CardId { get; }

		IDataModelCard OldCard { get; }

		HashSet<ConfigEnums.AbilitySlot> Skills { get; }
	}
	public interface IDataEventCardAscension : IDataEventBase, IEventBase
	{
		string CardId { get; }

		IDeckCard OldCard { get; }
	}
	public interface IDataEventCardCollectionLimitReached : IDataEventBase, IEventBase
	{
		bool IsUnitCardsLimitReached { get; }

		bool IsHeroCardsLimitReached { get; }
	}
	public interface IDataEventCardConvert : IDataEventBase, IEventBase
	{
		IResourceItem ResourceItem { get; }

		List<ICardBase> SacrificesCards { get; }
	}
	public interface IDataEventCardEvolve : IDataEventBase, IEventBase
	{
		IDeckCard Card { get; }

		IDeckCard OldCard { get; }

		List<ICardBase> Sacrifices { get; }

		List<IDeckCard> SacrificesCards { get; }
	}
	public interface IDataEventCardFoilLevelPurchased : IDataEventBase, IEventBase
	{
		string CardId { get; }

		string Source { get; }

		int LevelsCount { get; }

		int TotalPrice { get; }

		bool IsMaxUpgrade { get; }
	}
	public interface IDataEventCardFoilReset : IDataEventBase, IEventBase
	{
		int ResetLevelsCount { get; }

		int ReturnEssenceAmount { get; }

		int LeftFoilCardsCount { get; }

		string CardId { get; }

		SourceData Source { get; }
	}
	public interface IDataEventCardLevelCapUpgraded : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventCardLevelUp : IDataEventBase, IEventBase
	{
		string CardId { get; }

		IDataModelCard OldCard { get; }

		List<ICardBase> Sacrifices { get; }

		List<IDeckCard> SacrificesCards { get; }

		string Source { get; }
	}
	public interface IDataEventCardTraitify : IDataEventBase, IEventBase
	{
		string CardId { get; }

		List<ICardBase> Sacrifices { get; }

		List<IDeckCard> SacrificesCards { get; }
	}
	public interface IDataEventCardXpChanged : IDataEventBase, IEventBase
	{
		DataEventCardXpPlace DataEventPlace { get; }

		string CardId { get; }

		int GainedCardExp { get; }

		string Source { get; }

		bool IsBattleWin { get; }

		IReadOnlyDictionary<ConfigEnums.ResourceType, (int, int)> ResourceSpendDict { get; }

		IReadOnlyDictionary<IDeckCard, int> CardSpendDict { get; }

		int SparringPitSlotIndex { get; }

		int SparringPitSlotLevel { get; }

		bool IsSparringPitLevelUp { get; }

		int SparringPitTimeLevelUp { get; }

		int TimeFromPrevious { get; }
	}
	public interface IDataEventCheatDetected : IDataEventBase, IEventBase
	{
		AntiCheatState AntiCheatState { get; }

		string CheatReason { get; }
	}
	public interface IDataEventClaimMissionReward : IDataEventBase, IEventBase
	{
		IConfigMission MissionConfig { get; }

		bool IsRewardFromAd { get; }
	}
	public interface IDataEventCodexChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventDayCircleChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventDeckCardChanged : IDataEventBase, IEventBase
	{
		IDataModelCard DeckCard { get; }

		bool IsUpdateAutoEquipDeck { get; }
	}
	public interface IDataEventDeckCardsChanged : IDataEventBase, IEventBase
	{
		IReadOnlyList<IDataModelCard> Cards { get; set; }
	}
	public interface IDataEventDeckChanged : IDataEventBase, IEventBase
	{
		string ChangedDeckId { get; }
	}
	public interface IDataEventDeckCreated : IDataEventBase, IEventBase
	{
		string DeckId { get; }

		bool IsGodsDeck { get; }
	}
	public interface IDataEventDeckEquipUnEquipCard : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventDungeonUnlocked : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventFuseRefresh : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventFuseUpdateAlerts : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventGainStars : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventGodsCardChanged : IDataEventBase, IEventBase
	{
		IDataModelCard Card { get; }
	}
	public interface IDataEventGodsCardCollected : IDataEventBase, IEventBase
	{
		string CardName { get; }

		SourceData Source { get; }
	}
	public interface IDataEventGodsCardsChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventGodsCardUpgraded : IDataEventBase, IEventBase
	{
		string CardId { get; }

		GodsCardUpdateType GodsCardUpdateType { get; }
	}
	public interface IDataEventGodsGlobalStrengthMultiplChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventGodsShardsChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventGuildBossChestClaimed : IDataEventBase, IEventBase
	{
		ConfigEnums.GuildBossDifficulty BossDifficulty { get; }

		string BossName { get; }

		IReadOnlyList<IDataModelItem> Rewards { get; }

		string ChestId { get; }

		bool IsExtraChest { get; }
	}
	public interface IDataEventGuildBossChestUnlocked : IDataEventBase, IEventBase
	{
		IConfigGuildBossDifficulty BossDifficultyConfig { get; }

		string ChestId { get; }

		long Damage { get; }
	}
	public interface IDataEventGuildBossDifficultyUnlocked : IDataEventBase, IEventBase
	{
		ConfigEnums.GuildBossType BossType { get; }

		ConfigEnums.GuildBossDifficulty BossDifficulty { get; }
	}
	public interface IDataEventGuildFragmentsHelpChanged : IDataEventBase, IEventBase
	{
		bool IsTimeOutReset { get; }

		bool IsResetCooldown { get; }
	}
	public interface IDataEventGuildFragmentsHelpReceived : IDataEventBase, IEventBase
	{
		IReadOnlyList<UserFragmentsDonationInfo> DonationHistory { get; }

		string CardId { get; }

		bool IsRealTimeDonation { get; }
	}
	public interface IDataEventGuildFragmentsSendEnd : IDataEventBase, IEventBase
	{
		string HelpId { get; }

		IReadOnlyList<IDataModelItem> Loot { get; }
	}
	public interface IDataEventGuildLegendarySundayChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventGuildQuestRewardCollected : IDataEventBase, IEventBase
	{
		string QuestId { get; }

		IReadOnlyList<IDataModelItem> Rewards { get; }
	}
	public interface IDataEventGuildShopChanged : IDataEventBase, IEventBase
	{
		GuildShopChangedType GuildShopChangedType { get; }
	}
	public interface IDataEventGuildShopItemPurchased : IDataEventBase, IEventBase
	{
		string SlotId { get; }

		int BuyCount { get; }
	}
	public interface IDataEventGuildWarDailyRewardsClaimed : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventGuildWarRewardClaimed : IDataEventBase, IEventBase
	{
		int Amount { get; }

		string Source { get; }

		bool IsOffenseMvp { get; }

		bool IsDefenseMvp { get; }
	}
	public interface IDataEventLetterChanged : IDataEventBase, IEventBase
	{
		IDataModelLetter Letter { get; set; }
	}
	public interface IDataEventLettersChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventLevelUp : IDataEventBase, IEventBase
	{
		int LevelFrom { get; }

		int LevelTo { get; }
	}
	public interface IDataEventLiveOpsChanged : IDataEventBase, IEventBase
	{
		string EventId { get; }
	}
	public interface IDataEventLiveOpsEnded : IDataEventBase, IEventBase
	{
		string EventId { get; }
	}
	public interface IDataEventLiveOpsLootClaim : IDataEventBase, IEventBase
	{
		IReadOnlyList<IDataModelItem> Loot { get; }

		string EventId { get; }
	}
	public interface IDataEventLiveOpsMissionClaim : IDataEventBase, IEventBase
	{
		List<string> MissionIds { get; }
	}
	public interface IDataEventLiveOpsRefresh : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventLiveOpsScoreChanged : IDataEventBase, IEventBase
	{
		string EventId { get; }
	}
	public interface IDataEventLootOverflow : IDataEventBase, IEventBase
	{
		bool IsCards { get; }

		bool IsEquipments { get; }
	}
	public interface IDataEventLootOverflowToMail : IDataEventBase, IEventBase
	{
		bool IsWaitReact { get; }

		bool IsCards { get; }

		bool IsEquipments { get; }
	}
	public interface IDataEventLuckyBoardTriggered : IDataEventBase, IEventBase
	{
		string PackId { get; }
	}
	public interface IDataEventMakeFoilCard : IDataEventBase, IEventBase
	{
		IDataModelCard CardModel { get; }

		bool IsMigration { get; }

		string Source { get; }

		int FoilCardsCount { get; }
	}
	public interface IDataEventMarketItemPurchased : IDataEventBase, IEventBase
	{
		ConfigEnums.ResourceType SpendResource { get; }

		int SpendAmount { get; }

		IDataModelItem BuyItem { get; }
	}
	public interface IDataEventMarketLootRefresh : IDataEventBase, IEventBase
	{
		bool IsBuy { get; }

		int TimeToFree { get; }
	}
	public interface IDataEventMarketSlotPurchased : IDataEventBase, IEventBase
	{
		int SlotId { get; }
	}
	public interface IDataEventMissionComplete : IDataEventBase, IEventBase
	{
		IDataModelMission Mission { get; }
	}
	public interface IDataEventNotificationsReceiveBattlePassExp : IDataEventBase, IEventBase
	{
		string EventId { get; }

		int EventScore { get; }

		SourceData Source { get; }
	}
	public interface IDataEventNotificationsReceiveEventCurrency : IDataEventBase, IEventBase
	{
		string EventId { get; }

		IReadOnlyList<IDataModelItem> Items { get; }
	}
	public interface IDataEventNotificationsReceiveEventScore : IDataEventBase, IEventBase
	{
		string EventId { get; }

		int EventScore { get; }

		SourceData Source { get; }
	}
	public interface IDataEventNotificationsReceiveSoftCurrency : IDataEventBase, IEventBase
	{
		string EventId { get; }

		int EventScore { get; }
	}
	public interface IDataEventOfferPurchased : IDataEventBase, IEventBase
	{
		string OfferId { get; }

		IReadOnlyList<IDataModelItem> Rewards { get; }
	}
	public interface IDataEventOffersChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventOnLogin : IDataEventBase, IEventBase
	{
		ConfigEnums.LoginSourceType SourceType { get; }

		IAuthProvider Provider { get; }

		bool FirstTime { get; }
	}
	public interface IDataEventPlayerBanStatusChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventPlayerNameChanged : IDataEventBase, IEventBase
	{
		string OldName { get; }

		string NewName { get; }
	}
	public interface IDataEventResourceChanged : IDataEventBase, IEventBase
	{
		ConfigEnums.ResourceType ResourceType { get; }

		int Amount { get; }
	}
	public interface IDataEventResourcesChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventRewardedVideoSkipped : IDataEventBase, IEventBase
	{
		SourceData Source { get; }
	}
	public interface IDataEventShopPackPurchase : IDataEventBase, IEventBase
	{
		string PackId { get; }

		bool IsAdReward { get; }
	}
	public interface IDataEventSoftCurrencyChanged : IDataEventBase, IEventBase
	{
		string SoftCurrencyId { get; }

		int Count { get; }

		int NewValue { get; }
	}
	public interface IDataEventSoulsMixed : IDataEventBase, IEventBase
	{
		ConfigEnums.ResourceType TargetSoul { get; }

		int Amount { get; }
	}
	public interface IDataEventSparingPitCardsChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventSparringPitUpgraded : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventSummon : IDataEventBase, IEventBase
	{
		IReadOnlyList<ISummonItem> SummonedItems { get; }
	}
	public interface IDataEventSummonLiveOpsChanged : IDataEventBase, IEventBase
	{
		List<ISummonLiveOpsAnalytics> Analytics { get; }
	}
	public interface ISummonLiveOpsAnalytics
	{
		string Id { get; set; }

		int Value { get; set; }

		bool IsClaim { get; set; }
	}
	public interface IDataEventTempleRaiding : IDataEventBase, IEventBase
	{
		public enum EventType
		{
			Init,
			Complete,
			Exit,
			Resume,
			Outcome
		}

		public enum TileContent
		{
			Empty,
			RandomReward,
			Stone
		}

		string Id { get; }

		int Stage { get; }

		EventType Type { get; }

		TileContent Content { get; }

		IConfigTempleRaiding Config { get; }

		IEnumerable<RectInt> Items { get; }

		IReadOnlyList<IDataModelItem> Loot { get; }

		Vector2Int Cell { get; }

		int ClosedTilesCounter { get; }

		int EmptyTilesCounter { get; }

		int StoneTilesCounter { get; }

		int RewardTilesCounter { get; }

		int UnlockedStones { get; }
	}
	public interface IDataEventTimeReduced : IDataEventBase, IEventBase
	{
		int ReduceTime { get; }

		int LeftTimeAfterReduce { get; }

		string Placement { get; }

		SourceData Source { get; }
	}
	public interface IDataEventTownHallCardClassUpgraded : IDataEventBase, IEventBase
	{
		ConfigEnums.CardClassType ClassType { get; }

		int ClassLevel { get; }
	}
	public interface IDataEventTownHallUpgraded : IDataEventBase, IEventBase
	{
		ConfigEnums.FractionType FractionType { get; }
	}
	public interface IDataEventUpdateAlerts : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventUpdateDailyMissions : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventUseResources : IDataEventBase, IEventBase
	{
		IReadOnlyCollection<IDataModelItem> Items { get; }
	}
	public interface IDataEventWheelOfFortuneSpin : IDataEventBase, IEventBase
	{
		bool IsGoldSpin { get; }

		int Counter { get; }

		IReadOnlyList<IDataModelItem> Reward { get; }

		ConfigEnums.ResourceType Currency { get; }

		int CurrencyAmount { get; }
	}
	public interface IDataFragmentSummonEvent : IDataEventBase, IEventBase
	{
		IConfigCard CardConfig { get; }
	}
	public interface IDataFuseEvent : IDataEventBase, IEventBase
	{
		IReadOnlyList<IDeckCard> FusedCards { get; }

		string FuseId { get; }
	}
	public interface IDataLevelUpEquipmentChanged : IDataEventBase, IEventBase
	{
		IDataModelEquipment LevelUpEquipment { get; }

		bool IsSuccess { get; }

		int Price { get; }

		int StartLevel { get; }
	}
	public interface IDataRemovedNewBadgeChanged : IDataEventBase, IEventBase
	{
		IDataModelEquipment EquipmentId { get; }
	}
	public interface IDataResetActivityRewardsEvent : IDataEventBase, IEventBase
	{
	}
	public interface IDataSellEquipments : IDataEventBase, IEventBase
	{
	}
	public interface ITowerCheckpointProgress
	{
		int GoldCollected { get; set; }

		int DefeatedEnemies { get; set; }

		int StartFloor { get; set; }

		int ChestCollected { get; set; }

		int MaxProgress { get; set; }
	}
	public interface IDataModelAdRewards
	{
		IReadOnlyDictionary<string, int> RewardCategories { get; }

		IReadOnlyDictionary<string, IDataModelAdRewardsPlaceCategory> Places { get; }

		int Counter { get; }

		int TowerCounter { get; }
	}
	public interface IDataModelAdRewardsPlace
	{
		int Counter { get; }
	}
	public interface IDataModelAdRewardsPlaceCategory
	{
		int DayCount { get; }

		int ConsecutiveCount { get; }

		int TotalCount { get; }

		long CooldownTime { get; }
	}
	public sealed class DataMissionConditions
	{
		private readonly Dictionary<string, int> _numbers;

		private readonly Dictionary<string, string> _strings;

		private readonly Dictionary<string, IReadOnlyList<string>> _stringsCollection;

		public IReadOnlyDictionary<string, int> Numbers
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, string> Strings
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, IReadOnlyList<string>> StringsCollection
		{
			get
			{
				throw null;
			}
		}

		public DataMissionConditions()
		{
			throw null;
		}

		public bool HasKey(string key)
		{
			throw null;
		}

		public void AddNumber(string key, int valueNumber)
		{
			throw null;
		}

		public void AddString(string key, string valueString)
		{
			throw null;
		}

		public void AddStringsCollection(string key, IReadOnlyList<string> valueStrings)
		{
			throw null;
		}
	}
	public interface IBattleDataCardEffect
	{
		string TargetCardId { get; }

		bool IsTargetCardEnemy { get; }

		string SourceCardId { get; }

		List<string> Tags { get; }
	}
	public interface IBattleDataDeadResult
	{
		string CardConfigId { get; }

		IReadOnlyList<string> LastAttackingCardTags { get; }

		int TurnWhenDied { get; }
	}
	public interface IDataModelCardClass
	{
		int ClassId { get; }

		int Level { get; }
	}
	public interface IDataModelCardClasses
	{
		IReadOnlyList<IDataModelCardClass> CardClasses { get; }

		int GetCardClassLevel(ConfigEnums.CardClassType classType);
	}
	public interface IDataModelCardSkin
	{
		string SkinId { get; }

		int Level { get; }

		string AttachedCardId { get; }

		bool IsSelected { get; }
	}
	public interface IDataModelCardSkins
	{
		IReadOnlyList<IDataModelCardSkin> CardSkins { get; }

		IEnumerable<IDataModelCardSkin> GetAttachedSkins(string cardId);

		IDataModelCardSkin GetAttachedSkin(string cardId, string skinId);

		IDataModelCardSkin GetSelectedSkinOnCard(string cardId);

		IDataModelCardSkin FindSkin(Func<IDataModelCardSkin, bool> predicate);

		int GetAvailableCountBySkinId(string skinId);
	}
	public interface IDataModelGods
	{
		IReadOnlyList<IDataModelCard> Cards { get; }

		IReadOnlyDictionary<string, int> Shards { get; }

		IReadOnlyDictionary<string, bool> NewFoundedCards { get; }

		bool HasShard(string cardId, int amount);

		float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType);

		bool IsNewCard(string cardId);

		bool IsAnyNewCardByType(ConfigEnums.CardTypes cardType);

		int NewCardsCount();
	}
	public interface IDataModelGodsDecks
	{
		IReadOnlyDictionary<string, IDataModelDeck> Decks { get; }

		bool HasDeck(string deckName);

		IDataModelDeck GetDeck(string deckName);
	}
	public interface IDataModelGuildBoss
	{
		int Revision { get; }

		bool IsActive { get; }

		IReadOnlyDictionary<ConfigEnums.GuildBossDifficulty, IDataModelGuildBossDifficulty> Difficulties { get; }

		ConfigEnums.GuildBossDifficulty OpenDifficulty { get; }
	}
	public interface IDataModelGuildBossChest
	{
		string Chest { get; }

		int Damage { get; }

		GuildBossChestRewardType RewardType { get; }
	}
	public interface IDataModelGuildBossDifficulty
	{
		long Damage { get; }

		IReadOnlyList<IDataModelGuildBossChest> Chests { get; }
	}
	public interface IDataModelGuildBosses
	{
		IReadOnlyDictionary<ConfigEnums.GuildBossType, IDataModelGuildBoss> Bosses { get; }

		IReadOnlyList<string> UsedCards { get; }

		bool IsUnlockedShow { get; }

		bool IsAlert { get; }
	}
	public interface IDataModelGuildChat
	{
		int ReadAnnouncementRevision { get; }

		int CloseAnnouncementRevision { get; }

		string Cursor { get; }

		string LastReadMessageId { get; }

		long LastReadMessageCreateTime { get; }

		int SentMessagesCount { get; }

		long GuildLastEditTicks { get; }
	}
	public interface IDataModelGuildFragments
	{
		bool IsHelpRequestCooldown { get; }

		bool IsFragmentDonateCooldown { get; }

		string FragmentHelpMessageId { get; }

		string FragmentHelpCardId { get; }

		long FragmentHelpTime { get; }

		long FragmentHelpTimeout { get; }

		IReadOnlyDictionary<string, int> FragmentHelpDonation { get; }

		IReadOnlyDictionary<string, IDataModelGuildsDonation> FragmentOfflineHelpDonation { get; }
	}
	public interface IDataModelGuilds
	{
		string GuildId { get; }

		GuildRole GuildRole { get; }

		bool IsLegendarySundayActive { get; }

		bool IsShowJoinedPopUp { get; }

		bool IsShowKickedPopUp { get; }

		bool IsQuestsNewAlert { get; }

		int GuildLevel { get; }

		int JoinGuildLevel { get; }

		IReadOnlyDictionary<int, bool> LevelRewards { get; }
	}
	public interface IDataModelGuildsDonation
	{
		string UserName { get; }

		int Count { get; }
	}
	public interface IDataModelGuildShop
	{
		IReadOnlyDictionary<string, int> Limits { get; }

		IReadOnlyDictionary<string, long> TimerSlots { get; }

		int TimerSlotsAlert { get; }

		bool IsAlert { get; }
	}
	public interface IDataModelGuildWarDailyReward
	{
		string WarId { get; }

		bool IsClaimed { get; }

		string GuildId { get; }

		long StartTimeTicks { get; }
	}
	public interface IDataModelGuildWars
	{
		string CurrentWarId { get; }

		IReadOnlyList<IDataModelGuildWarDailyReward> DailyReward { get; }

		IReadOnlyList<string> UsedCards { get; }

		long JoinDateTicks { get; }

		IReadOnlyList<IDataModelGuildWarSeasonReward> SeasonRewards { get; }

		bool IsNewWarAlert { get; }

		long WarEnergyRefreshTimeTicks { get; }
	}
	public interface IDataModelGuildWarSeasonReward
	{
		int Week { get; }

		int Year { get; }

		bool IsClaimed { get; }
	}
	public interface IGuildWarDayliReward
	{
		string WarId { get; }

		IReadOnlyList<IDataModelItem> MvpDefenseLoot { get; }

		IReadOnlyList<IDataModelItem> MvpAttackLoot { get; }

		IReadOnlyList<IDataModelItem> Loot { get; }
	}
	public enum DataArenaLogType
	{
		Unknown,
		Defend,
		Attack
	}
	public interface IDataModelArenaLog
	{
		bool IsWin { get; }

		DateTime Time { get; }

		DataArenaLogType Type { get; }

		int CupsDelta { get; }

		IDataModelArenaPlayer Enemy { get; }

		NetworkGuildInfo GuildInfo { get; }
	}
	public interface IDataModelArenaPlayer
	{
		string Id { get; }

		int Cups { get; }

		int Rank { get; }

		string Name { get; }

		int Position { get; }

		string Avatar { get; }

		bool IsDefendTime { get; }

		DataTypes.Leagues League { get; }

		IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction { get; }

		IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses { get; }

		IReadOnlyDictionary<string, int> Traits { get; }

		IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins { get; }

		IReadOnlyList<IDataModelCard> CardsDefendData { get; }

		IReadOnlyList<IDataModelCard> CardsAttackData { get; }

		int DeckPowerDefend { get; }

		int HistoricalDeckPower { get; }

		bool Bot { get; }

		DataTypes.PlayerDifficulty Difficulty { get; }

		long LastSyncTime { get; }

		long TimeServer { get; }

		bool IsSubscription { get; }

		IReadOnlyList<IDataModelCard> Cards0 { get; }

		IReadOnlyList<IDataModelCard> Cards1 { get; }

		IReadOnlyList<IDataModelCard> Cards2 { get; }

		IReadOnlyList<IDataModelCard> CardsGods0 { get; }

		IReadOnlyList<IDataModelCard> CardsGods1 { get; }

		IReadOnlyList<IDataModelCard> CardsGods2 { get; }

		void LoadDecks(IReadOnlyList<string> deckIds, IReadOnlyList<NetworkPlayerDeck> decks);

		float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType);

		int GetTraitLevel(IConfigCard card, string cardId);

		bool Equals(IDataModelArenaPlayer other);
	}
	public interface IDataModelArena
	{
		int Cups { get; }

		DataTypes.Leagues League { get; }

		int Position { get; }

		IDataModelArenaPlayer ActiveEnemy { get; }

		int StartsCount { get; }

		bool IsLeaguesChanged { get; }

		int RankingLeague { get; }

		IReadOnlyList<IDataModelArenaPlayer> Leaderboard { get; }

		Dictionary<string, NetworkGuildInfo> GuildsShortInfo { get; }

		string ListId { get; }

		string LeagueSeasonChestId { get; }

		IReadOnlyList<string> WinHistory { get; }

		IReadOnlyList<DataTypes.Leagues> UnclaimedRewards { get; }

		int CrystalLeagueRewardPosition { get; }

		long LastBattleTimestamp { get; }

		IReadOnlyDictionary<int, DataTypes.Leagues> CompletedMissionsLeagues { get; }

		IReadOnlyDictionary<int, DataTypes.Leagues> UnclaimedMissionsRewards { get; }

		bool IsValidDeckCards(IReadOnlyList<IDataModelCard> cards);
	}
	public static class DataModelUserExtensions
	{
		public static bool IsPlayerOnline(IDataModelArenaPlayer dataModel)
		{
			throw null;
		}

		public static bool IsPlayerOnline(NetworkUserInfo dataModel)
		{
			throw null;
		}

		private static bool IsPlayerOnline(long timeServer, long lastSyncTime)
		{
			throw null;
		}

		public static TimeSpan GetOnlineTimeAgo(IDataModelArenaPlayer dataModel)
		{
			throw null;
		}
	}
	public interface IDataModelArenaGuildInfo
	{
		string Id { get; }

		string Name { get; }

		string AvatarUrl { get; }
	}
	public interface IDataModelArenaInfo
	{
		IReadOnlyList<IDataModelArenaPlayer> Enemies { get; }

		IReadOnlyList<IDataModelArenaLog> Logs { get; }
	}
	public interface IDataModelCampaign
	{
		IReadOnlyList<IDataModelProgressCampaign> Progress { get; }

		int LastCampaignEpisodeEntered { get; }

		int LastCampaignLevelEntered { get; }
	}
	public interface IDataModelCard
	{
		IConfigCard ConfigCard { get; }

		string Id { get; }

		string ConfigId { get; }

		int Rank { get; }

		int Level { get; }

		int Exp { get; }

		int Ascension { get; }

		IReadOnlyList<int> AbilityLevels { get; }

		IReadOnlyList<IDataModelEquipment> Equipments { get; }

		bool IsOld { get; }

		int FoilLevel { get; }

		string FQTN { get; }
	}
	public interface IDataModelDeck
	{
		IReadOnlyList<string> CardsIds { get; }

		string GetLeaderID { get; }

		string DeckID { get; }
	}
	public interface IDataModelDecks
	{
		IReadOnlyDictionary<string, IDataModelDeck> Decks { get; }

		IReadOnlyDictionary<string, IDataModelDeck> FrozenDecks { get; }

		string SelectedDeck { get; }

		string DefendDeck { get; }

		string SelectedGuildBossDeck { get; }

		string SelectedGuildWarAttackDeck { get; }

		string SelectedGuildWarDefendDeck { get; }

		string SelectedGuildWarGodsAttackDeck { get; }

		bool HasDeck(string deckName);

		IDataModelDeck GetDeck(string deckName);

		IDataModelDeck GetFrozenDeck(string deckName);

		int GetSelectedDeckIndex(ConfigEnums.DeckType deckType);

		string GetSelectedDeck(ConfigEnums.DeckType deckType);
	}
	public interface IDataModelDungeons
	{
		int LastDungeonsEpisodeEntered { get; }

		int LastDungeonsLevelEntered { get; }

		bool IsAlertDungeonsAllEnergy { get; }

		bool IsAlertDungeonsFactionEnergy { get; }

		IDataModelProgressDungeon GetProgress(string id);
	}
	public interface IDataModelEquipmentAttribute
	{
		EquipmentAttributeType Type { get; }

		int Level { get; }

		float Value { get; }

		string NameLoc { get; }

		string NameShortLoc { get; }

		bool IsPercent { get; }
	}
	public interface IDataModelEquipment
	{
		ulong Id { get; }

		EquipmentSlot EquipmentSlot { get; }

		EquipmentRarity Rarity { get; }

		int Rank { get; }

		int Level { get; }

		bool IsOld { get; }

		string IdAttributeConfig { get; }

		IReadOnlyList<IDataModelEquipmentAttribute> Attributes { get; }

		string SetId { get; }

		IConfigSetEquipment SetConfig { get; }

		ConfigEnums.FractionType FractionType { get; }

		string IconName { get; }

		string NameKey { get; }

		string SetIcon { get; }

		Color SetIconColor { get; }

		string SetNameLocKey { get; }

		string SetDescriptionLocKey { get; }

		int SetCountToBonus { get; }

		bool MultiSelectAttributes { get; set; }

		bool RandomSecondaryAttributes { get; set; }

		EquipmentViewEnum EquipmentView { get; }

		IConfigEquipmentElement EquipmentElementConfig { get; }

		float GetScore(IDeckCard card);

		bool IsSame(object obj);

		bool IsAttackTypes(out ConfigEnums.AttackTypes attackTypes);

		bool IsFractionType(out ConfigEnums.FractionType fractionType);
	}
	public interface IDataModelTower
	{
		bool IsActive { get; }

		int MaxProgress { get; }

		int LastProgress { get; }

		int MaxFloor { get; }

		IReadOnlyDictionary<string, int> PricesShiftIndex { get; }

		bool WasShownOpenPopup { get; }
	}
	public interface IDataModelFragmentSummon
	{
		IReadOnlyDictionary<string, int> Shards { get; }

		IReadOnlyDictionary<string, int> Limit { get; }
	}
	public interface IDataModelFuse
	{
		IReadOnlyList<string> IdShowedAlerts { get; }

		IReadOnlyList<string> ActiveFuses { get; }

		int GetLimit(string fuseId);

		string GetSelectedCardId(string fuseId, int slotIndex);

		bool IsCardIdSelected(string fuseId, string cardId);

		bool IsCardsInFuse(string cardId);

		bool IsAlertShowed(string id);
	}
	public interface IDataModelIAP
	{
		IDataPurchase GetLastPurchase(string productId);
	}
	public interface IDataModelInfo
	{
		int RateStatus { get; }

		bool IsShowArenaAlertFreeRefresh { get; }

		int GetAlertCounter(AlertType alertType);
	}
	public interface IDataModelLetter
	{
		string DynamicId { get; }

		string Id { get; }

		ulong UniqId { get; }

		LetterType Type { get; }

		int LTV { get; }

		DateTime StartTime { get; }

		DateTime EndTime { get; }

		float Duration { get; }

		LetterState State { get; }

		bool IsNew { get; }

		string Picture { get; }

		string Title { get; }

		string TitleEn { get; }

		string TitleRu { get; }

		string TitleDe { get; }

		string TitleFr { get; }

		string TitleEs { get; }

		string TitleIt { get; }

		string TitlePt { get; }

		string TitleJa { get; }

		string TitleZh { get; }

		string TitleKo { get; }

		string TitleUk { get; }

		string Text { get; }

		string TextEn { get; }

		string TextRu { get; }

		string TextDe { get; }

		string TextFr { get; }

		string TextEs { get; }

		string TextIt { get; }

		string TextPt { get; }

		string TextJa { get; }

		string TextZh { get; }

		string TextKo { get; }

		string TextUk { get; }

		bool HasDiscordInvite { get; }

		IReadOnlyList<IDataModelItem> Loot { get; }

		string Button { get; }

		string ButtonEn { get; }

		string ButtonRu { get; }

		string ButtonDe { get; }

		string ButtonFr { get; }

		string ButtonEs { get; }

		string ButtonIt { get; }

		string ButtonPt { get; }

		string ButtonJa { get; }

		string ButtonZh { get; }

		string ButtonKo { get; }

		string ButtonUk { get; }

		string Action { get; }

		bool HasLoot { get; }
	}
	public interface IDataModelMarketLootItem
	{
		string Id { get; }

		IDataModelItem Item { get; }

		int Price { get; }

		bool IsPurchase { get; }
	}
	public interface IDataModelMarketSlot
	{
		bool IsLock { get; }

		IDataModelMarketLootItem Item { get; }
	}
	public interface IDataModelMarket
	{
		DateTime GetRefreshTime { get; }

		IReadOnlyList<IDataModelMarketSlot> Slots { get; }

		IReadOnlyDictionary<string, int> GetBuyCap { get; }

		bool Refreshed { get; }
	}
	public interface IDataModelMission
	{
		string Id { get; }

		int Tier { get; }

		DataTypes.MissionType Type { get; }

		MissionTrigger Trigger { get; }

		IConfigMission Config { get; }

		bool IsAvailable { get; }

		bool IsCollected { get; }

		bool IsComplete { get; }

		bool IsLocked { get; }

		int ValueCurrent { get; }

		int TargetValue { get; }

		IDataModelMission PrevMission { get; }

		void CheckIsAvailable(IDataRootModelMissions missions);

		IReadOnlyList<IDataModelItem> GetReward(IGameRandom random = null);

		void ClearRewardCache();
	}
	public interface IDataModelNotifications
	{
		bool IsDisable { get; }

		bool DisabledSent { get; }

		int Timezone { get; }

		string Language { get; }

		string PushToken { get; }
	}
	public interface IDataOfferBase
	{
		string Id { get; }

		IReadOnlyList<IDataModelItem> Items { get; }

		IOfferConfig GetConfig();
	}
	public interface IDataOfferInactive : IDataOfferBase
	{
		int DaysInactive { get; }
	}
	public interface IDataOfferActive : IDataOfferBase
	{
		int BoughtCount { get; }

		bool IsBought { get; }

		bool IsActive { get; }

		float Weight { get; }

		DateTime StartTime { get; }

		DateTime EndTime { get; }

		bool IsShowPopUp { get; }

		bool IsCalendarAvailable { get; }

		bool IsAlerts { get; }

		bool IsMultiSelected { get; set; }
	}
	public interface IDataOffersStateCooldown
	{
		DateTime Unlocks { get; }
	}
	public interface IDataOffersStateStats
	{
		int Missed { get; }

		int Bought { get; }
	}
	public interface IDataOffersStateWeight
	{
		float Weight { get; }

		DateTime TriggerDate { get; }
	}
	public interface IDataOffersStateTriggers
	{
		string Id { get; }

		DateTime Trigger { get; }
	}
	public interface IDataStarterState
	{
		int Starter { get; }

		int StarterAlt { get; }

		int AddSmall { get; }

		int AddBig { get; }

		int MainCycle { get; }
	}
	public interface IDataModelOffersState
	{
		IReadOnlyList<IDataOfferActive> ActiveOffers { get; }

		IReadOnlyList<IDataOffersStateTriggers> ScheduledTriggers { get; }

		IReadOnlyList<IDataOffersStateTriggers> ScheduledAllTriggers { get; }

		IReadOnlyDictionary<string, IDataOffersStateWeight> WeightModifiers { get; }

		IReadOnlyDictionary<string, IDataOffersStateCooldown> Cooldown { get; }

		IReadOnlyDictionary<string, IDataOffersStateCooldown> ShowPopupCooldown { get; }

		IDataOffersStateStats OffersStats { get; }

		IDataStarterState StarterState { get; }

		IReadOnlyDictionary<string, DateTime> StatisticResets { get; }

		IReadOnlyDictionary<string, DateTime> StartTimeCooldown { get; }

		IReadOnlyList<IDataOfferInactive> RemovedOffers { get; }

		IReadOnlyList<IDataOfferBase> AllOffers { get; }

		IReadOnlyList<ConfigEnums.ResourceType> EssenseOfferGeneration { get; }
	}
	public interface IDataModelOffers
	{
		int MultiSelectAttackTypeIndex { get; }

		int MultiSelectFactionIndex { get; }
	}
	public interface IDataModelOffersSegments
	{
		IReadOnlyCollection<string> Segments { get; }
	}
	public interface IDataModelOfferwall
	{
		string LastOpenPopupTime { get; }
	}
	public interface IDataPlayer
	{
		bool Loaded { get; }

		IDataModelCampaign Campaign { get; }

		IDataModelTimers Timers { get; }

		IDataModelOffers Offers { get; }

		bool IsAvatarChanged { get; }

		bool IsNameChanged { get; }

		int Rank { get; }

		bool IsNewAvatar { get; }

		IReadOnlyList<string> FoundCards { get; }

		IReadOnlyList<string> NewFoundCards { get; }

		IReadOnlyList<string> ClaimRewardCards { get; }

		IReadOnlyCollection<IDataModelEquipment> Equipments { get; }

		IDataModelDecks Decks { get; }

		IReadOnlyList<IDataModelRewardDaily> DailyRewards { get; }

		int CurrentDailyRewardDay { get; }

		IReadOnlyList<IDataModelRewardActivity> ActivityRewards { get; }

		IDataModelMarket Market { get; }

		IDataModelFragmentSummon FragmentSummon { get; }

		int UnitsPoolCount { get; }

		int HeroesPoolCount { get; }

		IGameTime ServerTime { get; }

		DateTime ServerTimeWithPlayerShift { get; }

		DateTime ServerTimeUtc { get; }

		IDataModelArena Arena { get; }

		IDataModelArenaInfo ArenaInfo { get; }

		IDataModelTower Tower { get; }

		IDataRootModelMissions Missions { get; }

		IReadOnlyList<IDataModelShopPack> ShopPack { get; }

		IDataModelFuse Fuse { get; }

		IDataModelInfo Info { get; }

		int PurchasesCount { get; }

		IReadOnlyList<IDataModelLetter> Mail { get; }

		string PlayerName { get; }

		int AvatarIndex { get; }

		IReadOnlyList<int> AvailableAvatars { get; }

		bool IsBetaTest { get; }

		IDataModelAdRewards AdRewards { get; }

		IReadOnlyList<ConfigEnums.LockFeature> NeedShowWindow { get; }

		IReadOnlyDictionary<string, bool> Stages { get; }

		int GemMineLevel { get; }

		IReadOnlyList<IDataModelSparringPitSlot> PitSlots { get; }

		IDataModelGuilds Guilds { get; }

		IReadOnlyDictionary<int, bool> GuildsLevelRewards { get; }

		IDataModelGods Gods { get; }

		IDataModelCardClasses CardClasses { get; }

		IDataModelCardSkins CardSkins { get; }

		IReadOnlyDictionary<int, long> ActiveDays { get; }

		int CompletedBattlePuzzles { get; }

		bool IsStartMiniGameComplete { get; }

		int LastUnlockedBattlePuzzle { get; }

		int HistoricalDeckPower { get; }

		string SubscriptionId { get; }

		long SubscriptionRewardTime { get; }

		int ActiveTime { get; set; }

		int CardLevelCapLevel { get; }

		IDataModelTraits Traits { get; }

		IDataModelGuildBosses GuildBosses { get; }

		IDataModelGuildWars GuildWars { get; }

		IDataModelGuildFragments GuildFragments { get; }

		IDataModelGuildShop GuildShop { get; }

		IDataModelGodsDecks GodsDecks { get; }

		IDataModelOffersState OffersState { get; }

		IDataModelOffersSegments OffersSegments { get; }

		IDataModelSettings Settings { get; }

		IDataModelDungeons Dungeons { get; }

		IDataModelGuildChat GuildChat { get; }

		IDataModelIAP IAP { get; }

		IDataModelOfferwall Offerwall { get; }

		IDataModelNotifications Notifications { get; }

		IDataRootModelLiveOps RootLiveOps { get; }

		IDataModelSeeds Seeds { get; }

		TimeSpan GetTimeShift();

		TimeSpan GetCheatTimeShift();

		TimeSpan GetServerCheatTimeShift();

		TimeSpan GetTotalTimeShift();

		DateTime GetTimeWithShift(DateTime time);

		int GetResourceCount(ConfigEnums.ResourceType resourceType);

		bool HasResource(ConfigEnums.ResourceType resourceType, int count);

		IEnumerable<IDataModelCard> GetAllCards();

		List<IDataModelCard> GetAllCardsOfType(ConfigEnums.CardTypes type);

		List<IDataModelCard> GetAllCardsName(string name);

		bool IsCardInDeck(string cardId);

		IDataModelDeck GetSelectedDeckData();

		int GetTownHallLevel(ConfigEnums.FractionType fractionType);

		bool IsDungeonAlert(bool isAllFactions);

		bool IsCardInFavorites(string cardId);

		bool IsFeatureOpenContains(ConfigEnums.LockFeature feature);

		int GetStatistic(string key, int defaultValue = 0);

		bool HasCardShard(string cardId, int amount);

		bool IsNewbie();

		string GetReport();

		bool IsUnlockFeature(ConfigEnums.UnlockFeature feature);

		bool IsNewFeature(ConfigEnums.LockFeature lockFeature);
	}
	public interface IDataModelProgressCampaign
	{
		int Status { get; }

		int Starts { get; }

		int GetWins(int difficult);

		int GetStars(int difficult);
	}
	public interface IDataModelProgressDungeonStage
	{
		int Status { get; }

		int Starts { get; }

		int GetWins(int difficult);
	}
	public interface IDataModelProgressDungeon
	{
		DateTime Start { get; }

		DateTime End { get; }

		IReadOnlyList<IDataModelProgressDungeonStage> Stages { get; }
	}
	public interface IDataModelRewardActivity
	{
		IReadOnlyList<IDataModelItem> Rewards { get; }

		bool IsClaim { get; }
	}
	public interface IDataModelRewardDaily
	{
		int Day { get; }

		IReadOnlyList<IDataModelItem> Rewards { get; }
	}
	public interface IDataModelSeeds
	{
		int GetSeed<T>() where T : IDataRequest;
	}
	public interface IDataModelSettings
	{
		bool DontShowSacrificeCard3Stars { get; }

		bool DontShowSacrificeCardWithEquipments { get; }

		bool DontShowPossibleUseCardInFuse { get; }

		bool DontShowSacrificeCardWithFoil { get; }

		bool IsUsingFastSacrificeRareCards { get; }

		bool IsUsingFastSacrificeEpicCards { get; }

		bool IsPriorityFastSacrificeBrews { get; }

		bool DontShowSacrificeCardTrait { get; }

		bool DontShowSacrificeCardSkins { get; }

		int EquipmentUpgradeOption { get; }
	}
	public interface IDataModelShopPack
	{
		string Id { get; }

		bool IsCanShow { get; }

		bool InCoolDown { get; }

		DateTime GetUpdateTime { get; }

		int CountBuys { get; }

		bool IsNeedShowAlert();
	}
	public interface IDataModelSparringPitSlot
	{
		int Level { get; }

		string CardId { get; }

		DateTime Timer { get; }

		int TimeToLevelUp { get; }
	}
	public enum KeysStatisticLegacy
	{
		PaymentSegment,
		MaxStage,
		ArenaCups,
		MatchMakingVersion,
		DeckPower,
		Gold,
		Gems,
		FreeUnitSlots,
		FreeHeroesSlots,
		InAppGemPurchases,
		CardsAtMaxLevel4Stars,
		CardsAtMaxLevel5Stars,
		CardsAtMaxLevel6Stars,
		CardsAtMaxLevel7Stars,
		CardsAtMaxLevel8Stars,
		CardsAtMaxLevel9Stars,
		CardsAtMaxLevelSwamplands,
		CardsAtMaxLevelWasteland,
		CardsAtMaxLevelStormMountains,
		CardsAtMaxLevelOutsiders,
		CardsAtMaxLevelNecropolis,
		CardsAtMaxLevelLostCoast,
		CardsAtMaxLevelKalam,
		CardsAtMaxLevelGreatForest,
		CardsAtMaxLevelFarLands,
		CardsAtMaxLevelDesert,
		MissedCardDrops,
		CardsAtMaxLevel1Stars,
		CardsAtMaxLevel2Stars,
		CardsAtMaxLevel3Stars,
		Rank,
		Version,
		RecentEpicSummons,
		RecentLegendarySummons,
		RecentInsufficientEpicSkillTomes,
		RecentInsufficientLegendarySkillTomes,
		RecentInsufficientGems,
		RecentInsufficientCoin,
		EpicSkillTomes,
		LegendarySkillTomes
	}
	public static class DataStatisticsKey
	{
		public const string TECH_GROUP = "TechGroup";

		public const string APP_START = "AppStart";

		public const string DAY_START = "DayStart";

		public const string COUNTRY = "Country";

		public const string MAX_STAGE = "MaxStage";

		public const string DECK_POWER = "DeckPower";

		public const string HISTORICAL_DECK_POWER = "HistoricalDeckPower";

		public const string GOLD = "Gold";

		public const string GEMS = "Gems";

		public const string FREE_UNIT_SLOTS = "FreeUnitSlots";

		public const string FREE_HEROES_SLOTS = "FreeHeroesSlots";

		public const string IN_APP_GEM_PURCHASES = "InAppGemPurchases";

		public const string RECENT_ENERGY_RESTORES = "RecentEnergyRestores";

		public const string RECENT_CAMPAIGN_LOSSES = "RecentCampaignLosses";

		public const string CARDS_AT_MAX_LEVEL1_STARS = "CardsAtMaxLevel1Stars";

		public const string CARDS_AT_MAX_LEVEL2_STARS = "CardsAtMaxLevel2Stars";

		public const string CARDS_AT_MAX_LEVEL3_STARS = "CardsAtMaxLevel3Stars";

		public const string CARDS_AT_MAX_LEVEL4_STARS = "CardsAtMaxLevel4Stars";

		public const string CARDS_AT_MAX_LEVEL5_STARS = "CardsAtMaxLevel5Stars";

		public const string CARDS_AT_MAX_LEVEL6_STARS = "CardsAtMaxLevel6Stars";

		public const string CARDS_AT_MAX_LEVEL7_STARS = "CardsAtMaxLevel7Stars";

		public const string CARDS_AT_MAX_LEVEL8_STARS = "CardsAtMaxLevel8Stars";

		public const string CARDS_AT_MAX_LEVEL9_STARS = "CardsAtMaxLevel9Stars";

		public const string CARDS_AT_MAX_LEVEL_SWAMPLANDS = "CardsAtMaxLevelSwamplands";

		public const string CARDS_AT_MAX_LEVEL_WASTELAND = "CardsAtMaxLevelWasteland";

		public const string CARDS_AT_MAX_LEVEL_STORM_MOUNTAINS = "CardsAtMaxLevelStormMountains";

		public const string CARDS_AT_MAX_LEVEL_OUTSIDERS = "CardsAtMaxLevelOutsiders";

		public const string CARDS_AT_MAX_LEVEL_NECROPOLIS = "CardsAtMaxLevelNecropolis";

		public const string CARDS_AT_MAX_LEVEL_LOST_COAST = "CardsAtMaxLevelLostCoast";

		public const string CARDS_AT_MAX_LEVEL_KALAM = "CardsAtMaxLevelKalam";

		public const string CARDS_AT_MAX_LEVEL_GREAT_FOREST = "CardsAtMaxLevelGreatForest";

		public const string CARDS_AT_MAX_LEVEL_FAR_LANDS = "CardsAtMaxLevelFarLands";

		public const string CARDS_AT_MAX_LEVEL_DESERT = "CardsAtMaxLevelDesert";

		public const string MISSED_CARD_DROPS = "MissedCardDrops";

		public const string RANK = "Rank";

		public const string VERSION = "Version";

		public const string JOIN_VERSION = "JoinVersion";

		public const string IS_NEWBIE = "IsNewbie";

		public const string RECENT_EPIC_SUMMONS = "RecentEpicSummons";

		public const string RECENT_LEGENDARY_SUMMONS = "RecentLegendarySummons";

		public const string RECENT_INSUFFICIENT_EPIC_SKILL_TOMES = "RecentInsufficientEpicSkillTomes";

		public const string RECENT_INSUFFICIENT_LEGENDARY_SKILL_TOMES = "RecentInsufficientLegendarySkillTomes";

		public const string RECENT_INSUFFICIENT_GEMS = "RecentInsufficientGems";

		public const string RECENT_INSUFFICIENT_COIN = "RecentInsufficientCoin";

		public const string DUNGEON_PLAY = "DungeonPlay";

		public const string DUNGEON_WIN = "DungeonWin";

		public const string DUNGEON_LOSE = "DungeonLose";

		public const string CAMPAIGN_PLAY = "CampaignPlay";

		public const string CAMPAIGN_WIN = "CampaignWin";

		public const string CAMPAIGN_LOSE = "CampaignLose";

		public const string ARENA_CUPS = "ArenaCups";

		public const string ARENA_LEAGUE = "ArenaLeague";

		public const string ARENA_PLAY = "ArenaPlay";

		public const string ARENA_WIN = "ArenaWin";

		public const string ARENA_LOSE = "ArenaLose";

		public const string ARENA_STARTS = "ArenaStars";

		public const string ObtainRank = "ObtainRank{0}";

		public const string Summon = "Summon";

		public const string SummonWithType = "Summon{0}";

		public const string GrowthFundOfferProgress = "GrowthFundProgress_{0}";

		public const string ProgressSummonWithType = "ProgressSummon{0}_{1}";

		public const string SPEND = "Spend";

		public const string CUSTOM_LTV = "CustomLTV";

		public const string AVG_PAYMENT = "AvgPayment";

		public const string AVG_PAYMENT_CENTS = "AvgPaymentCents";

		public const string MAX_PAYMENT = "MaxPayment";

		public const string MAX_PAYMENT_CENTS = "MaxPaymentCents";

		public const string FOIL_OWNED = "FOILOwned";

		public const string ANTI_CHEAT_STATE = "AntiCheatState";

		public const string ACTIVE_DAY = "ActiveDay";

		public const string ANTI_CHEAT_IMMUNE = "AntiCheatImmune";

		public const string NEWBIE_IMMUNE = "NewbieImmune";

		public const string AD_SHOWS = "AdShows";

		public const string AD_TICKET_USED = "AdTicketUsed";

		public const string AD_INTERSTITIAL_SHOWN = "InterstitialsShown";

		public const string AD_BLOCK = "AdBlock";

		public const string ARENA_MISSIONS_LOST_BATTLES = "ArenaMissionsLostBattles";

		public const string AB_GROUP = "ABGroup";

		public const string CONFIG_ID = "ConfigID";

		public const string PLATFORM = "Platform";

		public const string DISABLE_INTERSTITIAL_ADS = "DisableInterstitialAds";

		public const string MONEY_BOX = "MoneyBox";

		public const string WHEEL_OF_FORTUNE_GOLD_SPIN = "WheelOfFortuneGoldSpin";

		public const string WHEEL_OF_FORTUNE_SILVER_SPIN = "WheelOfFortuneSilverSpin";

		public const string SUM_DEPO_LAST_3DAYS = "SumDepoLast3days";

		public const string SUM_DEPO_LAST_7DAYS = "SumDepoLast7days";

		public const string SUM_DEPO_LAST_10DAYS = "SumDepoLast10days";

		public const string SUM_DEPO_LAST_14DAYS = "SumDepoLast14days";

		public const string SUM_DEPO_LAST_30DAYS = "SumDepoLast30days";

		public const string DAYS_SINCE_LAST_DEPO = "DaysSinceLastDepo";

		public const string SUBSCRIPTION_STATE = "SubscriptionState";

		public const string GUILD_WAR_BATTLE_STARTS = "GuildWarBattleStarts";

		public const string RECENT_INSUFFICIENT_SOULSTONE_MELEE_T1 = "RecentInsufficientSoulstoneMeleeT1";

		public const string RECENT_INSUFFICIENT_SOULSTONE_MELEE_T2 = "RecentInsufficientSoulstoneMeleeT2";

		public const string RECENT_INSUFFICIENT_SOULSTONE_MELEE_T3 = "RecentInsufficientSoulstoneMeleeT3";

		public const string RECENT_INSUFFICIENT_SOULSTONE_RANGED_T1 = "RecentInsufficientSoulstoneRangedT1";

		public const string RECENT_INSUFFICIENT_SOULSTONE_RANGED_T2 = "RecentInsufficientSoulstoneRangedT2";

		public const string RECENT_INSUFFICIENT_SOULSTONE_RANGED_T3 = "RecentInsufficientSoulstoneRangedT3";

		public const string RECENT_INSUFFICIENT_SOULSTONE_HERO_T1 = "RecentInsufficientSoulstoneHeroT1";

		public const string RECENT_INSUFFICIENT_SOULSTONE_HERO_T2 = "RecentInsufficientSoulstoneHeroT2";

		public const string RECENT_INSUFFICIENT_SOULSTONE_HERO_T3 = "RecentInsufficientSoulstoneHeroT3";

		public const string RECENT_INSUFFICIENT_SOULSTONE_NEUTRAL_T1 = "RecentInsufficientSoulstoneNeutralT1";

		public const string RECENT_INSUFFICIENT_SOULSTONE_NEUTRAL_T2 = "RecentInsufficientSoulstoneNeutralT2";

		public const string RECENT_INSUFFICIENT_SOULSTONE_NEUTRAL_T3 = "RecentInsufficientSoulstoneNeutralT3";

		public const string MAX_FLOOR = "MaxFloor";

		public static string GetSummonKey(string summonType)
		{
			throw null;
		}

		public static string GetGrowthFundProgressKey(string offerId)
		{
			throw null;
		}

		public static string GetGuaranteedCounterKey(string summonIndexType, string rarity)
		{
			throw null;
		}
	}
	public struct ResourceTimerData
	{
		public ConfigEnums.ResourceType ResourceType;

		public DateTime Timer;
	}
	public interface IDataModelTimers
	{
		DateTime GetTimer(TimersType value);

		void SetTimer(TimersType key, DateTime value);

		DateTime GetResource(ConfigEnums.ResourceType value);

		DateTime GetTempResource(ConfigEnums.ResourceType key);

		IEnumerable<ResourceTimerData> GetAllResourceTimers();
	}
	public interface IDataModelTrait
	{
		string CardId { get; }

		int Level { get; }
	}
	public interface IDataModelTraits
	{
		IReadOnlyList<IDataModelTrait> Traits { get; }

		int GetTraitLevel(string cardId);
	}
	public interface IDataRootModelMissions
	{
		IReadOnlyList<IDataModelMission> Missions { get; }

		IReadOnlyDictionary<DataTypes.MissionType, int> Tiers { get; }

		IDataModelMission GetMission(Func<IDataModelMission, bool> predicate);

		IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, bool> predicate);
	}
	public interface IDataModelBattlePass
	{
		string Id { get; }

		long AdWatchedTime { get; }

		bool IsTournamentAlert { get; }
	}
	public interface IDataModelBotsState
	{
		long CalculatedTime { get; }

		int LastScreenOpenedPoints { get; }

		IReadOnlyList<ILiveOpsEntity> Bots { get; }
	}
	public interface IDataModelLiveOps
	{
		LiveOpsStatus Status { get; }

		bool IsActiveStatus { get; }

		IReadOnlyList<IDataModelItem> Rewards { get; }

		int Points { get; }

		int Position { get; }

		bool IsNew { get; }

		bool IsAnnounced { get; }

		bool IsNeedStartedPopup { get; }

		bool IsNeedEndedPopup { get; }

		bool IsClaimed { get; }

		long UpdateTime { get; }

		long TriggeredTime { get; }

		long ShopRefreshTime { get; }
	}
	public interface IDataRootModelLiveOps
	{
		IReadOnlyDictionary<string, IDataModelLiveOps> LiveOps { get; }

		IDataModelTempleRaiding TempleRaiding { get; }

		IDataModelBattlePass BattlePass { get; }

		IReadOnlyDictionary<string, int> SeasonShownNewWeekPopUps { get; }
	}
	public interface IDataModelTempleRaiding
	{
		string Id { get; }

		int Level { get; }

		IReadOnlyCollection<bool> Field { get; }

		IReadOnlyList<IDataModelTempleRaidingItem> Items { get; }

		int ClosedTilesCounter { get; }

		int EmptyTilesCounter { get; }

		int StoneTilesCounter { get; }

		int RewardTilesCounter { get; }
	}
	public interface IDataModelTempleRaidingItem
	{
		Vector2Int Position { get; }
	}
	public sealed class DataRequestAdRewardBattleRewardShowed : DataBaseAdRewardClaimRequest<DataRequestAdRewardBattleRewardShowed, DataResultAdRewardBattleRewardShowed>
	{
		public string Category
		{
			get
			{
				throw null;
			}
		}

		public string Tag
		{
			get
			{
				throw null;
			}
		}

		public bool IsSkipTicket
		{
			get
			{
				throw null;
			}
		}

		public DataRequestAdRewardBattleRewardShowed()
		{
			throw null;
		}

		public DataRequestAdRewardBattleRewardShowed(SourceData source, bool isSkipTicket, string place, string category, string tag)
		{
			throw null;
		}
	}
	public sealed class DataResultAdRewardBattleRewardShowed : BaseResult
	{
		public DataResultAdRewardBattleRewardShowed()
		{
			throw null;
		}
	}
	public class DataRequestAdReward : DataBaseAdRewardClaimRequest<DataRequestAdReward, DataResultAdReward>
	{
		public Place PlaceType;

		public int SlotIndex;

		public TimeSpan LeftTime;

		public string PackId;

		public TimeSpan TimeReduce;

		public bool IsSkipTicket;

		public DataRequestAdReward()
		{
			throw null;
		}

		public DataRequestAdReward(Place place, string placeId, bool isSkipTicket)
		{
			throw null;
		}

		public DataRequestAdReward(Place place, string placeId, bool isSkipTicket, TimeSpan timeReduce)
		{
			throw null;
		}

		public DataRequestAdReward(Place place, string placeId, bool isSkipTicket, TimeSpan timeReduce, int slotIndex, TimeSpan leftTime)
		{
			throw null;
		}

		public DataRequestAdReward(Place place, string placeId, bool isSkipTicket, TimeSpan timeReduce, string packId)
		{
			throw null;
		}
	}
	public sealed class DataResultAdReward : BaseResult
	{
		public DataResultAdReward()
		{
			throw null;
		}
	}
	public enum Place
	{
		EliteFreeChip,
		SparringPit,
		TreasureTower,
		ActivityRewards,
		ShopItem,
		BattleCardResurrect,
		LuckyBoard,
		BattlePass,
		TempleRaiding
	}
	public sealed class DataRequestAdRewardBattleRewardSkip : DataBaseAdRewardClaimRequest<DataRequestAdRewardBattleRewardSkip, DataResultAdRewardBattleRewardSkip>
	{
		public string Category;

		public DataRequestAdRewardBattleRewardSkip(SourceData source, string place, string category)
		{
			throw null;
		}
	}
	public sealed class DataResultAdRewardBattleRewardSkip : BaseResult
	{
		public DataResultAdRewardBattleRewardSkip()
		{
			throw null;
		}
	}
	public class DataRequestAdRewardNotEnoughShowed : DataBaseAdRewardClaimRequest<DataRequestAdRewardNotEnoughShowed, DataResultAdRewardNotEnoughShowed>
	{
		public bool IsStamina;

		public bool IsSkipTicket;

		public DataRequestAdRewardNotEnoughShowed()
		{
			throw null;
		}

		public DataRequestAdRewardNotEnoughShowed(SourceData source, string place, bool isStamina, bool isSkipTicket)
		{
			throw null;
		}
	}
	public sealed class DataResultAdRewardNotEnoughShowed : BaseResult
	{
		public DataResultAdRewardNotEnoughShowed()
		{
			throw null;
		}
	}
	public class DataRequestAdRewardShowed : BaseRequest<DataRequestAdRewardShowed, DataResultAdRewardShowed>
	{
		public bool IsSkipTicket;

		public SourceData Source;

		public string Place;

		public DataRequestAdRewardShowed()
		{
			throw null;
		}

		public DataRequestAdRewardShowed(SourceData source, string place, bool isSkipTicket)
		{
			throw null;
		}
	}
	public sealed class DataResultAdRewardShowed : BaseResult
	{
		public DataResultAdRewardShowed()
		{
			throw null;
		}
	}
	public class DataRequestAdRewardsResetConsecutive : BaseRequest<DataRequestAdRewardsResetConsecutive, DataResultAdRewardsResetConsecutive>
	{
		public DataRequestAdRewardsResetConsecutive()
		{
			throw null;
		}
	}
	public sealed class DataResultAdRewardsResetConsecutive : BaseResult
	{
		public DataResultAdRewardsResetConsecutive()
		{
			throw null;
		}
	}
	public class DataRequestAdRewardSummonShowed : DataBaseAdRewardClaimRequest<DataRequestAdRewardSummonShowed, DataResultAdRewardSummonShowed>
	{
		public bool IsSkipTicket;

		public DataRequestAdRewardSummonShowed()
		{
			throw null;
		}

		public DataRequestAdRewardSummonShowed(SourceData source, string place, bool isSkipTicket)
		{
			throw null;
		}
	}
	public sealed class DataResultAdRewardSummonShowed : BaseResult
	{
		public DataResultAdRewardSummonShowed()
		{
			throw null;
		}
	}
	public class DataRequestSetAlertCounter : BaseRequest<DataRequestSetAlertCounter, DataResultSetAlertCounter>
	{
		public AlertType AlertType;

		public int Counter;

		public DataRequestSetAlertCounter(AlertType alertType, int counter)
		{
			throw null;
		}
	}
	public sealed class DataResultSetAlertCounter : BaseResult
	{
		public DataResultSetAlertCounter()
		{
			throw null;
		}
	}
	public class DataRequestSetShowArenaAlertFreeRefresh : BaseRequest<DataRequestSetShowArenaAlertFreeRefresh, DataResultSetShowArenaAlertFreeRefresh>
	{
		public bool State;

		public DataRequestSetShowArenaAlertFreeRefresh(bool state)
		{
			throw null;
		}
	}
	public class DataResultSetShowArenaAlertFreeRefresh : BaseResult
	{
		public DataResultSetShowArenaAlertFreeRefresh()
		{
			throw null;
		}
	}
	public sealed class AddPurchaseRequest : BaseRequest<AddPurchaseRequest, AddPurchaseRequestResult>
	{
		public AddPurchaseRequest()
		{
			throw null;
		}
	}
	public sealed class AddPurchaseRequestResult : BaseResult
	{
		public AddPurchaseRequestResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaBattleBegan : BaseRequest<DataRequestArenaBattleBegan, DataResultArenaBattleBegan>
	{
		public IDataModelArenaPlayer Enemy;

		public DataRequestArenaBattleBegan()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaBattleBegan : BaseResult
	{
		public DataResultArenaBattleBegan()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaBattleComplete : BaseRequest<DataRequestArenaBattleComplete, DataResultArenaBattleComplete>
	{
		public IDataModelArenaPlayer Enemy;

		public bool HaveDeadCards;

		public bool IsWin;

		public int FoilCards;

		public int CupsDelta;

		public DataTypes.Leagues EnemyLeague;

		public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects;

		public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult;

		public DataRequestArenaBattleComplete()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaBattleComplete : BaseResult
	{
		public List<IDataModelItem> Reward;

		public bool RefreshEnemies;

		public DataResultArenaBattleComplete()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaClaimReward : BaseRewardClaimRequest<DataRequestArenaClaimReward, DataResultArenaClaimReward>
	{
		public DataTypes.Leagues League;

		public int RankOld;

		public bool IsAutoClaim;

		public DataRequestArenaClaimReward()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaClaimReward : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public IReadOnlyList<IDataModelItem> RewardsTop100;

		public DataResultArenaClaimReward()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaInfo : BaseRequest<DataRequestArenaInfo, DataResultArenaInfo>
	{
		public IReadOnlyList<string> Ids;

		public NetworkResultArenaInfo Response;

		public bool UpdateUI;

		public DataRequestArenaInfo()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaInfo : BaseResult
	{
		public DataResultArenaInfo()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaLeaderboardInfo : BaseRequest<DataRequestArenaLeaderboardInfo, DataResultArenaLeaderboardInfo>
	{
		public NetworkResultArenaInfo Response;

		public DataRequestArenaLeaderboardInfo()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaLeaderboardInfo : BaseResult
	{
		public DataResultArenaLeaderboardInfo()
		{
			throw null;
		}
	}
	public class DataRequestArenaLeagueChanged : BaseRequest<DataRequestArenaLeagueChanged, DataResultArenaLeagueChanged>
	{
		public DataTypes.Leagues OldLeague;

		public DataRequestArenaLeagueChanged()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaLeagueChanged : BaseResult
	{
		public DataResultArenaLeagueChanged()
		{
			throw null;
		}
	}
	public class DataRequestArenaMissionsRewardsClaim : BaseRequest<DataRequestArenaMissionsRewardsClaim, DataResultArenaMissionsRewardsClaim>
	{
		public DataRequestArenaMissionsRewardsClaim()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaMissionsRewardsClaim : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public DataResultArenaMissionsRewardsClaim()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaRefill : BaseRequest<DataRequestArenaRefill, DataResultArenaRefill>
	{
		public DataRequestArenaRefill()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaRefill : BaseResult
	{
		public DataResultArenaRefill()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaRefresh : BaseRequest<DataRequestArenaRefresh, DataResultArenaRefresh>
	{
		public bool RefreshEnemies;

		public bool AutoRefresh;

		public NetworkResultArenaRefresh Response;

		public DataRequestArenaRefresh()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaRefresh : BaseResult
	{
		public DataResultArenaRefresh()
		{
			throw null;
		}
	}
	public class DataRequestArenaRefreshBotPreset : BaseRequest<DataRequestArenaRefreshBotPreset, DataResultArenaRefreshBotPreset>
	{
		public NetworkResultArenaRefresh Response;

		public DataRequestArenaRefreshBotPreset()
		{
			throw null;
		}
	}
	public class DataResultArenaRefreshBotPreset : BaseResult
	{
		public DataResultArenaRefreshBotPreset()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaSeasonComplete : BaseRequest<DataRequestArenaSeasonComplete, DataResultArenaSeasonComplete>
	{
		public DateTime SeasonStart;

		public DateTime SeasonEnd;

		public DataRequestArenaSeasonComplete()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaSeasonComplete : BaseResult
	{
		public bool RefreshEnemies;

		public DataResultArenaSeasonComplete()
		{
			throw null;
		}
	}
	public class DataRequestArenaSeasonStart : BaseRequest<DataRequestArenaSeasonStart, DataResultArenaSeasonStart>
	{
		public DataRequestArenaSeasonStart()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaSeasonStart : BaseResult
	{
		public DataResultArenaSeasonStart()
		{
			throw null;
		}
	}
	public class DataRequestArenaUpdateGuild : BaseRequest<DataRequestArenaUpdateGuild, DataResultArenaUpdateGuild>
	{
		public NetworkGuildInfo GuildInfo;

		public DataRequestArenaUpdateGuild()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaUpdateGuild : BaseResult
	{
		public DataResultArenaUpdateGuild()
		{
			throw null;
		}
	}
	public class DataRequestArenaUpdatePlayer : BaseRequest<DataRequestArenaUpdatePlayer, DataResultArenaUpdatePlayer>
	{
		public IDataModelArenaPlayer ArenaPlayer;

		public NetworkGuildInfo GuildInfo;

		public DataRequestArenaUpdatePlayer()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaUpdatePlayer : BaseResult
	{
		public DataResultArenaUpdatePlayer()
		{
			throw null;
		}
	}
	public abstract class BaseResult : IDataRequestResult
	{
		public readonly List<IDataEventBase> Events;

		IReadOnlyList<IDataEventBase> IDataRequestResult.Events
		{
			get
			{
				throw null;
			}
		}

		protected BaseResult()
		{
			throw null;
		}
	}
	public abstract class BaseRequest<TRequest, TResult> : IDataRequest<TRequest, TResult>, IDataRequest where TRequest : BaseRequest<TRequest, TResult> where TResult : IDataRequestResult, new()
	{
		private DateTime _dateTime;

		public virtual bool IsForced
		{
			get
			{
				throw null;
			}
		}

		public virtual string OperationId
		{
			get
			{
				throw null;
			}
		}

		public virtual bool IsNeedLogs
		{
			get
			{
				throw null;
			}
		}

		public int RandomSeed
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DateTime DateTime
		{
			get
			{
				throw null;
			}
		}

		public bool Success
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsFinished
		{
			get
			{
				throw null;
			}
		}

		public string Error
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		IDataRequestResult IDataRequest.Result
		{
			get
			{
				throw null;
			}
		}

		public TResult Result
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Action<TRequest> OnComplete
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Action<TRequest> OnError
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public void InvokeOnComplete()
		{
			throw null;
		}

		public void InvokeOnError()
		{
			throw null;
		}

		public void SetupSeed(int seed)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		protected BaseRequest()
		{
			throw null;
		}
	}
	public class DataBattlePassExpPurchaseRequest : BaseRequest<DataBattlePassExpPurchaseRequest, DataBattlePassExpPurchaseRequestResult>
	{
		public string BattlePassId;

		public int Price;

		public int ExpCount;

		public bool IsAdTicket;

		public DataBattlePassExpPurchaseRequest()
		{
			throw null;
		}

		public DataBattlePassExpPurchaseRequest(string battlePassId, int price, int expCount, bool isAdTicket)
		{
			throw null;
		}
	}
	public class DataBattlePassExpPurchaseRequestResult : BaseResult
	{
		public DataBattlePassExpPurchaseRequestResult()
		{
			throw null;
		}
	}
	public class DataBattlePassInitRequest : BaseRequest<DataBattlePassInitRequest, DataBattlePassInitRequestResult>
	{
		public string BattlePassId;

		public DataBattlePassInitRequest()
		{
			throw null;
		}

		public DataBattlePassInitRequest(string battlePassId)
		{
			throw null;
		}
	}
	public class DataBattlePassInitRequestResult : BaseResult
	{
		public DataBattlePassInitRequestResult()
		{
			throw null;
		}
	}
	public class DataBattlePassTournamentAlertRequest : BaseRequest<DataBattlePassTournamentAlertRequest, DataBattlePassTournamentAlertRequestResult>
	{
		public string BattlePassId;

		public DataBattlePassTournamentAlertRequest()
		{
			throw null;
		}

		public DataBattlePassTournamentAlertRequest(string battlePassId)
		{
			throw null;
		}
	}
	public class DataBattlePassTournamentAlertRequestResult : BaseResult
	{
		public DataBattlePassTournamentAlertRequestResult()
		{
			throw null;
		}
	}
	public class DataBattlePassTournamentUpdateRequest : BaseRequest<DataBattlePassTournamentUpdateRequest, DataBattlePassTournamentUpdateRequestResult>
	{
		public string SeasonId;

		public string TournamentId;

		public int Income;

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public DataBattlePassTournamentUpdateRequest()
		{
			throw null;
		}

		public DataBattlePassTournamentUpdateRequest(string seasonId, string tournamentId, int income, SourceData source)
		{
			throw null;
		}
	}
	public class DataBattlePassTournamentUpdateRequestResult : BaseResult
	{
		public DataBattlePassTournamentUpdateRequestResult()
		{
			throw null;
		}
	}
	public sealed class CampaignFinishBattleRequest : BaseRequest<CampaignFinishBattleRequest, CampaignFinishBattleResult>
	{
		public int Difficulty;

		public int Level;

		public int Chapter;

		public int MinimumCardLevel;

		public bool HaveDeadCards;

		public bool AutoBattle;

		public int InstantBattlesCounter;

		public IReadOnlyList<int> AutoSellEquipmentsRanks;

		public bool IsWin;

		public int Stars;

		public int FoilCards;

		public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects;

		public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult;

		public string TutorialStageId;

		public CampaignFinishBattleRequest()
		{
			throw null;
		}
	}
	public sealed class CampaignFinishBattleResult : BaseResult
	{
		public Dictionary<string, ICardLevelProgress> CardProgresses;

		public IReadOnlyList<IDataModelItem> Rewards;

		public CampaignFinishBattleResult()
		{
			throw null;
		}
	}
	public sealed class CampaignStartBattleRequest : BaseRequest<CampaignStartBattleRequest, CampaignStartBattleResult>
	{
		public int Difficulty;

		public int Level;

		public bool UseStamina;

		public CampaignStartBattleRequest()
		{
			throw null;
		}
	}
	public sealed class CampaignStartBattleResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Reward;

		public CampaignStartBattleResult()
		{
			throw null;
		}
	}
	public class DataRequestSetLastCampaignEpisodeEntered : BaseRequest<DataRequestSetLastCampaignEpisodeEntered, DataResultSetLastCampaignEpisodeEntered>
	{
		public int Episode;

		public DataRequestSetLastCampaignEpisodeEntered(int episode)
		{
			throw null;
		}
	}
	public class DataResultSetLastCampaignEpisodeEntered : BaseResult
	{
		public DataResultSetLastCampaignEpisodeEntered()
		{
			throw null;
		}
	}
	public class DataRequestSetLastCampaignLevelEntered : BaseRequest<DataRequestSetLastCampaignLevelEntered, DataResultSetLastCampaignLevelEntered>
	{
		public int Level;

		public DataRequestSetLastCampaignLevelEntered(int level)
		{
			throw null;
		}
	}
	public class DataResultSetLastCampaignLevelEntered : BaseResult
	{
		public DataResultSetLastCampaignLevelEntered()
		{
			throw null;
		}
	}
	public sealed class CardClassUpgradeRequest : BaseRequest<CardClassUpgradeRequest, CardClassUpgradeRequestResult>, IHasSourceData
	{
		public ConfigEnums.CardClassType CardClass;

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public CardClassUpgradeRequest()
		{
			throw null;
		}

		public CardClassUpgradeRequest(SourceData source, ConfigEnums.CardClassType cardClass)
		{
			throw null;
		}
	}
	public sealed class CardClassUpgradeRequestResult : BaseResult
	{
		public CardClassUpgradeRequestResult()
		{
			throw null;
		}
	}
	public class RemoveNewCardsBadgeRequest : BaseRequest<RemoveNewCardsBadgeRequest, RemoveNewCardsRequestResult>
	{
		public IEnumerable<string> CardIds;

		public RemoveNewCardsBadgeRequest()
		{
			throw null;
		}
	}
	public sealed class RemoveNewCardsRequestResult : BaseResult
	{
		public RemoveNewCardsRequestResult()
		{
			throw null;
		}
	}
	public sealed class SetFavoriteCardRequest : BaseRequest<SetFavoriteCardRequest, SetFavoriteCardRequestResult>
	{
		public string CardId;

		public SetFavoriteCardRequest()
		{
			throw null;
		}

		public SetFavoriteCardRequest(string cardId)
		{
			throw null;
		}
	}
	public sealed class SetFavoriteCardRequestResult : BaseResult
	{
		public SetFavoriteCardRequestResult()
		{
			throw null;
		}
	}
	public class CardConverterRequest : BaseRequest<CardConverterRequest, CardConverterResult>
	{
		public ConfigEnums.ResourceType ConvertType;

		public int ConvertCount;

		public ConfigEnums.ResourceType PriceType;

		public int Price;

		public IReadOnlyList<string> SacrificesCardIds;

		public CardConverterRequest()
		{
			throw null;
		}
	}
	public sealed class CardConverterResult : BaseResult
	{
		public CardConverterResult()
		{
			throw null;
		}
	}
	public class ResourceConverterRequest : BaseRequest<ResourceConverterRequest, ResourceConverterResult>
	{
		public string ConverterItemId;

		public ResourceConverterRequest()
		{
			throw null;
		}
	}
	public sealed class ResourceConverterResult : BaseResult
	{
		public ResourceConverterResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestUpgradeCardLevelCap : BaseRequest<DataRequestUpgradeCardLevelCap, DataResultUpgradeCardLevelCap>, IHasSourceData
	{
		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public DataRequestUpgradeCardLevelCap(SourceData source)
		{
			throw null;
		}
	}
	public sealed class DataResultUpgradeCardLevelCap : BaseResult
	{
		public DataResultUpgradeCardLevelCap()
		{
			throw null;
		}
	}
	public sealed class DataRequestAssignCardSkin : BaseRequest<DataRequestAssignCardSkin, DataRequestAssignCardSkinResult>
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public string CardSkinId
		{
			get
			{
				throw null;
			}
		}

		public DataRequestAssignCardSkin(string cardId, string cardSkinId)
		{
			throw null;
		}
	}
	public sealed class DataRequestAssignCardSkinResult : BaseResult
	{
		public DataRequestAssignCardSkinResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestResetCardSkin : BaseRequest<DataRequestResetCardSkin, DataRequestResetCardSkinResult>
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public string SkinId
		{
			get
			{
				throw null;
			}
		}

		public int Price
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType PriceResource
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> ReturnResources
		{
			get
			{
				throw null;
			}
		}

		public DataRequestResetCardSkin(string cardId, string skinId, int price, ConfigEnums.ResourceType priceResource, IReadOnlyDictionary<ConfigEnums.ResourceType, int> returnResources)
		{
			throw null;
		}
	}
	public sealed class DataRequestResetCardSkinResult : BaseResult
	{
		public DataRequestResetCardSkinResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestSelectCardSkin : BaseRequest<DataRequestSelectCardSkin, DataRequestSelectCardSkinResult>
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public string CardSkinId
		{
			get
			{
				throw null;
			}
		}

		public bool IsDefault
		{
			get
			{
				throw null;
			}
		}

		public DataRequestSelectCardSkin(string cardId, string cardSkinId, bool isDefault)
		{
			throw null;
		}
	}
	public sealed class DataRequestSelectCardSkinResult : BaseResult
	{
		public DataRequestSelectCardSkinResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestUpgradeCardSkin : BaseRequest<DataRequestUpgradeCardSkin, DataRequestUpgradeCardSkinResult>
	{
		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public string CardSkinId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> PriceDict
		{
			get
			{
				throw null;
			}
		}

		public DataRequestUpgradeCardSkin(string cardId, string cardSkinId, IReadOnlyDictionary<ConfigEnums.ResourceType, int> priceDict)
		{
			throw null;
		}
	}
	public sealed class DataRequestUpgradeCardSkinResult : BaseResult
	{
		public DataRequestUpgradeCardSkinResult()
		{
			throw null;
		}
	}
	public class CardAbilityUpgradeRequest : BaseRequest<CardAbilityUpgradeRequest, CardAbilityUpgradeResult>
	{
		public string TargetCard;

		public IReadOnlyList<string> SacrificeCardIds;

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> SacrificeResources;

		public CardAbilityUpgradeRequest()
		{
			throw null;
		}
	}
	public sealed class CardAbilityUpgradeResult : BaseResult
	{
		public CardAbilityUpgradeResult()
		{
			throw null;
		}
	}
	public class CardAscensionRequest : BaseRequest<CardAscensionRequest, CardAscensionResult>
	{
		public string TargetCardId;

		public CardAscensionRequest()
		{
			throw null;
		}
	}
	public sealed class CardAscensionResult : BaseResult
	{
		public CardAscensionResult()
		{
			throw null;
		}
	}
	public class CardEvolveRequest : BaseRequest<CardEvolveRequest, CardEvolveResult>
	{
		public string TargetCard;

		public IReadOnlyList<string> SacrificeCardIds;

		public IReadOnlyList<(ConfigEnums.ResourceType, int, int)> SacrificeEvolveResources;

		public CardEvolveRequest()
		{
			throw null;
		}
	}
	public sealed class CardEvolveResult : BaseResult
	{
		public CardEvolveResult()
		{
			throw null;
		}
	}
	public sealed class CardLevelUpResult : BaseResult
	{
		public CardLevelUpResult()
		{
			throw null;
		}
	}
	public class CardLevelUpRequest : BaseRequest<CardLevelUpRequest, CardLevelUpResult>
	{
		public string TargetCard;

		public IReadOnlyList<string> SacrificeCardIds;

		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> SacrificeResources;

		public CardLevelUpRequest()
		{
			throw null;
		}
	}
	public class CheatAddArenaEnemyRequest : BaseRequest<CheatAddArenaEnemyRequest, CheatAddArenaEnemyResult>
	{
		public string EnemyId;

		public NetworkResultArenaInfo Response;

		public CheatAddArenaEnemyRequest()
		{
			throw null;
		}
	}
	public sealed class CheatAddArenaEnemyResult : BaseResult
	{
		public CheatAddArenaEnemyResult()
		{
			throw null;
		}
	}
	public sealed class CheatAddCardSkinsRequest : BaseRequest<CheatAddCardSkinsRequest, CheatAddCardSkinsRequestResult>
	{
		public IReadOnlyList<string> CardSkinsIds
		{
			get
			{
				throw null;
			}
		}

		public CheatAddCardSkinsRequest(IReadOnlyList<string> cardSkinsIds)
		{
			throw null;
		}
	}
	public sealed class CheatAddCardSkinsRequestResult : BaseResult
	{
		public CheatAddCardSkinsRequestResult()
		{
			throw null;
		}
	}
	public sealed class CheatAddCardsRequest : BaseRequest<CheatAddCardsRequest, CheatAddCardsResult>
	{
		public List<string> Ids;

		public int Level;

		public int Stars;

		public int Ascend;

		public int FoilLevel;

		public int TraitLevel;

		public CheatAddCardsRequest()
		{
			throw null;
		}
	}
	public sealed class CheatAddCardsResult : BaseResult
	{
		public CheatAddCardsResult()
		{
			throw null;
		}
	}
	public class CheatAddLootRequest : BaseRequest<CheatAddLootRequest, CheatAddLootResult>
	{
		public int Limit;

		public ConfigEnums.LootMode Mode;

		public string A;

		public int B;

		public int C;

		public CheatAddLootRequest()
		{
			throw null;
		}
	}
	public sealed class CheatAddLootResult : BaseResult
	{
		public List<IDataModelItem> Reward
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public CheatAddLootResult()
		{
			throw null;
		}
	}
	public class CheatAddNewEquipmentRequest : BaseRequest<CheatAddNewEquipmentRequest, CheatAddNewEquipmentRequestResult>
	{
		public int Count;

		public bool IsRandom;

		public bool IsAccessories;

		public string SetName;

		public EquipmentSlot Slot;

		public ConfigEnums.FractionType FractionType;

		public EquipmentType Type;

		public EquipmentRarity Rarity;

		public int Rank;

		public int Level;

		public bool IsFullSet;

		public CheatAddNewEquipmentRequest()
		{
			throw null;
		}
	}
	public sealed class CheatAddNewEquipmentRequestResult : BaseResult
	{
		public CheatAddNewEquipmentRequestResult()
		{
			throw null;
		}
	}
	public sealed class CheatAddOffersRequest : BaseRequest<CheatAddOffersRequest, CheatAddOffersResult>
	{
		public List<string> Ids;

		public CheatAddOffersRequest()
		{
			throw null;
		}
	}
	public sealed class CheatAddOffersResult : BaseResult
	{
		public CheatAddOffersResult()
		{
			throw null;
		}
	}
	public class CheatAddResourceRequest : BaseRequest<CheatAddResourceRequest, CheatAddResourceResult>
	{
		public Dictionary<ConfigEnums.ResourceType, int> Items;

		public string ActiveBattlePassEventId;

		public CheatAddResourceRequest()
		{
			throw null;
		}
	}
	public sealed class CheatAddResourceResult : BaseResult
	{
		public CheatAddResourceResult()
		{
			throw null;
		}
	}
	public class CheatAddShardRequest : BaseRequest<CheatAddShardRequest, CheatAddShardResult>
	{
		public Dictionary<string, int> Count;

		public CheatAddShardRequest()
		{
			throw null;
		}
	}
	public sealed class CheatAddShardResult : BaseResult
	{
		public CheatAddShardResult()
		{
			throw null;
		}
	}
	public class CheatAddTimeShiftRequest : BaseRequest<CheatAddTimeShiftRequest, CheatAddTimeShiftResult>
	{
		public TimeSpan TimeShift;

		public CheatAddTimeShiftRequest()
		{
			throw null;
		}
	}
	public sealed class CheatAddTimeShiftResult : BaseResult
	{
		public CheatAddTimeShiftResult()
		{
			throw null;
		}
	}
	public class CheatArenaUnclaimedRewardRequest : BaseRequest<CheatArenaUnclaimedRewardRequest, CheatArenaUnclaimedRewardResult>
	{
		public DataTypes.Leagues league;

		public int position;

		public CheatArenaUnclaimedRewardRequest()
		{
			throw null;
		}
	}
	public sealed class CheatArenaUnclaimedRewardResult : BaseResult
	{
		public CheatArenaUnclaimedRewardResult()
		{
			throw null;
		}
	}
	public sealed class CheatBossUsedCardsResetRequest : BaseRequest<CheatBossUsedCardsResetRequest, CheatBossUsedCardsResetResult>
	{
		public CheatBossUsedCardsResetRequest()
		{
			throw null;
		}
	}
	public sealed class CheatBossUsedCardsResetResult : BaseResult
	{
		public CheatBossUsedCardsResetResult()
		{
			throw null;
		}
	}
	public sealed class CheatCardClassesUpgradeRequest : BaseRequest<CheatCardClassesUpgradeRequest, CheatCardClassesUpgradeResult>
	{
		public ConfigEnums.CardClassType CardClass;

		public int Level;

		public CheatCardClassesUpgradeRequest()
		{
			throw null;
		}
	}
	public sealed class CheatCardClassesUpgradeResult : BaseResult
	{
		public CheatCardClassesUpgradeResult()
		{
			throw null;
		}
	}
	public sealed class CheatCardLevelCapRequest : BaseRequest<CheatCardLevelCapRequest, CheatCardLevelCapResult>
	{
		public int CardLevelCap;

		public CheatCardLevelCapRequest()
		{
			throw null;
		}
	}
	public sealed class CheatCardLevelCapResult : BaseResult
	{
		public CheatCardLevelCapResult()
		{
			throw null;
		}
	}
	public sealed class CheatChangeGuildWarJoinDateRequest : BaseRequest<CheatChangeGuildWarJoinDateRequest, CheatChangeGuildWarJoinDateResult>
	{
		public long JoinDateTicks;

		public CheatChangeGuildWarJoinDateRequest()
		{
			throw null;
		}

		public CheatChangeGuildWarJoinDateRequest(long joinDateTicks)
		{
			throw null;
		}
	}
	public sealed class CheatChangeGuildWarJoinDateResult : BaseResult
	{
		public CheatChangeGuildWarJoinDateResult()
		{
			throw null;
		}
	}
	public sealed class CheatCompleteDungeonRequest : BaseRequest<CheatCompleteDungeonRequest, CheatCompleteDungeonResult>
	{
		public string DungeonId;

		public int LevelToComplete;

		public ConfigEnums.CampaignStatus Status;

		public CheatCompleteDungeonRequest()
		{
			throw null;
		}

		public CheatCompleteDungeonRequest(string dungeonId, int dungeonLevel, ConfigEnums.CampaignStatus status)
		{
			throw null;
		}
	}
	public sealed class CheatCompleteDungeonResult : BaseResult
	{
		public CheatCompleteDungeonResult()
		{
			throw null;
		}
	}
	public sealed class CheatCompleteLevelsRequest : BaseRequest<CheatCompleteLevelsRequest, CheatCompleteLevelsResult>
	{
		public int LevelsNumber;

		public int Difficulty;

		public int LastLevelInChapter;

		public CheatCompleteLevelsRequest()
		{
			throw null;
		}
	}
	public sealed class CheatCompleteLevelsResult : BaseResult
	{
		public CheatCompleteLevelsResult()
		{
			throw null;
		}
	}
	public sealed class CheatRemoveAllEquipmentsRequest : BaseRequest<CheatRemoveAllEquipmentsRequest, CheatRemoveAllEquipmentsRequestResult>
	{
		public CheatRemoveAllEquipmentsRequest()
		{
			throw null;
		}
	}
	public sealed class CheatRemoveAllEquipmentsRequestResult : BaseResult
	{
		public CheatRemoveAllEquipmentsRequestResult()
		{
			throw null;
		}
	}
	public sealed class CheatRemoveAllOffersRequest : BaseRequest<CheatRemoveAllOffersRequest, CheatRemoveAllOffersResult>
	{
		public CheatRemoveAllOffersRequest()
		{
			throw null;
		}
	}
	public sealed class CheatRemoveAllOffersResult : BaseResult
	{
		public CheatRemoveAllOffersResult()
		{
			throw null;
		}
	}
	public sealed class CheatResetTowerRequest : BaseRequest<CheatResetTowerRequest, CheatResetTowerResult>
	{
		public CheatResetTowerRequest()
		{
			throw null;
		}
	}
	public sealed class CheatResetTowerResult : BaseResult
	{
		public CheatResetTowerResult()
		{
			throw null;
		}
	}
	public sealed class CheatSetRankRequest : BaseRequest<CheatSetRankRequest, CheatSetRankResult>
	{
		public int Rank;

		public CheatSetRankRequest()
		{
			throw null;
		}
	}
	public sealed class CheatSetRankResult : BaseResult
	{
		public CheatSetRankResult()
		{
			throw null;
		}
	}
	public class CheatSetStatisticRequest : BaseRequest<CheatSetStatisticRequest, CheatSetStatisticResult>
	{
		public string StatisticKey;

		public int Value;

		public CheatSetStatisticRequest()
		{
			throw null;
		}

		public CheatSetStatisticRequest(string statisticKey, int value)
		{
			throw null;
		}
	}
	public sealed class CheatSetStatisticResult : BaseResult
	{
		public CheatSetStatisticResult()
		{
			throw null;
		}
	}
	public sealed class CheatSetTowerCheckpointRequest : BaseRequest<CheatSetTowerCheckpointRequest, CheatSetTowerCheckpointResult>
	{
		public int Checkpoint;

		public CheatSetTowerCheckpointRequest()
		{
			throw null;
		}

		public CheatSetTowerCheckpointRequest(int checkpoint)
		{
			throw null;
		}
	}
	public sealed class CheatSetTowerCheckpointResult : BaseResult
	{
		public CheatSetTowerCheckpointResult()
		{
			throw null;
		}
	}
	public sealed class CheatSimulationCampaignBattleRequest : BaseRequest<CheatSimulationCampaignBattleRequest, CheatSimulationCampaignBattleResult>
	{
		public int Level;

		public int BattlesCount;

		public CheatSimulationCampaignBattleRequest()
		{
			throw null;
		}

		public CheatSimulationCampaignBattleRequest(int level, int battlesCount)
		{
			throw null;
		}
	}
	public sealed class CheatSimulationCampaignBattleResult : BaseResult
	{
		public IReadOnlyDictionary<string, int> SimulationResultDict;

		public CheatSimulationCampaignBattleResult()
		{
			throw null;
		}
	}
	public sealed class CheatSimulationDungeonBattleRequest : BaseRequest<CheatSimulationDungeonBattleRequest, CheatSimulationDungeonBattleResult>
	{
		public string Id;

		public int Level;

		public int BattlesCount;

		public CheatSimulationDungeonBattleRequest()
		{
			throw null;
		}

		public CheatSimulationDungeonBattleRequest(string id, int level, int battlesCount)
		{
			throw null;
		}
	}
	public sealed class CheatSimulationDungeonBattleResult : BaseResult
	{
		public IReadOnlyDictionary<string, int> SimulationResultDict;

		public CheatSimulationDungeonBattleResult()
		{
			throw null;
		}
	}
	public sealed class CheatSimulationLootGenerateRequest : BaseRequest<CheatSimulationLootGenerateRequest, CheatSimulationLootGenerateResult>
	{
		public enum LootGenerateType
		{
			ItemGenerationWeights,
			LootGroups,
			LootPackages
		}

		public int Rank;

		public int Amount;

		public LootGenerateType TestType;

		public CheatSimulationLootGenerateRequest()
		{
			throw null;
		}

		public CheatSimulationLootGenerateRequest(int amount, LootGenerateType testType, int rank)
		{
			throw null;
		}
	}
	public sealed class CheatSimulationLootGenerateResult : BaseResult
	{
		public Dictionary<string, Dictionary<string, int>> ResultDict
		{
			get
			{
				throw null;
			}
		}

		public CheatSimulationLootGenerateResult()
		{
			throw null;
		}
	}
	public sealed class CheatSimulationSummonRequest : BaseRequest<CheatSimulationSummonRequest, CheatSimulationSummonResult>
	{
		public int Amount;

		public string SummonType;

		public CheatSimulationSummonRequest()
		{
			throw null;
		}

		public CheatSimulationSummonRequest(int summonCardsCount, string summonType)
		{
			throw null;
		}
	}
	public sealed class CheatSimulationSummonResult : BaseResult
	{
		public Dictionary<string, Dictionary<string, int>> SummonResultDict
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public CheatSimulationSummonResult()
		{
			throw null;
		}
	}
	public class CheatUnlockDungeonRequest : BaseRequest<CheatUnlockDungeonRequest, CheatUnlockDungeonResult>
	{
		public string DungeonId;

		public CheatUnlockDungeonRequest()
		{
			throw null;
		}

		public CheatUnlockDungeonRequest(string dungeonId)
		{
			throw null;
		}
	}
	public sealed class CheatUnlockDungeonResult : BaseResult
	{
		public CheatUnlockDungeonResult()
		{
			throw null;
		}
	}
	public class CheatAddGodsShardsRequest : BaseRequest<CheatAddGodsShardsRequest, CheatAddGodsShardsResult>
	{
		public List<string> CardsIds;

		public int Level;

		public int Rank;

		public int Count;

		public CheatAddGodsShardsRequest()
		{
			throw null;
		}

		public CheatAddGodsShardsRequest(List<string> cardsIds, int count, int level, int rank)
		{
			throw null;
		}
	}
	public sealed class CheatAddGodsShardsResult : BaseResult
	{
		public CheatAddGodsShardsResult()
		{
			throw null;
		}
	}
	public class ClaimRewardCardRequest : BaseRequest<ClaimRewardCardRequest, ClaimRewardCardRequestResult>
	{
		public string CardId;

		public ClaimRewardCardRequest()
		{
			throw null;
		}
	}
	public class ClaimRewardCardRequestResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Reward;

		public ClaimRewardCardRequestResult()
		{
			throw null;
		}
	}
	public class RefreshFoundCardsRequest : BaseRequest<RefreshFoundCardsRequest, RefreshFoundCardsRequestResult>
	{
		public IReadOnlyList<string> NewCardIds;

		public RefreshFoundCardsRequest()
		{
			throw null;
		}
	}
	public sealed class RefreshFoundCardsRequestResult : BaseResult, IConditionallyRefresh
	{
		public bool IsRefresh
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public RefreshFoundCardsRequestResult()
		{
			throw null;
		}
	}
	public class RemoveNewFoundCardBadgeRequest : BaseRequest<RemoveNewFoundCardBadgeRequest, RemoveNewFoundCardRequestResult>
	{
		public string CardId;

		public RemoveNewFoundCardBadgeRequest()
		{
			throw null;
		}
	}
	public sealed class RemoveNewFoundCardRequestResult : BaseResult
	{
		public RemoveNewFoundCardRequestResult()
		{
			throw null;
		}
	}
	public class ChangeDefendDeckRequest : BaseRequest<ChangeDefendDeckRequest, ChangeDefendDeckRequestResult>
	{
		public string LeaderCardId;

		public IReadOnlyList<string> CardIds;

		public int DeckIndex;

		public ChangeDefendDeckRequest()
		{
			throw null;
		}
	}
	public class ChangeDefendDeckRequestResult : BaseResult
	{
		public ChangeDefendDeckRequestResult()
		{
			throw null;
		}
	}
	public class ChangeSelectedDeckRequest : BaseRequest<ChangeSelectedDeckRequest, ChangeSelectedDeckRequestResult>
	{
		public ConfigEnums.DeckType DeckType;

		public int DeckIndex;

		public ChangeSelectedDeckRequest()
		{
			throw null;
		}
	}
	public class ChangeSelectedDeckRequestResult : BaseResult
	{
		public ChangeSelectedDeckRequestResult()
		{
			throw null;
		}
	}
	public class CopyDeckRequest : BaseRequest<CopyDeckRequest, CopyDeckRequestResult>
	{
		public string SourceDeck;

		public string TargetDeck;

		public CopyDeckRequest()
		{
			throw null;
		}
	}
	public class CopyDeckRequestResult : BaseResult
	{
		public CopyDeckRequestResult()
		{
			throw null;
		}
	}
	public class DataRequestUpdateDecks : BaseRequest<DataRequestUpdateDecks, DataResultUpdateDecks>
	{
		public IReadOnlyList<(IDataModelDeck, string)> DecksSetId;

		public IReadOnlyList<NetworkPlayerDeck> SetFrozenDecks;

		public IReadOnlyList<(NetworkPlayerDeck, string)> SetDecks;

		public bool IsClearFrozenDecks;

		public DataRequestUpdateDecks()
		{
			throw null;
		}
	}
	public sealed class DataResultUpdateDecks : BaseResult
	{
		public DataResultUpdateDecks()
		{
			throw null;
		}
	}
	public class DeckEquipUnEquipRequest : BaseRequest<DeckEquipUnEquipRequest, DeckEquipUnEquipRequestResult>
	{
		public string DeckSid;

		public bool IsActive;

		public string LeaderId;

		public Dictionary<DeckCardEquipUnEquip, List<string>> ChangedCardsMap;

		public bool IsFrozenDeck;

		public List<string> AllUnitCardIds;

		public DeckEquipUnEquipRequest()
		{
			throw null;
		}
	}
	public sealed class DeckEquipUnEquipRequestResult : BaseResult
	{
		public DeckEquipUnEquipRequestResult()
		{
			throw null;
		}
	}
	public class UnEquipCardAllRequest : BaseRequest<UnEquipCardAllRequest, UnEquipCardAllResult>
	{
		public ConfigEnums.DeckType DeckType;

		public int DeckCount;

		public string CardId;

		public UnEquipCardAllRequest()
		{
			throw null;
		}
	}
	public sealed class UnEquipCardAllResult : BaseResult
	{
		public UnEquipCardAllResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestDungeonDisableAlert : BaseRequest<DataRequestDungeonDisableAlert, DataResultDungeonDisableAlert>
	{
		public bool IsAllFactions
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataRequestDungeonDisableAlert(bool isAllFactions)
		{
			throw null;
		}
	}
	public sealed class DataResultDungeonDisableAlert : BaseResult
	{
		public DataResultDungeonDisableAlert()
		{
			throw null;
		}
	}
	public class DataRequestSetLastDungeonsEpisodeEntered : BaseRequest<DataRequestSetLastDungeonsEpisodeEntered, DataResultSetLastDungeonsEpisodeEntered>
	{
		public int Episode;

		public DataRequestSetLastDungeonsEpisodeEntered(int episode)
		{
			throw null;
		}
	}
	public class DataResultSetLastDungeonsEpisodeEntered : BaseResult
	{
		public DataResultSetLastDungeonsEpisodeEntered()
		{
			throw null;
		}
	}
	public class DataRequestSetLastDungeonsLevelEntered : BaseRequest<DataRequestSetLastDungeonsLevelEntered, DataResultSetLastDungeonsLevelEntered>
	{
		public int Level;

		public DataRequestSetLastDungeonsLevelEntered(int level)
		{
			throw null;
		}
	}
	public class DataResultSetLastDungeonsLevelEntered : BaseResult
	{
		public DataResultSetLastDungeonsLevelEntered()
		{
			throw null;
		}
	}
	public sealed class DungeonsCheckStateRequest : BaseRequest<DungeonsCheckStateRequest, DungeonsCheckStateResult>
	{
		public DateTime Time;

		public DungeonsCheckStateRequest()
		{
			throw null;
		}
	}
	public sealed class DungeonsCheckStateResult : BaseResult
	{
		public bool IsRefresh;

		public DungeonsCheckStateResult()
		{
			throw null;
		}
	}
	public sealed class DungeonsFinishBattleRequest : BaseRequest<DungeonsFinishBattleRequest, DungeonsFinishBattleResult>
	{
		public bool AutoBattle;

		public bool AutoGrinding;

		public string DungeonID;

		public int DungeonLevel;

		public bool IsWin;

		public bool HaveDeadCards;

		public int FoilCards;

		public int InstantBattlesCounter;

		public IReadOnlyList<int> AutoSellEquipmentsRanks;

		public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects;

		public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult;

		public IReadOnlyList<IDeckCard> TargetDeckCards;

		public DungeonsFinishBattleRequest()
		{
			throw null;
		}
	}
	public sealed class DungeonsFinishBattleResult : BaseResult
	{
		public Dictionary<string, ICardLevelProgress> CardProgresses;

		public IReadOnlyList<IDataModelItem> Rewards;

		public DungeonsFinishBattleResult()
		{
			throw null;
		}
	}
	public sealed class DungeonsStartBattleRequest : BaseRequest<DungeonsStartBattleRequest, DungeonsStartBattleResult>
	{
		public string DungeonID;

		public int DungeonLevel;

		public DungeonsStartBattleRequest()
		{
			throw null;
		}
	}
	public sealed class DungeonsStartBattleResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Loot;

		public DungeonsStartBattleResult()
		{
			throw null;
		}
	}
	public class EquipOrUnEquipEquipmentRequest : BaseRequest<EquipOrUnEquipEquipmentRequest, EquipOrUnEquipEquipmentRequestResult>
	{
		public IReadOnlyList<ulong> EquipEquipmentIds;

		public IReadOnlyList<ulong> UnEquipEquipmentIds;

		public string CardId;

		public bool IsDestroy;

		public bool IsAll;

		public ConfigEnums.EquipUnEquipEquipmentEventSource Source;

		public EquipOrUnEquipEquipmentRequest()
		{
			throw null;
		}
	}
	public sealed class EquipOrUnEquipEquipmentRequestResult : BaseResult
	{
		public EquipOrUnEquipEquipmentRequestResult()
		{
			throw null;
		}
	}
	public class EquipOrUnEquipEquipmentsRequest : BaseRequest<EquipOrUnEquipEquipmentsRequest, EquipOrUnEquipEquipmentsRequestResult>
	{
		public IReadOnlyDictionary<string, IReadOnlyList<ulong>> EquipEquipments;

		public IReadOnlyDictionary<string, IReadOnlyList<ulong>> UnEquipEquipments;

		public ConfigEnums.EquipUnEquipEquipmentEventSource Source;

		public EquipOrUnEquipEquipmentsRequest()
		{
			throw null;
		}
	}
	public sealed class EquipOrUnEquipEquipmentsRequestResult : BaseResult
	{
		public EquipOrUnEquipEquipmentsRequestResult()
		{
			throw null;
		}
	}
	public class LevelUpEquipmentRequest : BaseRequest<LevelUpEquipmentRequest, LevelUpEquipmentRequestResult>
	{
		public ulong EquipmentId;

		public string CardId;

		public LevelUpEquipmentRequest()
		{
			throw null;
		}
	}
	public sealed class LevelUpEquipmentRequestResult : BaseResult
	{
		public bool IsSuccess;

		public LevelUpEquipmentRequestResult()
		{
			throw null;
		}
	}
	public class RemoveNewBadgeEquipmentRequest : BaseRequest<RemoveNewBadgeEquipmentRequest, RemoveNewBadgeEquipmentRequestResult>
	{
		public ulong EquipmentId;

		public RemoveNewBadgeEquipmentRequest()
		{
			throw null;
		}
	}
	public sealed class RemoveNewBadgeEquipmentRequestResult : BaseResult
	{
		public RemoveNewBadgeEquipmentRequestResult()
		{
			throw null;
		}
	}
	public class SellEquipmentsRequest : BaseRequest<SellEquipmentsRequest, DataSellEquipmentsRequestResult>
	{
		public List<ulong> EquipmentIds;

		public override string OperationId
		{
			get
			{
				throw null;
			}
		}

		public SellEquipmentsRequest()
		{
			throw null;
		}
	}
	public sealed class DataSellEquipmentsRequestResult : BaseResult
	{
		public int AmountCoins;

		public List<IDataModelEquipment> SellsEquipments;

		public DataSellEquipmentsRequestResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestResetCardFoil : BaseRequest<DataRequestResetCardFoil, DataResultResetCardFoil>, IHasSourceData
	{
		public string CardId;

		public SourceData Source
		{
			get
			{
				throw null;
			}
		}

		public DataRequestResetCardFoil()
		{
			throw null;
		}

		public DataRequestResetCardFoil(string cardId, SourceData source)
		{
			throw null;
		}
	}
	public sealed class DataResultResetCardFoil : BaseResult
	{
		public DataResultResetCardFoil()
		{
			throw null;
		}
	}
	public sealed class DataRequestUpgradeCardFoil : BaseRequest<DataRequestUpgradeCardFoil, DataResultUpgradeCardFoil>
	{
		public string CardId;

		public int TotalPrice;

		public int NextFoilLevel;

		public bool IsMaxUpgrade;

		public DataRequestUpgradeCardFoil()
		{
			throw null;
		}

		public DataRequestUpgradeCardFoil(string cardId, int totalPrice, int nextFoilLevel, bool isMaxUpgrade)
		{
			throw null;
		}
	}
	public sealed class DataResultUpgradeCardFoil : BaseResult
	{
		public DataResultUpgradeCardFoil()
		{
			throw null;
		}
	}
	public class FragmentSummonRequest : BaseRequest<FragmentSummonRequest, FragmentSummonRequestResult>
	{
		public string CardId;

		public FragmentSummonRequest()
		{
			throw null;
		}
	}
	public class FragmentSummonRequestResult : BaseResult
	{
		public FragmentSummonRequestResult()
		{
			throw null;
		}
	}
	public class FuseRefreshRequest : BaseRequest<FuseRefreshRequest, FuseRefreshResult>
	{
		public DateTime Time;

		public FuseRefreshRequest()
		{
			throw null;
		}
	}
	public sealed class FuseRefreshResult : BaseResult
	{
		public bool IsRefresh;

		public FuseRefreshResult()
		{
			throw null;
		}
	}
	public class DataRequestCopyGodsDeck : BaseRequest<DataRequestCopyGodsDeck, DataResultCopyGodsDeck>
	{
		public string SourceDeck;

		public string TargetDeck;

		public DataRequestCopyGodsDeck()
		{
			throw null;
		}
	}
	public class DataResultCopyGodsDeck : BaseResult
	{
		public DataResultCopyGodsDeck()
		{
			throw null;
		}
	}
	public class DataRequestGodPromote : BaseRequest<DataRequestGodPromote, DataRequestResultGodPromote>
	{
		public string CardId;

		public DataRequestGodPromote()
		{
			throw null;
		}

		public DataRequestGodPromote(string cardId)
		{
			throw null;
		}
	}
	public class DataRequestResultGodPromote : BaseResult
	{
		public DataRequestResultGodPromote()
		{
			throw null;
		}
	}
	public sealed class DataRequestGodsFoundCardChanged : BaseRequest<DataRequestGodsFoundCardChanged, DataResultGodsFoundCardChanged>
	{
		public IEnumerable<string> CardsName;

		public DataRequestGodsFoundCardChanged()
		{
			throw null;
		}

		public DataRequestGodsFoundCardChanged(IEnumerable<string> cardsName)
		{
			throw null;
		}
	}
	public sealed class DataResultGodsFoundCardChanged : BaseResult
	{
		public DataResultGodsFoundCardChanged()
		{
			throw null;
		}
	}
	public class DataRequestGodsLevelUp : BaseRequest<DataRequestGodsLevelUp, DataResultGodsLevelUp>
	{
		public string CardId;

		public DataRequestGodsLevelUp()
		{
			throw null;
		}

		public DataRequestGodsLevelUp(string cardId)
		{
			throw null;
		}
	}
	public sealed class DataResultGodsLevelUp : BaseResult
	{
		public DataResultGodsLevelUp()
		{
			throw null;
		}
	}
	public class GodsDeckEquipUnEquipRequest : BaseRequest<GodsDeckEquipUnEquipRequest, GodsDeckEquipUnEquipRequestResult>
	{
		public string DeckSid;

		public Dictionary<DeckCardEquipUnEquip, List<string>> ChangedCardsMap;

		public List<string> AllCardIds;

		public BigNumber PreviousDeckPower;

		public GodsDeckEquipUnEquipRequest()
		{
			throw null;
		}
	}
	public sealed class GodsDeckEquipUnEquipRequestResult : BaseResult
	{
		public GodsDeckEquipUnEquipRequestResult()
		{
			throw null;
		}
	}
	public class DataRequestChangeGuildName : BaseRequest<DataRequestChangeGuildName, DataResultChangeGuildName>
	{
		public DataRequestChangeGuildName()
		{
			throw null;
		}
	}
	public class DataResultChangeGuildName : BaseResult
	{
		public DataResultChangeGuildName()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildBuyShopItem : BaseRequest<DataRequestGuildBuyShopItem, DataResultGuildBuyShopItem>
	{
		public string ShopSlotId;

		public int BuyCount;

		public DataRequestGuildBuyShopItem()
		{
			throw null;
		}

		public DataRequestGuildBuyShopItem(string shopSlotId, int buyCount)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildBuyShopItem : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public DataResultGuildBuyShopItem()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildCreate : BaseRequest<DataRequestGuildCreate, DataResultGuildCreate>
	{
		public DataRequestGuildCreate()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildCreate : BaseResult
	{
		public DataResultGuildCreate()
		{
			throw null;
		}
	}
	public class DataRequestGuildFragmentsHelp : BaseRequest<DataRequestGuildFragmentsHelp, DataResultGuildFragmentsHelp>
	{
		public string MessageId;

		public string CardId;

		public DataRequestGuildFragmentsHelp()
		{
			throw null;
		}

		public DataRequestGuildFragmentsHelp(string messageId, string cardId)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildFragmentsHelp : BaseResult
	{
		public DataResultGuildFragmentsHelp()
		{
			throw null;
		}
	}
	public class DataRequestGuildFragmentsHelpClear : BaseRequest<DataRequestGuildFragmentsHelpClear, DataResultGuildFragmentsHelpClear>
	{
		public bool IsTimeOutReset
		{
			get
			{
				throw null;
			}
		}

		public bool IsResetCooldown
		{
			get
			{
				throw null;
			}
		}

		public DataRequestGuildFragmentsHelpClear(bool isTimeOutReset = false, bool isResetCooldown = false)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildFragmentsHelpClear : BaseResult
	{
		public DataResultGuildFragmentsHelpClear()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildFragmentsHelpReceive : BaseRequest<DataRequestGuildFragmentsHelpReceive, DataResultGuildFragmentsHelpReceive>
	{
		public IReadOnlyList<UserFragmentsDonationInfo> DonationHistory;

		public string CardId;

		public DataRequestGuildFragmentsHelpReceive()
		{
			throw null;
		}

		public DataRequestGuildFragmentsHelpReceive(IReadOnlyList<UserFragmentsDonationInfo> donationHistory, string cardId)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildFragmentsHelpReceive : BaseResult
	{
		public DataResultGuildFragmentsHelpReceive()
		{
			throw null;
		}
	}
	public class DataRequestGuildFragmentsHelpSpeedUp : BaseRequest<DataRequestGuildFragmentsHelpSpeedUp, DataResultGuildFragmentsHelpSpeedUp>
	{
		public DataRequestGuildFragmentsHelpSpeedUp()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildFragmentsHelpSpeedUp : BaseResult
	{
		public DataResultGuildFragmentsHelpSpeedUp()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildFragmentsOfflineHelpClear : BaseRequest<DataRequestGuildFragmentsOfflineHelpClear, DataResultGuildFragmentsOfflineHelpClear>
	{
		public DataRequestGuildFragmentsOfflineHelpClear()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildFragmentsOfflineHelpClear : BaseResult
	{
		public DataResultGuildFragmentsOfflineHelpClear()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildFragmentsOfflineHelpReceive : BaseRequest<DataRequestGuildFragmentsOfflineHelpReceive, DataResultGuildFragmentsOfflineHelpReceive>
	{
		public IReadOnlyList<NetworkGuildFragmentsDonationInfo> DonationInfo;

		public IReadOnlyDictionary<string, int> HelpDonation;

		public string CardId;

		public DataRequestGuildFragmentsOfflineHelpReceive()
		{
			throw null;
		}

		public DataRequestGuildFragmentsOfflineHelpReceive(IReadOnlyList<NetworkGuildFragmentsDonationInfo> fragmentsDonationInfo, IReadOnlyDictionary<string, int> helpDonation, string cardId)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildFragmentsOfflineHelpReceive : BaseResult
	{
		public DataResultGuildFragmentsOfflineHelpReceive()
		{
			throw null;
		}
	}
	public class DataRequestGuildFragmentsSend : BaseRequest<DataRequestGuildFragmentsSend, DataResultGuildFragmentsSend>
	{
		public string CardId;

		public int Count;

		public int ChapterIndex;

		public string HelpId;

		public DataRequestGuildFragmentsSend()
		{
			throw null;
		}

		public DataRequestGuildFragmentsSend(string cardId, int count, int chapterIndex, string helpId)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildFragmentsSend : BaseResult
	{
		public DataResultGuildFragmentsSend()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildJoin : BaseRequest<DataRequestGuildJoin, DataResultGuildJoin>
	{
		public string GuildId;

		public GuildRole GuildRole;

		public bool IsSelfJoin;

		public int GuildLevel;

		public DataRequestGuildJoin()
		{
			throw null;
		}

		public DataRequestGuildJoin(string guildId, GuildRole guildRole, bool isSelfJoin, int guildLevel)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildJoin : BaseResult
	{
		public DataResultGuildJoin()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildJoinedPopUpShowed : BaseRequest<DataRequestGuildJoinedPopUpShowed, DataResultGuildJoinedPopUpShowed>
	{
		public DataRequestGuildJoinedPopUpShowed()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildJoinedPopUpShowed : BaseResult
	{
		public DataResultGuildJoinedPopUpShowed()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildKickedPopUpShowed : BaseRequest<DataRequestGuildKickedPopUpShowed, DataResultGuildKickedPopUpShowed>
	{
		public DataRequestGuildKickedPopUpShowed()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildKickedPopUpShowed : BaseResult
	{
		public DataResultGuildKickedPopUpShowed()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildLeave : BaseRequest<DataRequestGuildLeave, DataResultGuildLeave>
	{
		public bool IsSelfLeave;

		public DataRequestGuildLeave()
		{
			throw null;
		}

		public DataRequestGuildLeave(bool isSelfLeave)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildLeave : BaseResult
	{
		public DataResultGuildLeave()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildLegendarySunday : BaseRequest<DataRequestGuildLegendarySunday, DataResultGuildLegendarySunday>
	{
		public bool IsLegendarySundayActive
		{
			get
			{
				throw null;
			}
		}

		public DataRequestGuildLegendarySunday(bool isLegendarySundayActive)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildLegendarySunday : BaseResult
	{
		public DataResultGuildLegendarySunday()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildLevelUp : BaseRequest<DataRequestGuildLevelUp, DataResultGuildLevelUp>
	{
		public int NewGuildLevel;

		public int NewShopSlotsCount;

		public DataRequestGuildLevelUp()
		{
			throw null;
		}

		public DataRequestGuildLevelUp(int newGuildLevel, int newShopSlotsCount)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildLevelUp : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public int NewShopSlotsCount;

		public DataResultGuildLevelUp()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildQuestDisableNewAlert : BaseRequest<DataRequestGuildQuestDisableNewAlert, DataResultGuildQuestDisableNewAlert>
	{
		public DataRequestGuildQuestDisableNewAlert()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildQuestDisableNewAlert : BaseResult
	{
		public DataResultGuildQuestDisableNewAlert()
		{
			throw null;
		}
	}
	public class DataRequestGuildSaveRoleInPlayer : BaseRequest<DataRequestGuildSaveRoleInPlayer, DataResultGuildSaveRoleInPlayer>
	{
		public GuildRole Role;

		public DataRequestGuildSaveRoleInPlayer()
		{
			throw null;
		}

		public DataRequestGuildSaveRoleInPlayer(GuildRole role)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildSaveRoleInPlayer : BaseResult
	{
		public DataResultGuildSaveRoleInPlayer()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildShopUpdate : BaseRequest<DataRequestGuildShopUpdate, DataResultGuildShopUpdate>
	{
		public int ReadyTimerSlots
		{
			get
			{
				throw null;
			}
		}

		public bool IsRefreshLimits
		{
			get
			{
				throw null;
			}
		}

		public bool IsDisableAlert
		{
			get
			{
				throw null;
			}
		}

		public DataRequestGuildShopUpdate(bool isDisableAlert, int readyTimerSlots = -1, bool isRefreshLimits = false)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildShopUpdate : BaseResult
	{
		public DataResultGuildShopUpdate()
		{
			throw null;
		}
	}
	public class DataRequestGuildBossChestClaim : BaseRequest<DataRequestGuildBossChestClaim, DataResultGuildBossChestClaim>
	{
		public ConfigEnums.GuildBossType BossType;

		public ConfigEnums.GuildBossDifficulty BossDifficulty;

		public string BossName;

		public DataRequestGuildBossChestClaim()
		{
			throw null;
		}

		public DataRequestGuildBossChestClaim(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty bossDifficulty, string bossName)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildBossChestClaim : BaseResult
	{
		public IDataModelGuildBossChest ChestData;

		public IReadOnlyList<IDataModelItem> Rewards;

		public DataResultGuildBossChestClaim()
		{
			throw null;
		}
	}
	public class DataRequestGuildBossDisableAlert : BaseRequest<DataRequestGuildBossDisableAlert, DataResultGuildBossDisableAlert>
	{
		public DataRequestGuildBossDisableAlert()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildBossDisableAlert : BaseResult
	{
		public DataResultGuildBossDisableAlert()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildBossesStateChanged : BaseRequest<DataRequestGuildBossesStateChanged, DataResultGuildBossesStateChanged>
	{
		public IReadOnlyList<(ConfigEnums.GuildBossType, int, bool, List<(ConfigEnums.GuildBossDifficulty, bool)>)> BossesState;

		public DataRequestGuildBossesStateChanged()
		{
			throw null;
		}

		public DataRequestGuildBossesStateChanged(IReadOnlyList<(ConfigEnums.GuildBossType, int, bool, List<(ConfigEnums.GuildBossDifficulty, bool)>)> bossesState)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildBossesStateChanged : BaseResult
	{
		public DataResultGuildBossesStateChanged()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildBossFinishBattle : BaseRequest<DataRequestGuildBossFinishBattle, DataResultGuildBossFinishBattle>
	{
		public ConfigEnums.GuildBossType BossType;

		public ConfigEnums.GuildBossDifficulty BossDifficulty;

		public IReadOnlyDictionary<string, int> AllyCardsCausedDamage;

		public long UserDamage;

		public bool IsWin;

		public DataRequestGuildBossFinishBattle()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildBossFinishBattle : BaseResult
	{
		public Dictionary<string, ICardLevelProgress> CardProgresses;

		public DataResultGuildBossFinishBattle()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildBossOpenDifficultyChanged : BaseRequest<DataRequestGuildBossOpenDifficultyChanged, DataResultGuildBossOpenDifficultyChanged>
	{
		public ConfigEnums.GuildBossType BossType;

		public ConfigEnums.GuildBossDifficulty OpenDifficulty;

		public DataRequestGuildBossOpenDifficultyChanged()
		{
			throw null;
		}

		public DataRequestGuildBossOpenDifficultyChanged(ConfigEnums.GuildBossDifficulty openDifficulty, ConfigEnums.GuildBossType bossType)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildBossOpenDifficultyChanged : BaseResult
	{
		public DataResultGuildBossOpenDifficultyChanged()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildBossSpendEnergy : BaseRequest<DataRequestGuildBossSpendEnergy, DataResultGuildBossSpendEnergy>
	{
		public DataRequestGuildBossSpendEnergy()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildBossSpendEnergy : BaseResult
	{
		public DataResultGuildBossSpendEnergy()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildBossStartBattle : BaseRequest<DataRequestGuildBossStartBattle, DataResultGuildBossStartBattle>
	{
		public List<string> CardIds;

		public DataRequestGuildBossStartBattle()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildBossStartBattle : BaseResult
	{
		public DataResultGuildBossStartBattle()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildBossUnlockedShow : BaseRequest<DataRequestGuildBossUnlockedShow, DataResultGuildBossUnlockedShow>
	{
		public DataRequestGuildBossUnlockedShow()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildBossUnlockedShow : BaseResult
	{
		public DataResultGuildBossUnlockedShow()
		{
			throw null;
		}
	}
	public class DataRequestGuildBossValidateDamages : BaseRequest<DataRequestGuildBossValidateDamages, DataResultGuildBossValidateDamages>
	{
		public NetworkGuildBosses GuildBosses;

		public DataRequestGuildBossValidateDamages()
		{
			throw null;
		}

		public DataRequestGuildBossValidateDamages(NetworkGuildBosses guildBosses)
		{
			throw null;
		}
	}
	public class DataResultGuildBossValidateDamages : BaseResult
	{
		public DataResultGuildBossValidateDamages()
		{
			throw null;
		}
	}
	public class DataRequestGuildChatClear : BaseRequest<DataRequestGuildChatClear, DataResultGuildChatClear>
	{
		public DataRequestGuildChatClear()
		{
			throw null;
		}
	}
	public class DataResultGuildChatClear : BaseResult
	{
		public DataResultGuildChatClear()
		{
			throw null;
		}
	}
	public class DataRequestGuildChatSetCloseAnnouncementRevision : BaseRequest<DataRequestGuildChatSetCloseAnnouncementRevision, DataResultGuildChatSetCloseAnnouncementRevision>
	{
		public int Revision;

		public DataRequestGuildChatSetCloseAnnouncementRevision(int revision)
		{
			throw null;
		}
	}
	public class DataResultGuildChatSetCloseAnnouncementRevision : BaseResult
	{
		public DataResultGuildChatSetCloseAnnouncementRevision()
		{
			throw null;
		}
	}
	public class DataRequestGuildChatSetCursor : BaseRequest<DataRequestGuildChatSetCursor, DataResultGuildChatSetCursor>
	{
		public string Cursor;

		public DataRequestGuildChatSetCursor(string cursor)
		{
			throw null;
		}
	}
	public class DataResultGuildChatSetCursor : BaseResult
	{
		public DataResultGuildChatSetCursor()
		{
			throw null;
		}
	}
	public class DataRequestGuildChatSetGuildLastEditTicks : BaseRequest<DataRequestGuildChatSetGuildLastEditTicks, DataResultGuildChatSetGuildLastEditTicks>
	{
		public long Ticks;

		public DataRequestGuildChatSetGuildLastEditTicks(long ticks)
		{
			throw null;
		}
	}
	public class DataResultGuildChatSetGuildLastEditTicks : BaseResult
	{
		public DataResultGuildChatSetGuildLastEditTicks()
		{
			throw null;
		}
	}
	public class DataRequestGuildChatSetLastReadMessage : BaseRequest<DataRequestGuildChatSetLastReadMessage, DataResultGuildChatSetLastReadMessage>
	{
		public string MessageId;

		public long CreateTime;

		public DataRequestGuildChatSetLastReadMessage(string messageId, long createTime)
		{
			throw null;
		}
	}
	public class DataResultGuildChatSetLastReadMessage : BaseResult
	{
		public DataResultGuildChatSetLastReadMessage()
		{
			throw null;
		}
	}
	public class DataRequestGuildChatSetReadAnnouncementRevision : BaseRequest<DataRequestGuildChatSetReadAnnouncementRevision, DataResultGuildChatSetReadAnnouncementRevision>
	{
		public int Revision;

		public DataRequestGuildChatSetReadAnnouncementRevision(int revision)
		{
			throw null;
		}
	}
	public class DataResultGuildChatSetReadAnnouncementRevision : BaseResult
	{
		public DataResultGuildChatSetReadAnnouncementRevision()
		{
			throw null;
		}
	}
	public class DataRequestGuildChatSetSentMessagesCount : BaseRequest<DataRequestGuildChatSetSentMessagesCount, DataResultGuildChatSetSentMessagesCount>
	{
		public int Count;

		public DataRequestGuildChatSetSentMessagesCount(int count)
		{
			throw null;
		}
	}
	public class DataResultGuildChatSetSentMessagesCount : BaseResult
	{
		public DataResultGuildChatSetSentMessagesCount()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildWarChanged : BaseRequest<DataRequestGuildWarChanged, DataResultGuildWarChanged>
	{
		public string CurrentWarId;

		public long WarEnergyRefreshTimeTicks;

		public DataRequestGuildWarChanged()
		{
			throw null;
		}

		public DataRequestGuildWarChanged(string currentWarId, long warEnergyRefreshTimeTicks)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildWarChanged : BaseResult
	{
		public DataResultGuildWarChanged()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildWarClaimDailyRewards : BaseRequest<DataRequestGuildWarClaimDailyRewards, DataResultGuildWarClaimDailyRewards>
	{
		public NetworkGuildInfo GuildInfo;

		public NetworkGuildWars GuildWars;

		public DataRequestGuildWarClaimDailyRewards()
		{
			throw null;
		}

		public DataRequestGuildWarClaimDailyRewards(NetworkGuildInfo guildInfo, NetworkGuildWars guildWars)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildWarClaimDailyRewards : BaseResult
	{
		public IReadOnlyList<IGuildWarDayliReward> Rewards;

		public DataResultGuildWarClaimDailyRewards()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildWarClaimWeeklyRewards : BaseRequest<DataRequestGuildWarClaimWeeklyRewards, DataResultGuildWarClaimWeeklyRewards>
	{
		public int Week;

		public int Year;

		public ConfigEnums.GuildWarLeague League;

		public int Position;

		public DataRequestGuildWarClaimWeeklyRewards()
		{
			throw null;
		}

		public DataRequestGuildWarClaimWeeklyRewards(int week, int year, ConfigEnums.GuildWarLeague league, int position)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildWarClaimWeeklyRewards : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public DataResultGuildWarClaimWeeklyRewards()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildWarDisableNewWarAlert : BaseRequest<DataRequestGuildWarDisableNewWarAlert, DataResultGuildWarDisableNewWarAlert>
	{
		public DataRequestGuildWarDisableNewWarAlert()
		{
			throw null;
		}
	}
	public sealed class DataResultGuildWarDisableNewWarAlert : BaseResult
	{
		public DataResultGuildWarDisableNewWarAlert()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildWarGodStartBattle : BaseRequest<DataRequestGuildWarGodStartBattle, DataResultGuildWarGodStartBattle>
	{
		public IReadOnlyList<string> CardIds;

		public string GuildShard;

		public DataRequestGuildWarGodStartBattle()
		{
			throw null;
		}

		public DataRequestGuildWarGodStartBattle(IReadOnlyList<string> cardIds, string guildShard)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildWarGodStartBattle : BaseResult
	{
		public DataResultGuildWarGodStartBattle()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildWarStartBattle : BaseRequest<DataRequestGuildWarStartBattle, DataResultGuildWarStartBattle>
	{
		public IReadOnlyList<string> CardIds;

		public string GuildShard;

		public DataRequestGuildWarStartBattle()
		{
			throw null;
		}

		public DataRequestGuildWarStartBattle(IReadOnlyList<string> cardIds, string guildShard)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildWarStartBattle : BaseResult
	{
		public DataResultGuildWarStartBattle()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildWarUpdateDailyRewards : BaseRequest<DataRequestGuildWarUpdateDailyRewards, DataResultGuildWarUpdateDailyRewards>
	{
		public IReadOnlyList<NetworkGuildWarInfo> WarInfos;

		public string GuildId;

		public DataRequestGuildWarUpdateDailyRewards()
		{
			throw null;
		}

		public DataRequestGuildWarUpdateDailyRewards(IReadOnlyList<NetworkGuildWarInfo> warInfos, string guildId)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildWarUpdateDailyRewards : BaseResult
	{
		public DataResultGuildWarUpdateDailyRewards()
		{
			throw null;
		}
	}
	public sealed class DataRequestGuildWarUpdateWeeklyRewards : BaseRequest<DataRequestGuildWarUpdateWeeklyRewards, DataResultGuildWarUpdateWeeklyRewards>
	{
		public bool IsAddPrevious;

		public bool IsAddCurrent;

		public int PreviousWeek;

		public int CurrentWeek;

		public int PreviousIsoYear;

		public int CurrentIsoYear;

		public DataRequestGuildWarUpdateWeeklyRewards()
		{
			throw null;
		}

		public DataRequestGuildWarUpdateWeeklyRewards(int previousWeek, int currentWeek, bool isAddPrevious, bool isAddCurrent, int previousIsoYear, int currentIsoYear)
		{
			throw null;
		}
	}
	public sealed class DataResultGuildWarUpdateWeeklyRewards : BaseResult
	{
		public DataResultGuildWarUpdateWeeklyRewards()
		{
			throw null;
		}
	}
	public class DataRequestIAPAddPurchase : BaseRequest<DataRequestIAPAddPurchase, DataResultIAPAddPurchase>
	{
		public long Time;

		public string ProductId;

		public string OfferId;

		public IReadOnlyList<IDataModelItem> Loot;

		public string PlacementId;

		public DataRequestIAPAddPurchase(long time, string productId, string offerId, IReadOnlyList<IDataModelItem> loot, string placementId)
		{
			throw null;
		}
	}
	public class DataResultIAPAddPurchase : BaseResult
	{
		public DataResultIAPAddPurchase()
		{
			throw null;
		}
	}
	public class DataRequestIAPClearPurchase : BaseRequest<DataRequestIAPClearPurchase, DataResultIAPClearPurchase>
	{
		public string ProductId;

		public DataRequestIAPClearPurchase(string productId)
		{
			throw null;
		}
	}
	public class DataResultIAPClearPurchase : BaseResult
	{
		public DataResultIAPClearPurchase()
		{
			throw null;
		}
	}
	public class DataLiveOpsRequest : BaseRequest<DataLiveOpsRequest, DataLiveOpsRequestResult>
	{
		public string EventId;

		public bool WasEnded;

		public DataLiveOpsRequest()
		{
			throw null;
		}

		public DataLiveOpsRequest(string eventId, bool wasEnded)
		{
			throw null;
		}
	}
	public class DataLiveOpsRequestResult : BaseResult
	{
		public Dictionary<string, int> Groups;

		public Dictionary<string, List<ILiveOpsEntity>> EntriesByEventId;

		public DataLiveOpsRequestResult()
		{
			throw null;
		}
	}
	public class DataRequestLiveOpsDisableNewAlert : BaseRequest<DataRequestLiveOpsDisableNewAlert, DataResultLiveOpsDisableNewAlert>
	{
		public string EventId;

		public bool IsAnnounced;

		public DataRequestLiveOpsDisableNewAlert()
		{
			throw null;
		}
	}
	public sealed class DataResultLiveOpsDisableNewAlert : BaseResult
	{
		public DataResultLiveOpsDisableNewAlert()
		{
			throw null;
		}
	}
	public sealed class DataRequestLiveOpsEnd : BaseRequest<DataRequestLiveOpsEnd, DataResultLiveOpsEnd>
	{
		public string EventId;

		public int Position;

		public int Points;

		public bool IsDefaultPurchased;

		public bool IsPremiumPurchased;

		public DataRequestLiveOpsEnd()
		{
			throw null;
		}

		public DataRequestLiveOpsEnd(string eventId, int position, int points, bool isDefaultPurchased, bool isPremiumPurchased)
		{
			throw null;
		}
	}
	public sealed class DataResultLiveOpsEnd : BaseResult
	{
		public DataResultLiveOpsEnd()
		{
			throw null;
		}
	}
	public class DataRequestLiveOpsEndedEmptyPopup : BaseRequest<DataRequestLiveOpsEndedEmptyPopup, DataResultLiveOpsEndedEmptyPopup>
	{
		public string EventId;

		public DataRequestLiveOpsEndedEmptyPopup()
		{
			throw null;
		}
	}
	public class DataResultLiveOpsEndedEmptyPopup : BaseResult
	{
		public DataResultLiveOpsEndedEmptyPopup()
		{
			throw null;
		}
	}
	public class DataRequestLiveOpsEndedPopup : BaseRequest<DataRequestLiveOpsEndedPopup, DataResultLiveOpsEndedPopup>
	{
		public string EventId;

		public DataRequestLiveOpsEndedPopup()
		{
			throw null;
		}
	}
	public sealed class DataResultLiveOpsEndedPopup : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public IReadOnlyList<IDataModelCard> Cards;

		public DataResultLiveOpsEndedPopup()
		{
			throw null;
		}
	}
	public class DataRequestLiveOpsRefresh : BaseRequest<DataRequestLiveOpsRefresh, DataResultLiveOpsRefresh>
	{
		public DateTime Time;

		public DataRequestLiveOpsRefresh()
		{
			throw null;
		}
	}
	public sealed class DataResultLiveOpsRefresh : BaseResult, IConditionallyRefresh
	{
		public bool IsRefresh
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataResultLiveOpsRefresh()
		{
			throw null;
		}
	}
	public class DataRequestLiveOpsSetSeasonShownNewWeekPopUps : BaseRequest<DataRequestLiveOpsSetSeasonShownNewWeekPopUps, DataResultLiveOpsSetSeasonShownNewWeekPopUps>
	{
		public Dictionary<string, int> SeasonShownNewWeekPopUps;

		public DataRequestLiveOpsSetSeasonShownNewWeekPopUps(Dictionary<string, int> seasonShownNewWeekPopUps)
		{
			throw null;
		}
	}
	public class DataResultLiveOpsSetSeasonShownNewWeekPopUps : BaseResult
	{
		public DataResultLiveOpsSetSeasonShownNewWeekPopUps()
		{
			throw null;
		}
	}
	public class DataRequestLiveOpsStartedPopup : BaseRequest<DataRequestLiveOpsStartedPopup, DataResultLiveOpsStartedPopup>
	{
		public string EventId;

		public DateTime PlayerTime;

		public DateTime UtcTime;

		public bool IsNeedAnnouncementLetter;

		public DataRequestLiveOpsStartedPopup()
		{
			throw null;
		}
	}
	public sealed class DataResultLiveOpsStartedPopup : BaseResult
	{
		public DataResultLiveOpsStartedPopup()
		{
			throw null;
		}
	}
	public sealed class DataRequestOnLogin : BaseRequest<DataRequestOnLogin, DataResultOnLogin>
	{
		public ConfigEnums.LoginSourceType SourceType;

		public IAuthProvider Provider;

		public bool Created;

		public DataRequestOnLogin()
		{
			throw null;
		}

		public DataRequestOnLogin(ConfigEnums.LoginSourceType sourceType, IAuthProvider provider, bool created)
		{
			throw null;
		}
	}
	public sealed class DataResultOnLogin : BaseResult
	{
		public DataResultOnLogin()
		{
			throw null;
		}
	}
	public class ClaimRewardLettersRequest : BaseRewardClaimRequest<ClaimRewardLettersRequest, ClaimRewardLettersRequestResult>
	{
		public IReadOnlyList<ulong> LettersIds;

		public ClaimRewardLettersRequest()
		{
			throw null;
		}

		public ClaimRewardLettersRequest(IReadOnlyList<ulong> lettersIds)
		{
			throw null;
		}
	}
	public sealed class ClaimRewardLettersRequestResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public ClaimRewardLettersRequestResult()
		{
			throw null;
		}
	}
	public class CreateDynamicLetterRequest : BaseRequest<CreateDynamicLetterRequest, CreteDynamicLetterResult>, IHasSourceData
	{
		public int Gems;

		public int Coins;

		public string LetterId;

		public string DynamicId;

		public DateTime Time;

		public MailLetterConfig LetterConfig;

		public SourceData Source
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public CreateDynamicLetterRequest()
		{
			throw null;
		}
	}
	public class CreteDynamicLetterResult : BaseResult
	{
		public CreteDynamicLetterResult()
		{
			throw null;
		}
	}
	public class CreatePackageLetterRequest : BaseRequest<CreatePackageLetterRequest, CretePackageLetterResult>, IHasSourceData
	{
		public string LetterId;

		public string PackageId;

		public DateTime Time;

		public MailLetterConfig LetterConfig;

		public SourceData Source
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public CreatePackageLetterRequest()
		{
			throw null;
		}
	}
	public class CretePackageLetterResult : BaseResult
	{
		public CretePackageLetterResult()
		{
			throw null;
		}
	}
	public class DeleteLettersRequest : BaseRequest<DeleteLettersRequest, DeleteLettersRequestResult>
	{
		public IReadOnlyList<ulong> LettersIds;

		public DeleteLettersRequest()
		{
			throw null;
		}

		public DeleteLettersRequest(IReadOnlyList<ulong> lettersIds)
		{
			throw null;
		}
	}
	public sealed class DeleteLettersRequestResult : BaseResult
	{
		public DeleteLettersRequestResult()
		{
			throw null;
		}
	}
	public class LoadMailConfigRequest : BaseRequest<LoadMailConfigRequest, LoadMailConfigRequestResult>
	{
		public MailConfig MailConfig;

		public Version MigrateVersion;

		public List<MailLetterConfig> BackendMails;

		public LoadMailConfigRequest()
		{
			throw null;
		}

		public LoadMailConfigRequest(MailConfig mailConfig, Version migrateVersion, List<MailLetterConfig> backendMails)
		{
			throw null;
		}
	}
	public sealed class LoadMailConfigRequestResult : BaseResult
	{
		public LoadMailConfigRequestResult()
		{
			throw null;
		}
	}
	public class ReadLetterRequest : BaseRequest<ReadLetterRequest, ReadLetterRequestResult>
	{
		public ulong LetterId;

		public ReadLetterRequest()
		{
			throw null;
		}

		public ReadLetterRequest(ulong letterId)
		{
			throw null;
		}
	}
	public sealed class ReadLetterRequestResult : BaseResult
	{
		public ReadLetterRequestResult()
		{
			throw null;
		}
	}
	public class RemoveNewBadgeLettersRequest : BaseRequest<RemoveNewBadgeLettersRequest, RemoveNewBadgeLettersRequestResult>
	{
		public RemoveNewBadgeLettersRequest()
		{
			throw null;
		}
	}
	public sealed class RemoveNewBadgeLettersRequestResult : BaseResult
	{
		public List<IDataModelLetter> NewBadgeChange;

		public RemoveNewBadgeLettersRequestResult()
		{
			throw null;
		}
	}
	public class UpdateLettersRequest : BaseRequest<UpdateLettersRequest, UpdateLettersRequestResult>
	{
		public UpdateLettersRequest()
		{
			throw null;
		}
	}
	public sealed class UpdateLettersRequestResult : BaseResult
	{
		public bool IsRefresh;

		public UpdateLettersRequestResult()
		{
			throw null;
		}
	}
	public class PurchaseMarketItemRequest : BaseRequest<PurchaseMarketItemRequest, PurchaseMarketItemRequestResult>
	{
		public int Id;

		public PurchaseMarketItemRequest()
		{
			throw null;
		}

		public PurchaseMarketItemRequest(int id)
		{
			throw null;
		}
	}
	public sealed class PurchaseMarketItemRequestResult : BaseResult
	{
		public PurchaseMarketItemRequestResult()
		{
			throw null;
		}
	}
	public class PurchaseMarketSlotRequest : BaseRequest<PurchaseMarketSlotRequest, PurchaseMarketSlotRequestResult>
	{
		public PurchaseMarketSlotRequest()
		{
			throw null;
		}
	}
	public sealed class PurchaseMarketSlotRequestResult : BaseResult
	{
		public PurchaseMarketSlotRequestResult()
		{
			throw null;
		}
	}
	public class RefreshMarketLootRequest : BaseRequest<RefreshMarketLootRequest, RefreshMarketLootRequestResult>
	{
		public bool IsPurchase;

		public DateTime Time;

		public RefreshMarketLootRequest()
		{
			throw null;
		}
	}
	public sealed class RefreshMarketLootRequestResult : BaseResult
	{
		public RefreshMarketLootRequestResult()
		{
			throw null;
		}
	}
	public class RefreshMarketOpenRequest : BaseRequest<RefreshMarketOpenRequest, RefreshMarketRequestResult>
	{
		public RefreshMarketOpenRequest()
		{
			throw null;
		}
	}
	public sealed class RefreshMarketRequestResult : BaseResult
	{
		public RefreshMarketRequestResult()
		{
			throw null;
		}
	}
	public class DataRequestCompleteBattlePuzzle : BaseRequest<DataRequestCompleteBattlePuzzle, DataResultCompleteBattlePuzzle>
	{
		public bool IsLoadingGame;

		public DataRequestCompleteBattlePuzzle()
		{
			throw null;
		}
	}
	public class DataResultCompleteBattlePuzzle : BaseResult
	{
		public DataResultCompleteBattlePuzzle()
		{
			throw null;
		}
	}
	public class DataRequestCompleteStartMiniGame : BaseRequest<DataRequestCompleteStartMiniGame, DataResultCompleteStartMiniGame>
	{
		public DataRequestCompleteStartMiniGame()
		{
			throw null;
		}
	}
	public class DataResultCompleteStartMiniGame : BaseResult
	{
		public DataResultCompleteStartMiniGame()
		{
			throw null;
		}
	}
	public class DataRequestNotificationsSetIsDisable : BaseRequest<DataRequestNotificationsSetIsDisable, DataResultNotificationsSetIsDisable>
	{
		public bool NewState;

		public DataRequestNotificationsSetIsDisable(bool newState)
		{
			throw null;
		}
	}
	public class DataResultNotificationsSetIsDisable : BaseResult
	{
		public DataResultNotificationsSetIsDisable()
		{
			throw null;
		}
	}
	public class DataRequestNotificationsSetLanguage : BaseRequest<DataRequestNotificationsSetLanguage, DataResultNotificationsSetLanguage>
	{
		public string Language;

		public DataRequestNotificationsSetLanguage(string language)
		{
			throw null;
		}
	}
	public class DataResultNotificationsSetLanguage : BaseResult
	{
		public DataResultNotificationsSetLanguage()
		{
			throw null;
		}
	}
	public class DataRequestNotificationsSetPushToken : BaseRequest<DataRequestNotificationsSetPushToken, DataResultNotificationsSetPushToken>
	{
		public string PushToken;

		public DataRequestNotificationsSetPushToken(string pushToken)
		{
			throw null;
		}
	}
	public class DataResultNotificationsSetPushToken : BaseResult
	{
		public DataResultNotificationsSetPushToken()
		{
			throw null;
		}
	}
	public class DataRequestNotificationsUpdateSettings : BaseRequest<DataRequestNotificationsUpdateSettings, DataResultNotificationsUpdateSettings>
	{
		public bool DisabledSentKey;

		public int TimezoneSentKey;

		public DataRequestNotificationsUpdateSettings(bool disabledSentKey, int timezoneSentKey)
		{
			throw null;
		}
	}
	public class DataResultNotificationsUpdateSettings : BaseResult
	{
		public DataResultNotificationsUpdateSettings()
		{
			throw null;
		}
	}
	public class AddOfferRequest : BaseRequest<AddOfferRequest, AddOfferResult>
	{
		public string OfferId;

		public AddOfferRequest()
		{
			throw null;
		}

		public AddOfferRequest(string offerID)
		{
			throw null;
		}
	}
	public class AddOfferResult : BaseResult
	{
		public IDataOfferActive OfferData;

		public AddOfferResult()
		{
			throw null;
		}
	}
	public class ChangeMultiSelectIndexRequest : BaseRequest<ChangeMultiSelectIndexRequest, ChangeMultiSelectIndexRequestResult>
	{
		public int MultiSelectAttackTypeIndex;

		public int MultiSelectFactionIndex;

		public ChangeMultiSelectIndexRequest()
		{
			throw null;
		}
	}
	public class ChangeMultiSelectIndexRequestResult : BaseResult
	{
		public ChangeMultiSelectIndexRequestResult()
		{
			throw null;
		}
	}
	public class DataRequestUpdateOffers : BaseRequest<DataRequestUpdateOffers, DataResultUpdateOffers>
	{
		public bool IsDayTimerUpdate
		{
			get
			{
				throw null;
			}
		}

		public bool IsDayCircleUpdate
		{
			get
			{
				throw null;
			}
		}

		public DateTime TimeUtc
		{
			get
			{
				throw null;
			}
		}

		public DataRequestUpdateOffers(bool isDayTimerUpdate, bool isDayCircleUpdate, DateTime timeUtc)
		{
			throw null;
		}
	}
	public class DataResultUpdateOffers : BaseResult
	{
		public DataResultUpdateOffers()
		{
			throw null;
		}
	}
	public sealed class OfferDisableAlertRequest : BaseRequest<OfferDisableAlertRequest, OfferDisableAlertRequestResult>
	{
		public string OfferId;

		public OfferDisableAlertRequest()
		{
			throw null;
		}
	}
	public class OfferDisableAlertRequestResult : BaseResult
	{
		public OfferDisableAlertRequestResult()
		{
			throw null;
		}
	}
	public class RemoveOfferRequest : BaseRequest<RemoveOfferRequest, RemoveOfferResult>
	{
		public string OfferId;

		public RemoveOfferRequest()
		{
			throw null;
		}

		public RemoveOfferRequest(string offerID)
		{
			throw null;
		}
	}
	public class RemoveOfferResult : BaseResult
	{
		public RemoveOfferResult()
		{
			throw null;
		}
	}
	public class ShowOffersRequest : BaseRequest<ShowOffersRequest, ShowOffersResult>
	{
		public bool IsLogin;

		public bool IsShowXpBoostPopUp;

		public DataTypes.OfferDisplayArea DisplayArea;

		public ShowOffersRequest()
		{
			throw null;
		}
	}
	public class ShowOffersResult : BaseResult
	{
		public IDataOfferActive LoginCalendarOffer;

		public bool IsShowDailyRewards;

		public bool IsShowXpBoostPopUp;

		public bool IsShowGuildFragmentsPopUp;

		public List<string> SeasonSummonWeekPopUps;

		public IReadOnlyList<(IDataOfferActive, bool)> ShowQueue;

		public IReadOnlyList<string> LiveOpsStartWindowIds;

		public IReadOnlyList<string> LiveOpsFinishWindowIds;

		public ShowOffersResult()
		{
			throw null;
		}
	}
	public class DataRequestSetLastOpenPopupTime : BaseRequest<DataRequestSetLastOpenPopupTime, DataResultSetLastOpenPopupTime>
	{
		public string LastOpenPopupTime;

		public DataRequestSetLastOpenPopupTime(string lastOpenPopupTime)
		{
			throw null;
		}
	}
	public class DataResultSetLastOpenPopupTime : BaseResult
	{
		public DataResultSetLastOpenPopupTime()
		{
			throw null;
		}
	}
	public sealed class PartialLoadProfileRequest : BaseRequest<PartialLoadProfileRequest, PartialLoadProfileResult>
	{
		public Dictionary<string, string> PartialRemoteData;

		public override bool IsForced
		{
			get
			{
				throw null;
			}
		}

		public PartialLoadProfileRequest()
		{
			throw null;
		}
	}
	public sealed class PartialLoadProfileResult : BaseResult
	{
		public PartialLoadProfileResult()
		{
			throw null;
		}
	}
	public class ClaimGemMineRequest : BaseRequest<ClaimGemMineRequest, ClaimGemMineResult>
	{
		public ClaimGemMineRequest()
		{
			throw null;
		}
	}
	public class ClaimGemMineResult : BaseResult
	{
		public ClaimGemMineResult()
		{
			throw null;
		}
	}
	public class UpgradeGemMineRequest : BaseRequest<UpgradeGemMineRequest, UpgradeGemMineResult>
	{
		public UpgradeGemMineRequest()
		{
			throw null;
		}
	}
	public class UpgradeGemMineResult : BaseResult
	{
		public UpgradeGemMineResult()
		{
			throw null;
		}
	}
	public class EquipUnEquipSlotSparringPitRequest : BaseRequest<EquipUnEquipSlotSparringPitRequest, EquipUnEquipSlotSparringPitResult>
	{
		public int SlotIndex;

		public DateTime TimeNow;

		public string EquipCardId;

		public string UnEquipCardId;

		public EquipUnEquipSlotSparringPitRequest()
		{
			throw null;
		}
	}
	public class EquipUnEquipSlotSparringPitResult : BaseResult
	{
		public EquipUnEquipSlotSparringPitResult()
		{
			throw null;
		}
	}
	public class LevelUpCardInSparringPitRequest : BaseRequest<LevelUpCardInSparringPitRequest, LevelUpCardInSparringPitResult>
	{
		public DateTime TimeNow;

		public int SlotIndex;

		public string CardId;

		public int SlotExp;

		public double SlotLeftTimeForLevelUp;

		public LevelUpCardInSparringPitRequest()
		{
			throw null;
		}
	}
	public class LevelUpCardInSparringPitResult : BaseResult
	{
		public LevelUpCardInSparringPitResult()
		{
			throw null;
		}
	}
	public class UpgradeSlotSparringPitRequest : BaseRequest<UpgradeSlotSparringPitRequest, UpgradeSlotSparringPitResult>
	{
		public DateTime TimeNow;

		public int SlotIndex;

		public UpgradeSlotSparringPitRequest()
		{
			throw null;
		}
	}
	public class UpgradeSlotSparringPitResult : BaseResult
	{
		public UpgradeSlotSparringPitResult()
		{
			throw null;
		}
	}
	public class DataRequestChangeAvatarIndex : BaseRequest<DataRequestChangeAvatarIndex, DataResultChangeAvatarIndex>
	{
		public int AvatarIndex;

		public bool IsUserChanged;

		public DataRequestChangeAvatarIndex()
		{
			throw null;
		}
	}
	public class DataResultChangeAvatarIndex : BaseResult
	{
		public DataResultChangeAvatarIndex()
		{
			throw null;
		}
	}
	public class DataRequestChangePlayerName : BaseRequest<DataRequestChangePlayerName, DataResultChangePlayerName>
	{
		public string Name;

		public bool Initialize;

		public DataRequestChangePlayerName()
		{
			throw null;
		}
	}
	public class DataResultChangePlayerName : BaseResult
	{
		public DataResultChangePlayerName()
		{
			throw null;
		}
	}
	public sealed class DataRequestDisableNewAvatarAlert : BaseRequest<DataRequestDisableNewAvatarAlert, DataResultDisableNewAvatarAlert>
	{
		public DataRequestDisableNewAvatarAlert()
		{
			throw null;
		}
	}
	public sealed class DataResultDisableNewAvatarAlert : BaseResult
	{
		public DataResultDisableNewAvatarAlert()
		{
			throw null;
		}
	}
	public class DataPurchaseTowerStaminaRequest : BaseRequest<DataPurchaseTowerStaminaRequest, DataPurchaseTowerStaminaRequestResult>
	{
		public DataPurchaseTowerStaminaRequest()
		{
			throw null;
		}
	}
	public class DataPurchaseTowerStaminaRequestResult : BaseResult
	{
		public DataPurchaseTowerStaminaRequestResult()
		{
			throw null;
		}
	}
	public class DungeonOpenPurchaseRequest : PurchaseRequestBase
	{
		public DungeonOpenPurchaseRequest(string itemId)
		{
			throw null;
		}
	}
	public class OfferPurchaseRequest : PurchaseRequestBase
	{
		public NetworkInventoryItem NetworkInventoryItem
		{
			get
			{
				throw null;
			}
		}

		public OfferPurchaseRequest()
		{
			throw null;
		}

		public OfferPurchaseRequest(string itemId, NetworkInventoryItem item = null)
		{
			throw null;
		}
	}
	public abstract class PurchaseRequestBase : BaseRewardClaimRequest<PurchaseRequestBase, PurchaseRequestResult>
	{
		public string ItemId;

		public override string OperationId
		{
			get
			{
				throw null;
			}
		}

		protected PurchaseRequestBase()
		{
			throw null;
		}

		protected PurchaseRequestBase(string source, string itemId)
		{
			throw null;
		}
	}
	public class PurchaseRequestResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public PurchaseRequestResult()
		{
			throw null;
		}
	}
	public class DataRequestSetRateUsStatus : BaseRequest<DataRequestSetRateUsStatus, DataResultSetRateUsStatus>
	{
		public int NewStatus;

		public DataRequestSetRateUsStatus(int newStatus)
		{
			throw null;
		}
	}
	public class DataResultSetRateUsStatus : BaseResult
	{
		public DataResultSetRateUsStatus()
		{
			throw null;
		}
	}
	public sealed class DataSubscriptionDailyBoostRequest : BaseRequest<DataSubscriptionDailyBoostRequest, DataSubscriptionDailyBoostRequestResult>
	{
		public int skipTicketsBoost;

		public int adTicketsBoost;

		public DataSubscriptionDailyBoostRequest()
		{
			throw null;
		}
	}
	public sealed class DataSubscriptionDailyBoostRequestResult : BaseResult
	{
		public DataSubscriptionDailyBoostRequestResult()
		{
			throw null;
		}
	}
	public sealed class MixSoulsRequest : BaseRequest<MixSoulsRequest, MixSoulsResult>
	{
		public ConfigEnums.ResourceType TargetSoul;

		public ConfigEnums.ResourceType SacrificeSoul;

		public ConfigEnums.ResourceType PriceRes;

		public int Amount;

		public int SacrificeCount;

		public MixSoulsRequest()
		{
			throw null;
		}
	}
	public sealed class MixSoulsResult : BaseResult
	{
		public MixSoulsResult()
		{
			throw null;
		}
	}
	public sealed class UseTemporaryResourceRequest : BaseRequest<UseTemporaryResourceRequest, UseTemporaryResourceResult>
	{
		public DateTime TimeNow;

		public ConfigEnums.ResourceType Type;

		public int Amount;

		public UseTemporaryResourceRequest()
		{
			throw null;
		}
	}
	public sealed class UseTemporaryResourceResult : BaseResult
	{
		public UseTemporaryResourceResult()
		{
			throw null;
		}
	}
	public abstract class BaseRewardClaimRequest<TRequest, TResult> : BaseRequest<TRequest, TResult>, IHasSourceData where TRequest : BaseRewardClaimRequest<TRequest, TResult> where TResult : IDataRequestResult, new()
	{
		protected SourceData source;

		public SourceData Source
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public BaseRewardClaimRequest()
		{
			throw null;
		}

		public BaseRewardClaimRequest(SourceData source)
		{
			throw null;
		}
	}
	public struct SourceData
	{
		public string Source;

		public string SourceId;

		public static SourceData Empty
		{
			get
			{
				throw null;
			}
		}

		public SourceData(string source, string sourceId)
		{
			throw null;
		}

		public string ToMergedString()
		{
			throw null;
		}
	}
	public class DataBaseAdRewardClaimRequest<TRequest, TResult> : BaseRewardClaimRequest<TRequest, TResult> where TRequest : DataBaseAdRewardClaimRequest<TRequest, TResult> where TResult : IDataRequestResult, new()
	{
		public string Place
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataBaseAdRewardClaimRequest()
		{
			throw null;
		}

		public DataBaseAdRewardClaimRequest(SourceData source, string place)
		{
			throw null;
		}
	}
	public interface IHasSourceData
	{
		SourceData Source { get; }
	}
	public class DataRequestSetDontShowPossibleUseCardInFuse : BaseRequest<DataRequestSetDontShowPossibleUseCardInFuse, DataResultSetDontShowPossibleUseCardInFuse>
	{
		public bool NewState;

		public DataRequestSetDontShowPossibleUseCardInFuse(bool newState)
		{
			throw null;
		}
	}
	public class DataResultSetDontShowPossibleUseCardInFuse : BaseResult
	{
		public DataResultSetDontShowPossibleUseCardInFuse()
		{
			throw null;
		}
	}
	public class DataRequestSetDontShowSacrificeCard3Stars : BaseRequest<DataRequestSetDontShowSacrificeCard3Stars, DataResultSetDontShowSacrificeCard3Stars>
	{
		public bool NewState;

		public DataRequestSetDontShowSacrificeCard3Stars(bool newState)
		{
			throw null;
		}
	}
	public class DataResultSetDontShowSacrificeCard3Stars : BaseResult
	{
		public DataResultSetDontShowSacrificeCard3Stars()
		{
			throw null;
		}
	}
	public class DataRequestSetDontShowSacrificeCardSkins : BaseRequest<DataRequestSetDontShowSacrificeCardSkins, DataResultSetDontShowSacrificeCardSkins>
	{
		public bool NewState;

		public DataRequestSetDontShowSacrificeCardSkins(bool newState)
		{
			throw null;
		}
	}
	public class DataResultSetDontShowSacrificeCardSkins : BaseResult
	{
		public DataResultSetDontShowSacrificeCardSkins()
		{
			throw null;
		}
	}
	public class DataRequestSetDontShowSacrificeCardTrait : BaseRequest<DataRequestSetDontShowSacrificeCardTrait, DataResultSetDontShowSacrificeCardTrait>
	{
		public bool NewState;

		public DataRequestSetDontShowSacrificeCardTrait(bool newState)
		{
			throw null;
		}
	}
	public class DataResultSetDontShowSacrificeCardTrait : BaseResult
	{
		public DataResultSetDontShowSacrificeCardTrait()
		{
			throw null;
		}
	}
	public class DataRequestSetDontShowSacrificeCardWithEquipments : BaseRequest<DataRequestSetDontShowSacrificeCardWithEquipments, DataResultSetDontShowSacrificeCardWithEquipments>
	{
		public bool NewState;

		public DataRequestSetDontShowSacrificeCardWithEquipments(bool newState)
		{
			throw null;
		}
	}
	public class DataResultSetDontShowSacrificeCardWithEquipments : BaseResult
	{
		public DataResultSetDontShowSacrificeCardWithEquipments()
		{
			throw null;
		}
	}
	public class DataRequestSetDontShowSacrificeCardWithFoil : BaseRequest<DataRequestSetDontShowSacrificeCardWithFoil, DataResultSetDontShowSacrificeCardWithFoil>
	{
		public bool NewState;

		public DataRequestSetDontShowSacrificeCardWithFoil(bool newState)
		{
			throw null;
		}
	}
	public class DataResultSetDontShowSacrificeCardWithFoil : BaseResult
	{
		public DataResultSetDontShowSacrificeCardWithFoil()
		{
			throw null;
		}
	}
	public class DataRequestSetEquipmentUpgradeOption : BaseRequest<DataRequestSetEquipmentUpgradeOption, DataResultSetEquipmentUpgradeOption>
	{
		public int Option;

		public DataRequestSetEquipmentUpgradeOption(int option)
		{
			throw null;
		}
	}
	public class DataResultSetEquipmentUpgradeOption : BaseResult
	{
		public DataResultSetEquipmentUpgradeOption()
		{
			throw null;
		}
	}
	public class DataRequestSetIsPriorityFastSacrificeBrews : BaseRequest<DataRequestSetIsPriorityFastSacrificeBrews, DataResultSetIsPriorityFastSacrificeBrews>
	{
		public bool NewState;

		public DataRequestSetIsPriorityFastSacrificeBrews(bool newState)
		{
			throw null;
		}
	}
	public class DataResultSetIsPriorityFastSacrificeBrews : BaseResult
	{
		public DataResultSetIsPriorityFastSacrificeBrews()
		{
			throw null;
		}
	}
	public class DataRequestSetIsUsingFastSacrificeEpicCards : BaseRequest<DataRequestSetIsUsingFastSacrificeEpicCards, DataResultSetIsUsingFastSacrificeEpicCards>
	{
		public bool NewState;

		public DataRequestSetIsUsingFastSacrificeEpicCards(bool newState)
		{
			throw null;
		}
	}
	public class DataResultSetIsUsingFastSacrificeEpicCards : BaseResult
	{
		public DataResultSetIsUsingFastSacrificeEpicCards()
		{
			throw null;
		}
	}
	public class DataRequestSetIsUsingFastSacrificeRareCards : BaseRequest<DataRequestSetIsUsingFastSacrificeRareCards, DataResultSetIsUsingFastSacrificeRareCards>
	{
		public bool NewState;

		public DataRequestSetIsUsingFastSacrificeRareCards(bool newState)
		{
			throw null;
		}
	}
	public class DataResultSetIsUsingFastSacrificeRareCards : BaseResult
	{
		public DataResultSetIsUsingFastSacrificeRareCards()
		{
			throw null;
		}
	}
	public class SetStatisticsValueRequest : BaseRequest<SetStatisticsValueRequest, SetStatisticsValueResult>
	{
		public Dictionary<string, int> SetValues;

		public Dictionary<string, int> AddValues;

		public SetStatisticsValueRequest()
		{
			throw null;
		}
	}
	public sealed class SetStatisticsValueResult : BaseResult
	{
		public SetStatisticsValueResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestChangeSubscription : BaseRequest<DataRequestChangeSubscription, DataResultChangeSubscription>
	{
		public string SubscriptionId;

		public DataRequestChangeSubscription()
		{
			throw null;
		}

		public DataRequestChangeSubscription(string subscriptionId)
		{
			throw null;
		}
	}
	public sealed class DataResultChangeSubscription : BaseResult
	{
		public DataResultChangeSubscription()
		{
			throw null;
		}
	}
	public sealed class SummonLiveOpsClaimRewardRequest : BaseRequest<SummonLiveOpsClaimRewardRequest, SummonLiveOpsClaimRewardRequestResult>
	{
		public string LiveOpsId;

		public SummonLiveOpsClaimRewardRequest()
		{
			throw null;
		}

		public SummonLiveOpsClaimRewardRequest(string liveOpsId)
		{
			throw null;
		}
	}
	public sealed class SummonLiveOpsClaimRewardRequestResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public SummonLiveOpsClaimRewardRequestResult()
		{
			throw null;
		}
	}
	public sealed class TempleRaidingAdRewardRequest : BaseRequest<TempleRaidingAdRewardRequest, TempleRaidingAdRewardResult>
	{
		public SourceData Source;

		public string EventId;

		public TempleRaidingAdRewardRequest()
		{
			throw null;
		}
	}
	public sealed class TempleRaidingAdRewardResult : BaseResult
	{
		public TempleRaidingAdRewardResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestTestSaveCollections : BaseRequest<DataRequestTestSaveCollections, DataResultTestSaveCollections>
	{
		public List<(IDataRequest, Dictionary<string, string>)> Requests;

		public DataRequestTestSaveCollections()
		{
			throw null;
		}
	}
	public sealed class DataResultTestSaveCollections : BaseResult
	{
		public DataResultTestSaveCollections()
		{
			throw null;
		}
	}
	public class DataRequestTowerSetShownOpenPopupState : BaseRequest<DataRequestTowerSetShownOpenPopupState, DataResulTowerSetShownOpenPopupState>
	{
		public bool NewState;

		public DataRequestTowerSetShownOpenPopupState(bool newState)
		{
			throw null;
		}
	}
	public class DataResulTowerSetShownOpenPopupState : BaseResult
	{
		public DataResulTowerSetShownOpenPopupState()
		{
			throw null;
		}
	}
	public sealed class TowerCheckpointClearedRequest : BaseRequest<TowerCheckpointClearedRequest, TowerCheckpointClearedResult>
	{
		public ITowerCheckpointProgress Progress;

		public int Checkpoint;

		public int MaxProgress;

		public int MaxFloor;

		public TowerCheckpointClearedRequest()
		{
			throw null;
		}
	}
	public sealed class TowerCheckpointClearedResult : BaseResult
	{
		public IDataModelTowerLoot Reward;

		public TowerCheckpointClearedResult()
		{
			throw null;
		}
	}
	public sealed class TowerFinishBattleRequest : BaseRequest<TowerFinishBattleRequest, TowerFinishBattleResult>
	{
		public ITowerCheckpointProgress Progress;

		public int Checkpoint;

		public int MaxProgress;

		public int MaxFloor;

		public int LastProgress;

		public int FoilCards;

		public bool IsWin;

		public IReadOnlyList<IBattleDataCardEffect> CardsAppliedEffects;

		public IReadOnlyList<IBattleDataDeadResult> DeadEnemyCardsResult;

		public TowerFinishBattleRequest()
		{
			throw null;
		}
	}
	public sealed class TowerFinishBattleResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public TowerFinishBattleResult()
		{
			throw null;
		}
	}
	public sealed class TowerStartBattleRequest : BaseRequest<TowerStartBattleRequest, TowerStartBattleResult>
	{
		public int Checkpoint;

		public TowerStartBattleRequest()
		{
			throw null;
		}
	}
	public sealed class TowerStartBattleResult : BaseResult
	{
		public IDataModelTowerLoot Reward;

		public TowerStartBattleResult()
		{
			throw null;
		}
	}
	public sealed class TownHallUpgradeRequest : BaseRequest<TownHallUpgradeRequest, TownHallUpgradeResult>
	{
		public IReadOnlyDictionary<ConfigEnums.ResourceType, int> UpgradePrice;

		public ConfigEnums.FractionType FractionType;

		public TownHallUpgradeRequest()
		{
			throw null;
		}
	}
	public sealed class TownHallUpgradeResult : BaseResult
	{
		public TownHallUpgradeResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestTraitLevelUp : BaseRequest<DataRequestTraitLevelUp, DataResultTraitLevelUp>
	{
		public string UpgradeCardId;

		public IReadOnlyList<string> SacrificeCardIds;

		public IReadOnlyList<(ConfigEnums.ResourceType, int, int)> SacrificeEvolveResources;

		public DataRequestTraitLevelUp()
		{
			throw null;
		}
	}
	public sealed class DataResultTraitLevelUp : BaseResult
	{
		public DataResultTraitLevelUp()
		{
			throw null;
		}
	}
	public class DataTrophyRoadClaimBonusRequest : BaseRequest<DataTrophyRoadClaimBonusRequest, DataTrophyRoadClaimBonusRequestResult>
	{
		public string EventId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public DataTrophyRoadClaimBonusRequest(string eventId)
		{
			throw null;
		}
	}
	public class DataTrophyRoadClaimBonusRequestResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public DataTrophyRoadClaimBonusRequestResult()
		{
			throw null;
		}
	}
	public class DataTrophyRoadUpdateRequest : BaseRequest<DataTrophyRoadUpdateRequest, DataTrophyRoadUpdateRequestResult>
	{
		public string TrophyRoadId;

		public string SoftCurrencyId;

		public int Count;

		public DataTrophyRoadUpdateRequest(string trophyRoadId, string softCurrencyId, int count)
		{
			throw null;
		}
	}
	public class DataTrophyRoadUpdateRequestResult : BaseResult
	{
		public DataTrophyRoadUpdateRequestResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestTutorialReceiveResources : BaseRequest<DataRequestTutorialReceiveResources, DataResultTutorialReceiveResources>
	{
		public List<ResourceCount> Resources;

		public DataRequestTutorialReceiveResources()
		{
			throw null;
		}

		public DataRequestTutorialReceiveResources(List<ResourceCount> resources)
		{
			throw null;
		}
	}
	public sealed class DataResultTutorialReceiveResources : BaseResult
	{
		public DataResultTutorialReceiveResources()
		{
			throw null;
		}
	}
	public sealed class DataRequestTutorialStage20 : BaseRequest<DataRequestTutorialStage20, DataResultTutorialReceiveLoot>
	{
		public DataRequestTutorialStage20()
		{
			throw null;
		}
	}
	public sealed class DataResultTutorialReceiveLoot : BaseResult
	{
		public DataResultTutorialReceiveLoot()
		{
			throw null;
		}
	}
	public sealed class UpdateProfileRequest : BaseRequest<UpdateProfileRequest, UpdateProfileResult>
	{
		public readonly bool IsMissionTrigger;

		public readonly int TechGroup;

		public readonly string UserCountry;

		public readonly int IsBetaTest;

		public readonly BackendType BackendType;

		public readonly bool IsFoilMigration1295;

		public UpdateProfileRequest(bool isMissionTrigger, int techGroup, string userCountry, int isBetaTest, BackendType backendType, bool isFoilMigration1295)
		{
			throw null;
		}
	}
	public sealed class UpdateProfileResult : BaseResult
	{
		public UpdateProfileResult()
		{
			throw null;
		}
	}
	public sealed class ValidateProfileRequest : BaseRequest<ValidateProfileRequest, ValidateProfileResult>
	{
		public bool IsCreated;

		public Version VersionMigrate;

		public ValidateProfileRequest(bool isCreated, Version versionMigrate)
		{
			throw null;
		}
	}
	public sealed class ValidateProfileResult : BaseResult
	{
		public bool IsMissionTrigger
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ValidateProfileResult()
		{
			throw null;
		}
	}
	public interface IFeatureAdInterstitial : IFeature
	{
		void BattleStart(string partPlace, Action onCallBack);

		void BattleEnd(string partPlace, bool isWin, Action onCallBack);

		void BattleSkipStart(string partPlace, Action onCallBack);

		void BattleSkipEnd(Action onCallBack);

		void BattleEndClaimLoot(bool isWin, Action onCallBack);

		void EnableAdsSkip(bool isEnable);
	}
	public interface IFeatureAdRewards : IFeature
	{
		event Action<IReadOnlyList<IDataModelItem>, IReadOnlyList<IDataModelItem>> OnBattleRewardShowed;

		event Action<int> OnNotEnoughShowed;

		event Action OnSummonShowed;

		event Action<bool> OnAdVideoAfterShowed;

		bool IsQuestVideo();

		void ShowQuestVideo(RectTransform rectTransform, string missionId);

		bool IsLuckyBoardVideoAvailable();

		bool IsEliteFreeChipTimerVideoAvailable();

		bool IsSparringPitTimerVideoAvailable();

		bool IsTowerStaminaTimerVideoAvailable();

		bool IsActivityRewardsTimerVideoAvailable();

		bool IsShopItemVideoAvailable(string packId);

		bool IsTempleRaidingVideoAvailable();

		int GetTempleRaidingVideoCount();

		int GetEliteFreeChipTimerVideoCount();

		int GetSparringPitTimerVideoCount();

		int GetTowerStaminaTimerVideoCount();

		int GetActivityRewardsTimerVideoCount();

		int GetNotEnoughVideoCount(bool isStamina);

		int GetShopItemVideoCount(string packId);

		int GetBattleCardResurrectVideoCount(ConfigEnums.GameMode gameMode);

		TimeSpan GetShopItemVideoNextIn(string packId);

		TimeSpan GetSparringPitTimerReward();

		TimeSpan GetEliteFreeChipTimerReward();

		TimeSpan GetTowerStaminaTimerReward();

		UniTask<bool> ShowEliteFreeChipTimerVideo(RectTransform rectTransform);

		UniTask<bool> ShowSparringPitTimerVideo(int slotIndex, RectTransform rectTransform);

		UniTask<bool> ShowTowerStaminaTimerVideo(RectTransform rectTransform);

		UniTask<bool> ShowActivityRewardsTimerVideo(RectTransform rectTransform);

		UniTask<bool> ShowShopItemVideo(string packId, RectTransform rectTransform);

		UniTask<bool> ShowBattleCardResurrectVideo(ConfigEnums.GameMode gameMode, RectTransform rectTransform);

		UniTask<bool> ShowLuckyBoardVideo(RectTransform rectTransform);

		UniTask<bool> ShowTempleRaidingVideo(RectTransform rectTransform);

		string GetSummonPlace(bool isResultSummon);

		string GetClaimQuestLootPlacement();

		string GetBattleRewardPlace(string place, bool isWin);

		string GetEliteFreeChipPlace();

		string GetSparringPitPlace();

		string GetTreasureTowerPlace();

		string GetActivityRewardsPlace();

		string GetBattleResurrectPlace();

		string GetLuckyBoardPlace();

		string GetBattlePassPlace();

		string GetCampaignReviveCardPlace();

		string GetPlaceNotEnoughResources();

		bool IsBattleRewardVideo(string place, bool isWin);

		bool IsNotEnoughVideo(bool isStamina);

		bool IsSummonVideo(out bool isNotAvailable, bool isResultSummon);

		IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoot(string place, bool isWin);

		IDataModelItem GetBattleReward(IConfigAdRewardsBattleRewardLoot loot, int seed);

		UniTask<bool> ShowBattleRewardVideo(RectTransform rectTransform, IConfigAdRewardsBattleRewardLoot loot, SourceData source);

		void SkipBattleRewardVideo(SourceData source, IConfigAdRewardsBattleRewardLoot loot);

		void ShowNotEnoughVideo(RectTransform rectTransform, bool isStamina);

		int GetNotEnoughRefillAmount(bool isStamina);

		void ShowSummonVideo(RectTransform rectTransform, bool isResultSummon);

		void EnableAdsSkip(bool isEnable);

		bool IsNotEnoughResourcesVideo(out bool isAvailable);

		IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetNotEnoughResourcesReward();

		bool IsRedealBattleCardsVideo(ConfigEnums.GameMode gameMode);

		void ShowRedealBattleCardsVideo(ConfigEnums.GameMode gameMode, RectTransform rectTransform);

		string GetRedealPlace(ConfigEnums.GameMode gameMode);

		bool IsAdTicketAvailable();

		bool IsAdTicketLock();

		UniTask<bool> ShowBattlePassAdsVideo(RectTransform rectTransform, string battlePassId, int expCount);

		bool IsBattlePassVideoAvailable(string eventId);

		TimeSpan GetNextBattlePassVideo(string eventId);
	}
	public static class AppUtils
	{
		public static readonly string PathLocalAssetBundles;

		public static readonly string MarketUrl;

		public static string GetLocalFileUrl(string filePath)
		{
			throw null;
		}

		public static void OpenMarket()
		{
			throw null;
		}

		public static void Quit()
		{
			throw null;
		}

		static AppUtils()
		{
			throw null;
		}
	}
	public interface IFeatureApplication : IFeature
	{
		ConfigEnums.GameMode GameMode { get; set; }

		bool IsFatalError { get; }

		bool IsReady { get; }

		bool OpenDefeatHelpDialog { get; set; }

		bool IsBetaAvailable { get; }

		bool IsPurchasesAvailable { get; }

		string BuildHash { get; }

		event Action OnReady;

		event Action OnFocus;

		event Action OnIsBetaAvailableChanged;

		void Reconnect();

		UniTask TryShowRateUs();

		void OpenLink(string link);

		string GetBuildInfoString();

		bool IsValidBundles();

		void LoadingCompleted();

		void SaveStatistics();

		void ChangeServer();

		void SetIsBetaAvailable(bool isBetaAvailable);
	}
	public interface IFeatureDownloadManager : IFeature
	{
		event Action<string> OnDownloadComplete;

		string GetTag(string spriteName);

		bool IsDownloadGroup(string tag);

		void BoostPriority(string tag);
	}
	public interface IFeatureLoading : IFeature, ILoading
	{
		bool IsLoadingComplete { get; }
	}
	public interface ILoadingTask
	{
		string Id { get; }

		float TimeStart { get; }

		float DurationWait { get; }

		float DurationExecute { get; }

		bool Executed { get; }

		bool Complete { get; }

		Exception Exception { get; }
	}
	public interface ILoading
	{
		IReadOnlyList<ILoadingTask> Tasks { get; }

		UniTask PartialLoad(Dictionary<string, string> remoteData, CancellationToken token);

		UniTask CopyFromPlayFab(NetworkContext playFabContext, NetworkContext nakamaContext, CancellationToken cancellationToken);
	}
	public interface ILoadingProcess
	{
		bool IsStepByStepLoading { get; }

		float StartTime { get; }

		string CurrentStep { get; }
	}
	public struct AutoBattleConfig
	{
		public bool isUi;

		public ConfigEnums.GameMode gameMode;

		public IConfigGuildBoss guildBoss;

		public IConfigGuildBossDifficulty guildBossDifficulty;

		public IEnumerable<IDataModelCard> playerCards;

		public IEnumerable<IDataModelCard> enemiesCards;
	}
	public interface IFeatureAutoBattle : IFeature
	{
		UniTask<ILogAutoBattle> StartBattle(bool isUi, IEnumerable<IDataModelCard> playerCards, IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty);

		UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IEnumerable<IDataModelCard> enemyCards);

		UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IReadOnlyList<IDeckCard> enemyCards);

		UniTask<ILogAutoBattle> StartBattle(bool isUi, ConfigEnums.GameMode gameMode, IReadOnlyList<IDeckCard> playerCards, IReadOnlyList<IDeckCard> enemyCards);
	}
	public interface ILogAutoBattle
	{
		ConfigEnums.GameMode GameMode { get; }

		long GuildBossDamage { get; }

		ConfigEnums.GuildBossDifficulty GuildBossDifficulty { get; }

		int BattleResult { get; }

		int AllTurnNumber { get; }

		int StartPlayerDecPower { get; }

		int StartEnemyDecPower { get; }

		int EndPlayerDecPower { get; }

		int EndEnemyDecPower { get; }

		Dictionary<string, object> Log { get; }

		string GetAnalyticsLog();
	}
	public enum AutoGrindingState
	{
		Inactive,
		ActiveBase,
		ActiveInstance,
		Stopped,
		Canceled,
		Completed
	}
	public interface IFeatureAutoGrinding : IFeature
	{
		AutoGrindingState State { get; }

		bool IsActiveGrindingState { get; }

		bool DontStopFightIfDefeat { get; set; }

		bool DontStopFightIfMaxLevel { get; set; }

		bool AutoRefillStamina { get; set; }

		int BattleSettingCount { get; set; }

		int BattleCount { get; }

		int BattleCompleteCount { get; }

		int BattleWinsCount { get; }

		int BattleLosesCount { get; }

		IReadOnlyList<int> EquipmentsRankParams { get; }

		IReadOnlyList<IDeckCard> Cards { get; }

		IReadOnlyList<IDataModelItem> LevelLoot { get; }

		IReadOnlyDictionary<string, ICardLevelProgress> CardUpgradeProgresses { get; }

		bool StateEquipmentsRankParam(int param);

		void SetEquipmentsRankParams(int param);

		void SetEquipmentsRankParamsMin();

		void SetEquipmentsRankParamsMax();

		void ResetParameters();

		int GetSkipTicketCount();

		int GetStaminaCount();

		int GetStaminaCostByMode();

		int GetFullStaminaCostByMode(int battleCount);

		bool IsPossibleStart();

		UniTask<int> TryStartGrinding(bool full, bool isUI, CancellationToken token);

		void TryContinueGrinding(bool isShowStateWindow = true);

		void TryStopGrinding();

		void TryCancelGrindingOnClickAutoPlay();

		void OnBattleVictory();

		void OnBattleDefeat();

		void TryCancelGrindingOnAllCardMaxLevel();

		void SaveBattleData(IReadOnlyList<IDataModelItem> loot, CampaignFinishBattleRequest request);

		void SaveBattleData(DungeonsFinishBattleRequest request);

		UniTask InstantBattles(CancellationToken token);
	}
	public interface IFeatureBattle : IFeature
	{
		bool BattleIsStarted { get; }

		IFeatureBattleCard Card { get; }

		IBattleLogics BattleLogics { get; set; }

		bool IsRedealLastBattle { get; }

		float CurrentBattleSpeed { get; }

		float CurrentDisplayableBattleSpeed { get; }

		IBattleWindow BattleWindow { get; }

		MonoBehaviour WindowObject { get; }

		bool UIConnected { get; }

		bool AnimationsEnable { get; }

		IReadOnlyList<IRectTransformArray> AlliesCardsPosition { get; }

		IReadOnlyList<IRectTransformArray> EnemiesCardsPosition { get; }

		int TowerStartFloor { get; }

		int TowerFinishFloor { get; }

		bool NeedSetupTowerBar { get; set; }

		float TowerProgress { get; }

		RectTransform GuildBossRect { get; }

		RectTransform AllyAltarRect { get; }

		RectTransform EnemyAltarRect { get; }

		event Action OnBattleSpeedChanged;

		void StartBattle(IDataAI botAI, IDataAI playerAI, bool withUI = false, bool animationsEnable = false, bool randomTeamFirst = false, bool isRedeal = false);

		void StopBattle(Action onClose = null, bool isHideLoadPanel = true, bool force = false);

		void ResetBattle();

		void SetDefaultGameSpeed();

		UniTask BattleVictory();

		UniTask BattleDefeat();

		void AddCards(IReadOnlyList<IDeckCard> cards, ConfigEnums.BattleTeamType team, bool shuffle = true);

		void SetupBotConfig(IDataAI enemyBotAI);

		void SetupPlayerConfig(IDataAI playerBotAI);

		(ConfigEnums.GameMode, Action) OnLeaveButtonClick();

		void OnAutoplayButtonClick(Action whenBlocked);

		void OnXSpeedButtonClick();

		void ShowCardsPosition(ConfigEnums.BattleTeamType team, Action action);

		void HideCardsPosition(ConfigEnums.BattleTeamType team, Action action);

		RectTransform DeckPosition(ConfigEnums.BattleTeamType teamType);

		void GiveStealthCard(IBattleCard card);

		void GiveCard(IBattleCard card, Action onStart = null, Action onFinish = null);

		void OnAllyTurnStart();

		void SetStateLeaveButtonCanvas(bool state);

		void UpdateDeckCardCount(int count, ConfigEnums.BattleTeamType teamType);

		void SetBarText(string text, bool localize = false);

		void UpdateTextBarByTurn(ConfigEnums.BattleTeamType currentTeamTurnFirst, ConfigEnums.BattleTeamType currentTeamTurnSecond);

		void DisableBackgroundFade();

		void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer);

		void SetupAutoplayDefault();

		void SetupAutoplayBlock();

		void ShowAutoplay(bool animation);

		void HideAutoplay(bool animation);

		void SetBattleSpeed(int battleSpeed);

		void BaseAttack(IBattleCard attackCard, IBattleCard targetCard, Action onCompleteHit, Action onCompleteFull);

		void RangedAttack(IBattleCard attackCard, IBattleCard targetCard, ConfigEnums.ParticleArrowType type, Action onCompleteHit, Action onCompleteFull);

		void EffectArrow(RectTransform start, RectTransform finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false);

		void EffectArrow(Vector3 start, Vector3 finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false);

		void ScaleShakeAnimation(IBattleCard card);

		void ShakeUI(bool full = true);

		void ShakeUIGuildBossAttack();

		void UpdateDebug();

		void ShowDamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type);

		void HideDamageBubble(IBattleCard card);

		void PlayFX(IBattleCard card, ConfigEnums.CardParticleEffectsType type, Action callback = null);

		void PlayFX(IBattleCard card, ConfigEnums.CardCanvasEffectsType type);

		void PlayFX(IBattleCard card, ConfigEnums.CardAnimationEffectsType type, Action callback = null, Action animationCallback = null);

		void StopFX(IBattleCard card, ConfigEnums.CardCanvasEffectsType type);

		void SetupTowerBar(int towerFloor, int unitsCount);

		ITowerBattleCheckpointUI GetTowerBattleCheckpointUI();

		void TowerShowCheckpoint(IReadOnlyList<IDeckCard> cards);

		void TowerCardDestroyed();

		void SetGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty);

		void GiveCardGuildBoss(IBattleCard battleCard, Action onStart = null, Action onFinish = null);

		void AddCardGuildBoss(IBattleCard battleCard);

		void UpdateGuildBossHp();

		void UpdateGuildBossAbilityStep();

		void GuildBossStartAnimation();

		void GuildBossEndAnimation();

		void SetGuildBossBackFxState(bool isActive);

		void SetCardInactive();

		void SetCardActive();

		void SetGuildBossPauseBattle(bool isPause);

		void AddCardAltar(IBattleCard battleCard, bool isAlly);

		void UpdateGodsAbility(ConfigEnums.BattleTeamType teamType);

		void SetupGodsHp();

		void UpdateGodsHp();
	}
	public interface IFeatureBattleCard
	{
		Sprite FireTexture { get; }

		Sprite FrostTexture { get; }

		Sprite LightningTexture { get; }

		Sprite PoisonTexture { get; }

		Sprite GroundTexture { get; }

		Sprite ElementShieldTexture { get; }

		IBattleCard GetCard(IBattleCardUI cardUI);

		IBattleCardUI GetCardUI(IBattleCard card);

		RectTransform GetCardRect(IBattleCard card);

		void AddCard(IBattleCard card, RectTransform rectTransform, bool isDefault = true);

		void RemoveCard(IBattleCard card);

		void UpdateCard(IBattleCard card);

		void AddCardUI(IBattleCard card, IBattleCardUI cardUI);

		void OnTapCard(IBattleCardUI cardUI);

		void OnPressCard(IBattleCardUI cardUI);

		void SetStatusEffect(IBattleCard card, ConfigEnums.AbilityType type);

		void SetDeadStatusEffect(IBattleCard card);

		void SetEffectValue(IBattleCard card, float value);

		void StatusEffectReset(IBattleCard card);

		void SetEffectTurns(IBattleCard card, int value);

		void DamageBubble(IBattleCard card, BigNumber damage, BattleCardUIDamageEffectType type);

		void Deflect(IBattleCard card, BattleCardUIDeflectEffectType type);

		void StartDaggerSwing(IBattleCard card, IBattleCard targetCard);

		void StopDaggerSwing(IBattleCard card);

		void SetupAttackTypeIcon(IBattleCard card);

		void SetPatternIcon(IBattleCard card);

		void SetCardLight(IBattleCard card, bool isLeader);

		void UpdateHpValue(IBattleCard card, BigNumber value);

		void UpdateHpColor(IBattleCard card, BigNumber value);

		void UpdateHpColorGrey(IBattleCard card);

		void UpdateHpColorNormal(IBattleCard card);

		void EnablePhaseOutCounter(IBattleCard card, bool isEnable);

		void UpdatePhaseOutCounter(IBattleCard card, int leftDuration);

		void UpdateGodPhaseOutCounter(IBattleCard card, int leftDuration);

		bool IsInfoShow(IBattleCard card);

		void SetStateInfo(IBattleCard card, bool state);

		void SetAdResurrectTimer(IBattleCard card, float delay);

		void SetAdResurrectVariants(IBattleCard card, string[] cards);

		bool IsShieldShow(IBattleCard card);

		void SetStateShield(IBattleCard card, bool state);

		bool IsCardShow(IBattleCard card);

		void Show(IBattleCard card);

		void Hide(IBattleCard card);

		bool IsHighlight(IBattleCard card);

		void SetHighlight(IBattleCard card);

		void SetUnhighlight(IBattleCard card);

		bool IsActive(IBattleCard card);

		void SetCardActive(IBattleCard card);

		void SetCardInactive(IBattleCard card);

		void ShowCardInfo(IBattleCard card);

		void ShowCardInfo(IDeckCard card);

		IBattleCard GetBattleCard(IDeckCard card);

		void UpdateAbilitiesIcons(IBattleCard card);
	}
	public interface IFeatureCampaign : IFeature
	{
		int LastCampaignEpisodeEntered { get; set; }

		int LastCampaignLevelEntered { get; set; }

		int CollectedStarsAmount { get; }

		int CurrentLevel { get; set; }

		int CurrentEpisode { get; set; }

		int CurrentDifficulty { get; }

		bool NewEpisodeUnlocked { get; set; }

		int MaxReachedLevelZeroBase { get; }

		int LevelProgressCount { get; }

		int StarsByCards(int aliveCards, IConfigCampaignStage stageData);

		int CountAliveCards(IReadOnlyList<IBattleCard> cards);

		int GetLastLevelInChapter(int chapter);

		bool IsChapterComplete(int chapterNum, ConfigEnums.Difficult diff);

		int GetLevelStatus(int episodeNum, int levelNum);

		int GetLevelStarts(int levelNum);

		int GetLevelWins(int levelNum, int difficult);

		int EpisodeAndLevelToNum(int episodeNum, int levelNum);

		int GetWins(int level, int episode, int difficult);

		(int, int) GetLevelInfo(int level);

		void LevelsProgressUpdate();

		void ClearChaptersMigrate();

		void LevelNumToEpisodeAndLevel(int level, ref int episodeNum, ref int levelNum, ref int lastLevelInEpisode);

		int CalcMaxLevelForDiff(int diff);
	}
	public interface IFeatureCampaignChapter
	{
		IReadOnlyList<IDataModelProgressCampaign> LevelProgress { get; }

		bool IsComplete(ConfigEnums.Difficult difficult);

		bool IsReached(ConfigEnums.Difficult difficult);

		bool IsLast();

		void UpdateLevels(IReadOnlyList<IDataModelProgressCampaign> levelProgresses);

		void CalculateIsReached(int i);
	}
	public interface IFeatureCardClasses : IFeature
	{
		string GetLocalizedCardClass(ConfigEnums.CardClassType cardClass);

		bool IsCanBuyUpgrade(int level);

		UniTask RequestCardClassUpgrade(SourceData source, ConfigEnums.CardClassType cardClass, CancellationToken token);

		int GetAlertsCount();
	}
	public interface IFeatureCardCollection : IFeature
	{
		IReadOnlyList<IDeckCard> Cards { get; }

		int UnitsPoolCount { get; }

		int HeroesPoolCount { get; }

		int MaxUnitsPoolAmount { get; }

		int MaxHeroesPoolAmount { get; }

		bool IsUnitsMaxPool { get; }

		bool IsHeroesMaxPool { get; }

		event Action<IDeckCard, bool> OnCardChanged;

		event Action OnCardsChanged;

		event Action<string> OnCardDestroyed;

		IDeckCard CreateDeckCard(IDataModelCard dataDeckCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null, bool isDead = false);

		IDeckCard CreateDeckCard(string name, int rank = 1, int level = 1, int exp = 0, int ascension = 0, IReadOnlyList<int> abilityLevels = null, IReadOnlyList<IDataModelEquipment> equipments = null, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, bool inCage = false, int foilLevel = 0, bool isSupportFoil = true, IDataModelArenaPlayer arenaPlayer = null, string cardId = "", int traitLevel = 0, string skinId = null);

		IDeckCard CreateDeckCard(IDeckCard inCard);

		IDeckCard CreateDeckCard(IStageCardsConfig inCard);

		IDeckCard CreateDeckCardGuildBoss(IStageCardsConfig inCard, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy);

		IDeckCard CreateDeckCardGods(string name, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally);

		IDeckCard CreateMaxDeckCardGods(string name, bool isNotCollected);

		IDeckCard CreateDeckCardGods(IDeckCard inCard, bool isNotCollected);

		IDeckCard CreateDeckCardGods(IDataModelCard dataDeckCard, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Ally, IDataModelArenaPlayer arenaPlayer = null);

		IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, IReadOnlyList<string> deadCards, IDataModelArenaPlayer arenaPlayer = null);

		IReadOnlyList<IDeckCard> CreateDeckCards(IReadOnlyList<IDataModelCard> dataDeckCards, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null);

		IReadOnlyList<IDeckCard> CreateDeckCardsGods(IReadOnlyList<IDataModelCard> dataDeckCards, bool isNotCollected, ConfigEnums.BattleTeamType team = ConfigEnums.BattleTeamType.Enemy, IDataModelArenaPlayer arenaPlayer = null);

		IDeckCard GetCard(string cardId);

		List<IDeckCard> GetCards(IEnumerable<string> cardIds);

		List<IDeckCard> GetCards(Predicate<IDeckCard> predicate);

		string GetCardLocalizedDescription(IDeckCard card);

		string GetCardLocalizedStory(IDeckCard card);

		string GetCardLocalizedName(IDeckCard card);

		void RemoveNewCardsBadge(IReadOnlyList<IDeckCard> cards = null);

		UniTask UnEquipCardAll(string cardId, ConfigEnums.DeckType deckType, Action onComplete, CancellationToken token);

		string GetListDeckWithCard(string cardId);

		IReadOnlyList<string> GetDeckIds(string cardId);

		bool IsCardInAllDeck(string cardId);

		bool IsCardInSimpleDeck(string cardId);

		bool IsCardInGuildWarDefendDeck(string cardId, bool isCheckFrozen);

		bool IsCardInDeck(string cardId, ConfigEnums.DeckType deckType);

		bool IsUniqueCardInCollection(IDeckCard card, IReadOnlyList<IDeckCard> excludeCards);

		IDeckCard GetCardForCraftExp(IDeckCard targetCard, ICardLevelProgress cardLevelProgress);

		IDeckCard GetCardNextEvolve(IDeckCard targetCard);

		IDeckCard GetCardNextAscension(IDeckCard targetCard);

		IDeckCard GetCardNextEquipmentLevel(IDeckCard targetCard, IDataModelEquipment equipment);

		IDeckCard GetFoilCard(IDeckCard targetCard, int foilLevel);

		IDeckCard GetLevelCapCard(IDeckCard targetCard);

		IDeckCard GetMaxDeckCard(IDeckCard targetCard, int foilLevel);

		IDeckCard GetGodNextLevelUp(IDeckCard targetCard);

		IDeckCard GetGodNextRank(IDeckCard targetCard);

		IDeckCard GetCardWithFakeTraitLevel(IDeckCard targetCard, int traitLevel);

		IDeckCard GetFakeCard(IDataModelCard card, int traitLevel, string cardSkinId, int cardSkinLevel, bool isSkinSelected);

		UniTask SetFavoriteCard(string cardId, CancellationToken token);

		CardDisabledState GetDisableState(IDeckCard deckCard, bool isDisabled);

		IExpCard GetResourceCard(ConfigEnums.ResourceType resourceType, int amount);
	}
	public interface IFeatureCardsStats : IFeature
	{
		BigNumber GetDeckPower(IEnumerable<IDeckCard> cards, bool includeTransformation = false);
	}
	public interface IBattleCardEffectUIData
	{
		IBattleCardEffect BattleCardEffect { get; }

		ConfigEnums.AbilityType SuppressedType { get; }

		IConfigSetEquipment ConfigSetEquipment { get; }

		int CurrentDuration { get; }

		int Duration { get; }

		Color Color { get; }

		ConfigEnums.AbilityEffectQualityType EffectQuality { get; }

		bool IsFoilEffect { get; }

		string GetEffectIcon();

		bool IsShowCard();

		bool IsSquare();

		string GetCardIconName();

		string GetLabel();
	}
	public interface IFeatureCardEffectInfo : IFeature
	{
		bool IsCardEffectDebug { get; }

		IReadOnlyList<IBattleCardEffectUIData> GetBattleCardEffects(IBattleCard battleCard);
	}
	public interface IFeatureCardComparison : IFeature
	{
		ICardComparisonResult CompareCards(IDeckCard firstCard, IDeckCard secondCard);

		ICardAbilityComparisonResult CompareCardAbilities(IConfigAbilityBase firstAbility, IConfigAbilityBase secondAbility);

		IEquipmentComparisonResult CompareEquipments(IDataModelEquipment firstEquipment, IDeckCard firstCard, IDataModelEquipment secondEquipment, IDeckCard secondCard);
	}
	public interface ICardComparisonResult
	{
		IDeckCard FirstCard { get; }

		IDeckCard SecondCard { get; }

		IReadOnlyList<ICardDifference> Differences { get; }

		bool HasDifference(CardPropertyType property);

		ICardDifference GetDifference(CardPropertyType property);
	}
	public interface ICardAbilityComparisonResult
	{
		IConfigAbilityBase FirstAbility { get; }

		IConfigAbilityBase SecondAbility { get; }

		IReadOnlyList<ICardDifference> Differences { get; }

		bool HasDifference(CardPropertyType property);

		ICardDifference GetDifference(CardPropertyType property);
	}
	public interface IEquipmentComparisonResult
	{
		IDataModelEquipment FirstEquipment { get; }

		IDataModelEquipment SecondEquipment { get; }

		IReadOnlyList<ICardDifference> Differences { get; }

		bool HasDifference(CardPropertyType property);

		ICardDifference GetDifference(CardPropertyType property);
	}
	public interface ICardDifference
	{
		CardPropertyType PropertyType { get; }

		Type ValueType { get; }

		string PropertyName { get; }

		string DifferenceString { get; }

		int DifferenceSign { get; }

		ICardPropertyValue GetFirstValue();

		ICardPropertyValue<T> GetFirstValue<T>();

		ICardPropertyValue GetSecondValue();

		ICardPropertyValue<T> GetSecondValue<T>();

		T GetDifference<T>();
	}
	public interface ICardPropertyValue
	{
		CardPropertyType PropertyType { get; }

		Type ValueType { get; }

		string PropertyName { get; }

		string ValueString { get; }

		T GetValue<T>();
	}
	public interface ICardPropertyValue<T> : ICardPropertyValue
	{
	}
	public interface IFeatureCardInfo : IFeature
	{
		string GetCardAbilityDescription(IConfigAbilityBase ability, IDeckCard card);

		List<string> GetCardAbilityLevelsInfo(IDeckCard card, ConfigEnums.AbilitySlot slot);

		string GetCardAbilityDescription(IDeckCard card, ConfigEnums.AbilitySlot slot, int level);

		Dictionary<CardPropertyType, float> GetCardSkillEffectsBySlot(IDeckCard card, ConfigEnums.AbilitySlot abilitySlot);

		bool IsSpecialCardInfo(IConfigCard configCard);
	}
	public interface IFeatureCardLevelCap : IFeature
	{
		bool IsUnlock { get; }

		int AlertsCount { get; }

		int CurrentMaxCardLevelCap { get; }

		int NextMaxCardLevelCap { get; }

		IConfigTownHallCardLevelCap NextCardLevelCapConfig { get; }

		event Action OnCardLevelCapUpgraded;

		int GetCurrentMaxCardLevel(IDeckCard deckCard);

		(bool, bool) CanUpgradeLevelCap();

		UniTask UpgradeLevelCap(SourceData source, CancellationToken token);

		void FindLevelUpPoints();
	}
	public interface IFeatureCardSkins : IFeature
	{
		event Action OnCardSkinChanged;

		IConfigCardSkin GetCardSkinConfig(IDataModelItem modelItem);

		void OpenCardSkinsWindow(IDeckCard deckCard);

		void OpenAssignCardSkinPopup(IDeckCard deckCard, IConfigCardSkin cardSkin);

		void OpenCardSkinInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin);

		void OpenCardSkinInfoPopUp(string cardSkinId);

		void OpenFindCardSkinPopUp(IConfigCardSkin cardSkin);

		void OpenCardInfoPopUp(IDeckCard deckCard, CardInfoViewMode infoViewMode, ConfigEnums.CardInfoPage infoPage);

		void OpenCardSkinsInspectPopUp(IDeckCard deckCard, ConfigEnums.CardSkinsInspectMode cardSkinsInspectMode);

		void OpenCardBigIconPopUp(IDeckCard deckCard, bool isHideRewardState, bool isDefaultCardSprite);

		void OpenCardSkinBigIconPopUp(IConfigCardSkin cardSkin);

		void OpenResetCardSkinPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin);

		void OpenCardSkinSacrificePopUp(IDeckCard deckCard, Action callback);

		void OpenCardSkinLevelsInfoPopUp(IDeckCard deckCard, IConfigCardSkin cardSkin, bool isInfoState);

		void ShowLockedSkinTooltip(RectTransform rect);

		void ShowUnassignedSkinTooltip(RectTransform rect);

		void ShowInfoCardSkinsTooltip(IConfigCardSkin configCardSkin, RectTransform rect);

		void ShowInfoCardSkinsTooltip(string cardSkinId, RectTransform rect);

		void SetLocalDontShowSacrificeCardSkins(bool value);

		UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

		UniTask SelectDefaultSkin(IDeckCard deckCard, CancellationToken token);

		UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

		UniTask<bool> UpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

		UniTask<bool> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

		UniTask<bool> ResetCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

		ConfigEnums.CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId);

		string GetSelectedCardSkinId(IDeckCard deckCard);

		int GetAvailableSkinsCount(string skinId);

		int GetCurrentSkinLevel(IDeckCard deckCard, string skinId);

		List<NetworkPlayerDeckCardSkin> GetAttachedSkins(string cardId);

		int GetAttachedSkinsCount(IDeckCard deckCard);

		IReadOnlyList<IConfigCardSkin> GetAttachedSkinsConfigs(IDeckCard deckCard);

		IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> GetMaxDeckCardSkins(IDeckCard deckCard);

		bool IsAltSkinUpgradePrice(IDeckCard deckCard, string skinId);

		string GetSkinUpgradePriceString(IDeckCard deckCard, string skinId);

		string GetAltSkinUpgradePriceString(IDeckCard deckCard, string skinId);

		string GetSkinResetPriceString();

		IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(IDeckCard deckCard, string skinId);

		IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinsResetResources(IDeckCard deckCard);

		int GetMaxSkinLevel(string cardId, string skinId);

		IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int level);

		IConfigCardSkin GetCardSkinConfig(string skinId);

		IConfigCardSkin TryGetCardSkinConfig(string skinId);

		IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(IDeckCard deckCard);

		IConfigCardSkin GetCardSkinConfig(IDeckCard deckCard, string skinId);

		Color GetSkinHangerColor(ConfigEnums.RarityType rarityType);

		Color GetSkinRarityColor(ConfigEnums.RarityType rarityType);

		string GetSkinRarityColorString(ConfigEnums.RarityType rarity);

		string GetSkinLocalizedTitle(string skinId);

		string GetSkinLocalizedName(string skinId);

		string GetCardSkinsLocalizedTitle(IDeckCard deckCard);

		bool IsCardSupportSkins(IDeckCard card);

		bool IsCardSkinsLocked();

		bool IsCardSkinsFeatureLocked();

		string FormatStatValue(float value, ConfigEnums.AbilityStatsType statType);

		bool IsUnAttachedSkins(IDeckCard deckCard);

		int GetAvatarSkinUnlockLevel();
	}
	public interface IFeatureCardSkinsConfigProvider
	{
		IReadOnlyList<IConfigCardSkin> GetCardSkinsConfigs(string cardId);

		IConfigCardSkin GetCardSkinConfig(string skinId);

		IConfigCardSkin TryGetCardSkinConfig(string skinId);

		IConfigCardSkin GetCardSkinConfig(string cardId, string skinId);

		IConfigCardSkinStatLevel GetSkinStatLevelConfig(string skinId, int skinLevel);

		bool IsMaxSkinLevel(string cardId, string skinId, int skinLevel);

		int GetMaxSkinLevel(string cardId, string skinId);

		IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetSkinResetResources(string cardId, string skinId, int level);

		(ConfigEnums.ResourceType, int) GetSkinResetPrice();

		int GetResourceConversionRate();

		Color GetSkinRarityColor(ConfigEnums.RarityType rarityType);

		Color GetSkinHangerColor(ConfigEnums.RarityType rarityType);

		bool IsCardSkinAvailable(DateTime current, string skinId);
	}
	public interface IFeatureCardSkinsDataProvider
	{
		ConfigEnums.CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId);

		string GetSelectedCardSkinId(IDeckCard deckCard);

		int GetAvailableSkinsCount(string skinId);

		int GetCurrentSkinLevel(IDeckCard deckCard, string skinId);

		IReadOnlyList<IDataModelCardSkin> GetCardAttachedSkins(string cardId);

		bool HasResource(int price, ConfigEnums.ResourceType resourceType);

		int GetResourceCount(ConfigEnums.ResourceType resourceType);

		UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

		UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

		UniTask SelectDefaultCardSkin(IDeckCard deckCard, CancellationToken token);

		UniTask<bool> UpgradeCardSkin(IDeckCard deckCard, string skinId, int price, ConfigEnums.ResourceType resourceType, CancellationToken token);

		UniTask<bool> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, IReadOnlyDictionary<ConfigEnums.ResourceType, int> price, CancellationToken token);

		UniTask ResetCardSkin(IDeckCard deckCard, string skinId, int price, ConfigEnums.ResourceType priceResource, IReadOnlyDictionary<ConfigEnums.ResourceType, int> returnResources, CancellationToken token);
	}
	public interface IFeatureCardAbilityUpgrade : IFeature
	{
		event Action<IDataEventCardAbilityUpgraded> OnCardAbilityUpgraded;

		UniTask CardAbilityUpgrade(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrificeCards);

		List<ICardBase> GetAllSacrificeCards(IDeckCard card);

		bool IsNotification(IDeckCard card);

		int GetCardAbilityUpgradeCountAvailable(IDeckCard card);

		int GetCardAbilityUpgradeCountAvailableForSlot(ConfigEnums.AbilitySlot slot, IDeckCard card);

		int GetAbilityUpgradePrice(IDeckCard card, int sacrificeCount);

		bool CheckAbilityUpgradePrice(IDeckCard card, int sacrificeCount);
	}
	public interface IFeatureCardAscension : IFeature
	{
		event Action<IDataEventCardAscension> OnCardAscension;

		event Action<ConfigEnums.ResourceType, int> OnMixSouls;

		UniTask CardAscension(IDeckCard targetCard);

		IReadOnlyList<IResourcePrice> GetAscensionPrice(IDeckCard card);

		bool CheckAscensionPrice(IDeckCard card);

		IReadOnlyList<IResourceItem> GetAllAscensionResourceTypes();

		bool TryGetSoulPrevTier(ConfigEnums.ResourceType soul, out ConfigEnums.ResourceType outValue);

		bool TryGetSoulNextTier(ConfigEnums.ResourceType soul, out ConfigEnums.ResourceType outValue);

		int GetSoulMixPrice(ConfigEnums.ResourceType targetSoul, int amount);

		bool CheckSoulMixResources(ConfigEnums.ResourceType targetSoul, int amount);

		UniTask MixSouls(ConfigEnums.ResourceType targetSoul, int amount);
	}
	public interface IFeatureCardConverter : IFeature
	{
		event Action<IDataEventCardConvert> OnCardConvert;

		IExpCard GetConverterResourceCard(int amount);

		List<ICardBase> GetAllSacrificeCards();

		ConfigEnums.ResourceType GetConverterResourceType();

		int GetConvertPrice(IReadOnlyList<ICardBase> sacrificeCards);

		int GetConvertAmount(IReadOnlyList<ICardBase> sacrificeCards);

		int GetConvertAmount(ICardBase card);

		bool CheckConvertPrice(IReadOnlyList<ICardBase> sacrificeCards);

		UniTask Convert(IReadOnlyList<ICardBase> sacrifices);

		int GetFoodConverterAlert();

		IReadOnlyList<IConfigConverterItem> GetFoodConverterItems();
	}
	public interface IFeatureCardEvolve : IFeature
	{
		event Action<IDataEventCardEvolve> OnCardEvolve;

		UniTask CardEvolve(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrificeCards);

		bool IsCardReadyToEvolve(IDeckCard card);

		List<ICardBase> GetAllSacrificeCards(IDeckCard card);

		int GetSacrificeCountForEvolve(IDeckCard card);

		int GetEvolvePrice(IDeckCard card);

		bool CheckEvolvePrice(IDeckCard card);
	}
	public interface IFeatureCardLevelUp : IFeature
	{
		event Action<IDataEventCardLevelUp> OnCardLevelUp;

		UniTask CardLevelUp(IDeckCard targetCard, IReadOnlyList<ICardBase> sacrificeCards);

		List<ICardBase> GetAllSacrificeCards(IDeckCard upgradeCard);

		int GetExpFromSacrificeCard(IDeckCard upgradeCard, ICardBase sacrificeCard);

		int GetLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards);

		bool CheckLevelUpPrice(IDeckCard card, IReadOnlyList<ICardBase> sacrificeCards);

		ICardLevelProgress GetCardLevelProgress(int totalExp, IDeckCard card);

		ICardLevelProgress GetCardLevelProgress(IDeckCard card, int craftedExp);

		int GetCardTotalExp(IDeckCard card);

		int GetExpForLevel(int level, IDeckCard card);

		int GetExpForLevel(int level, int rank);
	}
	public interface IFeatureAutoEquipDeck : IFeature
	{
		event Action<string> OnAutoEquipDeck;

		ConfigEnums.AutoEquipState GetAutoEquipState(string deckId, IReadOnlyList<string> availableTags);

		UniTask AutoEquipDeck(string deckId, IReadOnlyList<string> availableTags, CancellationToken token);

		UniTask UndoAutoEquipDeck(string deckId, CancellationToken token);

		void ResetDeck(string deckId);

		void ResetAllDecks();
	}
	public interface IFeatureDecks : IFeature
	{
		int DeckCapacity { get; }

		int UnitsPoolCount { get; }

		int HeroesPoolCount { get; }

		IReadOnlyList<IDeckCard> TargetDeckCards { get; set; }

		string TargetDeckSId { get; set; }

		string TargetDeckUniqId { get; set; }

		event Action<string> OnDeckChanged;

		int GetDeckCount(ConfigEnums.DeckType deckType);

		UniTask ChangeDefenceDeck(int tab, CancellationToken token);

		UniTask ChangeSelectedDeck(int tab, ConfigEnums.DeckType deckType, CancellationToken token);

		UniTask CopyDeck(string sourceDeckId, string targetDeckId, CancellationToken token);

		UniTask CopyGuildWarAttackDeck(CancellationToken token);

		string DeckIdByNumber(int number, ConfigEnums.DeckType deckType = ConfigEnums.DeckType.SimpleDeck);

		int DeckNumberByID(string deckId);

		ConfigEnums.DeckType DeckTypeByID(string deckId);

		string GetDeckNameShort(string deckId, bool isSingleDeck = false);

		string GetDeckName(string deckId, bool isSingleDeck = false);

		string GetFrozenDeckName(string deckId, bool isSingleDeck = false);

		string GetDeckDescriptionKey(string deckId, ConfigEnums.DeckType deckType);

		IReadOnlyList<IDeckCard> GetDeckCards(string deckId, IReadOnlyList<string> availableCardTag = null);

		IDeckCard GetDeckLeaderCard(string deckId, IReadOnlyList<string> availableCardTag = null);

		bool IsAnyCardFoil(string deckId);

		bool IsAnyCardFoil(IReadOnlyList<IDeckCard> cards);

		BigNumber GetDeckPower(string deckId);

		BigNumber GetDeckPower(IReadOnlyList<IDeckCard> cards);

		UniTask EquipUnEquipCard(string deckSid, bool isActive, Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds, string leaderId, List<string> allUnitCardIds, CancellationToken token);

		bool IsDeckContainsCard(string deckSid, IDeckCard card);

		bool IsDeckContains(string deckSid, IDeckCard card);

		bool IsAnyDeckContains(IDeckCard card);

		int GetFreeUnitsSlots();

		int GetFreeHeroSlots();

		void SetDecks(IReadOnlyList<NetworkPlayerDeck> validationDataDecks);
	}
	public interface IDeepLinkHandler
	{
		void Initialize();

		void Handle(IReadOnlyDictionary<string, string> parameters);
	}
	public interface IFeatureDeepLink : IFeature
	{
		void ProcessDeepLink();

		void ProcessDeepLink(string deepLink);
	}
	public interface IFeatureDungeons : IFeature
	{
		bool IsDungeonFactionsLocked { get; }

		DateTime GetFactionsDungeonShopRefreshTime();

		int GetChapterIndex(IConfigDungeonChapter chapter);

		IConfigDungeonChapter GetChapter(int index);

		IReadOnlyList<IConfigDungeonChapter> GetChaptersAll();

		IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap();

		IConfigDungeonChapter GetChapterFactionsAll();

		IReadOnlyList<IConfigDungeonChapter> GetChapterFactions();

		bool IsDungeonOwnDeck(IConfigDungeonChapter chapter);

		string GetDungeonDeckId(IConfigDungeonChapter chapter);

		List<string> GetDungeonAllDecks();

		void OpenDungeonNoEnergyPopUp(IConfigDungeonChapter chapter);

		void OpenFactionDungeonsRulesPopUp();

		void OpenDungeonHubWindow();

		void OpenFactionDungeonShop();

		void ShowLockedDungeonInfo(RectTransform rect);

		bool IsAlert(bool isAllFactions);

		void DisableAlert(bool isAllFactions);
	}
	public interface IFeatureDungeonsConfigProvider
	{
		IReadOnlyList<IConfigDungeonChapter> GetChaptersAll();

		IReadOnlyList<IConfigDungeonChapter> GetChaptersForMap();

		IConfigDungeonChapter GetChapterFactionsAll();

		IReadOnlyList<IConfigDungeonChapter> GetChapterFactions();
	}
	public interface IFeatureDungeonsDataProvider
	{
	}
	public interface IFeatureEquipmentCollection : IFeature
	{
		int FreeSlots { get; }

		bool IsFullSlots { get; }

		IReadOnlyCollection<IDataModelEquipment> Equipments { get; }

		event Action<IReadOnlyList<IDataModelEquipment>, IReadOnlyList<IDataModelEquipment>, string, bool, ConfigEnums.EquipUnEquipEquipmentEventSource> OnEquipUnEquipEquipmentChanged;

		event Action OnSellEquipments;

		event Action<IDataModelEquipment> OnRemovedNewBadgeChanged;

		void RemoveNewEquipmentBadge(IDataModelEquipment equipment);

		UniTask EquipUnEquipEquipment(IDataModelEquipment equipID, IDataModelEquipment unEquipID, string cardId, bool isDestroy);

		UniTask UndoAutoEquipEquipment(string cardId, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token);

		UniTask UndoAutoEquipEquipments(IReadOnlyList<string> cardIds, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token);

		void ResetAutoEquipUndo();

		void ResetAutoEquipUndo(string cardId);

		bool CanAutoEquipUndo(string cardId);

		bool CanAutoEquipBest(string cardId, out IReadOnlyList<IDataModelEquipment> autoEquipments);

		bool CanAutoEquipBestInEmptySlots(IReadOnlyList<string> cardIds, out Dictionary<string, IReadOnlyList<IDataModelEquipment>> autoEquipments);

		UniTask AutoEquipEquipment(string cardId, IReadOnlyList<IDataModelEquipment> autoEquipments, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token);

		UniTask AutoEquipEquipments(IReadOnlyDictionary<string, IReadOnlyList<IDataModelEquipment>> cardsEquipments, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token);

		IReadOnlyList<IConfigSetEquipment> GetAllSetsInfo();

		IReadOnlyList<IConfigSetEquipment> GetAllSetsInCard(IDeckCard card);

		IReadOnlyList<(string, List<IDataModelEquipment>)> GetAllSetsEquipmentsInCard(IDeckCard card);

		IConfigSetEquipment GetSetConfig(string setId);

		bool IsCardSlotUnLocked(IDeckCard card, EquipmentSlot slot);

		IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(string cardId);

		IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(IDeckCard card);

		UniTask UnEquipAllEquipment(IDeckCard card, CancellationToken token);

		int GetSellPriceEquipment(IDataModelEquipment equipment);

		void SellEquipments(List<IDataModelEquipment> equipments);

		bool IsNotStackSetEffects(IDeckCard card, IDataModelEquipment equipment, out string tag);

		bool IsNotHeroSetEffects(IDeckCard card, string tag);

		string GetAttributeShortName(IDataModelEquipment equipment, IDataModelEquipmentAttribute attribute);

		string GetIconName(IDataModelEquipment dataEquipment);

		string GetSetIconName(IDataModelEquipment dataEquipment);

		Color GetSetColor(IDataModelEquipment dataEquipment);

		string GetSetName(IDataModelEquipment dataEquipment);
	}
	public enum EUpgradeOption
	{
		manual = 0,
		level = 1,
		toLevel4 = 4,
		toLevel8 = 8,
		toLevel12 = 12,
		toLevel16 = 16
	}
	public interface IFeatureLevelUpEquipment : IFeature
	{
		EUpgradeOption UpgradeOption { get; }

		event Action<IDataLevelUpEquipmentChanged> OnLevelUpEquipmentChanged;

		void LevelUpEquipment(ulong equipmentId, string cardId, EUpgradeOption upgradeOption);

		float GetMaxPrimaryStatEquipment(int rank, EquipmentSlot slot, EquipmentAttributeType type);

		int GetPriceLevelUpEquipment(IDataModelEquipment equipment);

		float GetMaxPrimaryStatEquipment(IDataModelEquipment equipment);

		bool IsCanLevelUpForCoins(IDataModelEquipment equipment);

		float GetLevelUpEquipmentValue(IDataModelEquipment equipment);

		bool IsEquipementAtMaxLevel(IDataModelEquipment equipment);

		int AttributeLevelUnlock(IDataModelEquipment equipment, int attributeIndex);

		IDataModelEquipment GetEquipmentUpgradeLevel(IDataModelEquipment equipment, int level);

		string GetChanceKey(IDataModelEquipment equipment);
	}
	public interface IFeatureFoil : IFeature
	{
		bool IsCardSupportFoil(IDeckCard card);

		void OpenFoilCardWindow(IDeckCard deckCard);

		UniTask UpgradeFoil(IDeckCard dataDeckCard, int totalPrice, int nextFoilLevel, bool isMaxUpgrade, CancellationToken token);

		UniTask ResetFoil(IDeckCard dataDeckCard, SourceData source, CancellationToken token);

		(int, int) GetPossibleFoilUpgrades(IDeckCard deckCard, bool isMaxLevelUpgrade);

		int GetFoilPrice(IDeckCard deckCard);

		bool IsUpgradeNotification(IDeckCard deckCard);
	}
	public interface IFeatureFragmentSummon : IFeature
	{
		event Action<IConfigCard> OnFragmentSummon;

		IReadOnlyList<IFragmentSummonCardConfig> GetAvailableIdsCardConfigs();

		string GetCardId(string gameItemId);

		IConfigCard GetCardConfig(string gameItemId);

		string GetShardId(string cardId);

		int GetShardCount(string cardId);

		int GetShardPrice(string cardId);

		void Summon(string cardId);

		void Transition(string cardId);

		int GetAlerts();

		bool IsCardLimit(string cardId);

		string GetPriceString(IConfigCard configCard, string format, bool highlightDeficit);
	}
	public interface IFeatureFuse : IFeature
	{
		event Action<string, int, string> OnSelectedCardChanged;

		IReadOnlyList<IConfigFuseCard> GetAllMainFuses();

		IReadOnlyList<IConfigFuseCard> GetSubFuses(string id);

		void RemoveSelectedCard(List<string> cardIds);

		bool IsFuseReady(string fuseId);

		UniTask Fuse(string fuseId, Action onComplete);

		IReadOnlyList<IConfigCard> GetMainInfo();

		List<IDeckCard> CreateSubCardData(string mainFuseId);

		bool IsLimitedTimeEvent(string mainFuseId);

		bool IsLimitedTimeEvent(IConfigFuseCard fuseConfig);

		TimeSpan GetTimer(string mainFuseId);

		bool IsLimitedEvent(string fuseId);

		int GetLostFuseLimit(string fuseId);

		int GetCountAlertsInFuse();

		void AlertsShowed();

		bool IsPossibleUseCard(IDeckCard card);

		bool IsCardIdSelected(string fuseId, string cardId);

		string GetSelectedCardId(string fuseID, int slotIndex);

		void SelectCard(string fuseId, int slotIndex, string fullCardId);

		FuseCardStatus GetStatus(string fuseId, int slotIndex);

		IDeckCard GetSelectedCard(string fuseId, int slotIndex);

		bool IsCanSelectCard(IDeckCard card, string fuseId, int slotIndex);
	}
	public interface IFeatureGods : IFeature
	{
		IReadOnlyList<IDeckCard> Cards { get; }

		IEnumerable<IDeckCard> Gods { get; }

		IEnumerable<IDeckCard> Altars { get; }

		event Action<IDeckCard> OnCardChanged;

		event Action OnCardsChanged;

		event Action OnShardsChanged;

		int GetUnlockPrice(string cardName);

		int GetShardCount(string cardName);

		string GetShardNameText(string cardImage, bool isGod);

		string GetNotCollectedText(string cardName, string cardImage, bool isGod);

		IConfigCard GetCardConfigFromShardId(string shardId, bool isGod);

		UniTask LevelUp(IDeckCard dataDeckCard, CancellationToken token);

		int GetPromoteStrength(IDeckCard deckCard);

		int GetPromoteAbilityLevel(IDeckCard deckCard, ConfigEnums.AbilitySlot slot);

		int GetPromotePrice(IDeckCard deckCard);

		bool CheckPromotePrice(IDeckCard deckCard);

		int GetPromoteReward(IDeckCard deckCard);

		bool CheckLevelUpPrice(IDeckCard deckCard);

		int GetLevelUpPrice(IDeckCard deckCard);

		int GetLevelUpReward(IDeckCard deckCard);

		void RequestFoundCardChange(ConfigEnums.CardTypes cardType = ConfigEnums.CardTypes.None);

		void RequestFoundCardChange(IDeckCard deckCard);

		int GetGodsDeckBuilderAlerts();

		bool IsLevelUpAlert(IDeckCard deckCard);

		bool IsLevelUpNotification(IDeckCard deckCard);

		bool IsPromoteNotification(IDeckCard deckCard);

		void RefreshLevelUpAlerts();

		bool CheckAlreadyAttacked();

		string GetCardSpriteStatic(string cardImage);
	}
	public interface IFeatureGodsDecks : IFeature
	{
		UniTask EquipUnEquipCard(string deckSid, Dictionary<DeckCardEquipUnEquip, List<string>> changedCardIds, List<string> allCardIds, CancellationToken token);

		IDeckCard GetDeckCard(string cardId);

		IReadOnlyList<IDeckCard> GetDeckCards(IDataModelDeck deck);

		IReadOnlyList<IDeckCard> GetDeckCards(string deckId);

		BigNumber GetDeckPower(string deckId);

		IDeckCard GetDeckAltarCard(string deckId);

		List<IDeckCard> GetDeckGodsCards(string deckId);

		bool IsGodsDeck(ConfigEnums.DeckType deckType);

		bool IsGodsDeck(string deckId);

		bool IsDeckComplete(string deckId);

		bool CanUnEquipDefendCard(string cardId);

		UniTask CopyGuildWarGodsAttackDeck(CancellationToken token);
	}
	public interface IFeatureGodsSummon : IFeature
	{
		UniTask<IReadOnlyList<ISummonItem>> Summon(int amount, ConfigEnums.ResourceType resource, int price, CancellationToken token);

		int GetSummonGemPrice();

		int GetSummonGemPrice10();

		bool CheckSummonGemPrice(int amount);

		bool CheckSummonGemPrice10();
	}
	public interface IFeatureGuildBoss : IFeature
	{
		event Action OnGuildBossesStateChanged;

		event Action<ConfigEnums.GuildBossType, ConfigEnums.GuildBossDifficulty> OnGuildBossChestClaimed;

		List<NetworkGuildBossRevision> GetRevisions();

		int GetRevision(IConfigGuildBoss bossConfig);

		bool IsActiveState(IConfigGuildBoss bossConfig);

		bool IsOpenState(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

		TimeSpan GetTimerTimeSpan();

		TimeSpan GetTimerTimeSpan(IConfigGuildBoss bossConfig);

		IConfigGuildBoss GetActiveGuildBoss();

		long GetReceivedDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

		long GetUserDamage(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

		int GetChestCount(IConfigGuildBoss bossConfig);

		int GetAlerts();

		string GetChestActive(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

		bool CheckEnergy();

		int GetEnergyCost();

		bool IsAlreadyAttacked(string cardId);

		bool IsAlreadyAttacked(int deckIndex);

		bool CheckAlreadyAttacked();

		UniTask<(IDataModelGuildBossChest, IReadOnlyList<IDataModelItem>)> ChestClaim(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token);

		UniTask<long> SendDamage(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, long damage, CancellationToken token);

		UniTask<IReadOnlyList<UserDamageInfo>> GetTopUsers(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token);

		bool IsUnlockedShow();

		void SetUnlockedShow();

		bool IsAlert();

		void DisableAlert();

		int GetAttackedCount(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);

		NetworkGuildBossDifficultyUserAttackedLast GetUserAttackedLast(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty guildBossDifficulty);
	}
	public interface IBaseChatMessage
	{
		IApiChannelMessage Message { get; }

		NetworkChatMessage MessageInfo { get; }

		long CreateTimeTicks { get; }
	}
	public interface IChatLoadingFake : IBaseChatMessage
	{
	}
	public interface IChatMessage : IBaseChatMessage
	{
		NetworkUserInfo UserInfo { get; }
	}
	public interface IChatMessageAnnouncement : IBaseChatMessage
	{
		NetworkChatMessageContentGuildAnnouncement ContentGuildAnnouncement { get; }
	}
	public interface IChatMessageFragmentsRequest : IChatMessage, IBaseChatMessage
	{
		bool IsDonationLimit { get; }

		NetworkChatMessageContentFragmentRequest ContentFragmentRequest { get; }
	}
	public interface IChatMessageGuildEdit : IBaseChatMessage
	{
		NetworkChatMessageContentGuildEdit ContentGuildEdit { get; }
	}
	public interface IChatMessageInitiator : IBaseChatMessage
	{
		NetworkChatMessageContentInitiator ContentInitiator { get; }
	}
	public interface IChatMessageJoinRequest : IChatMessage, IBaseChatMessage
	{
		NetworkChatMessageContentJoinRequest ContentJoinRequest { get; }
	}
	public interface IChatMessageText : IChatMessage, IBaseChatMessage
	{
		string MessageText { get; }
	}
	public interface IChatMessageTransfer : IBaseChatMessage
	{
		NetworkChatMessageContentTransfer ContentTransfer { get; }
	}
	public interface IChatNewMessagesLabel : IBaseChatMessage
	{
	}
	public interface IFeatureGuildChat : IFeature
	{
		bool IsWorkChat { get; }

		CancellationToken Token { get; }

		IReadOnlyList<IBaseChatMessage> Messages { get; }

		IReadOnlyDictionary<string, IUserPresence> Users { get; }

		event Action OnWorkChatChanged;

		event Action OnMessagesChanged;

		event Action OnUsersChanged;

		event Action OnLastReadMessageChanged;

		string GetPrevCursor();

		string GetNextCursor();

		bool IsAutoLoadPrev();

		bool IsAutoLoadNext();

		UniTask<NetworkResultListChannelMessages> GetMessagesAsync(bool isNext, bool isSetDirty, CancellationToken token);

		IChatNewMessagesLabel UpdateNewMessagesLabel();

		bool SaveLastReadMessage(string lastReadMessageId, ref long lastReadMessageCreateTime);

		UniTask WriteTextMessage(string message, CancellationToken token);

		int GetNewCount(string lastReadMessageId);

		void TransitionToNewMessages();

		void TransitionToNewMessagesEnd();

		int GetFragmentRequestsCount(IBaseChatMessage visibleElement, bool isUp);

		void CheckGuildFragments(NetworkGuildData validationData);

		int GetJoinRequestCount();
	}
	public class GuildWarDay
	{
		public ConfigEnums.DayOfWeek DayOfWeek
		{
			get
			{
				throw null;
			}
		}

		public string GuildWarId
		{
			get
			{
				throw null;
			}
		}

		public string EmptyGuildWarId
		{
			get
			{
				throw null;
			}
		}

		public bool IsWarPossible
		{
			get
			{
				throw null;
			}
		}

		public GuildWarDay(ConfigEnums.DayOfWeek dayOfWeek, string guildWarId, string emptyGuildWarId, bool isWarPossible)
		{
			throw null;
		}
	}
	public interface IFeatureGuildWar : IFeature
	{
		NetworkGuildWarAction CurrentBattleWarAction { get; set; }

		NetworkGuildWarChampion DefenderChampion { get; set; }

		List<IDataModelCard> TestFightCards { get; set; }

		event Action OnDailyRewardsChanged;

		string GetLeagueName(ConfigEnums.GuildWarLeague league);

		string GetCastlePositionName(ConfigEnums.GuildWarPosition bastion);

		bool IsAvailableGuildWars();

		int GetAllPointsFromSlot(string warId);

		int GetCapturePointsFromBastion(string warId, ConfigEnums.GuildWarPosition position);

		UniTask<NetworkGuildWarAction> GuildWarBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, CancellationToken token);

		UniTask<NetworkGuildWarAction> GuildWarGodBattleBegan(string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, CancellationToken token);

		UniTask<IReadOnlyList<NetworkGuildWarAction>> GuildWarBattleEmpty(string wardId, CancellationToken token);

		UniTask<NetworkRequestBase2<NetworkResultGuildWarBattleResult>> GuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<string> defenderKilledCards, int cardsCount, int pointsAll, CancellationToken token);

		UniTask<NetworkRequestBase2<NetworkResultGuildWarGodBattleResult>> GuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, int pointsAll, int altarDamageReceived, CancellationToken token);

		UniTask<IReadOnlyList<NetworkGuildWarLeaderboard>> GetGuildLeaderboard(int week, CancellationToken token);

		IEnumerable<NetworkGuildWarAction> GetGuildWarActions(string warId);

		NetworkGuildWarInfo GetGuildWarInfo(string warId);

		(int, int) GetGuildWarScore(string warId);

		int GetGuildWarBastionScore(string warId, ConfigEnums.GuildWarPosition bastion, bool isOffense);

		Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopAttackers(string warId);

		Dictionary<string, (NetworkGuildWarChampion, int)> GetGuildWarTopDefenders(string warId);

		(BigNumber, int) CalculateUserDecksPower(NetworkUserInfo userInfo);

		UniTask UpdateChampions(List<string> userIds, bool autoChampions, CancellationToken token);

		bool IsCurrentWar(string warId);

		string GetGuildWarLogPopUpTitle(NetworkGuildWarInfo warInfo);

		string GetGuildWarStartDateString(NetworkGuildWarInfo warInfo);

		NetworkGuildInfo GetEnemyGuildInfo(string guildId);

		NetworkGuildInfo GetEnemyGuildInfoAtUserId(string userId);

		string GetWarEndTimeString(string warId);

		string GetNextWarStartTimeString();

		string GetPreviousWeekDateString();

		DateTime GetNextWarStartTime();

		IReadOnlyList<GuildWarDay> GetCurrentWeek();

		IReadOnlyList<GuildWarDay> GetPreviousWeek();

		NetworkGuildWarInfo GetCurrentWar(bool isCheckEmptyWar = true);

		NetworkGuildWarInfo GetWar(DateTime timeUtc);

		bool IsInWar();

		IEnumerable<NetworkGuildWarChampion> GetActiveChampions(string warId, string guildId);

		IEnumerable<NetworkGuildWarChampion> GetAllChampions(string warId, string guildId);

		IEnumerable<NetworkGuildWarChampion> GetPlanedActiveChampions();

		IEnumerable<NetworkGuildWarChampion> GetPlanedAllChampions();

		NetworkGuildWarChampion GetPlanedSelfChampion();

		NetworkGuildWarChampion GetSelfChampion(string warId);

		NetworkGuildWarChampion GetCurrentSelfChampion();

		void OpenGuildWarInfoPopUp(ConfigEnums.GuildWarLeague league = ConfigEnums.GuildWarLeague.None, bool showRules = false);

		void OpenGuildWarLogPopUp(string warId);

		void OpenGuildWarTopWarriorsPopUp(string warId);

		void OpenChampionsPopUp(string warId, string guildId, bool isPlanningState);

		bool IsCurrentWarChampion(string userId);

		IReadOnlyList<IGuildWarBastionInfo> GetBastionInfos(string warId, IConfigGuildWarMapLocation locationConfig, bool isDefense, IReadOnlyList<IGuildWarBastionInfo> lastData);

		IReadOnlyList<IGuildWarBastionInfo> GetBastionInfosNextWar(IConfigGuildWarMapLocation locationConfig, IReadOnlyList<IGuildWarBastionInfo> lastData);

		NetworkGuildWarChampion GetChampion(string warId, string userId);

		bool IsInFightAction(NetworkGuildWarAction action);

		bool IsDefenderDead(NetworkGuildWarAction action);

		void SetDisableNewWarAlert();

		int GetGuildWarsRewardsAlert();

		bool IsDailyReward(string warId);

		UniTask CheckDailyReward(CancellationToken token);

		UniTask<bool> CheckWeeklyReward(bool isAddRewards);

		UniTask ClaimWeeklyReward(NetworkGuildWarMetadataLeaderboard leaderboard, IReadOnlyList<IDataModelItem> loot);

		(int, int) CalculateDeckPower(NetworkUserInfo userInfo, bool isGodSlot);

		(int, int) CalculateAltarHealth(NetworkUserInfo userInfo);

		UniTask FillDecks(IEnumerable<NetworkGuildWarChampion> champions, bool attackDeck, CancellationToken token);

		bool IsLockMapLocation(ConfigEnums.GuildWarPosition warPosition, IEnumerable<NetworkGuildWarAction> actions);

		bool IsCaptureBastionBattleEmpty(string warId, int position);

		UniTask FillDecks(IReadOnlyList<IGuildWarBastionInfo> bastionInfos, CancellationToken token);

		int ConvertPosition(ConfigEnums.GuildWarPosition warPosition, int deckIndex);

		(ConfigEnums.GuildWarPosition, int) ConvertPosition(int position);

		UniTask<bool> SelectDeck(ConfigEnums.GuildWarPosition warPosition, int deckIndex, int slot, CancellationToken token);

		bool CheckAlreadyAttacked();

		bool IsAlreadyAttacked(IDeckCard deckCard);

		bool IsAlreadyAttacked(int deckIndex, ConfigEnums.DeckType deckType);

		bool CheckEnergy();

		int GetFilledDecksCount();

		DateTime GetTime();

		DateTime GetCurrentMonday(DateTime currentDate);

		string GetGuildWarDayOfWeekString(string dayOfWeek);
	}
	public interface IGuildWarBastionInfo
	{
		NetworkGuildWarAction Action { get; }

		NetworkGuildWarChampion Champion { get; }

		string DeckId { get; }

		int DeckIndex { get; }

		int SumAttackPoints { get; }
	}
	public interface IFeatureGuilds : IFeature
	{
		NetworkGuildInfo GuildInfo { get; }

		NetworkGuildBosses GuildBosses { get; }

		NetworkGuildWars GuildWars { get; }

		string GuildShard { get; }

		string GuildId { get; }

		GuildRole GuildRole { get; }

		int ActiveGuildJoinRequestCount { get; }

		int ActiveGuildBansCount { get; }

		IReadOnlyList<NetworkGuildInfo> SearchGuilds { get; }

		event Action<NetworkGuildInfo> OnGuildChanged;

		event Action<IDataModelArenaPlayer> OnArenaPlayerChanged;

		event Action OnJoinLeaveGuild;

		event Action<string> OnGuildRemoved;

		event Action<NetworkGuildInfo> OnGuildJoin;

		event Action OnGuildLeave;

		event Action OnSearchGuildsChanged;

		event Action<bool> OnRoleChanged;

		event Action OnGuildChatOpened;

		event Action OnGuildChatClosed;

		event Action<string> OnAnnouncementChanged;

		event Action<string> OnGuildArenaPlayerLeave;

		event Action OnGuildBossesChanged;

		event Action OnGuildInfoUpdated;

		event Action OnGuildWarsChanged;

		event Action OnFragmentRequestQueueChanged;

		void SetGuildInfo(NetworkGuildInfo guildInfo, GuildChangeStatsType type = GuildChangeStatsType.None);

		void JoinGuildInfo(NetworkGuildInfo guildInfo);

		string GetSearchGuildsNextCursor();

		IReadOnlyList<IDataModelItem> GetShopSlotLootById(string slotId, IGameRandom random = null);

		void UpdateShopSlotLoot(string slotId, IGameRandom random = null);

		bool IsNextLeader();

		bool IsSupportGuilds();

		UniTask AutoJoin();

		void OpenGuilds(bool isLoadPanel = false, bool isOpenPopUps = true, Action callBack = null);

		void OpenGuild(NetworkGuildInfo guildInfo, bool isShowPreloader = false, bool isDisableSendWars = false);

		void OpenPlayerInfo(IDataModelArenaPlayer player, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, IDataModelArenaLog log = null);

		void OpenChampionInfo(NetworkGuildWarChampion champion, bool attackDeck = false, int deckIndex = -1, bool forceSelectButtonsState = false);

		UniTask<(bool, bool)> GuildSearch(string nameFilter, bool? isOpen, string language, CancellationToken token);

		UniTask GuildSearchNext(CancellationToken token);

		UniTask<NetworkGuildInfo> GetGuildInfo(CancellationToken token);

		UniTask<NetworkGuildInfo> GuildAutoJoin(string language, bool guildPopup, CancellationToken token);

		UniTask GuildJoinRequest(string guildId, string requestMessage, CancellationToken token);

		UniTask GuildJoinAccept(string userId, string messageId, CancellationToken token);

		UniTask GuildJoinReject(string userId, string messageId, CancellationToken token);

		UniTask<bool> RequestGuildEdit(string guildId, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, CancellationToken token);

		UniTask<bool> GuildAnnouncementUpdate(string message, CancellationToken token);

		UniTask<bool> GuildUserPromote(string userId, CancellationToken token);

		UniTask<bool> GuildUserDemote(string userId, bool clearMessages, CancellationToken token);

		UniTask<bool> GuildLeave(CancellationToken token);

		UniTask<NetworkUserInfo> GuildNextLeaderInfo(CancellationToken token);

		UniTask GuildRequestFragmentsHelp(int maxFragmentsCount, string cardId, CancellationToken token);

		UniTask GuildRequestFragmentSendHelp(IChatMessageFragmentsRequest message, int count, int chapterIndex, CancellationToken token);

		bool IsQueueGuildRequestFragmentSendHelp(string helpId);

		UniTask GuildRequestFragmentsHelpSpeedUp(string messageId, CancellationToken token);

		UniTask<(NetworkGuildInfo, GuildJoinType)> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, CancellationToken token);

		bool CheckCreateGuild();

		bool IsHaveGuild();

		bool IsMyGuild(string guildId);

		bool IsUserGuild(NetworkGuildInfo guildInfo, string userId);

		bool CheckRoleAction(ConfigEnums.GuildRoleAction roleAction);

		NetworkUserInfo GetUserInfo(string userId);

		TimeSpan GetFragmentsHelpRequestCooldownTime();

		string GetLegendarySundayLeftTime();

		bool CanSendAnnouncement(out TimeSpan o);

		bool CanSendFragmentsHelpRequest();

		int GetAlerts();

		int GetGuildChatAlerts();

		int? GetGuildLevel();

		int? GetCurrentGuildExp();

		void SetActiveGuildJoinRequestCount(int activeGuildJoinRequestCount);

		void SetActiveGuildBansCount(int activeGuildBansCount);

		bool IsRoleChanged(out bool isPromoted);

		void SaveRoleInPlayer();

		bool IsNeedShowJoinedPopUp();

		bool IsNeedShowKickedPopUp();

		void JoinedPopUpShowed();

		void KickedPopUpShowed();

		void InvokeOnGuildChatClosed();

		UniTask<IReadOnlyList<IDataModelItem>> RequestGuildBuyShopItem(IConfigGuildShopSlot configGuildShopSlot, int buyCount, CancellationToken token);

		bool IsGuildShopTimerSlotLocked(IConfigGuildShopSlot slotConfig);

		string GetGuildShopSlotTimerString(IConfigGuildShopSlot slotConfig);

		string GetGuildShopResetTimeString();

		string GetGuildQuestsResetTimeString();

		UniTask<bool> RequestGuildAddExpAsync(int addExp, SourceData source, CancellationToken token);

		void UpdateUserDamage(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty difficulty, long userDamage, int revision);
	}
	public class PurchaseResult
	{
		public bool IsSuccess;

		public IReadOnlyList<IDataModelItem> Rewards;

		public PurchaseResult()
		{
			throw null;
		}
	}
	public interface IFeatureIAP : IFeature
	{
		bool InPurchaseProcess { get; }

		bool IsInitialized { get; }

		bool IsInventoryLoaded { get; }

		bool IsSubscription { get; }

		bool IsSubscriptionCanceled { get; }

		bool IsSubscriptionDataReady { get; }

		IInAppProductsConfig InAppProductsConfig { get; }

		event Action<NetworkInventoryItem> OnProductPurchased;

		UniTask RestoreSubscription(CancellationToken token);

		void Initialize(IInAppProductsConfig inAppProductsConfig);

		IapTransaction GetTransaction(string productId);

		string GetOrderId(IapTransaction transaction);

		string GetProductPriceString(string productId, bool isIsoCurrencyCode = false);

		string GetDiscountPriceString(float discountValue, string productId);

		UniTask<PurchaseResult> TryPurchaseProduct(IShopItemConfig packConfig, IReadOnlyList<IDataModelItem> loot, string offerId, CancellationToken token);

		UniTask RestorePurchases(CancellationToken token);

		UniTask CheckAllPurchases(CancellationToken token);

		UniTask<bool> WasOfferPurchased(string offerId, CancellationToken token);

		IEnumerable<SubscriptionIAPData> GetSubscriptionsData();

		void CancelSubscription(IReadOnlyList<string> productPriority);

		IEnumerable<string> GetActiveSubscriptionProductId();

		UniTask CheckInventoryCompensation(CancellationToken token);

		void NonConfirmedPurchaseReceived();
	}
	public struct SubscriptionIAPData
	{
		public string productId;

		public int isSubscribed;

		public int isCancelled;

		public int isExpired;

		public int isFreeTrial;

		public int isAutoRenewing;
	}
	public interface IArenaPlayerCheatConverter
	{
		void ToReadableFormat(IDataModelArenaPlayer source);

		IDataModelArenaPlayer ParseJson();
	}
	public interface IFeature
	{
		void OnInitialized();

		void OnDispose();

		T GetFeatureConfigProvider<T>() where T : class;
	}
	public interface IFeatureUpdate : IFeature
	{
		void OnUpdate(float deltaTime);
	}
	public interface IFeatureLateUpdate : IFeature
	{
		void OnLateUpdate();
	}
	public interface IFeatureAlerts : IFeature
	{
		event Action OnChanged;

		int GetAlertCount(AlertType alertType);

		int GetAlertCount(string alertName);

		void UpdateAlert();

		void OpenFeature(ConfigEnums.LockFeature lockFeature);

		void OnSummonPanelTap(AlertType alertType);
	}
	public interface IFeatureAnalytics
	{
	}
	public interface IFeatureArena : IFeature
	{
		public enum InitStatus
		{
			None,
			Fail,
			InProgress,
			Done
		}

		InitStatus InitializeStatus { get; }

		bool IsPresetBattlesCompleted { get; }

		IDataModelArenaPlayer Player { get; }

		IDataModelArenaPlayer EnemySelected { get; }

		bool IsPaidRefresh { get; }

		DataTypes.Leagues NewLeague { get; set; }

		int NewDefenceLogCount { get; }

		event Action<bool> OnArenaChanged;

		UniTask<IBaseWindow> ShowArenaWindow(int beginTab = 0);

		IReadOnlyList<IDataModelArenaPlayer> GetEnemies(Func<IDataModelArenaPlayer, bool> predicate = null);

		IReadOnlyList<IDataModelArenaPlayer> GetLeaderboards(Func<IDataModelArenaPlayer, bool> predicate = null);

		bool EqualsLeaderboards(IReadOnlyList<IDataModelArenaPlayer> leaderboards1, IReadOnlyList<IDataModelArenaPlayer> leaderboards2);

		NetworkGuildInfo GetGuildInfo(string playerId);

		IReadOnlyList<IDataModelArenaLog> GetLogs(Func<IDataModelArenaLog, bool> predicate = null);

		DateTime GetTimeRanking();

		UniTask<bool> Initialize(CancellationToken token);

		UniTask<bool> RequestCheckArenaDefense(CancellationToken token);

		UniTask<bool> RefreshArena(bool autoRefresh, bool refreshEnemies, DataRequestArenaBattleComplete requestArenaBattle, string refreshType, CancellationToken token);

		UniTask<bool> RefreshEnemies(CancellationToken cancellationToken);

		UniTask OnBattleBegan(CancellationToken token);

		int GetScore(bool isWin, int playerRating, int enemyRating, DataTypes.Leagues league);

		void OnEnemyPressBattle(IDataModelArenaPlayer arenaPlayer);

		UniTask OnEnemyPressLeaders(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, CancellationToken token);

		UniTask OnEnemyPressLog(IDataModelArenaPlayer arenaPlayer, bool attackDeck, IDataModelArenaLog log, NetworkGuildInfo guildInfo, CancellationToken token);

		UniTask OnBattleComplete(bool isWin, bool isLeave, bool haveDeadCards, int foilCards, bool isEnemyFirst, CancellationToken token);

		int GetUnclaimedLeagueRewardsCount();

		bool IsUnclaimedLeagueRewards();

		bool IsLeagueRewardUnclaimed(DataTypes.Leagues league);

		UniTask<LeagueReward> ClaimLeagueReward(DataTypes.Leagues league, bool isAutoClaim, CancellationToken token);

		bool IsWin(IDataModelArenaPlayer enemy);

		void ArenaRefill();

		IEnumerable<IDataModelMission> GetProgressMissions(DataTypes.Leagues league, bool isProgressLeague);

		bool IsUnclaimedMissionsRewards();

		UniTask<IReadOnlyList<IDataModelItem>> ClaimMissionsRewards(CancellationToken token);

		UniTask ClearNewDefenseLogCount(CancellationToken token);
	}
	public struct LeagueReward
	{
		public IReadOnlyList<IDataModelItem> reward;

		public IReadOnlyList<IDataModelItem> rewardTop100;
	}
	public interface IFeatureBattlePass : IFeature
	{
		IConfigLiveOpsEvent SeasonConfig { get; }

		IConfigLiveOpsEvent TournamentConfig { get; }

		int CurrentLevel { get; }

		int FirstBonusLevel { get; }

		int RewardPanelLevel { get; }

		bool IsDefaultPass { get; }

		bool IsPremiumPass { get; }

		IReadOnlyDictionary<int, List<IDataModelMission>> MissionsByLevel { get; }

		event Action<string> OnPassPurchased;

		event Action<string> OnSeasonStarted;

		event Action<string> OnSeasonFinished;

		bool IsTournamentUnlocked();

		void Initialize();

		bool IsActive();

		IEventTime GetEventTime();

		bool IsDisplayMode();

		int GetPoints();

		int GetLevelPoints();

		int GetMaxLevel();

		int GetNextRewardIndex();

		int GetLevelRewardIndex(int index);

		float GetCurrentLevelProgress();

		void ShowPremiumOfferPopUp();

		void ShowDefaultOfferPopUp();

		string GetSeasonName();

		UniTask ClaimProcess(IDataModelMission mission, int level, CancellationToken token);

		UniTask ClaimAllProcess(CancellationToken token);

		IEnumerable<IDataModelMission> GetUnclaimedMissions();

		IConfigLiveOpsEvent GetSeasonByTournamentId(string tournamentId);

		bool IsLootContainsCardSkin(string cardSkinId);

		int GetAlertCount();

		int GetTournamentAlertCount();
	}
	public interface IFeatureCheats : IFeature
	{
		bool IsTestNotification { get; }

		bool IsClickObjectEnable { get; }

		bool IsUseFuseWithoutCards { get; }

		List<string> SelectedCards { get; set; }

		string SelectedGod { get; set; }

		bool ShowPowersInfoDebug { get; }

		bool OverrideNetworkMode { get; set; }

		bool OverrideNakamaSettings { get; set; }

		NetworkMode NetworkMode { get; set; }

		string NakamaScheme { get; set; }

		string NakamaServerAddress { get; set; }

		string NakamaServerKey { get; set; }

		int NakamaServerPort { get; set; }

		int GuildShard { get; }

		string EnemyGuildId { get; set; }

		string WarId { get; set; }

		bool IsCopyDeckButtonsActive { get; }

		void AddOffers(List<string> ids);

		void ShowDebugPanel();

		void x5();

		void SkipTutorial();

		void SetRank(int rank);

		void SetCups(int cups);

		void AddResource(ConfigEnums.ResourceType resourceType, int resourceCount);

		IDataModelArenaPlayer ChangeArenaPlayerCardsDefend(IDataModelArenaPlayer dataPlayer, IReadOnlyList<IDeckCard> cards);

		IArenaPlayerCheatConverter GetArenaPlayerCheatConverter();
	}
	public interface IFeatureCodex : IFeature
	{
		event Action OnCodexChanged;

		IEnumerable<IConfigCard> GetAllCards();

		IEnumerable<IConfigCard> GetCardsByFraction(ConfigEnums.FractionType fraction);

		int GetFoundCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None);

		int GetNewCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None);

		IEnumerable<IDataModelMission> GetProgressMissionsToCollect();

		int GetNotClaimRewardCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None);

		int GetTotalCardsCount(ConfigEnums.FractionType fraction = ConfigEnums.FractionType.None);

		bool IsCardFound(string cardId);

		bool IsCardNew(string cardId);

		UniTask MarkAsSeen(string cardId, Action action, CancellationToken token);

		IReadOnlyList<IDataModelItem> GetCardReward(string cardId);

		bool IsCardReward(string cardId);

		UniTask<IReadOnlyList<IDataModelItem>> ClaimReward(string cardId, CancellationToken token);

		UniTask<bool> RefreshFoundCards(CancellationToken token);
	}
	public interface IFeatureCollection : IModuleInitialize, IModule, IModuleUpdate, IModuleLateUpdate, IModuleOnApplicationPause2, IModuleOnApplicationResume, IModuleDestroy
	{
		IReadOnlyList<IFeature> FeaturesList { get; }

		T GetFeature<T>() where T : IFeature;
	}
	public interface IFeatureConfigBundleLoader : IFeature
	{
		string StartBundleName { get; }

		string AddressableBundlesUrl { get; }

		string BundlePath { get; }

		bool IsLoadFromCache { get; }

		UniTask OnLoadFromCache(CancellationToken cancellationToken);

		void ClearCache();

		UniTask<bool> OnLoad(BundlesConfig config, int group, CancellationToken cancellationToken);
	}
	public interface IFeatureEvents : IFeature
	{
		string CurrentEvent { get; }

		int CurrentEventBattle { get; set; }
	}
	public interface IFeatureFastSacrifice : IFeature
	{
		IReadOnlyDictionary<string, int> FastSelectedDictionary { get; }

		void ResetFastSelect();

		void RemoveSelected(string key);

		IReadOnlyList<ICardBase> SelectCards(IDeckCard cardToUpgrade, IEnumerable<ICardBase> selected, IEnumerable<ICardBase> cards, IEnumerable<ICardBase> resources, bool isRealSelection = true);
	}
	public interface IFeatureLuckyBoard : IFeature
	{
		bool IsFreeSpin { get; }

		IReadOnlyList<IGameItemWeight> Items { get; }

		int BestRewardId { get; }

		void Triggered(string groupId);

		UniTask TryShowLuckyBord(CancellationToken token);

		UniTask<DataRequestLuckyBoardSpinResult> ApplyLoot(int rewardId, CancellationToken token);

		UniTask<int> Spin(RectTransform rectTransform, CancellationToken token);
	}
	public interface IFeatureMainMenu : IFeature
	{
		bool IsFirstOpenMainMenu { get; set; }

		UniTask OpenMainMenuWindow(CancellationToken token);

		IFeatureTutorialStage TryStartTutorial(bool trigger = true);

		void ExitToMainMenu();
	}
	public interface IFeatureMigration : IFeature
	{
		bool IsNeedMigrate { get; }

		UniTask Migration(NetworkContext contextFrom, NetworkContext contextTo, CancellationToken token);
	}
	public interface IFeatureMissions : IFeature
	{
		IEnumerable<IDataModelMission> NotClaimedMissions { get; }

		IEnumerable<IDataModelMission> NotCompleteMissions { get; }

		event Action OnMissionsChanged;

		event Action<IConfigMission> OnMissionCompleted;

		void MissionCompleted(IEventBase eventBase);

		UniTask<IReadOnlyList<IDataModelItem>> MissionClaim(DataTypes.MissionType group, string missionId, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1);

		UniTask<IReadOnlyList<IDataModelItem>> MissionsClaim(IReadOnlyCollection<IDataModelMission> missions, CancellationToken token, bool isRewardFromAd = false, int coinsFactor = 1);

		UniTask CheatCompleteMission(DataTypes.MissionType group, string missionId, CancellationToken token);

		IEnumerable<IDataModelMission> GetMissions(Func<IDataModelMission, bool> predicate);

		IDataModelMission GetMission(Func<IDataModelMission, bool> predicate);

		void MissionRefresh();

		bool HasUnclaimedMissions(DataTypes.MissionType missionType);

		int GetUnclaimedMissionsCount(DataTypes.MissionType missionType);

		bool IsMissionLock(DataTypes.MissionType type);
	}
	public interface IFeatureNotifications : IFeature
	{
		void MissionComplete(IDataModelMission mission);

		void ReceiveEventScore(string eventId, int addedEventScore, SourceData source);

		void ReceiveEventCurrency(string eventId, IReadOnlyList<IDataModelItem> loot);
	}
	public interface IFeatureOffers : IFeature
	{
		IReadOnlyList<IDataOfferActive> AllOffers { get; }

		event Action OnOffersChanged;

		event Action<string, IReadOnlyList<IDataModelItem>> OnBuyOffer;

		UniTask ShowOffers(bool isLogin, DataTypes.OfferDisplayArea displayArea);

		void ShowOfferPopUp(IDataOfferActive progress, DataTypes.SourceType source, bool isAutoOpen, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.OnClosePrevious);

		bool CheckBuyOffer(IDataOfferActive offer);

		UniTask BuyOffer(IDataOfferActive offer);

		UniTask RemoveFlashOffer(IDataOfferActive offer);

		bool IsActiveOffer(IOfferConfig config, IDataOfferActive active);

		IReadOnlyList<IDataOfferActive> GetOtherGroupOffers(IDataOfferActive offer, bool isIncludeSelf = false);

		IReadOnlyList<IDataOfferInactive> GetOtherGroupOffers(IDataOfferInactive offer, bool isIncludeSelf = false);

		IReadOnlyList<IOfferConfig> GetOtherGroupOfferConfigs(IOfferConfig offerConfig);

		IOfferConfig GetHeadGroupOfferConfig(IOfferConfig offerConfig);

		IReadOnlyList<IDataOfferActive> GetActiveOffers();

		IEnumerable<IDataOfferActive> GetActiveCardSkinOffers();

		bool IsActiveSkinOffer(IConfigCardSkin configCardSkin);

		IReadOnlyList<IDataOfferActive> GetActiveAlertsProgressNoPopUpOffers();

		IReadOnlyList<IDataOfferActive> GetActiveAlertsNoPopUpOffers();

		IDataOfferActive GetActiveGrowthFundOffer(DataTypes.OfferDisplayArea displayArea);

		IReadOnlyList<IDataOfferActive> GetMainMenuIconOffers();

		IReadOnlyList<IDataOfferActive> GetGuildLobbyIconOffers();

		IReadOnlyList<IDataOfferActive> GetShopOffers();

		int GetCalendarClaimAlerts();

		bool IsAlertEnable(IDataOfferActive offer);

		void DisableAlert(string id, Action onComplete = null);

		DateTime GetLoginCalendarRewardNextTime();

		TimeSpan GetLoginCalendarRewardNextLeftTime();

		IDataOfferActive GetLoginCalendarOfferAvailable(IDataOfferActive offer);

		void SetEquipmentsAsMultiSelectAttributes(IReadOnlyList<IDataModelItem> items);

		void SetEquipmentsAsRandomSecondaryAttributes(IReadOnlyList<IDataModelItem> items);

		IEnumerable<IDataSegment> GetPlayerSegments(Func<IDataSegment, bool> predicate);
	}
	public interface IFeatureOfferwall : IFeature
	{
		bool IsConnected { get; }

		void Initialize();

		void Open(string source, string placementId);

		void Resume();

		void ShowRewardInfoPopUp();
	}
	public interface IFeatureOnApplicationPause2
	{
		void OnApplicationPause();
	}
	public interface IFeatureOnApplicationResume
	{
		UniTask OnApplicationResume();
	}
	public interface IFeaturePlayer : IFeature
	{
		bool NewRankAchieved { get; set; }

		int LastRank { get; set; }

		bool IsArenaBan { get; }

		bool IsGuildsBan { get; }

		bool IsLiveopsBan { get; }

		List<string> ABSegmentsList { get; set; }

		event Action<int> OnPlayerRankChanged;

		event Action<int> OnPlayerAvatarChanged;

		event Action OnPlayerAvatarAdded;

		event Action OnPlayerIsBannedChanged;

		void SetSettings(NetworkPlayerSettings data);

		UniTask<bool> TryCheckProfile(bool ignoreTimer, CancellationToken token);

		string GetUniqueId(bool temp);
	}
	public interface IFeaturePossibleLoot : IFeature
	{
		UniTask InitializeLoot(CancellationToken token);

		IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int currentEpisode, int currentLevel, int campaignDifficulty);

		IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty);

		IReadOnlyList<IDataModelItem> GetCampaignPossibleLoot(int levelAbsoluteNumber, int campaignDifficulty, ConfigEnums.GameItemType itemType);

		IReadOnlyList<IDataModelItem> GetCampaignPossibleLimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty, int lootReceivedCount);

		IReadOnlyList<IDataModelItem> GetCampaignPossibleUnlimitedLoot(int currentEpisode, int currentLevel, int campaignDifficulty);

		void GetCampaignPossibleLoot(out List<IReadOnlyList<IDataModelItem>> loots, int currentEpisode, int campaignDifficulty);

		IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level);

		IReadOnlyList<IDataModelItem> GetDungeonsPossibleLoot(string dungeonId, int level, ConfigEnums.ResourceType resourceFilter);

		IReadOnlyList<IDataModelItem> GetDungeonsPossibleLimitedLoot(string dungeonId, int level, int limit);

		IReadOnlyList<IDataModelItem> GetDungeonsPossibleUnlimitedLoot(string dungeonId, int level);

		IReadOnlyList<IDataModelItem> GetPackagePossibleLoot(ILootPackage lootPackage);

		void GetItemMinMaxRank(IReadOnlyList<IDataModelItem> items, out int equipmentMinRank, out int equipmentMaxRank);

		List<IDataModelEquipment> GetOneItemByRank(IReadOnlyList<IDataModelItem> items);

		void CombineLoot(List<IReadOnlyList<IDataModelItem>> loots, out IReadOnlyList<IDataModelItem> equipments, out int equipmentMinRank, out int equipmentMaxRank, out IReadOnlyList<IDataModelItem> resources);

		void CombineLoot(IReadOnlyList<IDataModelItem> loot, out List<IDataModelItem> ring, out List<IDataModelItem> necklace, out List<IDataModelItem> banner, out List<IDataModelItem> others);
	}
	public interface IFeaturePreBattleWindows : IFeature
	{
		IConfigCampaign ConfigCampaign { get; }

		int GetCurrentEpisode { get; }

		int GetCurrentLevel { get; }

		int LastOpenEpisodeCampaign { get; }

		int LastEpisodeCampaignEntered { get; set; }

		int LastLevelCampaignEntered { get; set; }

		IConfigDungeons ConfigDungeons { get; }

		int LastEpisodeDungeonsEntered { get; set; }

		int LastLevelDungeonsEntered { get; set; }

		int GetSkipTicketCount { get; }

		Color GetSkipTicketTextColor { get; }

		event Action<int> OnChangeCampaignDifficulty;

		bool IsCampaignChapterComplete(int index, ConfigEnums.Difficult difficult);

		bool IsCampaignChapterAvailable(int index, ConfigEnums.Difficult difficult);

		bool IsCampaignChapterActive(int index, ConfigEnums.Difficult difficult);

		int GetCampaignChapterStars(int index, ConfigEnums.Difficult difficult);

		IConfigCampaignStage GetCampaignStageData(int currentEpisode = -1, int currentLevel = -1);

		bool IsLevelSkipAvailable(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

		int GetCampaignLevelWins(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

		int GetCampaignLevelStarts(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

		bool IsCampaignLevelAvailable(int index, ConfigEnums.Difficult difficult);

		int GetCampaignLevelStars(int index, ConfigEnums.Difficult difficult);

		int GetCampaignLevelStaminaCost(int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

		int GetCampaignLevelStatus(int index);

		List<IDeckCard> GetCampaignEnemies(out double enemyDeckPower, int currentEpisode = -1, int currentLevel = -1, int campaignDifficulty = -1);

		UniTask TryStartCampaignBattle(int currentEpisode, int currentLevel, int campaignDifficulty, CancellationToken token);

		int GetLastLevelInChapterGlobal(int index);

		int GetLastLevelInChapter(int index);

		bool CampaignNewEpisodeUnlocked();

		IReadOnlyList<IDataModelItem> GetCampaingPossibleUnlimitedLoot(ref bool excludeEquipments);

		IReadOnlyList<IDataModelItem> GetCampaingPossibleLimitedLoot();

		(IConfigDungeonChapter, int) GetDungeonChapterById(string id);

		List<IDeckCard> GetDungeonEnemies(string dungeonId, int level);

		List<IDeckCard> GetDungeonEnemies(string dungeonId, int level, out double enemyDeckPower, out double clientPowerShift);

		int GetDungeonLevelWins(string dungeonId, int level);

		int GetDungeonLevelStarts(string dungeonId, int level);

		int GetDungeonLevelStatus(string dungeonId, int level);

		bool IsDungeonLevelSkipAvailable(string dungeonId, int level);

		bool IsDungeonLevelAvailable(string dungeonId, int level);

		int GetDungeonLevelStaminaCost(string dungeonId, int level);

		IConfigCampaignStage GetTargetDungeonStageData();

		int GetPriceBuyOpenDungeon(string dungeonId);

		int GetHourPeriodOpenBuy(string dungeonId);

		void BuyOpenDungeon(string dungeonId);

		bool IsDungeonEnable(string id);

		DateTime GetDungeonStartTime(string id);

		DateTime GetDungeonEndTime(string id);

		string GetDungeonTimer(string id);

		UniTask TryStartDungeonBattle(string id, int level, CancellationToken token);

		IReadOnlyList<IDataModelItem> GetDungeonAllLoot();

		bool GetFreeUnitsSlots();

		bool GetFreeHeroSlots();

		bool IsEnoughStamina(int cost);

		bool SetUserCardsByMode(ConfigEnums.GameMode modeType);

		UniTask StartBattle(CancellationToken token, bool isRedeal = false, bool isUI = true);

		UniTask StartBattleGuildBoss(IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty, CancellationToken token);

		UniTask StartBattleGods(CancellationToken token);

		void StartTestBattleGods();

		void StartTestFightBattleGods();

		void StartTestBattle(IReadOnlyList<IDeckCard> allyCards, IReadOnlyList<IDeckCard> enemiesCards, ConfigEnums.GameMode mode);

		string GetLootId(IDataModelItem item);
	}
	public interface IFeatureRank : IFeature
	{
		bool IsLock(ConfigEnums.LockFeature feature, bool isVisible, out IRankLock lockConfig);

		IReadOnlyList<IRankLock> GetLocks(bool isVisible, int rank, int stage);
	}
	public interface IFeatureRemoteNotifications : IFeature
	{
		bool IsDisable { get; set; }

		void UpdateRemoteProperties();
	}
	public interface IFeatureResources : IFeature
	{
		event Action OnResourcesChanged;

		event Action OnResourceChanged;

		int GetResourceMaxValue(int rank, ConfigEnums.ResourceType resourceType);

		int GetResourceRegenTime(ConfigEnums.ResourceType resourceType);

		int GetResourceCount(ConfigEnums.ResourceType resourceType);

		int GetResourceCount(string currency);

		int GetResourceMaxValue(ConfigEnums.ResourceType resourceType);

		bool HasResource(ConfigEnums.ResourceType resourceType, int count);

		bool HasResource(string currency, int count);

		void UseResources(IReadOnlyCollection<IDataModelItem> items);

		string GetPriceString(string currency, int priceAmount);

		string GetPriceString(IReadOnlyDictionary<ConfigEnums.ResourceType, int> price);
	}
	public interface IFeatureRewards : IFeature
	{
		int DailyRewardsLineDays { get; }

		int DailyRewardsBlockDays { get; }

		IReadOnlyList<IDataModelRewardDaily> DailyRewards { get; }

		int CurrentDailyRewardDay { get; }

		bool IsAvailableDailyReward { get; }

		IReadOnlyList<IDataModelRewardActivity> ActivityRewards { get; }

		IReadOnlyList<IActivityRewardConfig> ActivityRewardConfigs { get; }

		event Action OnClaimDailyReward;

		event Action OnResetActivityRewards;

		event Action OnActivityRewardReady;

		event Action OnClaimActivityReward;

		event Action OnActivityRewardTimerChanged;

		UniTask<IReadOnlyList<IDataModelItem>> ClaimDailyReward(CancellationToken token);

		DateTime GetActivityRewardsResetTime();

		TimeSpan GetActivityRewardNextTime();

		UniTask<IReadOnlyList<IDataModelItem>> ClaimActivityReward(int index, CancellationToken token);

		UniTask<IReadOnlyList<IDataModelItem>> ClaimActivityRewardNow(int index, CancellationToken token);

		bool IsAvailableActivityReward(int index);

		int GetActivityRewardCount();

		IReadOnlyList<IDataModelItem> MergeRewards(IReadOnlyList<IDataModelItem> rawRewards);

		IReadOnlyList<IDataModelItem> SortRewards(IReadOnlyList<IDataModelItem> rawRewards);

		IReadOnlyList<IDataModelItem> GenerateLoot(IReadOnlyList<IDataLootConfig> configs);

		IReadOnlyList<IDataModelItem> RemoveDisableInterstitialAds(IReadOnlyList<IDataModelItem> rewards);

		IReadOnlyList<IDataModelItem> GetRewardRankUp(int rank);
	}
	public interface IFeatureSentry : IFeature
	{
		void Init();

		void AddShownPopup(string type);

		void AddShownScreen(IReadOnlyList<ICleanNameProvider> openedWindows);

		void AddClosedScreen(IReadOnlyList<ICleanNameProvider> openedWindows);

		ITransactionTracer StartTrace(string stepName);

		void TrySendError(string message);

		void SendButtonClick(string buttonName);
	}
	public interface IFeatureSupport : IFeature
	{
		int NewMessageCounter { get; }

		event Action OnNewMessageCounterChanged;

		void Initialize();

		void ShowSupport(string reason = null, string description = null);
	}
	public interface IFeatureTimer : IFeature
	{
		bool IsAvailable { get; }

		event Action OnTimerUpdated;

		event Action OnDayCircleChanged;

		DateTime GetServerTime();

		DateTime GetUtcTime();

		DateTime GetTime();

		DateTime GetTime(TimeSpan shift);

		DateTime GetTimer(TimersType timerType);

		TimeSpan GetLeftTime(TimersType timerType);

		TimeSpan GetLeftTime(DateTime dataTime);

		TimeSpan GetResourceLeftTime(ConfigEnums.ResourceType resource);

		TimeSpan GetTemporaryResourceLeftTime(ConfigEnums.ResourceType resource);

		TimeSpan GetPassedTime(IDataPlayer player, TimersType timerType);

		TimeSpan GetPassedTime(DateTime dataTime);
	}
	public interface ITransitionTooltipsWindow
	{
	}
	public interface IFeatureTransitionTooltips : IFeature
	{
		void SetTransitionTooltipsWindows(ITransitionTooltipsWindow window, ConfigEnums.ResourceType? resourceType, MissionTrigger? missionTrigger, string equipmentSet, string places, IConfigCard card, string shopCategory, string convertCategory, string softCurrency, IConfigCardSkin configCardSkin);

		void CheckStatistics(ConfigEnums.ResourceType? resourceType);

		void Go(string target, string param = null);

		void OpenGuildFeatureWindow<T>(string poolTag, WindowData data = null, Func<IBaseWindow, bool> condition = null) where T : IBaseWindow;
	}
	public enum TutorialPlace
	{
		Unknown,
		Menu,
		Tower,
		Missions,
		Arena,
		Battle,
		Tutorial,
		Summon,
		Map,
		LevelSelect,
		StageInfo,
		DeckBuilder,
		CardInfo,
		Artifacts,
		LevelUp,
		SetInfo,
		ArtifactsUpgrade,
		ArtifactsUpgradeOptions,
		MissionsClaim,
		CardUpgrade,
		WheelOfFortune,
		GuildLobby,
		GuildWars,
		NextWarDefense,
		DefenseOffense,
		GodsSummon,
		Foil,
		TownHall,
		Traitify,
		DungeonHub
	}
	public enum TutorialPhase
	{
		Unknown = 0,
		PlaceOpen = 4,
		BattlePrepare = 9,
		BattleBegan = 10,
		BattleFinish = 12,
		BattleInfoCard = 19,
		BattleSpawnCardYour = 20,
		BattleSpawnCardEnemy = 21,
		BattleHitCard = 22,
		BattleTurnYour = 30,
		BattleTurnEnemy = 31,
		BattleMoveYour = 40,
		BattleMoveEnemy = 41,
		BattleTowerLootCards = 50,
		BattleSave = 51,
		TowerMimicOrGoldChest = 52,
		TowerGoldReward = 53,
		TowerMonolith = 54,
		TowerCage = 55,
		TowerMimicTransform = 56,
		BattleAltarAllyCharged = 60,
		MenuOpen = 100,
		SummonOpen = 200,
		SummonResultOpen = 201,
		SummonResultClose = 202,
		SummonComplete = 203,
		MapOpen = 300,
		MapClose = 301,
		LevelSelectOpen = 400,
		LevelSelectClose = 401,
		StageInfoOpen = 500,
		StageInfoClose = 501,
		StageInfoAutoGrindingAvailable = 502,
		DeckBuilderOpen = 600,
		DeckBuilderClose = 601,
		DeckBuilderLevelUpOpen = 602,
		DeckBuilderLevelUpClose = 603,
		DeckBuilderSkillUpgradeOpen = 604,
		DeckBuilderSkillUpgradeClose = 605,
		DeckBuilderAscendOpen = 606,
		DeckBuilderAscendClose = 607,
		DeckBuilderDeck1Open = 608,
		DeckBuilderDeck2Open = 609,
		DeckBuilderDeck3Open = 610,
		DeckBuilderDeck4Open = 611,
		DeckBuilderDeck5Open = 612,
		DeckBuilderAfterAutoEquipDeck = 613,
		DeckBuilderGodsPromoteOpen = 614,
		DeckBuilderGodsPromoteClose = 615,
		DeckBuilderGodsLevelUpOpen = 616,
		DeckBuilderGodsLevelUpClose = 617,
		DeckBuilderTraitifyOpen = 618,
		CardInfoOpen = 700,
		CardInfoClose = 701,
		ArtifactsOpen = 800,
		ArtifactsClose = 801,
		LevelUpOpen = 900,
		LevelUpClose = 901,
		SetInfoOpen = 1000,
		SetInfoClose = 1001,
		ArtifactsUpgradeOpen = 1100,
		ArtifactsUpgradeClose = 1101,
		ArtifactsUpgradeSuccess = 1102,
		ArtifactsUpgradeFail = 1103,
		ArtifactsUpgradeComplete = 1104,
		ArtifactsUpgradeOptionsOpen = 1200,
		ArtifactsUpgradeOptionsClose = 1201,
		MissionsOpen = 1300,
		MissionsClose = 1301,
		MissionsClaimOpen = 1400,
		MissionsClaimClose = 1401,
		MissionsClaimComplete = 1402,
		ArenaOpen = 1500,
		ArenaClose = 1501,
		ArenaPreBattleOpen = 1502,
		ArenaPreBattleClose = 1503,
		CardUpgradeOpen = 1600,
		CardUpgradeClose = 1601,
		CardUpgradeComplete = 1602,
		GuildLobbyOpen = 1700,
		GuildLobbyClose = 1701,
		GuildWarsOpen = 1801,
		GuildWarsClose = 1802,
		GuildWarsWarChanged = 1803,
		GuildWarsCurrentWarOpen = 1804,
		GuildWarsChampionsOpen = 1805,
		GuildWarsChampionsClose = 1806,
		GuildWarsManageDecksOpen = 1807,
		GuildWarsManageDecksClose = 1808,
		NextWarDefenseOpen = 1901,
		NextWarDefenseClose = 1902,
		DefenseOffenseOpen = 2001,
		DefenseOffenseClose = 2002,
		GodsSummonOpen = 2101,
		GodsSummonClose = 2102,
		GodsSummonResultsOpen = 2103,
		FoilOpen = 2201,
		FoilClose = 2202,
		ScrollToMerchants = 2301,
		TownHallOpen = 2401,
		TownHallCardLevelCapOpen = 2402,
		TraitifyOpen = 2501,
		DungeonHubOpen = 2601
	}
	public enum TutorialStepCustomCondition
	{
		None,
		CardClassesUnlock,
		CardFoil,
		CardLevelCap,
		CardSkins,
		CardTrait,
		DungeonFactionsAvailable,
		PromoteGod,
		SummonGods,
		SummonIs3DChip
	}
	public interface IFeatureTutorialStep
	{
		IConfigTutorialStep Config { get; }

		bool IsRunning { get; }

		bool IsComplete { get; }

		UniTask Wait(CancellationToken token);
	}
	public interface IFeatureTutorialStage
	{
		IConfigTutorialStage Config { get; }

		IFeatureTutorialStep StepActive { get; }

		bool IsComplete { get; }

		bool IsRunning { get; }

		bool IsStarted { get; }

		void Complete();

		void Reset();

		UniTask Wait(CancellationToken token);
	}
	public interface IFeatureTutorial : IFeature
	{
		bool IsComplete { get; }

		bool IsCompleteMain { get; }

		bool IsCompleteFirstStage { get; }

		bool IsCompleteSecondStage { get; }

		ConfigEnums.OverrideCardItemId OverrideCardItemId { get; }

		event Action<IFeatureTutorialStage> OnStageStart;

		event Action<IFeatureTutorialStep> OnStepStart;

		event Action<IFeatureTutorialStage> OnStageComplete;

		void Initialize(IReadOnlyList<IConfigTutorialStage> stages);

		bool IsCompleteStage(string stageName);

		IFeatureTutorialStage GetStageThatCanRun(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null);

		IFeatureTutorialStage StageTrigger(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null);

		IFeatureTutorialStage StageActive();

		void StageCancel();

		void StageComplete();

		UniTask OnClickBackground(CancellationToken token);

		UniTask OnClickItem(string id, CancellationToken token);

		bool IsNeedReturnToMainMenu();

		void SetCompleteStage(string stageId);
	}
	public interface IFeatureTutorialCustom : IFeature
	{
		bool CheckCondition(TutorialStepCustomCondition condition);

		void StartStep(IConfigTutorialCustomLogic logicConfig);

		void CompleteStep(IConfigTutorialCustomLogic logicConfig);
	}
	public interface IFeatureUnlock : IFeature
	{
		string GetLabel(ConfigEnums.LockFeature feature);

		string GetDescription(ConfigEnums.LockFeature feature);

		string GetPopUpTag(ConfigEnums.LockFeature feature);

		string GetSpriteName(ConfigEnums.LockFeature feature);

		void OnWindowShown(ConfigEnums.LockFeature feature);
	}
	public interface IFeatureWheelOfFortune : IFeature
	{
		bool IsLock();

		void ShowWheelOfFortunePopUp();

		bool IsSilverSpinAvailable();

		UniTask<DataRequestWheelOfFortuneSpin> Spin(bool isGoldSpin);
	}
	public interface ITutorialCustomCondition
	{
		bool CheckCondition();
	}
	public interface ITutorialCustomLogic
	{
		void StartStep(IConfigTutorialCustomLogic config);

		void CompleteStep(IConfigTutorialCustomLogic config);
	}
	public interface IFeatureLiveOps : IFeature
	{
		bool IsLocked { get; }

		IReadOnlyDictionary<string, List<IDataModelMission>> LiveOpsMissions { get; }

		event Action OnLiveOpsRefresh;

		event Action<string> OnLiveOpsStatusChanged;

		IConfigLiveOpsEvent GetEventConfig(string eventId);

		IConfigLiveOpsGroup GetEventGroup(string eventId);

		IReadOnlyList<string> GetLiveOpsIdsByGroupId(string groupId);

		IConfigLiveOpsEvent GetActiveLiveOpsEventByType(ConfigEnums.LiveOpsEventType eventType);

		IEnumerable<IConfigLiveOpsEvent> GetActiveLiveOpsEventsByType(ConfigEnums.LiveOpsEventType eventType);

		IEnumerable<IConfigLiveOpsEvent> GetLiveOpsEventsByCondition(Func<IConfigLiveOpsEvent, bool> condition);

		IConfigLiveOpsEvent GetActiveBattlePassEvent();

		bool IsAvailableEvent(string eventId);

		bool IsEventActiveAndAvailable(string eventId);

		bool IsEventGroupActiveAndUnlocked(string groupId);

		bool IsEventGroupActiveAndUnlocked(IConfigLiveOpsGroup group);

		LiveOpsStatus GetLiveOpsStatus(string id);

		string GetLastTime(string id);

		DateTime GetEventEndTime(IConfigLiveOpsEvent eventConfig);

		DateTime GetEventEndTime(string eventId);

		string GetListSpriteName(string id);

		string GetPopupSpriteName(string id);

		string GetLocalizationKey(string id);

		string GetLiveOpsLabel1(string id);

		string GetLiveOpsLabel2(string id);

		string GetLiveOpsDescription(string id);

		string GetLiveOpsAnnouncementTitle(string id);

		ConfigEnums.LiveOpsEventType GetLiveOpsEventType(string id);

		bool IsGodsEvent(string id);

		void StartedPopUpShowed(string id);

		UniTask EndedPopUpClaimRewards(string id, CancellationToken token);

		UniTask EndedPopUpEmptyRewards(string id, CancellationToken token);

		int GetLeaderboardPosition(string id);

		IReadOnlyList<IDataModelItem> GetAllRewards(string id);

		void GoToEvent(string id);

		int GetAlertCount();

		int GetEventAlertCount(string eventId);

		int GetGroupAlertCount(string groupId);

		string GetPostLeaderboardTime(string id);

		string GetAnnouncementTime(string id);

		IReadOnlyList<IDataModelMission> GetLiveOpsMissionsByType(string id, DataTypes.MissionType missionType);

		LiveOpsLockStatus GetLiveOpsLockStatus(string id);

		void DisableNewAlert(string eventId);

		void DisableAnnouncedAlert(string eventId);

		bool NeedSyncDataFrequently();

		IConfigLiveOpsLeaderboard GetLeaderboardLoot(IReadOnlyList<IConfigLiveOpsLeaderboard> liveOpsLeaderboardsConfig, int position);

		string GetActiveSummonLiveOps(string summonType, ConfigEnums.LiveOpsEventType type);

		UniTask CheckToClaimSummonGuaranteedCard(CancellationToken token);

		IDataModelItem GetReward(string eventId);

		int GetPoints(string eventId);

		(ConfigEnums.LiveOpsEventType, string) GetMainMenuSummonAlertStatus();

		(ConfigEnums.LiveOpsEventType, string) GetAlertStatus(string summonType);

		UniTask<bool> TryUpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token);

		UniTask<bool> UpdateLeaderboard(string liveOpsId, bool isLocalBoard, CancellationToken token, bool wasEnded = false);

		IReadOnlyList<ILiveOpsEntity> GetLeaderboardEntries(string liveOpsId);

		ILiveOpsEntity GetSelfLeaderboardEntry(string id);

		int GetLiveOpsLeaderboardGroup(string id);

		void OpenStartedPopUp(string id, bool iiShowedCheaterDetected);

		bool TryGetLiveOpsCurrency(string groupId, out ConfigEnums.ResourceType currencyId);

		void OpenLiveOpsShop(IConfigLiveOpsEvent eventConfig);

		IConfigLiveOpsEvent GetShopEventConfig(IConfigLiveOpsEvent eventConfig);

		IReadOnlyList<IConfigLiveOpsGroup> GetLiveOpsGroups();

		string GetEventIconName();
	}
	public interface ILocalizable
	{
		LocalizationValidationResult ValidateLocalizations(ILocalization localization);
	}
	public class LocalizationValidationResult
	{
		public bool IsValid
		{
			get
			{
				throw null;
			}
		}

		public List<string> Errors
		{
			get
			{
				throw null;
			}
		}

		public LocalizationValidationResult(bool isValid, List<string> errors)
		{
			throw null;
		}
	}
	public interface ILocalization
	{
		string Language { get; set; }

		event Action LocalizationChanged;

		UniTask LocalizationLoad(string bundleName, CancellationToken token);

		string Localize(string localizationKey);

		string Localize(string localizationKey, object[] args);

		bool IsHaveLocalize(string keys);

		void InitBuiltInLocalization();

		LocalizationValidationResult ValidateSimple(IEnumerable<string> keys);
	}
	public interface ILocalizationData
	{
		string ID { get; }

		IReadOnlyList<ILocalizationLanguageData> LanguagesData { get; }
	}
	public interface ILocalizationLanguageData
	{
		string Language { get; }

		string Translation { get; }
	}
	public interface ILocalizationSheet
	{
		IReadOnlyList<ILocalizationData> LocalizationData { get; }
	}
	public interface IFeatureLogin : IFeature
	{
		LoadBalancerSession LoadBalancerSession { get; }

		NetworkResultLogin LoginResult { get; }

		IAuthProvider LoginProvider { get; }

		event Action<ConfigEnums.LoginSourceType, IAuthProvider> OnLogin;

		event Action<ConfigEnums.LoginSourceType, IAuthProvider> OnLogout;

		event Action<ConfigEnums.LoginSourceType, (IAuthProvider, NetworkContext), (IAuthProvider, NetworkContext)> OnConflict;

		event Action<ConfigEnums.LoginSourceType, IAuthProvider, ConfigEnums.LoginErrorType> OnError;

		event Action OnPreloaderShow;

		event Action OnPreloaderHide;

		bool IsLinked(ConfigEnums.LoginProviderType providerType);

		UniTask<string> GetDeviceId(CancellationToken cancellationToken);

		UniTask<NetworkRequestBase2<NetworkResultLogin>> LoginNakama(CancellationToken token);

		UniTask<NetworkResultLogin> Login(LoadBalancerSession loadBalancerSession, CancellationToken token);

		UniTask Select(ConfigEnums.LoginSourceType source, (IAuthProvider, NetworkContext) selected, (IAuthProvider, NetworkContext) rejected, CancellationToken token);

		void Cancel(ConfigEnums.LoginProviderType cancelProvider);

		UniTask Link(ConfigEnums.LoginProviderType providerType, ConfigEnums.LoginSourceType sourceType, CancellationToken token);

		UniTask UnLink(ConfigEnums.LoginProviderType providerType, CancellationToken token);

		UniTask CreateNewAccount(CancellationToken token);

		void TryShowLoginButton();

		void HideLoginButton();

		UniTask OnLoading(CancellationToken cancellationToken);
	}
	public interface IFeatureMail : IFeature
	{
		event Action<IDataModelLetter> OnLetterChanged;

		event Action OnLettersChanged;

		UniTask LoadMailConfig(MailConfig mailConfig, Version migrateVersion, CancellationToken token);

		UniTask ReadNewMail(MailConfig mailConfig, CancellationToken token);

		IReadOnlyList<IDataModelLetter> GetLetters();

		void ShowPriorityLetters();

		bool IsLetterValid(IDataModelLetter dataLetter, DateTime? time = null);

		string GetLetterTitle(IDataModelLetter dataLetter);

		string GetLetterText(IDataModelLetter dataLetter);

		string GetLetterButtonText(IDataModelLetter dataLetter);

		void Read(IDataModelLetter dataLetter);

		UniTask<IReadOnlyList<IDataModelItem>> ClaimRewards(IReadOnlyList<IDataModelLetter> letters, CancellationToken token);

		void DeleteAllRead();

		bool SetHoldEventLootOverflowToMail(bool isHold);

		bool IsWaitReactLootOverflowToMail();

		int GetAlertCount();

		void RemoveNewBadgeLetters();

		UniTask<bool> CreateLetterWithGems(int gems, int coins, string letterId, string dynamicId, string source);

		bool IsLetterLootValid(IReadOnlyList<IDataModelItem> letterLoot);
	}
	public interface IFeatureMarket : IFeature
	{
		int GetRefreshPrice { get; }

		TimeSpan GetRefreshTime { get; }

		bool IsCanBuyRefresh { get; }

		int SlotsCount { get; }

		event Action<int> OnSlotPurchase;

		event Action OnLootRefresh;

		IConfigMarketSlot GetUnlockSlotPrice();

		bool IsLock(int id);

		bool IsCanUnlock(int id);

		IDataModelItem GetSlotItem(int id);

		int GetPriceItem(int id);

		void OnOpen();

		void RefreshLoot(Action onComplete = null);

		void PurchaseSlot(Action onComplete = null);

		UniTask PurchaseReward(int id, Action onComplete = null);

		bool IsPurchased(int id);

		bool IsCanBuyItem(int id);

		bool IsCanBuySlot(int id);

		int GetFirstLockSlotId();

		bool IsHaseResourceToBuy(int id);
	}
	public interface IFeatureMiniGames : IFeature
	{
		MiniGameMode Mode { get; }

		bool IsLoadingGame { get; }

		int AvailableBattlePuzzles { get; }

		IConfigBattlePuzzle NextBattlePuzzles { get; }

		bool IsBattlePuzzlesActive { get; }

		bool IsTutorialFingerBattlePuzzle { get; }

		IReadOnlyList<IDataModelMission> BattlePuzzlesMissions { get; }

		event Action<bool> OnComplete;

		IReadOnlyList<IDataModelItem> GetReward(IConfigMiniGame configMiniGame);

		void PlayMiniGame(MiniGameMode mode, bool isLoading, bool isTutorial);

		UniTask CompleteMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token);

		UniTask CompleteMiniGame(IReadOnlyList<IDataModelItem> loot, IMinigameLogs logs, CancellationToken token);

		UniTask<bool> DefeatMiniGame(IConfigMiniGame gameConfig, IMinigameLogs logs, CancellationToken token);

		void LeaveMiniGame();
	}
	public interface IFeatureMoneyBox : IFeature
	{
		int Amount { get; }

		bool IsActive();

		MoneyBoxProgressData GetProgressData();

		IEventTime GetEventTimer();

		UniTask ShowIncrementMoneyBoxPopUp(bool isIncrease, IWidget widget);

		void ShowMoneyBoxOffer();
	}
	public class MoneyBoxProgressData
	{
		public int StartValue
		{
			get
			{
				throw null;
			}
		}

		public int EndValue
		{
			get
			{
				throw null;
			}
		}

		public int CurrentValue
		{
			get
			{
				throw null;
			}
		}

		public int Increment
		{
			get
			{
				throw null;
			}
		}

		public MoneyBoxProgressData(int startValue, int endValue, int currentValue, int increment)
		{
			throw null;
		}
	}
	public interface IFeaturePackage : IFeature
	{
		bool HasPackageIcon(string packageID);

		string GetPackageIconName(string packageID, bool packInfo = false);

		string GetPackageAdditionalIconName(string packageID);

		IReadOnlyList<IDataModelItem> GetLootPackage(string packageID);

		string GetName(string id);

		string GetSubtitle(string id);

		string GetDescription(string id);

		Color GetBackColor(string id);
	}
	public interface IFeatureGemMine : IFeature
	{
		event Action OnUpgraded;

		int GetLevel();

		int GetMaxLevel();

		TimeSpan GetRegenTime();

		TimeSpan GetRegenTimeAfterUpgrade();

		TimeSpan GetLeftTimeForGem();

		int GetGemMineCount();

		int GetCapacity();

		int GetCapacityAfterUpgrade();

		bool CheckUpgrade();

		int GetUpgradePrice();

		void Upgrade();

		void Collect();
	}
	public interface IFeatureSparringPit : IFeature
	{
		event Action OnUpgraded;

		event Action OnCardsChanged;

		int GetSlotCount();

		bool IsSlotUpgradeLocked(int slotIndex);

		IDeckCard GetSlotCard(int slotIndex);

		float GetCardProgress(IDeckCard card);

		float GetSlotProgress(int slotIndex, IDeckCard card, out bool isLevelUpState);

		IDataModelSparringPitSlot GetSlot(int slotIndex);

		TimeSpan GetSlotLeftTimeForLevelUp(int slotIndex, IDeckCard card);

		bool CheckSlotUpgrade(int slotIndex);

		int GetSlotUpgradePrice(int slotIndex);

		int GetSlotMaxLevel();

		int GetSlotSpeed(int slotIndex, IDeckCard card);

		int GetSlotSpeedAfterUpgrade(int slotIndex, IDeckCard card);

		UniTask UpgradeSlot(int slotIndex);

		UniTask LevelUpCardInSlot(int slotIndex, IDeckCard card);

		void EquipUnEquipCardInSlot(int slotIndex, IDeckCard card, Action callBack);

		bool IsEquipCardAnySlot(IDeckCard card);

		int GetAlertCount();

		void SendStartAnalytics();
	}
	public interface IFeatureSeason : IFeature
	{
		event Action OnTimerUpdated;

		void OpenCardInfo(IConfigCard cardConfig);

		void OpenSeasonTrophyRoadWindow(string seasonId);

		bool OpenSeasonTrophyRoadInfo(string seasonId, string trophyRoadId);

		void OpenSeasonBattlePassWindow(string seasonId);

		void OpenSeasonSummonWindow(string seasonId);

		void OpenSeasonPromoWindow(string seasonId);

		void OpenSeasonPromoWindow(string seasonId, int order, ConfigEnums.WindowOpenWhen condition);

		string GetTimerText(string seasonId);

		IConfigSeason GetSeasonConfig(string seasonId);

		IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek = -1);

		IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId);

		IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek = -1);

		bool IsSeasonActiveAndUnlocked(string eventId);

		int? GetCurrentWeek(string seasonId);

		void OpenSeasonNewWeekPopUp(string seasonId);
	}
	public interface ISeasonConfigProvider
	{
		IReadOnlyList<IConfigLiveOpsEvent> GetSeasonEventsConfigsByType(string seasonId, ConfigEnums.LiveOpsEventType eventType);

		IConfigLiveOpsEvent GetSeasonConfig(string seasonId);

		List<IConfigLiveOpsEvent> GetSeasonConfigs();

		UniTask<IConfigSeason> GetSeasonConfigAsync(string seasonId);

		IReadOnlyList<IConfigCard> GetNewCardsConfigs(string seasonId, int currentWeek);

		IReadOnlyList<IConfigCard> GetOldPromoCardsConfigs(string seasonId);

		IReadOnlyList<IConfigCard> GetHubPromoCardsConfigs(string seasonId, int currentWeek);
	}
	public interface ISeasonPlayerDataModel
	{
		IReadOnlyList<IDataModelLiveOps> GetActiveSeasonEvents();
	}
	public interface IFeatureSettings : IFeature
	{
		int BattleSpeed { get; set; }

		int AutoBattleSpeed { get; set; }

		bool IsBattleAutoplayEnable { get; set; }

		bool DontShowSacrificeCard3Stars { get; set; }

		bool DontShowSacrificeCardWithEquipments { get; set; }

		bool DontShowPossibleUseCardInFuse { get; set; }

		bool DontShowSacrificeCardWithFoil { get; set; }

		bool IsUsingFastSacrificeRareCards { get; set; }

		bool IsUsingFastSacrificeEpicCards { get; set; }

		bool IsPriorityFastSacrificeBrews { get; set; }

		bool DontShowSacrificeCardTrait { get; set; }

		bool DontShowSacrificeCardSkins { get; set; }

		int EquipmentUpgradeOption { get; set; }

		event Action OnFastSacrificeSettingsChanged;
	}
	public interface IFeatureShopPacks : IFeature
	{
		event Action<string> OnPackPurchase;

		event Action<ConfigEnums.ShopTabs> OnTabChanged;

		Dictionary<ConfigEnums.ShopTabs, Dictionary<string, List<IConfigShopPack>>> GetPacksInfoTabs(string shopId = null);

		bool IsConfirmPurchaseWindow(string packId);

		bool IsCanShow(string id);

		bool IsLocked(string id);

		UniTask<IReadOnlyList<IDataModelItem>> OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, bool isAdReward = false);

		UniTask<IReadOnlyList<IDataModelItem>> OnPurchaseButtonClick(string id, int amount, CancellationToken token);

		UniTask OnPurchaseButtonClick(string id, Action onComplete, CancellationToken token, string source);

		bool IsContainsCardSkinItem(string shopId, IConfigCardSkin cardSkin);

		bool HasPackageIcon(string id);

		string GetPacksImageName(string id, bool packInfo = false);

		string GetPacksDescription(string id);

		bool HasTagImage(string id);

		string GetTagImageName(string id);

		string GetLocalizedNameCategory(string category);

		Color GetBackColor(string id);

		string GetLocalizeLabel(string id);

		string GetLocalizeSubtitle(string id);

		string GetPrice(string id, int count = 1);

		int GetResourcePrice(string id);

		IReadOnlyList<IDataModelItem> GetLoot(string id, int amount = 1);

		IGameItemGroup GetGameItemGroup(string id);

		TimeSpan GetCooldownTimer(string id);

		UniTask<bool> PurchaseIapPack(string packId, CancellationToken token);

		bool IsHasResourceToBuy(string id, int amount = 1);

		bool IsShowLootText(string id);

		string GetLootText(string id);

		bool IsNeedShowRefreshText(string id);

		string GetRefreshText(string id, IDataModelShopPack modelShopPack);

		bool IsHaseFree(string id);

		bool IsFull(string id);

		bool IsStock(string id);

		int GetDiscount(string id);

		bool IsHasFreeTab(ConfigEnums.ShopTabs tab);

		void TabChanged(string shopId, ConfigEnums.ShopTabs tabs);

		int GetCountAlerts(ConfigEnums.ShopTabs tab);

		int GetAllCountAlerts();

		ShopPackState GetState(string packId);
	}
	public enum ShopPackState
	{
		Available,
		Hidden,
		Full,
		Cooldown,
		OutOfStocks,
		Lock
	}
	public interface IFeatureSubscribe : IFeature
	{
		bool IsSubscribe { get; }

		bool IsCanceled { get; }

		IReadOnlyList<IConfigSubscription> Subscriptions { get; }

		event Action OnSubscribeChanged;

		UniTask<bool> PurchaseSubscribe(string purchaseId);

		void RestoreSubscribe();

		void CancelSubscribe();

		void Initialize();

		bool TryGetSubscriptionConfigByProductId(string productId, out IConfigSubscription configSubscription);

		bool TryGetActiveSubscription(out IConfigSubscription configSubscription);

		bool IsSubscriptionActive(string subscriptionId);

		void OpenSubscriptionSelector(ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately);

		void OpenSubscriptionSelector(string subscriptionId, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately);

		int GetActivePurchaseOption(IConfigSubscription configSubscription);
	}
	public enum SubscribeType
	{
		None,
		Golden,
		Diamond
	}
	public interface IFeatureSummon : IFeature
	{
		bool Is3DChip { get; }

		bool CanPurchaseChipsViaGems { get; }

		event Action<IDataEventSummon> OnSummon;

		IBaseWindow OpenSummonWindow(int tabIndex = 0, string tab = "");

		void Summon(string summonType, int amount, bool isChips = false, bool isRewardAd = false);

		string GetRarityStringColor(ConfigEnums.RarityType rarity);

		IDataSummonPanelConfig GetSummonPanelConfig(string summonType);

		IDataSummonItem GetSummonItem(string summonType, ConfigEnums.SummonRarityType rarity);

		string GetSummonChipCurrency(string summonType);

		int GetChipPrice(string summonType);

		int GetSummonPrice(string summonType);

		int GetSummonPrice10(string summonType);

		int GetSummonPriceCustom(string summonType, int gemCount);

		bool CheckSummonPrice(string summonType, bool isPriceGem, int amount);

		bool CheckSummonPrice10(string summonType);

		bool CheckSummonChipPrice(string summonType, int amount);

		string GetRarityName(ConfigEnums.SummonRarityType rarity);

		IReadOnlyList<IDataSummonCard> GetPossibleCards(string summonType);

		Dictionary<ConfigEnums.SummonRarityType, float> GetSummonDropRates(string summonType);

		IReadOnlyDictionary<ConfigEnums.SummonRarityType, float> GetRawSummonDropRates(string summonType);

		Dictionary<ConfigEnums.SummonRarityType, float> GetMultipliedSummonDropRates(string summonType);

		ConfigEnums.RarityType GetRarityType(ConfigEnums.SummonRarityType summonRarityType);
	}
	public interface IFeatureTower : IFeature
	{
		int TowerStartProgress { get; }

		int CurrentTowerFloor { get; }

		int TowerMaxFloor { get; }

		int TowerMaxProgress { get; }

		int StartTowerFloor { get; set; }

		int StartTowerKills { get; }

		int CurrentTowerProgress { get; }

		int StartTowerMax { get; }

		int StartCheckPoint { get; }

		bool IsCanPlay { get; }

		int LastTowerProgress { get; }

		int LastKills { get; }

		bool RewardWindowShown { get; }

		UniTask InitializeFields(CancellationToken token);

		int ProgressToTowerFloor(int inProgress);

		int TowerFloorToProgress(int floor);

		void OnTowerLevelWillStart(int towerFloor);

		void AddTowerEnemyKill();

		List<ITowerCardID> CardIdsOnCheckpoint(int checkPointID, bool canGenerateBoss = true);

		IEventTowerCheckPoint GetCheckPoint(int num);

		int GetCardCategory(string inId);

		IEventTowerFloor GetEventTowerFloor(int num);

		int GetCardTowerLevel(int checkPointId, int floorNum, string cardId);

		void SetGeneratedReward(IDataModelTowerLoot inRewards);

		void SetupNewTowerEvent();

		void SetStartEnemyDeck(IEnumerable<IBattleCard> inDeck);

		List<IDeckCard> GetTowerDeckCards(bool generateNew);

		void OnCardDestroyed(IBattleCard card, CancellationToken token);

		void OnEnemyCardAddedOnField(ref IBattleCard card);

		TowerFinishBattleRequest CreateFinishRequest(int checkPoint);

		TowerCheckpointClearedRequest CreateCheckpointClearedRequest(int checkPoint);

		List<IDataModelItem> GetChestFinalReward();

		UniTask ShowConnectedLootPopUp(CancellationToken token);

		IReadOnlyList<IDataModelItem> GetAllLoot();

		void OnCloseRewardWindow();
	}
	public interface IFeatureTownHall : IFeature
	{
		event Action<ConfigEnums.FractionType> OnTownHallUpgraded;

		bool IsLock();

		int GetCurrentLevel(ConfigEnums.FractionType fractionType);

		int GetCurrentBonus(ConfigEnums.FractionType fractionType);

		bool IsMaxLevel(ConfigEnums.FractionType fractionType);

		int GetNextLevelBonus(ConfigEnums.FractionType fractionType);

		UniTask UpgradeTownHall(ConfigEnums.FractionType fractionType, bool altPrice);

		string GetUpgradePriceString(ConfigEnums.FractionType fractionType, bool altPrice);

		IReadOnlyDictionary<ConfigEnums.ResourceType, int> GetUpgradePrice(ConfigEnums.FractionType fractionType, bool altPrice);

		bool IsCanBuyUpgrade(ConfigEnums.FractionType fractionType, bool altPrice);

		ConfigEnums.ResourceType GetResourceTypeForUpgrade(ConfigEnums.FractionType fractionType);

		bool IsCanShowAltPrice(ConfigEnums.FractionType fractionType);

		int GetAlertsCount();
	}
	public interface IFeatureCardTraits : IFeature
	{
		event Action<IDataEventCardTraitify> OnCardTraitify;

		List<ICardBase> GetAllSacrificeCards(IDeckCard upgradeCard);

		int GetSacrificeCountForTraitify(IDeckCard card);

		int GetSacrificeCardRankForTraitify(IDeckCard card);

		bool IsSupportTraits(IConfigCard card);

		bool IsCanTraits(IDeckCard card);

		bool IsEnoughResourcesToTrait(IDeckCard card);

		bool CheckTraitLevelUp(IDeckCard card, int sacrificeCount);

		UniTask TraitLevelUp(IDeckCard upgradeCard, IReadOnlyList<ICardBase> sacrifices, CancellationToken token);

		int PriceCoinTraitLevelUp(IDeckCard card);

		int PriceStarDustTraitLevelUp(IDeckCard card);
	}
	public interface IFeatureTrophyRoad : IFeature
	{
		event Action<string> OnScoreChanged;

		void OpenWindow(string trophyRoadId, Action onInfoButtonClick, Action onShopButtonClick, IConfigLiveOpsEvent shopEventConfig);

		void ShowBonusRewardPopUp(string trophyRoadId);

		void ShowTransitionPopUp(string trophyRoadId);

		void ShowCollectedPopUp(string trophyRoadId, RectTransform rectTransform);

		void ShowLootPopUp(string trophyRoadId, IDataModelItem loot, int index);

		bool IsCompleted(string trophyRoadId);

		float GetEventProgress(string trophyRoadId);

		IDataModelMission GetNextRewardMission(string trophyRoadId);

		int GetNextLevel(string trophyRoadId);

		List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs();

		IReadOnlyList<IDataModelMission> GetRewardMissions(string trophyRoadId);

		int GetRewardLevel(string trophyRoadId, string rewardId);

		int GetBonusRewardsCount(string trophyRoadId);

		List<IDataModelMission> GetUncompletedSpecialRewardMissions(string trophyRoadId);

		UniTask ClaimBonusRewards(string trophyRoadId, CancellationToken token);

		UniTask ClaimReward(IDataModelMission reward, CancellationToken token);

		string GetLastTimeText(string trophyRoadId);

		string GetAlternativeTimeText(string trophyRoadId);

		int GetHoursToEnd(string trophyRoadId);

		string GetTrophyRoadBySoftCurrency(string softCurrencyId);

		int GetAlertCount(string trophyRoadId);
	}
	public interface ITrophyRoadConfigProvider
	{
		List<IConfigLiveOpsEvent> GetAllTrophyRoadConfigs();

		UniTask<IConfigTrophyRoad> GetTrophyRoadConfigAsync(string trophyRoadId);

		IConfigLiveOpsEvent GetEventConfig(string trophyRoadId);

		int GetRank(IDataPlayer playerData);
	}
	public interface ITrophyRoadPlayerDataModel
	{
		IDataModelMission GetMissionData(string missionId);

		int GetEventPoints(string trophyRoadId);

		int GetBonusRewardsCount(string trophyRoadId);

		UniTask<DataTrophyRoadUpdateRequest> UpdateRequestAsync(DataTrophyRoadUpdateRequest request);

		UniTask<DataTrophyRoadClaimBonusRequest> ClaimBonusRequestAsync(DataTrophyRoadClaimBonusRequest request);
	}
	public interface IXPBoostFeature : IFeature
	{
		bool IsActive { get; }

		bool IsBoostEndSoon { get; }

		bool IsNeedResetShowTimer { get; }

		event Action<bool> OnStateChanged;

		UniTask UseBoost(int amount, CancellationToken token);

		string GetTimeLeft();

		void CheckToActivate();

		bool IsNeedShowPopUp(DataTypes.OfferDisplayArea displayArea);

		void ResetShowPopUpCooldown(bool isNeedReset = true);
	}
	public interface INetworkEventReceivedChannelMessage : IEventBase
	{
		IApiChannelMessage Message { get; }
	}
	public interface INetworkEventReceivedChannelPresence : IEventBase
	{
		IChannelPresenceEvent Presence { get; }
	}
	public interface INetworkEventSocketClosed : IEventBase
	{
	}
	public interface INetworkEventSocketConnected : IEventBase
	{
	}
	public interface INetwork : IModuleInitialize, IModule
	{
		NetworkBackendApi API { get; }

		NetworkBackendApi PlayFab { get; }

		NetworkBackendApi Nakama { get; }

		NetworkContext Context { get; }

		event Action<NetworkEventType, IError> OnNetworkEvent;

		UniTask<TRequest> RequestStart<TRequest>(TRequest request, CancellationToken token) where TRequest : INetworkRequest;

		UniTask<TRequest> RequestStartNoQueue<TRequest>(TRequest request, CancellationToken token) where TRequest : INetworkRequest;

		void SetContext(NetworkContext context);

		void Setup();
	}
	public interface INetworkRealtimeSubsystem
	{
		ISocket Socket { get; }

		bool IsConnected { get; }

		void SetEnable(bool isEnable, bool isLocksGuilds);

		void Connect(bool isLocksGuilds);

		void Disconnect();
	}
	public interface INetworkBackendGuildsApi
	{
		NetworkRequestBase2<NetworkResultGuildSearch> RequestGuildSearch(string nameFilter, bool? isOpen, string language, int limit, string cursor, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildCreate> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, int shard, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildInfo(string guildId, List<NetworkGuildBossRevision> revisions, bool disableSendWars, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildAutoJoin> RequestGuildAutoJoin(string language, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildJoin> RequestGuildJoinRequest(string guildId, string requestMessage, NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinAccept(string userId, string messageId, NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestGuildJoinReject(string userId, string messageId, long banDuration, NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestGuildEdit(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserPromote(string userId, NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestGuildUserDemote(string userId, long banDuration, bool clearMessages, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildInfo> RequestGuildLeave(NetworkContext context);

		NetworkRequestBase2<NetworkResultUserInfo> RequestGuildNextLeaderInfo(NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestGuildAnnouncementUpdate(string message, NetworkContext context);

		NetworkRequestBase2<NetworkResultJoinChat> RequestJoinChat(string guildId, NetworkContext context);

		NetworkRequestBase2<NetworkResultListChannelMessages> RequestListChannelMessages(string channelId, int limit, bool forward, string cursor, NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestSendChatMessage(string message, NetworkContext context);

		NetworkRequestBase2<NetworkResultFragmentsHelp> RequestFragmentsHelp(int maxFragmentsCount, string cardId, string currentMessageId, NetworkContext context);

		NetworkRequestBase2<NetworkResultFragmentsSendHelp> RequestFragmentsSendHelp(string targetUser, string messageId, int count, int addExp, NetworkContext context);

		NetworkRequestBase2<NetworkResultRemoveFragmentsHelp> RequestRemoveFragmentsHelp(string messageId, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildBossAddDamage> RequestGuildBossAddDamage(ConfigEnums.GuildBossType type, ConfigEnums.GuildBossDifficulty difficulty, long damage, int maxHp, int revision, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildBossUsersDamage> RequestGuildBossUsersDamage(ConfigEnums.GuildBossType type, ConfigEnums.GuildBossDifficulty difficulty, int revision, NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestGuildAddExp(int addExp, int maxExp, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarGodBattleBegan(string warId, string userIdAttacker, string userIdDefender, string userDeckIdAttacker, string userDeckIdDefender, int userDpAttacker, int userDpDefender, int position, string attackGuildId, int attackCooldown, int battleStartDpDefender, int userAltarHpDefender, int battleStartAltarHpDefender, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildWarBattleEmptyResult> RequestGuildWarBattleEmpty(string warId, List<NetworkGuildWarAction> actions, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildWarBattleResult> RequestGuildWarBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, List<string> defenderKilledCards, int cardsCount, int pointsAll, NetworkContext context);

		NetworkRequestBase2<NetworkResultGuildWarGodBattleResult> RequestGuildWarGodBattleComplete(NetworkGuildWarAction guildWarAction, string defenderDeckId, int pointsAll, int altarDamageReceived, NetworkContext context);

		NetworkRequestBase2<NetworkResultGetGuildLeaderboard> RequestGetGuildLeaderboard(int week, string guildShard, NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionsUpdate(List<string> userIds, bool autoChampions, NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestGuildWarChampionUpdatePosition(int deckPosition0, int deckPosition1, int deckPosition2, int deckPositionGod0, NetworkContext context);
	}
	public class NetworkMailResponse : INetworkResult
	{
		public List<NetworkMail> Mails;

		public bool IsOk
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkMailResponse()
		{
			throw null;
		}
	}
	public interface INetworkBackendMailApi
	{
		NetworkRequestBase2<NetworkMailResponse> RequestMailCheck(NetworkContext context);

		NetworkRequestBase2<NetworkResultEmpty> RequestMailDelete(List<string> mailIds, NetworkContext context);
	}
	[Serializable]
	public class LiveOpsEntity : ILiveOpsEntity
	{
		public string playFabId;

		public int score;

		public int rank;

		public string avatar;

		public string name;

		public int position;

		public bool subscription;

		public ObscuredLong updateTime;

		string ILiveOpsEntity.Id
		{
			get
			{
				throw null;
			}
		}

		int ILiveOpsEntity.Score
		{
			get
			{
				throw null;
			}
		}

		int ILiveOpsEntity.Rank
		{
			get
			{
				throw null;
			}
		}

		string ILiveOpsEntity.Avatar
		{
			get
			{
				throw null;
			}
		}

		string ILiveOpsEntity.Name
		{
			get
			{
				throw null;
			}
		}

		int ILiveOpsEntity.Position
		{
			get
			{
				throw null;
			}
		}

		bool ILiveOpsEntity.Subscription
		{
			get
			{
				throw null;
			}
		}

		long ILiveOpsEntity.UpdateTime
		{
			get
			{
				throw null;
			}
		}

		public LiveOpsEntity()
		{
			throw null;
		}
	}
	public class LoadBalancerSession
	{
		[StructLayout((LayoutKind)3)]
		private struct <Create>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<LoadBalancerSession> <>t__builder;

			public CancellationToken token;

			private LoadBalancerSession <loadBalancerSession>5__2;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <Update>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public LoadBalancerSession <>4__this;

			public CancellationToken cancellationToken;

			private SayKitNetworkConfig <settings>5__2;

			private int <i>5__3;

			private UnityWebRequest <request>5__4;

			private object <>7__wrap4;

			private int <>7__wrap5;

			private UniTask<UnityWebRequest>.Awaiter <>u__1;

			private UniTask.Awaiter <>u__2;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public const string HEADER_KEY = "load-balancer-session-id";

		public string Id
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		private LoadBalancerSession()
		{
			throw null;
		}

		public virtual UniTask Update(CancellationToken cancellationToken)
		{
			throw null;
		}

		public static UniTask<LoadBalancerSession> Create(CancellationToken token)
		{
			throw null;
		}
	}
	public abstract class NetworkBackendApi
	{
		private List<string> NonRetryRequests;

		public string RpcLogAuth
		{
			get
			{
				throw null;
			}
		}

		public string RpcArenaBattleBegan
		{
			get
			{
				throw null;
			}
		}

		public string RpcArenaRefresh
		{
			get
			{
				throw null;
			}
		}

		public string RpcArenaInfo
		{
			get
			{
				throw null;
			}
		}

		public string RpcLiveOpsRequest
		{
			get
			{
				throw null;
			}
		}

		public string RpcProfileGet
		{
			get
			{
				throw null;
			}
		}

		public string RpcProfileSync
		{
			get
			{
				throw null;
			}
		}

		public string RpcProfileCheck
		{
			get
			{
				throw null;
			}
		}

		public string RpcConfigsGetStartup
		{
			get
			{
				throw null;
			}
		}

		public string RpcOfferwallGet
		{
			get
			{
				throw null;
			}
		}

		public string RpcGuildWarBattleComplete
		{
			get
			{
				throw null;
			}
		}

		public string RpcGuildWarGodBattleComplete
		{
			get
			{
				throw null;
			}
		}

		public bool IsUpdateLoadBalancerSessionInProgress
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public abstract string Name { get; }

		public INetworkRealtimeSubsystem RealtimeSubsystem
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public int GetRequestSize<TParams>(TParams parameters) where TParams : NetworkParametersBase
		{
			throw null;
		}

		public abstract NetworkRequestBase2<TResult> CallBackend<TResult>(string functionName, NetworkParametersBase parameters, NetworkContext context) where TResult : NetworkBackendResult, new();

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestRegisterRemoteNotification(string token, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestUpdateAvatar(string url, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestUpdateTitleDisplayName(string name, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultLogin> RequestLogin(ConfigEnums.LoginProviderType type, string token, bool createAccount, LoadBalancerSession loadBalancerSession);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestLink(ConfigEnums.LoginProviderType providerType, string token, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestUnlink(ConfigEnums.LoginProviderType providerType, string token, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestBackendLink(string id, string token, bool delete, NetworkContext context);

		public virtual NetworkRequestBase2<NetworkResultEmpty> RequestLogAuth(ConfigEnums.LoginProviderType type, string token, string accountFrom, string accountTo, NetworkContext context)
		{
			throw null;
		}

		public abstract NetworkRequestBase2<NetworkResultAccountInfo> RequestAccountInfo(NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultInventory> RequestValidatePurchase(IapTransaction transaction, IReadOnlyList<IDataModelItem> loot, float price, bool isSubscription, string packId, string offerId, bool isTestPurchase, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultInventory> RequestInventory(bool isAll, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultConsumeItem> RequestConsumeItem(string item, NetworkContext context);

		public virtual NetworkRequestBase2<NetworkResultEmpty> RequestArenaBattleBegan(IDataModelArenaPlayer player, NetworkContext context)
		{
			throw null;
		}

		public virtual NetworkRequestBase2<NetworkResultArenaRefresh> RequestArenaRefresh(NetworkParametersArenaRefresh parameters, NetworkContext context)
		{
			throw null;
		}

		public virtual NetworkRequestBase2<NetworkResultArenaInfo> RequestArenaInfo(IReadOnlyList<string> playersIds, IReadOnlyList<bool> excludeCardsAttack, IReadOnlyList<bool> excludeCardsDefend, bool isGuildInfo, List<string> decks, NetworkContext context)
		{
			throw null;
		}

		public virtual NetworkRequestBase2<NetworkResultLiveOps> RequestLiveOps(IReadOnlyList<string> liveOpsIds, NetworkContext context)
		{
			throw null;
		}

		public virtual NetworkRequestBase2<NetworkResultProfileGet> RequestProfileGet(string place, IReadOnlyDictionary<string, bool> sentData, IReadOnlyDictionary<string, string> localData, bool isCompressed, NetworkContext context)
		{
			throw null;
		}

		public abstract NetworkRequestBase2<NetworkResultConfigsGetStartup> RequestConfigsGetStartup(NetworkParametersBase parameters, LoadBalancerSession loadBalancerSession);

		public virtual NetworkRequestBase2<NetworkResultProfileSync> RequestProfileSync(NetworkParametersProfileSync parameters, NetworkContext context, string version = null)
		{
			throw null;
		}

		public abstract NetworkRequestBase2<NetworkResultSubscriptions> RequestSubscriptions(NetworkContext context);

		public virtual NetworkRequestBase2<NetworkResultProfileCheck> RequestProfileCheck(string bundleName, IReadOnlyDictionary<string, ulong> revisions, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultEmpty> RequestDecksSync(IReadOnlyList<NetworkPlayerDeck> decks, NetworkContext context)
		{
			throw null;
		}

		public NetworkRequestBase2<NetworkResultDecksGet> RequestDecksGet(IReadOnlyList<string> decks, NetworkContext context)
		{
			throw null;
		}

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestProfileDelete(NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationPushSend(string targetUser, string pushType, bool withDelay, bool doChecks, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestLanguageChange(string language, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettingsChange(bool disableNotifications, int timeZoneShiftMinutes, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationTokenUpdate(string token, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultOfferwallGet> RequestOfferwallGet(NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultOfferwallLoot> RequestOfferwallLoot(NetworkParametersOfferwallLoot parameters, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultCdnConfig> CdnConfigGet(string[] tags, NetworkContext context);

		public abstract NetworkRequestBase2<NetworkResultEmpty> RequestNotificationSettings(bool isNotificationEnable, int timezoneMinutes, NetworkContext context);

		public virtual void OnInitialize()
		{
			throw null;
		}

		public virtual void Setup()
		{
			throw null;
		}

		public abstract UniTaskVoid OnDestroy(NetworkContext networkContext);

		public abstract UniTask CheckSession(NetworkContext networkContext, CancellationToken token);

		public abstract UniTask RefreshSession(NetworkContext networkContext, CancellationToken cancellationToken);

		public abstract UniTask ReLoginSession(NetworkContext networkContext, CancellationToken cancellationToken);

		public abstract UniTask UpdateLoadBalancerSession(NetworkContext networkContext, CancellationToken cancellationToken);

		public abstract UniTask<(DateTime, TimeSpan, bool)> GetServerTime(NetworkContext networkContext, CancellationToken token);

		public virtual void SetContext(NetworkContext context)
		{
			throw null;
		}

		public bool CanRequestBeSkipped(string url)
		{
			throw null;
		}

		protected NetworkBackendApi()
		{
			throw null;
		}
	}
	[Serializable]
	public abstract class NetworkContext : INetworkContext
	{
		public abstract NetworkMode Mode { get; }

		public ConfigEnums.LoginProviderType Type
		{
			get
			{
				throw null;
			}
		}

		public string Token
		{
			get
			{
				throw null;
			}
		}

		public NetworkPlayer Player
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public LoadBalancerSession LoadBalancerSession
		{
			get
			{
				throw null;
			}
		}

		protected NetworkContext(ConfigEnums.LoginProviderType type, string token, LoadBalancerSession loadBalancerSession, NetworkPlayer player)
		{
			throw null;
		}

		public void OnUpdatePlayer(NetworkPlayer player)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public virtual void TrackTime()
		{
			throw null;
		}

		public virtual void OnSessionExpired()
		{
			throw null;
		}
	}
	public interface INetworkContext
	{
	}
	[Serializable]
	public class NetworkParametersCheatGuildWarChangeStartTime : NetworkParametersBase
	{
		public string warId;

		public long dateStart;

		public NetworkParametersCheatGuildWarChangeStartTime()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersCheatGuildWarCreate : NetworkParametersBase
	{
		public string enemyGuildId;

		public bool isActivateChampions;

		public bool isSetupPosition;

		public long dateStart;

		public NetworkParametersCheatGuildWarCreate()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersCheatGuildWarDelete : NetworkParametersBase
	{
		public List<string> warIds;

		public NetworkParametersCheatGuildWarDelete()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersCheatGuildWarEndCycle : NetworkParametersBase
	{
		public int week;

		public string guildShard;

		public int guildsCount;

		public bool isUp;

		public bool isMoveOnlyMyGuild;

		public NetworkParametersCheatGuildWarEndCycle()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersFragmentsHelp : NetworkParametersBase
	{
		public int MaxFragmentsCount;

		public string CardId;

		public string CurrentMessageId;

		public int RequestDuration;

		public NetworkParametersFragmentsHelp()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersFragmentsSendHelp : NetworkParametersBase
	{
		public string TargetUser;

		public string MessageId;

		public int Count;

		public int AddExp;

		public int MaxExp;

		public NetworkParametersFragmentsSendHelp()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkParametersGetGuildLeaderboard : NetworkParametersBase
	{
		public int Week;

		public string GuildShard;

		public NetworkParametersGetGuildLeaderboard()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildAddExp : NetworkParametersBase
	{
		public int AddExp;

		public int MaxExp;

		public NetworkParametersGuildAddExp()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildAnnouncementUpdate : NetworkParametersBase
	{
		public string Message;

		public NetworkParametersGuildAnnouncementUpdate()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildBossAddDamage : NetworkParametersBase
	{
		public int BossType;

		public int Difficulty;

		public int MaxDifficulty;

		public long Damage;

		public int MaxHp;

		public int Revision;

		public NetworkParametersGuildBossAddDamage()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildBossUsersDamage : NetworkParametersBase
	{
		public int BossType;

		public int Difficulty;

		public int Revision;

		public NetworkParametersGuildBossUsersDamage()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildCheatAddTime : NetworkParametersBase
	{
		public string Action;

		public int AddTimeMinutes;

		public NetworkParametersGuildCheatAddTime()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildCreateEdit : NetworkParametersBase
	{
		public string Name;

		public string Description;

		public string LangTag;

		public string AvatarUrl;

		public bool Open;

		public int MaxCount;

		public int MinRank;

		public int Shard;

		public NetworkParametersGuildCreateEdit()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildBossRevision
	{
		private int type;

		private int revision;

		public NetworkGuildBossRevision()
		{
			throw null;
		}

		public NetworkGuildBossRevision(int type, int revision)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildInfo : NetworkParametersBase
	{
		public string GuildId;

		public List<NetworkGuildBossRevision> BossesRevision;

		public bool DisableSendWars;

		public NetworkParametersGuildInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildRemoveFragmentsHelp : NetworkParametersBase
	{
		public string MessageId;

		public NetworkParametersGuildRemoveFragmentsHelp()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildRequestAutoJoin : NetworkParametersBase
	{
		public string LangTag;

		public NetworkParametersGuildRequestAutoJoin()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildRequestJoin : NetworkParametersBase
	{
		public string GuildId;

		public string RequestMessage;

		public NetworkParametersGuildRequestJoin()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildSearch : NetworkParametersBase
	{
		public string Name;

		public string LangTag;

		public bool? Open;

		public int Limit;

		public string Cursor;

		public NetworkParametersGuildSearch()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildUserAcceptReject : NetworkParametersUser
	{
		public string MessageId;

		public long BanDuration;

		public NetworkParametersGuildUserAcceptReject()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildUserDemote : NetworkParametersUser
	{
		public long BanDuration;

		public bool ClearMessages;

		public NetworkParametersGuildUserDemote()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildWarBattleBegan : NetworkParametersBase
	{
		public int WarType;

		public string WarId;

		public string UserIdAttacker;

		public string UserIdDefender;

		public string UserDeckIdAttacker;

		public string UserDeckIdDefender;

		public int UserDpAttacker;

		public int UserDpDefender;

		public int Position;

		public string AttackGuildId;

		public int AttackCooldown;

		public int BattleStartDpDefender;

		public int UserAltarHpDefender;

		public int BattleStartAltarHpDefender;

		public NetworkParametersGuildWarBattleBegan()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkParametersGuildWarBattleComplete : NetworkParametersBase
	{
		public NetworkGuildWarAction GuildWarAction;

		public string DefendDeckId;

		public List<string> DeadCards;

		public int CardsCount;

		public int PointsAll;

		public NetworkParametersGuildWarBattleComplete()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkParametersGuildWarBattleEmpty : NetworkParametersBase
	{
		public string WarId;

		public List<NetworkGuildWarAction> Actions;

		public NetworkParametersGuildWarBattleEmpty()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkParametersGuildWarChampionsUpdate : NetworkParametersBase
	{
		public List<string> UserIds;

		public bool AutoChampions;

		public NetworkParametersGuildWarChampionsUpdate()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersGuildWarChampionUpdatePosition : NetworkParametersBase
	{
		public int Position0;

		public int Position1;

		public int Position2;

		public int PositionGod0;

		public NetworkParametersGuildWarChampionUpdatePosition()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkParametersGuildWarGodBattleComplete : NetworkParametersBase
	{
		public NetworkGuildWarAction GuildWarAction;

		public string DefendDeckId;

		public int PointsAll;

		public int AltarDamageReceived;

		public NetworkParametersGuildWarGodBattleComplete()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersSendMessage : NetworkParametersBase
	{
		public string Message;

		public NetworkParametersSendMessage()
		{
			throw null;
		}
	}
	public class NetworkCheatChangeTime : NetworkParametersBase
	{
		public long offset;

		public NetworkCheatChangeTime()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersArenaBattleBegan : NetworkParametersBase
	{
		public IDataModelArenaPlayer Profile;

		public NetworkParametersArenaBattleBegan()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersArenaInfo : NetworkParametersBase
	{
		public IReadOnlyList<string> PlayersIds;

		public IReadOnlyList<bool> PlayersExcludeAttack;

		public IReadOnlyList<bool> PlayersExcludeDefend;

		public bool IsGuildInfo;

		public List<string> Decks;

		public NetworkParametersArenaInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersArenaRefresh : NetworkParametersBase
	{
		public IDataModelArenaPlayer Profile;

		public IDataModelArenaPlayer BattleEnemy;

		public DataTypes.Leagues BattleEnemyLeague;

		public bool BattleIsWin;

		public int BattleCupsDelta;

		public bool RefreshEnemies;

		public int RankMinimum;

		public long TimeShift;

		public ParameterMatchmakingConfig MatchmakingConfig;

		public NetworkParametersArenaRefresh(IConfig config, IDataPlayer playerData, IDataModelArenaPlayer playerArena, bool refreshEnemies, DataRequestArenaBattleComplete dataRequest)
		{
			throw null;
		}
	}
	[Serializable]
	public class ParameterMatchmakingConfig
	{
		public int EnemyAmount;

		public int RefreshHistoryCount;

		public int DailyLossesCount;

		public float MinRatingIncrementHard;

		public float MaxRatingIncrementHard;

		public float MinDPIncrementHard;

		public float MaxDPIncrementHard;

		public float RatingStepHard;

		public float DPStepHard;

		public float MinRatingIncrementMedium;

		public float MaxRatingIncrementMedium;

		public float MinDPMedium;

		public float MaxDPMedium;

		public float RatingStepMedium;

		public float DPStepMedium;

		public float MinRatingDecrementEasy;

		public float MaxRatingDecrementEasy;

		public float MinDPEasy;

		public float MaxDPEasy;

		public float RatingStepEasy;

		public float DPStepEasy;

		public ParameterMatchmakingConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersBase
	{
		public string Key;

		public string Version;

		public int BuildCode;

		public string SessionId;

		public long TimeClient;

		public string Platform;

		public string RequestId;

		public int TechGroup;

		public string BuildBranch;

		public string Idfa;

		public string UserId;

		public string PossibleUserId;

		public string DeviceId;

		public string DeviceIdAletrnative;

		public int? AbGroup;

		public NetworkParametersBase()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersCdnConfigGet : NetworkParametersBase
	{
		public string[] tags;

		public NetworkParametersCdnConfigGet()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersDecksGet : NetworkParametersBase
	{
		public IReadOnlyList<string> decks;

		public NetworkParametersDecksGet()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersDecksSync : NetworkParametersBase
	{
		public IReadOnlyList<NetworkPlayerDeck> decks;

		public NetworkParametersDecksSync()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersInventoryGet : NetworkParametersBase
	{
		public bool IsAll;

		public NetworkParametersInventoryGet()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkParametersLiveOps : NetworkParametersBase
	{
		public IReadOnlyList<string> LiveOps;

		public NetworkParametersLiveOps()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersLogAuth : NetworkParametersBase
	{
		public ConfigEnums.LoginProviderType ProviderType;

		public string Token;

		public string AccountFrom;

		public string AccountTo;

		public NetworkParametersLogAuth()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkParametersOfferwallGet : NetworkParametersBase
	{
		public NetworkParametersOfferwallGet()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkParametersOfferwallLoot : NetworkParametersBase
	{
		public List<string> OfferwallIds;

		public NetworkParametersOfferwallLoot()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersProfileCheck : NetworkParametersBase
	{
		public IReadOnlyDictionary<string, ulong> Revisions;

		public string BundleName;

		public new int AbGroup;

		public NetworkParametersProfileCheck(IReadOnlyDictionary<string, ulong> revisions, string bundleName, int abGroup)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersProfileGet : NetworkParametersBase
	{
		public string BuildVersion;

		public string BuildHash;

		public string Place;

		public IReadOnlyDictionary<string, bool> SentData;

		public IReadOnlyDictionary<string, string> LocalData;

		public bool IsCompressed;

		public NetworkParametersProfileGet(string place, IReadOnlyDictionary<string, bool> sentData, IReadOnlyDictionary<string, string> localData, bool isCompressed)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersProfileSync : NetworkParametersBase
	{
		public string BundleName;

		public string BuildVersion;

		public string Place;

		public IReadOnlyDictionary<string, bool> SentData;

		public IReadOnlyDictionary<string, ulong> Revisions;

		public IReadOnlyDictionary<string, string> Data;

		public IReadOnlyDictionary<string, int> PublicStatistics;

		public IReadOnlyDictionary<string, int> LiveOps;

		public IReadOnlyDictionary<string, bool> Compressed;

		public IList<IDataOperation> Operations;

		public bool IsGuildInfo;

		public NetworkParametersProfileSync(string place, string bundleName, IReadOnlyDictionary<string, bool> sentData, IReadOnlyDictionary<string, ulong> revisions, IReadOnlyDictionary<string, string> data, IReadOnlyDictionary<string, bool> compressed, IReadOnlyDictionary<string, int> publicStatistics, IReadOnlyDictionary<string, int> rawLiveOps, bool isGuildInfo, IList<IDataOperation> operations)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersPurchaseConsumeItem : NetworkParametersBase
	{
		public string itemId;

		public NetworkParametersPurchaseConsumeItem()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersPurchaseValidate : NetworkParametersBase
	{
		public bool isTestPurchase;

		public string receipt;

		public bool isSubscription;

		public string shopPackId;

		public string productId;

		public string offerId;

		public float price;

		public string transactionId;

		public IReadOnlyList<IDataModelItem> loot;

		public bool isSayKitBillingService;

		public NetworkParametersPurchaseValidate()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkParametersUser : NetworkParametersBase
	{
		public new string UserId;

		public NetworkParametersUser()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultFragmentsHelp : NetworkBackendResult
	{
		public string MessageId;

		public NetworkResultFragmentsHelp()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultFragmentsSendHelp : NetworkBackendResult
	{
		public bool NotSuccessHelp;

		public NetworkResultFragmentsSendHelp()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultGetGuildLeaderboard : NetworkBackendResult
	{
		public List<NetworkGuildWarLeaderboard> Leaderboard;

		public NetworkResultGetGuildLeaderboard()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultGuildAutoJoin : NetworkBackendResult
	{
		public NetworkGuildInfo GuildInfo;

		public bool AlreadyInGuild;

		public NetworkResultGuildAutoJoin()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultGuildBossAddDamage : NetworkBackendResult
	{
		public long UserDamage;

		public bool IsKilled;

		public NetworkResultGuildBossAddDamage()
		{
			throw null;
		}
	}
	[Serializable]
	public class UserDamageInfo
	{
		public string UserId;

		public long CausedDamage;

		public int AttackCount;

		public UserDamageInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultGuildBossUsersDamage : NetworkBackendResult
	{
		public List<UserDamageInfo> Users;

		public NetworkResultGuildBossUsersDamage()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultGuildCreate : NetworkBackendResult
	{
		public NetworkGuildInfo GuildInfo;

		public bool AlreadyInGuild;

		public NetworkResultGuildCreate()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultGuildInfo : NetworkBackendResult
	{
		public NetworkGuildInfo GuildInfo;

		public NetworkGuildBosses GuildBosses;

		public NetworkGuildWars GuildWars;

		public NetworkResultGuildInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultGuildJoin : NetworkBackendResult
	{
		public NetworkGuildInfo GuildInfo;

		public bool AlreadyInGuild;

		public NetworkResultGuildJoin()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultGuildSearch : NetworkBackendResult
	{
		public List<NetworkGuildInfo> Guilds;

		public string Cursor;

		public bool ResetOpen;

		public bool ResetLangTag;

		public NetworkResultGuildSearch()
		{
			throw null;
		}
	}
	public class NetworkResultGuildWarBattleEmptyResult : NetworkBackendResult
	{
		public List<NetworkGuildWarAction> Actions;

		public NetworkResultGuildWarBattleEmptyResult()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultGuildWarBattleResult : NetworkBackendResult
	{
		public NetworkGuildWarAction GuildWarAction;

		public List<string> DeadCards;

		public int UnitPoints;

		public NetworkResultGuildWarBattleResult()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultGuildWarGodBattleResult : NetworkBackendResult
	{
		public NetworkGuildWarAction GuildWarAction;

		public int AttackPoints;

		public int AltarTotalDamage;

		public NetworkResultGuildWarGodBattleResult()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultJoinChat : NetworkBackendResult
	{
		public string ChannelId;

		public IEnumerable<IUserPresence> Users;

		public NetworkResultJoinChat()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultListChannelMessages : NetworkBackendResult
	{
		public IApiChannelMessageList List;

		public NetworkResultListChannelMessages()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultRemoveFragmentsHelp : NetworkBackendResult
	{
		public NetworkResultRemoveFragmentsHelp()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultUserInfo : NetworkBackendResult
	{
		public NetworkUserInfo UserInfo;

		public NetworkResultUserInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultWriteChatMessage : NetworkBackendResult
	{
		public string MessageId;

		public NetworkResultWriteChatMessage()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultAccountInfo : NetworkBackendResult
	{
		public NetworkPlayer AccountInfo;

		public NetworkResultAccountInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultArenaInfo : NetworkBackendResult
	{
		public List<IDataModelArenaPlayer> Enemies;

		public bool[] EnemiesExcludeDefend;

		public Dictionary<string, NetworkGuildInfo> GuildsInfo;

		public IReadOnlyList<NetworkPlayerDeck> decks;

		public NetworkResultArenaInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultArenaRefresh : NetworkBackendResult
	{
		public List<IDataModelArenaPlayer> Leaders;

		public List<IDataModelArenaPlayer> Enemies;

		public int Position;

		public Dictionary<string, NetworkGuildInfo> GuildsShortInfo;

		public NetworkResultArenaRefresh()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultCdnConfig : NetworkBackendResult
	{
		public NetworkConfigInfo[] Configs
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public NetworkResultCdnConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultABGroup
	{
		private Version _versionData;

		public Version VersionData
		{
			get
			{
				throw null;
			}
		}

		public string Id
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string DeviceId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public string Version
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public int ABGroup
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long CreatedAt
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public long UpdatedAt
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkResultABGroup()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultConfigsGetStartup : NetworkBackendResult
	{
		public BundlesConfig Bundles
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<VersionConfig> Versions
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkResultABGroup[] ABGroups
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public JObject InAppProductsConfig
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool? IsProvideLocalData
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkResultConfigsGetStartup()
		{
			throw null;
		}
	}
	public static class NetworkResultABGroupUtils
	{
		public static int GetABGroup(NetworkResultABGroup[] abGroups, Version version)
		{
			throw null;
		}

		public static string GetOriginalDeviceId(NetworkResultABGroup[] abGroups, string deviceId)
		{
			throw null;
		}
	}
	public sealed class NetworkResultConsumeItem : NetworkBackendResult
	{
		public string ItemInstanceId;

		public int RemainingUses;

		public NetworkResultConsumeItem()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultDecksGet : NetworkBackendResult
	{
		public IReadOnlyList<NetworkPlayerDeck> decks;

		public NetworkResultDecksGet()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultEmpty : NetworkBackendResult
	{
		public NetworkResultEmpty()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkInventoryItem
	{
		public string transactionId;

		public string shopPackId;

		public string productId;

		public string offerId;

		public long time;

		public float price;

		public bool isConsumed;

		public IReadOnlyList<IDataModelItem> loot;

		public NetworkInventoryItem()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultInventory : NetworkBackendResult
	{
		public List<NetworkInventoryItem> items;

		public NetworkResultInventory()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultLiveOps : NetworkBackendResult
	{
		public Dictionary<string, List<LiveOpsEntity>> LiveOps;

		public Dictionary<string, int> LiveOpsGroups;

		public NetworkResultLiveOps()
		{
			throw null;
		}
	}
	public sealed class NetworkResultLogAuth : NetworkBackendResult
	{
		public NetworkResultLogAuth()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultLogin : INetworkResult
	{
		public NetworkContext Context
		{
			get
			{
				throw null;
			}
		}

		public bool IsBanned
		{
			get
			{
				throw null;
			}
		}

		public bool IsCreated
		{
			get
			{
				throw null;
			}
		}

		public bool IsOk
		{
			get
			{
				throw null;
			}
		}

		public NetworkResultLogin()
		{
			throw null;
		}

		public NetworkResultLogin(bool isBanned)
		{
			throw null;
		}

		public NetworkResultLogin(NetworkContext context, bool isCreated)
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class Offerwall
	{
		public string Id;

		public string ExternalId;

		public DateTime CreateTime;

		public string UserId;

		public long Currency;

		public bool Looted;

		public Offerwall()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultOfferwallGet : NetworkBackendResult
	{
		public List<Offerwall> Offerwalls;

		public NetworkResultOfferwallGet()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultOfferwallLoot : NetworkBackendResult
	{
		public NetworkResultOfferwallLoot()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultProfileCheck : NetworkBackendResult
	{
		public VolatileRevisionsUpdate VolatileRevisionsUpdate;

		public ProfileCheckGuildData ProfileCheckGuildData;

		public NetworkPlayerSettings Settings;

		public bool isBetaAvailable
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkResultProfileCheck()
		{
			throw null;
		}
	}
	[Serializable]
	public class VolatileRevisionsUpdate
	{
		public Dictionary<string, string> Data;

		public VolatileRevisionsUpdate()
		{
			throw null;
		}
	}
	[Serializable]
	public class ProfileCheckGuildData
	{
		private int joinRequestCount;

		private int bansCount;

		public int JoinRequestCount
		{
			get
			{
				throw null;
			}
		}

		public int BansCount
		{
			get
			{
				throw null;
			}
		}

		public ProfileCheckGuildData()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultProfileGet : NetworkBackendResult
	{
		public List<string> UniqueIds
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkPlayerSettings Settings
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public JValue MailConfig
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public Dictionary<string, string> Data
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkGuildData GuildData
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<NetworkPlayerDeck> decks
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool isBetaAvailable
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkResultProfileGet()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkResultProfileSync : NetworkBackendResult
	{
		public List<string> UniqueIds;

		public int AntiCheatState;

		public string AntiCheatReason;

		public string AntiCheatError;

		public NetworkPlayerSettings Settings;

		public NetworkGuildInfo GuildInfo;

		public bool isBetaAvailable
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkResultProfileSync()
		{
			throw null;
		}
	}
	[Serializable]
	public sealed class NetworkResultSubscriptions : NetworkBackendResult
	{
		public IReadOnlyList<string> ProductsId
		{
			get
			{
				throw null;
			}
		}

		public NetworkResultSubscriptions(IEnumerable<string> productsId)
		{
			throw null;
		}
	}
	public sealed class NetworkResultValidatePurchase : NetworkBackendResult
	{
		public NetworkResultValidatePurchase()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContent
	{
		private string message;

		private NetworkUserInfo userInfo;

		public string Message
		{
			get
			{
				throw null;
			}
		}

		public NetworkUserInfo UserInfo
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContent(string message, NetworkUserInfo userInfo)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentGuildWar
	{
		private List<NetworkGuildWarInfo> wars;

		private List<NetworkGuildInfo> guilds;

		private bool isRemove;

		private bool isRemoveGuildsInfo;

		public IReadOnlyList<NetworkGuildWarInfo> Wars
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<NetworkGuildInfo> Guilds
		{
			get
			{
				throw null;
			}
		}

		public bool IsRemove
		{
			get
			{
				throw null;
			}
		}

		public bool IsRemoveGuildsInfo
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentGuildWar()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentGuildActions
	{
		private List<NetworkGuildWarAction> actions;

		public IReadOnlyList<NetworkGuildWarAction> Actions
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentGuildActions()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentGuildChampions
	{
		private List<NetworkGuildWarChampion> champions;

		private bool isRemove;

		public IReadOnlyList<NetworkGuildWarChampion> Champions
		{
			get
			{
				throw null;
			}
		}

		public bool IsRemove
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentGuildChampions()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentGuildBosses
	{
		private NetworkGuildBosses guildBosses;

		public NetworkGuildBosses GuildBosses
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentGuildBosses()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentGuildInfo
	{
		private NetworkGuildInfo guildInfo;

		private int type;

		private string source;

		public NetworkGuildInfo GuildInfo
		{
			get
			{
				throw null;
			}
		}

		public int Type
		{
			get
			{
				throw null;
			}
		}

		public string Source
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentGuildInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentGuildAnnouncement
	{
		private string message;

		private long time;

		private long lastNotEmptyMessageTime;

		public string Message
		{
			get
			{
				throw null;
			}
		}

		public long Time
		{
			get
			{
				throw null;
			}
		}

		public long LastNotEmptyMessageTime
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentGuildAnnouncement()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentTransfer
	{
		private string transferId;

		private string transferUsername;

		public string TransferId
		{
			get
			{
				throw null;
			}
		}

		public string TransferUsername
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentTransfer()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentInitiator
	{
		private string initiatorId;

		private string initiatorUsername;

		public string InitiatorId
		{
			get
			{
				throw null;
			}
		}

		public string InitiatorUsername
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentInitiator()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentJoinRequest
	{
		private string requestMessage;

		private NetworkUserInfo userInfo;

		public string RequestMessage
		{
			get
			{
				throw null;
			}
		}

		public NetworkUserInfo UserInfo
		{
			get
			{
				throw null;
			}
		}

		internal void OnDeserialized(StreamingContext context)
		{
			throw null;
		}

		public NetworkChatMessageContentJoinRequest()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentFragmentRequest
	{
		private int current;

		private int max;

		private string cardId;

		private List<UserFragmentsDonationInfo> donationHistory;

		public int Current
		{
			get
			{
				throw null;
			}
		}

		public int Max
		{
			get
			{
				throw null;
			}
		}

		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public List<UserFragmentsDonationInfo> DonationHistory
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentFragmentRequest()
		{
			throw null;
		}
	}
	[Serializable]
	public class UserFragmentsDonationInfo
	{
		private string userId;

		private int count;

		public string UserId
		{
			get
			{
				throw null;
			}
		}

		public int Count
		{
			get
			{
				throw null;
			}
		}

		public UserFragmentsDonationInfo()
		{
			throw null;
		}

		public UserFragmentsDonationInfo(string userId, int count)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessageContentGuildEdit
	{
		private string oldDescription;

		private string newDescription;

		private string oldIcon;

		private string newIcon;

		private bool oldOpen;

		private bool newOpen;

		private int oldMinRank;

		private int newMinRank;

		private string oldLangTag;

		private string newLangTag;

		private string oldName;

		private string newName;

		public string OldDescription
		{
			get
			{
				throw null;
			}
		}

		public string NewDescription
		{
			get
			{
				throw null;
			}
		}

		public string OldIcon
		{
			get
			{
				throw null;
			}
		}

		public string NewIcon
		{
			get
			{
				throw null;
			}
		}

		public bool OldOpen
		{
			get
			{
				throw null;
			}
		}

		public bool NewOpen
		{
			get
			{
				throw null;
			}
		}

		public int OldMinRank
		{
			get
			{
				throw null;
			}
		}

		public int NewMinRank
		{
			get
			{
				throw null;
			}
		}

		public string OldLangTag
		{
			get
			{
				throw null;
			}
		}

		public string NewLangTag
		{
			get
			{
				throw null;
			}
		}

		public string OldName
		{
			get
			{
				throw null;
			}
		}

		public string NewName
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessageContentGuildEdit()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkChatMessage
	{
		private int protocol;

		private int type;

		private string content;

		public int Protocol
		{
			get
			{
				throw null;
			}
		}

		public GuildChatMessageType Type
		{
			get
			{
				throw null;
			}
		}

		public string Content
		{
			get
			{
				throw null;
			}
		}

		public NetworkChatMessage()
		{
			throw null;
		}

		public NetworkChatMessage(int protocol, int type, string content)
		{
			throw null;
		}
	}
	public class NetworkConfigInfo
	{
		public string Id
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string ConfigId
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string VersionMin
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string[] Tags
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Url
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Hash
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string CreateTime
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string ActiveTime
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public override string ToString()
		{
			throw null;
		}

		public NetworkConfigInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildBossDifficultyUserAttackedLast
	{
		private string userId;

		private long time;

		public string UserId
		{
			get
			{
				throw null;
			}
		}

		public long Time
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildBossDifficultyUserAttackedLast()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildBossDifficultyCallerUserState
	{
		private long userDamage;

		public long UserDamage
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildBossDifficultyCallerUserState()
		{
			throw null;
		}

		public NetworkGuildBossDifficultyCallerUserState(long userDamage)
		{
			throw null;
		}

		public void SetUserDamage(long damage)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildBossDifficulty
	{
		private int difficulty;

		private long receivedDamage;

		private int userAttackedCount;

		private NetworkGuildBossDifficultyUserAttackedLast userAttackedLast;

		private NetworkGuildBossDifficultyCallerUserState callerUserState;

		public ConfigEnums.GuildBossDifficulty Difficulty
		{
			get
			{
				throw null;
			}
		}

		public long ReceivedDamage
		{
			get
			{
				throw null;
			}
		}

		public int UserAttackedCount
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildBossDifficultyUserAttackedLast UserAttackedLast
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildBossDifficultyCallerUserState CallerUserState
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildBossDifficulty()
		{
			throw null;
		}

		public NetworkGuildBossDifficulty(int difficulty, long userDamage)
		{
			throw null;
		}

		public void UpdateInfo(NetworkGuildBossDifficulty other)
		{
			throw null;
		}

		public void SetUserDamage(long damage)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildBossInfo
	{
		private int type;

		private int revision;

		private int openDifficulty;

		private List<NetworkGuildBossDifficulty> difficulties;

		public ConfigEnums.GuildBossType Type
		{
			get
			{
				throw null;
			}
		}

		public int Revision
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public ConfigEnums.GuildBossDifficulty OpenDifficulty
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public List<NetworkGuildBossDifficulty> Difficulties
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildBossInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildBosses
	{
		private List<NetworkGuildBossInfo> bossesInfo;

		public List<NetworkGuildBossInfo> BossesInfo
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildBosses()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildData
	{
		private List<NetworkGuildFragmentsDonationInfo> fragmentHelpDonates;

		private NetworkGuildInfo guildInfo;

		private int joinRequestCount;

		private int bansCount;

		public List<NetworkGuildFragmentsDonationInfo> FragmentHelpDonates
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildInfo GuildInfo
		{
			get
			{
				throw null;
			}
		}

		public int JoinRequestCount
		{
			get
			{
				throw null;
			}
		}

		public int BansCount
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildData()
		{
			throw null;
		}
	}
	public static class NetworkGuildExtensions
	{
		public static bool IsLimit(NetworkChatMessageContentFragmentRequest request, string userId)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildFragmentsDonationInfo
	{
		private string userId;

		private string userName;

		private int count;

		public string UserId
		{
			get
			{
				throw null;
			}
		}

		public string UserName
		{
			get
			{
				throw null;
			}
		}

		public int Count
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildFragmentsDonationInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildBan
	{
		private string reason;

		private long banTime;

		private long autoUnbanTime;

		public string Reason
		{
			get
			{
				throw null;
			}
		}

		public long BanTime
		{
			get
			{
				throw null;
			}
		}

		public long AutoUnbanTime
		{
			get
			{
				throw null;
			}
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public NetworkGuildBan()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildAnnouncementMessage
	{
		private string message;

		private long time;

		private int revision;

		private long lastNotEmptyMessageTime;

		public string Message
		{
			get
			{
				throw null;
			}
		}

		public long Time
		{
			get
			{
				throw null;
			}
		}

		public int Revision
		{
			get
			{
				throw null;
			}
		}

		public long LastNotEmptyMessageTime
		{
			get
			{
				throw null;
			}
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public NetworkGuildAnnouncementMessage()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildLevel
	{
		private int currentExp;

		private int maxExp;

		public int CurrentTotalExp
		{
			get
			{
				throw null;
			}
		}

		public int MaxExp
		{
			get
			{
				throw null;
			}
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public NetworkGuildLevel()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildCallerUserState
	{
		private bool isRequest;

		private NetworkGuildBan ban;

		public bool IsRequest
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildBan Ban
		{
			get
			{
				throw null;
			}
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public NetworkGuildCallerUserState()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildMetadataBosses
	{
		private int timeShift;

		public int TimeShift
		{
			get
			{
				throw null;
			}
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public NetworkGuildMetadataBosses()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildWarMetadataLeaderboard
	{
		private int position;

		private int league;

		private bool isUp;

		private bool isDown;

		private bool isStay;

		private int week;

		private int points;

		public int Position
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildWarLeague League
		{
			get
			{
				throw null;
			}
		}

		public bool IsUp
		{
			get
			{
				throw null;
			}
		}

		public bool IsDown
		{
			get
			{
				throw null;
			}
		}

		public bool IsStay
		{
			get
			{
				throw null;
			}
		}

		public int Week
		{
			get
			{
				throw null;
			}
		}

		public int Points
		{
			get
			{
				throw null;
			}
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public void UpdateGuildWardLeaderboard(NetworkGuildWarMetadataLeaderboard leaderboard)
		{
			throw null;
		}

		public NetworkGuildWarMetadataLeaderboard()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildMetadata
	{
		private int minRank;

		private NetworkGuildAnnouncementMessage announcementMessage;

		private NetworkGuildMetadataBosses bosses;

		private NetworkGuildLevel level;

		private List<NetworkGuildWarMetadataLeaderboard> guildWardLeaderboards;

		private string guildShard;

		private bool autoChampions;

		private string version;

		private ConfigEnums.GuildWarLeague guildLeague;

		public int MinRank
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildAnnouncementMessage AnnouncementMessage
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildMetadataBosses Bosses
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildLevel Level
		{
			get
			{
				throw null;
			}
		}

		public string GuildShard
		{
			get
			{
				throw null;
			}
		}

		public bool AutoChampions
		{
			get
			{
				throw null;
			}
		}

		public string Version
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildWarLeague GuildLeague
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildWarMetadataLeaderboard GetCurrentGuildLeague()
		{
			throw null;
		}

		public NetworkGuildWarMetadataLeaderboard GetPreviousGuildLeague()
		{
			throw null;
		}

		public NetworkGuildWarMetadataLeaderboard GetGuildLeagueByWeek(int week)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public void UpdateMetadata(NetworkGuildMetadata otherMetadata, GuildChangeStatsType statsType, string source)
		{
			throw null;
		}

		public NetworkGuildMetadata()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildInfo
	{
		private string id;

		private string name;

		private string description;

		private string avatarUrl;

		private bool open;

		private string langTag;

		private int maxCount;

		private long power;

		private string createTime;

		private NetworkGuildMetadata metadata;

		private List<NetworkUserInfo> users;

		private NetworkGuildCallerUserState callerUserState;

		private int? _iconBack;

		private int? _iconFront;

		private string _cleanName;

		private DateTime _createTime;

		private Version _versionData;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
		}

		public string AvatarUrl
		{
			get
			{
				throw null;
			}
		}

		public bool Open
		{
			get
			{
				throw null;
			}
		}

		public string LangTag
		{
			get
			{
				throw null;
			}
		}

		public int MaxCount
		{
			get
			{
				throw null;
			}
		}

		public long Power
		{
			get
			{
				throw null;
			}
		}

		public DateTime CreateTime
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildMetadata Metadata
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<NetworkUserInfo> Users
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildCallerUserState CallerUserState
		{
			get
			{
				throw null;
			}
		}

		public string GuildShard
		{
			get
			{
				throw null;
			}
		}

		public string Version
		{
			get
			{
				throw null;
			}
		}

		public Version VersionData
		{
			get
			{
				throw null;
			}
		}

		public int IconBack
		{
			get
			{
				throw null;
			}
		}

		public int IconFront
		{
			get
			{
				throw null;
			}
		}

		public int OnlineCount
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildInfo()
		{
			throw null;
		}

		public NetworkGuildInfo(string id, string name, string avatarUrl)
		{
			throw null;
		}

		public NetworkGuildInfo(NetworkGuildInfo other)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public void UpdateGuildInfo(NetworkGuildInfo other, GuildChangeStatsType statsType, string source)
		{
			throw null;
		}

		public string GetCleanName(int maxSymbols = -1)
		{
			throw null;
		}

		public string GetCleanDescription()
		{
			throw null;
		}

		public int GetGuildLevel(IConfigGuildLevel configGuildLevel)
		{
			throw null;
		}

		public int GetCurrentGuildExp(IConfigGuildLevel configGuildLevel)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildWars
	{
		private List<NetworkGuildWarInfo> wars;

		private List<NetworkGuildWarAction> actions;

		private List<NetworkGuildWarChampion> champions;

		private List<NetworkGuildInfo> guildsInfo;

		public List<NetworkGuildWarInfo> Wars
		{
			get
			{
				throw null;
			}
		}

		public List<NetworkGuildWarAction> Actions
		{
			get
			{
				throw null;
			}
		}

		public List<NetworkGuildWarChampion> Champions
		{
			get
			{
				throw null;
			}
		}

		public List<NetworkGuildInfo> GuildsInfo
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildWars()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildWarInfo
	{
		private string warId;

		private long dataStart;

		private long dataEnd;

		private string guildId0;

		private string guildId1;

		private float guildScoreFactor1;

		private int week;

		private DateTime _startTime;

		private DateTime _endTime;

		public string WarId
		{
			get
			{
				throw null;
			}
		}

		public DateTime StartTime
		{
			get
			{
				throw null;
			}
		}

		public DateTime EndTime
		{
			get
			{
				throw null;
			}
		}

		public string GuildId0
		{
			get
			{
				throw null;
			}
		}

		public string GuildId1
		{
			get
			{
				throw null;
			}
		}

		public float GuildScoreFactor1
		{
			get
			{
				throw null;
			}
		}

		public int Week
		{
			get
			{
				throw null;
			}
		}

		public void UpdateWarInfo(NetworkGuildWarInfo other)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}

		public void Validate()
		{
			throw null;
		}

		public NetworkGuildWarInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildWarChampion
	{
		private string championId;

		private string userId;

		private string guildId;

		private string warId;

		private string userMeta;

		private int attacks;

		private bool active;

		private int position0;

		private int position1;

		private int position2;

		private int positionGod0;

		private string defendDeckId0;

		private string defendDeckId1;

		private string defendDeckId2;

		private string defendGodDeckId0;

		private string attackDeckId0;

		private string attackDeckId1;

		private string attackDeckId2;

		private string attackGodDeckId0;

		private string attackGodDeckId1;

		private string attackGodDeckId2;

		private NetworkUserInfo _userInfo;

		public string ChampionId
		{
			get
			{
				throw null;
			}
		}

		public string UserId
		{
			get
			{
				throw null;
			}
		}

		public string GuildId
		{
			get
			{
				throw null;
			}
		}

		public string WarId
		{
			get
			{
				throw null;
			}
		}

		public int Attacks
		{
			get
			{
				throw null;
			}
		}

		public bool Active
		{
			get
			{
				throw null;
			}
		}

		public NetworkUserInfo UserInfo
		{
			get
			{
				throw null;
			}
		}

		public int ActivePositionsAmount
		{
			get
			{
				throw null;
			}
		}

		public string DefendDeckId0
		{
			get
			{
				throw null;
			}
		}

		public string DefendDeckId1
		{
			get
			{
				throw null;
			}
		}

		public string DefendDeckId2
		{
			get
			{
				throw null;
			}
		}

		public string DefendGodDeckId0
		{
			get
			{
				throw null;
			}
		}

		public string AttackDeckId0
		{
			get
			{
				throw null;
			}
		}

		public string AttackDeckId1
		{
			get
			{
				throw null;
			}
		}

		public string AttackDeckId2
		{
			get
			{
				throw null;
			}
		}

		public string AttackGodDeckId0
		{
			get
			{
				throw null;
			}
		}

		public string AttackGodDeckId1
		{
			get
			{
				throw null;
			}
		}

		public string AttackGodDeckId2
		{
			get
			{
				throw null;
			}
		}

		public int Position0
		{
			get
			{
				throw null;
			}
		}

		public int Position1
		{
			get
			{
				throw null;
			}
		}

		public int Position2
		{
			get
			{
				throw null;
			}
		}

		public int PositionGod0
		{
			get
			{
				throw null;
			}
		}

		public int Slot0
		{
			get
			{
				throw null;
			}
		}

		public int Slot1
		{
			get
			{
				throw null;
			}
		}

		public int Slot2
		{
			get
			{
				throw null;
			}
		}

		public int SlotGod0
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildWarPosition WarPosition0
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildWarPosition WarPosition1
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildWarPosition WarPosition2
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildWarPosition WarPositionGod0
		{
			get
			{
				throw null;
			}
		}

		public bool IsFake
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildWarChampion()
		{
			throw null;
		}

		public NetworkGuildWarChampion(string userId, string guildId, NetworkUserInfo userInfo, bool isFake)
		{
			throw null;
		}

		public NetworkGuildWarChampion(NetworkGuildWarChampion other)
		{
			throw null;
		}

		public string GetDeckId(int index, bool isAttack, bool isGods)
		{
			throw null;
		}

		public int GetDeckPanelIndex(string deckId, bool isAttack)
		{
			throw null;
		}

		public void UpdateChampion(NetworkGuildWarChampion other)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildWarAction
	{
		private string actionId;

		private string warId;

		private string userIdAttacker;

		private string userIdDefender;

		private string userDeckIdAttacker;

		private string userDeckIdDefender;

		private int userDpAttacker;

		private int userDpDefender;

		private int defenderPosition;

		private long timeBegan;

		private int userDpBattleStartDefender;

		private int userDpResultDefender;

		private int userDamageAttacker;

		private int userDamageDefender;

		private int attackPoints;

		private string attackGuildId;

		private long timeComplete;

		private bool capture;

		private int captureBonus;

		private int userAltarHpDefender;

		private int userAltarHpBattleStartDefender;

		private int userAltarHpResultDefender;

		private int warType;

		private NetworkGuildWarChampion _defenderChampion;

		private NetworkGuildWarChampion _attackerChampion;

		private DateTime _timeComplete;

		private DateTime _timeBegan;

		public string ActionId
		{
			get
			{
				throw null;
			}
		}

		public string WarId
		{
			get
			{
				throw null;
			}
		}

		public string UserIdAttacker
		{
			get
			{
				throw null;
			}
		}

		public string UserIdDefender
		{
			get
			{
				throw null;
			}
		}

		public string UserDeckIdAttacker
		{
			get
			{
				throw null;
			}
		}

		public string UserDeckIdDefender
		{
			get
			{
				throw null;
			}
		}

		public int UserDpAttacker
		{
			get
			{
				throw null;
			}
		}

		public int UserDpDefender
		{
			get
			{
				throw null;
			}
		}

		public int UserDpStartBattleDefender
		{
			get
			{
				throw null;
			}
		}

		public int UserDpResultDefender
		{
			get
			{
				throw null;
			}
		}

		public int UserDamageAttacker
		{
			get
			{
				throw null;
			}
		}

		public int UserDamageDefender
		{
			get
			{
				throw null;
			}
		}

		public int AttackPoints
		{
			get
			{
				throw null;
			}
		}

		public string AttackGuildId
		{
			get
			{
				throw null;
			}
		}

		public bool IsCapture
		{
			get
			{
				throw null;
			}
		}

		public int CaptureBonus
		{
			get
			{
				throw null;
			}
		}

		public int UserAltarHpDefender
		{
			get
			{
				throw null;
			}
		}

		public int UserAltarHpBattleStartDefender
		{
			get
			{
				throw null;
			}
		}

		public int UserAltarHpResultDefender
		{
			get
			{
				throw null;
			}
		}

		public DateTime TimeComplete
		{
			get
			{
				throw null;
			}
		}

		public DateTime TimeBegan
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildWarChampion DefenderChampion
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildWarChampion AttackerChampion
		{
			get
			{
				throw null;
			}
		}

		public int DefenderSlot
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildWarPosition DefenderPosition
		{
			get
			{
				throw null;
			}
		}

		public int DefenderPositionRaw
		{
			get
			{
				throw null;
			}
		}

		public NetworkGuildWarAction()
		{
			throw null;
		}

		public NetworkGuildWarAction(string warId, string userIdAttacker, int attackPoints, int captureBonus, int rawDefenderPosition, string attackGuildId, bool isCapture, int warType)
		{
			throw null;
		}

		public void UpdateAfterBattleComplete(int userDpResultDefender, int userDamageAttacker, int userDamageDefender)
		{
			throw null;
		}

		public void UpdateAfterGodBattleComplete(int userDpResultDefender, int userDamageAttacker, int userDamageDefender, int userAltarHpResultDefender)
		{
			throw null;
		}

		public void UpdateAction(NetworkGuildWarAction other)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkGuildWarLeaderboard : IEquatable<NetworkGuildWarLeaderboard>
	{
		private NetworkGuildInfo guildInfo;

		public NetworkGuildInfo GuildInfo
		{
			get
			{
				throw null;
			}
		}

		public bool Equals(NetworkGuildWarLeaderboard other)
		{
			throw null;
		}

		public NetworkGuildWarLeaderboard()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkPlayerDeck : IEquatable<NetworkPlayerDeck>
	{
		private string deckId;

		private string userId;

		private int versionId;

		private string deckType;

		private int power;

		private string cards;

		private string hash;

		private string meta;

		private string townhall;

		private int league;

		private float[] altarsMultipliers;

		private string cardClasses;

		private string traits;

		private string cardSkins;

		private NetworkPlayerDeckMeta _meta;

		public string DeckId
		{
			get
			{
				throw null;
			}
		}

		public string DeckType
		{
			get
			{
				throw null;
			}
		}

		public string Cards
		{
			get
			{
				throw null;
			}
		}

		public string Hash
		{
			get
			{
				throw null;
			}
		}

		public int VersionId
		{
			get
			{
				throw null;
			}
		}

		public int League
		{
			get
			{
				throw null;
			}
		}

		public string Townhall
		{
			get
			{
				throw null;
			}
		}

		public float[] AltarsMultipliers
		{
			get
			{
				throw null;
			}
		}

		public string CardClasses
		{
			get
			{
				throw null;
			}
		}

		public string Traits
		{
			get
			{
				throw null;
			}
		}

		public string CardSkins
		{
			get
			{
				throw null;
			}
		}

		public NetworkPlayerDeckMeta Meta
		{
			get
			{
				throw null;
			}
		}

		public NetworkPlayerDeck()
		{
			throw null;
		}

		public NetworkPlayerDeck(string userId, int versionId, string deckType, int power, string cards, string townhall, int league, float[] altarsMultipliers, string cardClasses, string traits, string cardSkins, string deckId = null, List<string> deadCards = null)
		{
			throw null;
		}

		public bool Equals(NetworkPlayerDeck other)
		{
			throw null;
		}

		public bool IsAltarMultipliersEmpty()
		{
			throw null;
		}

		public bool IsTraitsEmpty()
		{
			throw null;
		}

		public bool IsCardSkinsEmpty()
		{
			throw null;
		}

		private bool EqualsAltarsMultipliers(float[] otherAltarsMultipliers)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkPlayerDeckMeta
	{
		public List<string> DeadCards;

		public int AltarDamageReceived;

		public bool AltarDead;

		public NetworkPlayerDeckMeta()
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkPlayerDeckCardSkin
	{
		private string skinId;

		private int level;

		private bool isSelected;

		public string SkinId
		{
			get
			{
				throw null;
			}
		}

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public bool IsSelected
		{
			get
			{
				throw null;
			}
		}

		public NetworkPlayerDeckCardSkin()
		{
			throw null;
		}

		public NetworkPlayerDeckCardSkin(string skinId, int level, bool isSelected)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkUserMetadataStatistics
	{
		private int arenaCups;

		private int deckPower;

		private int rank;

		public int ArenaCups
		{
			get
			{
				throw null;
			}
		}

		public int DeckPower
		{
			get
			{
				throw null;
			}
		}

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public NetworkUserMetadataStatistics()
		{
			throw null;
		}

		public NetworkUserMetadataStatistics(NetworkUserMetadataStatistics other)
		{
			throw null;
		}

		public NetworkUserMetadataStatistics(int arenaCups, int deckPower, int rank, int maxStage)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}
	}
	[Serializable]
	public class NetworkUserMetadata
	{
		private NetworkUserMetadataStatistics statistics;

		public NetworkUserMetadataStatistics Statistics
		{
			get
			{
				throw null;
			}
		}

		public NetworkUserMetadata()
		{
			throw null;
		}

		public NetworkUserMetadata(NetworkUserMetadata other)
		{
			throw null;
		}

		public NetworkUserMetadata(NetworkUserMetadataStatistics statistics)
		{
			throw null;
		}

		public override bool Equals(object obj)
		{
			throw null;
		}
	}
	public class NetworkUserInfo : IDataModelArenaPlayer, IEquatable<NetworkUserInfo>
	{
		private string id;

		private string name;

		private string avatarUrl;

		private int guildRole;

		private long lastSyncTime;

		private NetworkUserMetadata metadata;

		private bool subscription;

		private bool isChampion;

		private DataTypes.Leagues _league;

		private Dictionary<ConfigEnums.FractionType, int> _faction;

		private Dictionary<ConfigEnums.CardClassType, int> _cardClasses;

		private readonly Dictionary<string, List<NetworkPlayerDeckCardSkin>> _cardSkins;

		private readonly Dictionary<string, int> _traits;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public string Name
		{
			get
			{
				throw null;
			}
		}

		public string Avatar
		{
			get
			{
				throw null;
			}
		}

		public int AvatarIndex
		{
			get
			{
				throw null;
			}
		}

		public long LastSyncTime
		{
			get
			{
				throw null;
			}
		}

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public int DeckPowerDefend
		{
			get
			{
				throw null;
			}
		}

		public int HistoricalDeckPower
		{
			get
			{
				throw null;
			}
		}

		public int Cups
		{
			get
			{
				throw null;
			}
		}

		public GuildRole GuildRole
		{
			get
			{
				throw null;
			}
		}

		public int Position
		{
			get
			{
				throw null;
			}
		}

		public bool IsDefendTime
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards0
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards1
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> Cards2
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods0
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods1
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsGods2
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public NetworkUserMetadata Metadata
		{
			get
			{
				throw null;
			}
		}

		public long TimeServer
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool IsSubscription
		{
			get
			{
				throw null;
			}
		}

		public bool IsChampion
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.Leagues League
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.FractionType, int> Faction
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<ConfigEnums.CardClassType, int> CardClasses
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, List<NetworkPlayerDeckCardSkin>> CardSkins
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsDefendData
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<string> DeadDefendCards
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelCard> CardsAttackData
		{
			get
			{
				throw null;
			}
		}

		public bool Bot
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.PlayerDifficulty Difficulty
		{
			get
			{
				throw null;
			}
		}

		public string DefendDeckId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		private float[] AltarsMultipliers
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, int> Traits
		{
			get
			{
				throw null;
			}
		}

		public int AltarDamageReceived
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public bool AltarDead
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public NetworkUserInfo()
		{
			throw null;
		}

		public NetworkUserInfo(NetworkUserInfo other)
		{
			throw null;
		}

		public NetworkUserInfo(string id, string name, string avatarUrl, int guildRole, NetworkUserMetadata metadata)
		{
			throw null;
		}

		public void LoadCardsDefend(NetworkPlayerDeck deck)
		{
			throw null;
		}

		public void LoadDecks(IReadOnlyList<string> deckIds, IReadOnlyList<NetworkPlayerDeck> decks)
		{
			throw null;
		}

		public float GetAltarsMultiplier(DataTypes.CardPropertyMultiplierType multiplierType)
		{
			throw null;
		}

		public int GetTraitLevel(IConfigCard card, string cardId)
		{
			throw null;
		}

		public bool Equals(IDataModelArenaPlayer other)
		{
			throw null;
		}

		public bool Equals(NetworkUserInfo other)
		{
			throw null;
		}

		private void OnDeserializingMethod(StreamingContext context)
		{
			throw null;
		}

		private void LoadDeckBonuses(NetworkPlayerDeck deck)
		{
			throw null;
		}

		private void LoadDeckGodsBonuses(NetworkPlayerDeck deck)
		{
			throw null;
		}

		private void LoadTraits(List<NetworkPlayerDeck> decks)
		{
			throw null;
		}

		private void UpdateTraits(NetworkPlayerDeck deck)
		{
			throw null;
		}

		private void LoadCardSkins(List<NetworkPlayerDeck> decks)
		{
			throw null;
		}

		private void UpdateCardSkins(NetworkPlayerDeck deck)
		{
			throw null;
		}
	}
	public interface INotification : IModule
	{
		void DisableNotifications();

		void EnableNotifications();
	}
	public interface IAudioData
	{
		string AudioName { get; }

		float Timer { get; }
	}
	public interface IConfigSound
	{
		float SpamDelay { get; }

		IReadOnlyList<AudioClip> ClipsList { get; }
	}
	public interface ISound : IModuleFixedUpdate, IModule
	{
		bool GetMusicOn { get; }

		bool GetSoundOn { get; }

		bool GetHapticOn { get; }

		HapticCollection HapticCollection { get; }

		void PlayMusic(ConfigEnums.SoundName name, bool looped);

		void MusicOff();

		void MusicOn();

		AudioSource PlaySounds(ConfigEnums.SoundName name, float volume = 1f, float pitch = 1f);

		void HideSound(AudioSource audioSource);

		void SoundOff();

		void SoundOn();

		void PlayHaptic(HapticConfig clip);

		void HapticOff();

		void HapticOn();

		bool IsHapticSupported();
	}
	public interface ITime : IModuleInitialize, IModule
	{
		DateTime TimeLocal { get; }

		DateTime TimeUtc { get; }

		void AddTask(ITimeModuleTask timeModuleTask);

		void RemoveTask(ITimeModuleTask timeModuleTask);

		UniTask ForceUpdate(DateTime time, CancellationToken cancellationToken);

		UniTask InitData(CancellationToken cancellationToken);
	}
	public interface ITimeModuleSubTask
	{
		UniTask Execute(DateTime timeUtc, CancellationToken cancellationToken);
	}
	public interface ITimeModuleTask : ITimeModuleSubTask
	{
		DateTime Time { get; }
	}
	public class RepeatedTimerAction : ITimeModuleTask, ITimeModuleSubTask
	{
		private readonly Action _action;

		private readonly double _intervalSeconds;

		public DateTime Time
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public RepeatedTimerAction(Action action, double intervalSeconds)
		{
			throw null;
		}

		public UniTask Execute(DateTime timeUtc, CancellationToken cancellationToken)
		{
			throw null;
		}
	}
	public interface ICustomCellSize
	{
		float CellSize { get; }
	}
	public interface ICustomPosition
	{
		Vector2 Position { get; }
	}
	public interface IBattleCardUI
	{
		RectTransform Rect { get; }

		IBattleCardUILogic Logic { get; }

		IBattleCardUIFX FX { get; }

		Vector3 PositionOnDesk { get; set; }

		Vector2 ScaleDefault { get; set; }

		ConfigEnums.CardOrderEffectsType Order { get; set; }

		void Setup(IBattleCard card);

		void Release();
	}
	public interface IBattleCardUIFX
	{
		void SetStatusEffect(ConfigEnums.AbilityType type);

		void SetDeadStatusEffect();

		void SetEffectValue(float value);

		void StatusEffectReset();

		void SetEffectTurns(int value);

		void Deflect(BattleCardUIDeflectEffectType type);

		void StartDaggerSwing(ConfigEnums.BattleTeamType selfTeamType, RectTransform rect);

		void StopDaggerSwing();
	}
	public interface IBattleCardUILogic
	{
		bool IsInfoShow { get; }

		bool IsShieldShow { get; }

		bool IsCardShow { get; }

		bool IsHighlight { get; }

		bool IsActive { get; }

		void SetupAttackTypeIcon(string effectName, string attackTypeName, IReadOnlyList<string> effects);

		void SetPatternIcon(ConfigEnums.AttackPattern attackPattern, int targetCount);

		void SetCardLight(bool isLeader);

		void UpdateHpValue(BigNumber value);

		void UpdateHpColor(BigNumber value, ConfigEnums.CardTypes cardType);

		void UpdateHpColorGrey();

		void UpdateHpColorNormal();

		void SetStateInfo(bool state);

		void SetAdResurrectTimer(float delay);

		void SetAdResurrectVariants(string[] cards);

		void EnablePhaseOutCounter(bool isEnable);

		void UpdatePhaseOutCounter(int leftDuration);

		void EnableGodPhaseOutCounter(bool isEnable);

		void UpdateGodPhaseOutCounter(int leftDuration);

		void SetStateShield(bool state);

		void Show();

		void Hide();

		void SetHighlight();

		void SetUnhighlight();

		void SetCardActive();

		void SetCardInactive();

		void ShowBlockInBattle();

		void UpdateAbilitiesIcons(IReadOnlyList<IBattleCardUIAbilityIconData> abilitiesIcons);
	}
	public interface IBattleCardUIAbilityIconData
	{
		string IconName { get; }

		ConfigEnums.BattleCardEffectBoostType BoostType { get; }
	}
	public enum FuseCardStatus
	{
		None,
		Found,
		Selected
	}
	public interface IFuseSubCard
	{
	}
	public interface IBattleWindow
	{
		IBattleWindowFields Fields { get; }

		IBattleWindowAsset Asset { get; }

		IBattleWindowAnimation Animation { get; }

		IBattleWindowFX FX { get; }

		IBattleWindowLogic Logic { get; }

		IBattleWindowUtils Utils { get; }

		void ForceReset();
	}
	public interface IBattleWindowAnimation
	{
		void BaseAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, ConfigEnums.BattleTeamType attackCardTeamType, Action onCompleteHit, Action onCompleteFull);

		void RangedAttack(IBattleCardUI attackCardUI, IBattleCardUI targetCardUI, ConfigEnums.BattleTeamType attackCardTeamType, ConfigEnums.ParticleArrowType type, Action onCompleteHit, Action onCompleteFull);

		void AttackScale(IBattleCardUI cardUI, float duration);

		void EffectArrow(RectTransform start, RectTransform finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false);

		void EffectArrow(Vector3 start, Vector3 finish, ConfigEnums.ParticleArrowType type, Action onCompleteHit, bool overhead = false);

		void ScaleShakeAnimation(IBattleCardUI cardUI);

		void ShakeUI(bool full = true);

		void ShakeUIGuildBossAttack();

		void MoveToPositionFast(IBattleCardUI cardUI);
	}
	public interface IBattleWindowFX
	{
		void ShowDamageBubble(IBattleCardUI cardUI, BigNumber damage, BattleCardUIDamageEffectType type);

		void HideDamageBubble(IBattleCardUI cardUI);

		void PlayFX(IBattleCardUI cardUI, ConfigEnums.CardParticleEffectsType type, bool isFrontFx, Action callback);

		void PlayFX(IBattleCardUI cardUI, ConfigEnums.CardCanvasEffectsType type);

		void PlayFX(IBattleCardUI cardUI, ConfigEnums.CardAnimationEffectsType type, Action callback = null, Action animationCallback = null);

		void StopFX(IBattleCardUI cardUI, ConfigEnums.CardCanvasEffectsType type);

		void SetState(bool state, IBattleCardUI cardUI);
	}
	public interface IBattleWindowLogic
	{
		void UpdateTextBarByTurn(ConfigEnums.BattleTeamType currentTeamTurnFirst, ConfigEnums.BattleTeamType currentTeamTurnSecond);

		void UpdateDeckCardCount(int count, ConfigEnums.BattleTeamType team);

		void GiveStealthCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault);

		void GiveCard(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, ConfigEnums.BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null);

		void GiveCardGods(IBattleCardUI cardUI, bool isLeader, Vector2 scaleDefault, ConfigEnums.BattleTeamType cardTeamType, Action onStart = null, Action onFinish = null);

		void DisableBackgroundFade();

		void ShowCardsPosition(ConfigEnums.BattleTeamType team, Action action);

		void HideCardsPosition(ConfigEnums.BattleTeamType team, Action action);

		void SetBackground(string spriteName);

		void ShowEnemyArenaUser(IDataModelArenaPlayer arenaPlayer);

		void SetupAutoplayDefault();

		void SetupAutoplayBlock();

		void ShowAutoplay(bool animation);

		void ShowXSpeed(bool animation);

		void HideAutoplay(bool animation);

		void HideXSpeed(bool animation);

		void GiveCardGuildBoss(Vector3 startPosition, IBattleCardUI cardUI, Action onStart, Action onFinish);
	}
	public interface IBattleWindowUtils
	{
		void SetPowersInfoDebug(bool isPowersInfoDebug);

		void SetMoveInfoDebug(bool isMoveInfoDebug);

		void ShowBalanceInfoDebug();

		void HideBalanceInfoDebug();

		void ShowTurnBasedDebug();

		void HideTurnBasedDebug();

		void ClearDebug();
	}
	public interface IBattleWindowFields
	{
		IReadOnlyList<IRectTransformArray> EnemiesCardsPosition { get; }

		IReadOnlyList<IRectTransformArray> AlliesCardsPosition { get; }

		GameObject EnemyDeck { get; }

		GameObject TowerBarObject { get; }

		ITowerBattleBarUI TowerBarUI { get; }

		ITowerBattleCheckpointUI TowerBattleCheckpointUI { get; }

		RectTransform GuildBossRect { get; }

		RectTransform EnemyAltarRect { get; }

		RectTransform AllyAltarRect { get; }

		RectTransform DeckPosition(ConfigEnums.BattleTeamType teamType);

		void SetBarText(string text);

		void SetBattleSpeedText(int speed);

		UniTask ShowLuckAnimation(ConfigEnums.BattleTeamType teamType, CancellationToken token);

		void ResetLuckAnimation();

		RectTransform TransformCard(ConfigEnums.BattleTeamType teamType);

		void HideRedealButton();

		void SetStateLeaveButtonCanvas(bool state);

		void SetStateMainButtons(bool state);

		void SetAutoplayButton(bool state);

		void StartZoomAnimation();

		void UpdateGuildBossProgressChests(IConfigGuildBossReward rewardConfig, long score);

		void SetEnemyAltarHp(int value, int maxValue);

		void SetAllyAltarHp(int value, int maxValue);

		void UpdateEnemyAltarHp(int value, int maxValue);

		void UpdateAllyAltarHp(int value, int maxValue);
	}
	public interface IBattleWindowAsset
	{
		Sprite FireTexture { get; }

		Sprite FrostTexture { get; }

		Sprite LightningTexture { get; }

		Sprite PoisonTexture { get; }

		Sprite GroundTexture { get; }

		Sprite ElementShieldTexture { get; }
	}
	public interface IRectTransformArray
	{
		IReadOnlyList<RectTransform> RectTransforms { get; }
	}
	public interface ITowerBattleBarUI
	{
		void SetTowerPanel(int currentFloor, int nextFloor, int unitsCount);

		void OnCardDestroyed();
	}
	public interface ITowerBattleCheckpointUI
	{
		bool IsOpen { get; }

		void Show(IReadOnlyList<IDeckCard> lootCards);
	}
	public interface ICardInfoPopUp
	{
		IDeckCard DeckCard { get; }

		CardInfoViewMode ViewMode { get; }
	}
}
namespace BlackDeck.UI
{
	public enum CardDisabledState
	{
		None,
		Simple,
		InUse,
		NotAllowed,
		InSparringPit,
		MaxLvl,
		InFavorites,
		GuildBossAlreadyAttacked,
		GuildWarAlreadyAttacked,
		GodsNotCollected,
		OtherFaction
	}
	public interface IBaseElement : ICreatable
	{
		RectTransform Rect { get; }

		new string ToString();

		void SetName(string value);

		void ResetElement();
	}
	public interface IWidget
	{
		RectTransform RectTransform { get; }

		bool Visible { get; }

		void Show();

		void Hide();
	}
	public enum CardInfoViewMode
	{
		None,
		SimpleHideArtifacts,
		Simple,
		Codex,
		Upgrade,
		SimpleShowArtifacts,
		FragmentSummon,
		FragmentTransition,
		BattleShowArtifacts,
		BattleHideArtifacts,
		Gods,
		GodsNoButtons
	}
	public enum FlyPrefab
	{
		None,
		Gem,
		Coin,
		Stamina,
		StaminaArena,
		AdTicket,
		Essence,
		ClassPoint,
		CardLevelPoint,
		FoodR3,
		FoodR4,
		FoodR5
	}
	public interface IUI : IModule
	{
		Camera GetCamera { get; }

		bool PlayAnimations { get; set; }

		int InQueueCount { get; }

		IBaseWindow PreLastOpenedWindow { get; }

		IReadOnlyList<IBaseWindow> OpenedWindows { get; }

		bool IsHoldCheckClosePrevious { get; set; }

		bool IsEnabledAntiTapPanel { get; }

		bool IsPreloaderShowed { get; }

		event Action UpdateUI;

		event Action UpdateFrame;

		event Action LateUpdateFrame;

		event Action UpdateCamera;

		event Action UpdateCards;

		event Action UpdateItems;

		event Action UpdateResources;

		event Action ScreenClick;

		event Action<IBaseWindow> OnOpenWindow;

		event Action<IBaseWindow> OnAfterCloseWindow;

		void BlockButtons();

		bool IsButtonsLocked();

		void CardsUpdate();

		void ItemsUpdate();

		void ResourcesUpdate();

		void TimerAction(Action action, float time, bool realTime = false);

		void SetCanvasCamera(Canvas canvas);

		IBaseWindow OpenWindow(string poolTag, WindowData data = null, int order = 99, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately, bool noUseTimeScale = false, bool resetQueue = false);

		T OpenWindow<T>(string poolTag, WindowData data = null, int order = 99, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately, bool noUseTimeScale = false, bool resetQueue = false) where T : IBaseWindow;

		void CloseWindow<T>(bool animated = true) where T : IBaseWindow;

		T ChangeGuildState<T, T2>(string poolTag, WindowData data = null, int order = 99, ConfigEnums.WindowOpenWhen condition = ConfigEnums.WindowOpenWhen.Immediately, bool noUseTimeScale = false) where T : IBaseWindow where T2 : IBaseWindow;

		UniTask WaitForCloseWindow<T>(CancellationToken token) where T : IBaseWindow;

		UniTask WaitForSingeWindow<T>(CancellationToken token) where T : IBaseWindow;

		UniTask LoadScene(string sceneName);

		T GetWindow<T>() where T : IBaseWindow;

		T GetWindowFullSreeen<T>() where T : IBaseWindow;

		void RiseWindow(IBaseWindow window);

		IBaseWindow GetWindowUnderTarget(IBaseWindow window);

		bool IsOpenWindow<T>() where T : IBaseWindow;

		bool IsVisibleWindow<T>() where T : IBaseWindow;

		void AddWindow(IBaseWindow window);

		void RemoveWindow(IBaseWindow window);

		void CloseWindowsExcept(Type[] windows);

		void CloseWindowsExcept(Func<IBaseWindow, bool> conditionFunc);

		void CloseWindowsDuplicate<T>();

		void CloseAllWindows();

		void ResetQueue();

		void EnableAntiTapPanel();

		void DisableAntiTapPanel(bool force = false);

		void TrashUpdateOrders();

		void ShowPreloader(bool animated = true);

		void ShowPreloaderWithText(string text, bool animated = true);

		void HidePreloader(bool animated = true, bool force = false);

		void ShowErrorPanel(string text, bool localize, Action onClose = null, float size = 600f, bool animated = true);

		void ShowLoadPanel(Func<IBaseWindow> message, bool animated = true, bool showLoadingBar = false, bool isCloseWindow = false);

		void ShowLoadingError(bool isMigrationNotSupport);

		bool IsNeedLoadPanel(IBaseWindow window);

		void AddNeedLoadPanel(IBaseWindow window);

		bool RemoveNeedLoadPanel(IBaseWindow window);

		void ClearAllNeedsLoadPanel();

		void HideLoadPanel(bool isDelay = true, float delay = 0.25f, bool animated = true);

		void ShowNoCardSpacePopup();

		void ShowInfoWindow(RectTransform mainRect, string label, string body = "", bool localize = true);

		void ShowNextInInfo(RectTransform mainRect, string label, TimeSpan timer);

		void TransitionTooltips(ConfigEnums.ResourceType? resourceType, IConfigCard cardConfig = null, string shopCategory = null);

		void TransitionTooltipForSoftCurrency(string softCurrency);

		void TransitionTooltipForSoftCurrency(string softCurrency, string labelText, string infoText);

		void TransitionTooltips(MissionTrigger? missionTrigger);

		void TransitionTooltips(MissionTrigger? missionTrigger, string infoText);

		void TransitionTooltips(string places, string infoText);

		void TransitionTooltips(string places, string labelText, string infoText, UnityAction infoCallback);

		void TransitionTooltipsEquip(string setId);

		void TransitionTooltipsFragmentSummon(IConfigCard cardConfig, string places, bool isEmptyState = false);

		void TransitionTooltipsFuse(IConfigCard cardConfig, string places);

		void ShowAccountSelectionWindow(ConfigEnums.LoginSourceType type, (IAuthProvider, NetworkContext) current, (IAuthProvider, NetworkContext) alternative);

		void SpawnFly(int count, Vector3 startPosition, FlyPrefab flyPrefab, float flyTimedMult = 1f);

		void ShowFatalBundleError();

		void ShowFatalError(IError error = null);

		void ShowStageServerNotAvailable();

		void ShowInitializationIAPError(string error);

		void ShowBanned();
	}
	public class WindowData
	{
		public WindowData()
		{
			throw null;
		}
	}
	public interface IBaseWindow : IPoolElement, ICleanNameProvider
	{
		ConfigEnums.WindowType WindowType { get; }

		TimeSpan WindowLiveTime { get; }

		bool Visible { get; }

		void Show(bool animated = true, bool noUseTimeScale = false);

		void AddData(WindowData data);

		void Hide(bool animated = true);

		void FastHide();

		void OnBack();

		void OnVisible();

		void SetOrderCanvases(int order);

		void EnableCanvases();

		void DisableCanvases();

		void SetParent(Transform parent, bool worldPositionStays = false);

		void SetAsLastSibling();
	}
	public interface IGuildWindow
	{
	}
	public interface IGuildWarPreBattleWindow
	{
		bool IsMatchingChampion(string championId, int position);

		void UpdateEnemyDeck(NetworkGuildWarChampion championDefender);
	}
	public interface ISubWindow
	{
	}
	public enum TopBarItem
	{
		RankBar,
		StaminaBar,
		StaminaBarPVP,
		ArenaRefill,
		CoinBar,
		GemBar,
		GemBarNoButton,
		SkipTicket,
		ArenaBronzeMedal,
		ArenaSilverMedal,
		ArenaGoldMedal,
		XPBrew,
		FoodR1,
		FoodR2,
		FoodR3,
		FoodR4,
		FoodR5,
		RareSkillTome,
		EpicSkillTome,
		LegendarySkillTome,
		Essence,
		AdSkipTicketsBar,
		GuildCoin,
		GuildBossEnergy,
		CardShard,
		GuildWarEnergy,
		GuildWarGodSummon,
		GodsXP,
		AltarsXP,
		ClassPoint,
		CardLevelPoint,
		StarDust,
		SunShard,
		DungeonsAllEnergy,
		DungeonsFactionEnergy
	}
	public interface ITopPanel
	{
	}
	public interface ITopPanelWindow
	{
		ITopPanel TopPanel { get; }
	}
}
namespace BlackDeck.Sound
{
	public class HapticCollection : ScriptableObject
	{
		public HapticConfig UnitClick;

		public HapticConfig UnitInfo;

		public HapticConfig StartMove;

		public HapticConfig EnemyLeaderDeath;

		public HapticConfig EnemyAttack;

		public HapticConfig FoilLevelUp;

		public HapticConfig GodLevelUp;

		public HapticConfig CardLevelCapUp;

		public HapticCollection()
		{
			throw null;
		}
	}
	public class HapticConfig : ScriptableObject
	{
		public HapticConfig()
		{
			throw null;
		}
	}
}
namespace BlackDeck.Network
{
	public class NetworkError : IError
	{
		private readonly string userReadableMessageKey;

		protected const string EMPTY_DESCRIPTION = "";

		public string UserReadableMessage
		{
			get
			{
				throw null;
			}
		}

		public string Message
		{
			get
			{
				throw null;
			}
		}

		public string Description
		{
			get
			{
				throw null;
			}
		}

		public override string ToString()
		{
			throw null;
		}

		protected NetworkError(string message, string description, string userReadableMessageKey = null)
		{
			throw null;
		}

		public static NetworkError ConstructFrom(string message, string description)
		{
			throw null;
		}

		public static NetworkError ConstructFrom(string message, string description, bool isFatal)
		{
			throw null;
		}

		public static NetworkError ConstructFrom(Exception e, string addDescription = "", ISession session = null)
		{
			throw null;
		}

		public static NetworkError HttpCodeToError(int httpCode, int grpcStatusCode, string addDescription, ISession session = null)
		{
			throw null;
		}

		public static NetworkError ConstructFrom(NetworkCode networkCode, string description = "")
		{
			throw null;
		}
	}
	public class NotFatalError : NetworkError
	{
		public NotFatalError(string description)
		{
			throw null;
		}
	}
	public class Cancel : NetworkError
	{
		public Cancel(string message, string description)
		{
			throw null;
		}
	}
	public class WrongSessionId : NetworkError
	{
		public WrongSessionId(string description)
		{
			throw null;
		}
	}
	public class WrongBundle : NetworkError
	{
		public WrongBundle(string description)
		{
			throw null;
		}
	}
	public class AccountBanned : NetworkError
	{
		public AccountBanned(string description)
		{
			throw null;
		}
	}
	public class AccountAlreadyLinked : NotFatalError
	{
		public AccountAlreadyLinked(string description)
		{
			throw null;
		}
	}
	public class PurchaseValidationFailed : NetworkError
	{
		public PurchaseValidationFailed(string description)
		{
			throw null;
		}
	}
	public class PurchaseValidationSeenBefore : NotFatalError
	{
		public PurchaseValidationSeenBefore(string description)
		{
			throw null;
		}
	}
	public class UserAlreadyInGuild : NotFatalError
	{
		public UserAlreadyInGuild(string description)
		{
			throw null;
		}
	}
	public class HasNoGuild : NotFatalError
	{
		public HasNoGuild(string description)
		{
			throw null;
		}
	}
	public class GuildMessageNotFound : NotFatalError
	{
		public GuildMessageNotFound(string description)
		{
			throw null;
		}
	}
	public class UserHasNoGuild : NotFatalError
	{
		public UserHasNoGuild(string description)
		{
			throw null;
		}
	}
	public class GuildIsNotExist : NotFatalError
	{
		public GuildIsNotExist(string description)
		{
			throw null;
		}
	}
	public class UserRankToLower : NotFatalError
	{
		public UserRankToLower(string description)
		{
			throw null;
		}
	}
	public class GuildIsFull : NotFatalError
	{
		public GuildIsFull(string description)
		{
			throw null;
		}
	}
	public class UserHasPendingGuildOperation : NotFatalError
	{
		public UserHasPendingGuildOperation(string description)
		{
			throw null;
		}
	}
	public class GuildHasPendingOperation : NotFatalError
	{
		public GuildHasPendingOperation(string description)
		{
			throw null;
		}
	}
	public class FragmentHelpNotExist : NotFatalError
	{
		public FragmentHelpNotExist(string description)
		{
			throw null;
		}
	}
	public class ClientExceptionInNetworkRequest : NetworkError
	{
		public Exception Exception
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public ClientExceptionInNetworkRequest(Exception ex, string addDescription)
		{
			throw null;
		}
	}
	public class PermissionDeniedError : NetworkError
	{
		public int GrpcStatusCode
		{
			get
			{
				throw null;
			}
		}

		public PermissionDeniedError(string description, int grpcStatusCode)
		{
			throw null;
		}
	}
	public class BadRequest : NetworkError
	{
		public int GrpcStatusCode
		{
			get
			{
				throw null;
			}
		}

		public BadRequest(string description, int grpcStatusCode)
		{
			throw null;
		}
	}
	public class BadInternet : NetworkError
	{
		public BadInternet(string description)
		{
			throw null;
		}
	}
	public class ServerUnresponsive : NetworkError
	{
		public ServerUnresponsive(string description)
		{
			throw null;
		}
	}
	public class ServerRestart : NetworkError
	{
		public ServerRestart(string description)
		{
			throw null;
		}
	}
	public class GuildUserNotChampion : NotFatalError
	{
		public GuildUserNotChampion(string description)
		{
			throw null;
		}
	}
	public class GuildBattleAlreadyStarted : NotFatalError
	{
		public GuildBattleAlreadyStarted(string description)
		{
			throw null;
		}
	}
	public class GuildWarNotFound : NotFatalError
	{
		public GuildWarNotFound(string description)
		{
			throw null;
		}
	}
	public class GuildUnableSetChampion : NotFatalError
	{
		public GuildUnableSetChampion(string description)
		{
			throw null;
		}
	}
	public class GuildUnableSetChampionPosition : NotFatalError
	{
		public GuildUnableSetChampionPosition(string description)
		{
			throw null;
		}
	}
	public class GuildFreePointsAlreadyCollect : NotFatalError
	{
		public GuildFreePointsAlreadyCollect(string description)
		{
			throw null;
		}
	}
	public class MaxBattleCountReached : NotFatalError
	{
		public MaxBattleCountReached(string description)
		{
			throw null;
		}
	}
	public abstract class NetworkRequestBase2<TResult> : INetworkRequest where TResult : INetworkResult
	{
		protected const int AttemptDelay = 500;

		protected const int DelayCap = 20000;

		public int Attempts
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public TResult Result
		{
			get
			{
				throw null;
			}
			protected set
			{
				throw null;
			}
		}

		public IError Error
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		INetworkResult INetworkRequest.Result
		{
			get
			{
				throw null;
			}
		}

		public bool IsOk
		{
			get
			{
				throw null;
			}
		}

		public abstract string AnalyticsName { get; }

		public virtual bool IsCheck
		{
			get
			{
				throw null;
			}
		}

		public Func<NetworkEventType> ErrorReactionStrategy
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public NetworkEventType WhatToDoWithError()
		{
			throw null;
		}

		protected NetworkRequestBase2()
		{
			throw null;
		}

		public abstract UniTask Send(CancellationToken token);

		public static NetworkEventType BasicReaction(INetworkRequest request)
		{
			throw null;
		}

		private NetworkEventType <.ctor>b__27_0()
		{
			throw null;
		}
	}
	[Serializable]
	public abstract class NetworkBackendResult : INetworkResult
	{
		public string Key;

		private string CodeAsString;

		public string ErrorDescription;

		public long TimeClient;

		public long TimeServer;

		public string ServerVersion;

		public NetworkCode Code
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public bool IsOk
		{
			get
			{
				throw null;
			}
		}

		internal void OnDeserializingMethod(StreamingContext context)
		{
			throw null;
		}

		internal void OnSerializingMethod(StreamingContext context)
		{
			throw null;
		}

		protected NetworkBackendResult()
		{
			throw null;
		}
	}
	[Serializable]
	internal sealed class NetworkResultRpc : NetworkBackendResult
	{
		public NetworkResultRpc()
		{
			throw null;
		}
	}
}
namespace BlackDeck.Tutorial
{
	public class DataRequestTutorialCheatComplete : BaseRequest<DataRequestTutorialCheatComplete, DataResultTutorialCheatComplete>
	{
		public List<string> CompleteTutorials;

		public List<string> UnCompleteTutorials;

		public DataRequestTutorialCheatComplete()
		{
			throw null;
		}
	}
	public sealed class DataResultTutorialCheatComplete : BaseResult
	{
		public DataResultTutorialCheatComplete()
		{
			throw null;
		}
	}
	public sealed class DataRequestTutorialSet : BaseRequest<DataRequestTutorialSet, DataResultTutorialSet>
	{
		public Dictionary<string, bool> Values;

		public DataRequestTutorialSet()
		{
			throw null;
		}
	}
	public sealed class DataResultTutorialSet : BaseResult
	{
		public DataResultTutorialSet()
		{
			throw null;
		}
	}
}
namespace BlackDeck.Data
{
	public interface IDataAnalytics
	{
		void LogWaringWithDescription(string message, string description, Exception exception, string[] tags);

		void LogErrorWithDescription(string message, string description, Exception exception, string[] tags);

		void LogNetworkErrorWithDescription(string message, string description, Exception exception, string[] tags);

		void LogServerScriptError(string message, string description, Exception exception, string[] tags);

		void OnLogin(ConfigEnums.LoginSourceType source, IAuthProvider provider, bool created);

		void SendBuildNumberChanged(int buildNumber, int platform);

		void SendEnvironmentChanged(int environmentIndex, string environment, int platform);

		void BattlePassStats();

		void EventPointsIncome(string eventId, int pointsCount, SourceData source);

		void ConsecutiveDays();

		void TriggerOffer(IOfferConfig config);

		void CurrentSegment(string current);

		void UserSegmentChange(IReadOnlyList<string> segments);

		void LogCardSlotPurchased(int amount);

		void BattlePassLevelUp();

		void BattlePassChestUnlock(IGameRandom random);

		void ArenaDefenseResult(IDataModelArenaLog data, string listId);

		void PitCardEquipUnequip(IDeckCard card, int slotIndex, int slotLevel, int timeToLevelUp, bool isEquip, int timeFromPrevious);

		void MailNew(IDataModelLetter mail, SourceData source);

		void AvailableMails();

		void MailClaim(IDataModelLetter mail, SourceData source);

		void MissionCompleted(IConfigMission configMission);

		void EquipmentSold(int amoutCoins, List<IDataModelEquipment> dataEquipments);

		void GodsCollectionStats();
	}
	internal class GameRandom : IGameRandom
	{
		private readonly System.Random _random;

		public float Value
		{
			get
			{
				throw null;
			}
		}

		public GameRandom()
		{
			throw null;
		}

		public GameRandom(int seed)
		{
			throw null;
		}

		public int Range(int minInclude, int maxExclude)
		{
			throw null;
		}

		public float Range(float minInclude, float maxExclude)
		{
			throw null;
		}

		public double Next()
		{
			throw null;
		}

		public int Next(int maxValue)
		{
			throw null;
		}
	}
	public static class GameRandomFactory
	{
		public static IGameRandom Create(int seed)
		{
			throw null;
		}

		public static IGameRandom Create()
		{
			throw null;
		}

		public static int GenerateRandomSeed()
		{
			throw null;
		}
	}
	internal class GameTime : IGameTime
	{
		private readonly IDataPlayer _playerData;

		public DateTime Now
		{
			get
			{
				throw null;
			}
		}

		public GameTime(IDataPlayer playerData, DateTime dateTime)
		{
			throw null;
		}

		public DateTime GetServerTime(TimeSpan withShift)
		{
			throw null;
		}

		public DateTime GetServerTime(IDataPlayer player)
		{
			throw null;
		}

		public DateTime GetUtcTime(IDataPlayer player)
		{
			throw null;
		}

		private TimeSpan GetServerCheatTimeShift(IDataPlayer player)
		{
			throw null;
		}

		public DateTime Add(TimeSpan fromDays)
		{
			throw null;
		}

		private static DateTime SafeAdd(DateTime baseTime, TimeSpan delta)
		{
			throw null;
		}
	}
	public static class GameTimeFactory
	{
		private static IDataPlayer _playerData;

		public static void Setup(IDataPlayer playerData)
		{
			throw null;
		}

		public static IGameTime Create(DateTime dateTime)
		{
			throw null;
		}
	}
	public interface IGameTime
	{
		DateTime Now { get; }

		DateTime GetServerTime(TimeSpan withShift);

		DateTime GetServerTime(IDataPlayer player);

		DateTime GetUtcTime(IDataPlayer player);

		DateTime Add(TimeSpan fromDays);
	}
	public interface IDataEventGemMineUpgraded : IDataEventBase, IEventBase
	{
		int Level { get; }
	}
	public interface IDataEventMissionsChanged : IDataEventBase, IEventBase
	{
	}
	public interface IDataEventMoneyBoxChanged : IDataEventBase, IEventBase
	{
		int Increment { get; }

		bool IsMoneyBoxOfferReady { get; }
	}
	public interface IFuseSelectCardChanged : IDataEventBase, IEventBase
	{
		string FuseId { get; }

		int SlotIndex { get; }

		string FullCardId { get; }
	}
	public sealed class DataRequestArenaCheats : BaseRequest<DataRequestArenaCheats, DataResultArenaCheats>
	{
		public int CupsDelta;

		public DataRequestArenaCheats()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaCheats : BaseResult
	{
		public bool RefreshEnemies;

		public DataResultArenaCheats()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaCheckDefense : BaseRequest<DataRequestArenaCheckDefense, DataResultArenaCheckDefense>
	{
		public DataRequestArenaCheckDefense()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaCheckDefense : BaseResult
	{
		public int NewDefenseLogCount;

		public DataResultArenaCheckDefense()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaCheckMailDefense : BaseRequest<DataRequestArenaCheckMailDefense, DataResultArenaCheckMailDefense>
	{
		public List<NetworkMail> Mails;

		public DataRequestArenaCheckMailDefense()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaCheckMailDefense : BaseResult
	{
		public List<NetworkMail> ReadMails;

		public int NewDefenseLogCount;

		public DataResultArenaCheckMailDefense()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaClearNewDefense : BaseRequest<DataRequestArenaClearNewDefense, DataResultArenaClearNewDefense>
	{
		public DataRequestArenaClearNewDefense()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaClearNewDefense : BaseResult
	{
		public DataResultArenaClearNewDefense()
		{
			throw null;
		}
	}
	public sealed class DataRequestArenaGameLoaded : BaseRequest<DataRequestArenaGameLoaded, DataResultArenaGameLoaded>
	{
		public DataRequestArenaGameLoaded()
		{
			throw null;
		}
	}
	public sealed class DataResultArenaGameLoaded : BaseResult
	{
		public bool RefreshEnemies;

		public DataResultArenaGameLoaded()
		{
			throw null;
		}
	}
	public sealed class AutoGrindingBattleRequest : BaseRequest<AutoGrindingBattleRequest, AutoGrindingBattleResult>
	{
		public ConfigEnums.GameMode GameMode;

		public int Price;

		public AutoGrindingBattleRequest()
		{
			throw null;
		}
	}
	public sealed class AutoGrindingBattleResult : BaseResult
	{
		public AutoGrindingBattleResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestSetNewFeatureState : BaseRequest<DataRequestSetNewFeatureState, DataResultSetNewFeatureState>
	{
		public ConfigEnums.LockFeature Feature;

		public bool NewState;

		public DataRequestSetNewFeatureState()
		{
			throw null;
		}

		public DataRequestSetNewFeatureState(ConfigEnums.LockFeature feature, bool newState)
		{
			throw null;
		}
	}
	public sealed class DataResultSetNewFeatureState : BaseResult
	{
		public DataResultSetNewFeatureState()
		{
			throw null;
		}
	}
	public sealed class FeatureNewWindowShownRequest : BaseRequest<FeatureNewWindowShownRequest, FeatureNewWindowShownRequestResult>
	{
		public ConfigEnums.LockFeature Feature;

		public FeatureNewWindowShownRequest()
		{
			throw null;
		}

		public FeatureNewWindowShownRequest(ConfigEnums.LockFeature feature)
		{
			throw null;
		}
	}
	public sealed class FeatureNewWindowShownRequestResult : BaseResult
	{
		public FeatureNewWindowShownRequestResult()
		{
			throw null;
		}
	}
	public class FuseAlertsShowedRequest : BaseRequest<FuseAlertsShowedRequest, FuseAlertsShowedRequestResult>
	{
		public FuseAlertsShowedRequest()
		{
			throw null;
		}
	}
	public sealed class FuseAlertsShowedRequestResult : BaseResult
	{
		public FuseAlertsShowedRequestResult()
		{
			throw null;
		}
	}
	public class FuseCardRemoveRequest : BaseRequest<FuseCardRemoveRequest, FuseCardRemoveRequestResult>
	{
		public List<string> CardIds;

		public FuseCardRemoveRequest()
		{
			throw null;
		}

		public FuseCardRemoveRequest(List<string> cardIds)
		{
			throw null;
		}
	}
	public sealed class FuseCardRemoveRequestResult : BaseResult
	{
		public FuseCardRemoveRequestResult()
		{
			throw null;
		}
	}
	public sealed class FuseCardRequest : BaseRequest<FuseCardRequest, FuseCardRequestResult>
	{
		public string FuseId;

		public FuseCardRequest()
		{
			throw null;
		}

		public FuseCardRequest(string fuseId)
		{
			throw null;
		}
	}
	public sealed class FuseCardRequestResult : BaseResult
	{
		public FuseCardRequestResult()
		{
			throw null;
		}
	}
	public class FuseSelectCardRequest : BaseRequest<FuseSelectCardRequest, SelectCardRequestResult>
	{
		public string FuseId;

		public int SlotIndex;

		public string FullCardId;

		public FuseSelectCardRequest()
		{
			throw null;
		}

		public FuseSelectCardRequest(string fuseId, int slotIndex, string fullCardId)
		{
			throw null;
		}
	}
	public sealed class SelectCardRequestResult : BaseResult
	{
		public SelectCardRequestResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestGodsSummon : BaseRequest<DataRequestGodsSummon, DataResultGodsSummon>
	{
		public int Amount;

		public ConfigEnums.ResourceType Resource;

		public int Price;

		public List<string> TopPowerIds;

		public bool IsTutorial;

		public bool IsTest;

		public override string OperationId
		{
			get
			{
				throw null;
			}
		}

		public DataRequestGodsSummon()
		{
			throw null;
		}
	}
	public sealed class DataResultGodsSummon : BaseResult
	{
		public IReadOnlyList<ISummonItem> SummonedItems;

		public DataResultGodsSummon()
		{
			throw null;
		}
	}
	public class DataRequestLuckyBoardSpin : BaseRequest<DataRequestLuckyBoardSpin, DataRequestLuckyBoardSpinResult>
	{
		public string LootPackageId
		{
			get
			{
				throw null;
			}
		}

		public int RewardIndex
		{
			get
			{
				throw null;
			}
		}

		public DataRequestLuckyBoardSpin(string lootPackageId, int rewardIndex)
		{
			throw null;
		}
	}
	public sealed class DataRequestLuckyBoardSpinResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Reward
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataRequestLuckyBoardSpinResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestMissionUpdate : BaseRequest<DataRequestMissionUpdate, DataResultMissionUpdate>
	{
		public DataRequestMissionUpdate()
		{
			throw null;
		}
	}
	public sealed class DataResultMissionUpdate : BaseResult
	{
		public DataResultMissionUpdate()
		{
			throw null;
		}
	}
	public sealed class MissionCheatCompleteRequest : BaseRequest<MissionCheatCompleteRequest, MissionCheatCompleteResult>
	{
		public string MissionId;

		public MissionCheatCompleteRequest()
		{
			throw null;
		}
	}
	public sealed class MissionCheatCompleteResult : BaseResult
	{
		public MissionCheatCompleteResult()
		{
			throw null;
		}
	}
	public sealed class MissionClaimRequest : BaseRequest<MissionClaimRequest, MissionClaimResult>
	{
		public string FirstMissionId;

		public DataTypes.MissionType FirstMissionType;

		public int FirstMissionTier;

		public IReadOnlyList<string> FirstMissionEventsId;

		public MissionTrigger FirstMissionTrigger;

		public List<string> MissionIds;

		public int CoinsFactor;

		public bool IsRewardFromAd;

		public int LootRandomSeed;

		public MissionClaimRequest()
		{
			throw null;
		}
	}
	public sealed class MissionClaimResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public MissionClaimResult()
		{
			throw null;
		}
	}
	public class ClaimActivityRewardRequest : BaseRequest<ClaimActivityRewardRequest, ClaimActivityRewardResult>
	{
		public int Index;

		public ClaimActivityRewardRequest()
		{
			throw null;
		}
	}
	public sealed class ClaimActivityRewardResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public ClaimActivityRewardResult()
		{
			throw null;
		}
	}
	public sealed class ClaimDailyRewardRequest : BaseRequest<ClaimDailyRewardRequest, ClaimDailyRewardResult>
	{
		public ClaimDailyRewardRequest()
		{
			throw null;
		}
	}
	public sealed class ClaimDailyRewardResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Rewards;

		public ClaimDailyRewardResult()
		{
			throw null;
		}
	}
	public class DataRequestUpdateShopPacks : BaseRequest<DataRequestUpdateShopPacks, DataResultUpdateShopPacks>
	{
		public DateTime Time
		{
			get
			{
				throw null;
			}
		}

		public DataRequestUpdateShopPacks(DateTime time)
		{
			throw null;
		}
	}
	public sealed class DataResultUpdateShopPacks : BaseResult
	{
		public DataResultUpdateShopPacks()
		{
			throw null;
		}
	}
	public class DisableShopAlertsRequest : BaseRequest<DisableShopAlertsRequest, DisableShopAlertsRequestResult>
	{
		public string ShopId;

		public ConfigEnums.ShopTabs TabPackId;

		public DisableShopAlertsRequest()
		{
			throw null;
		}

		public DisableShopAlertsRequest(string shopId, ConfigEnums.ShopTabs tabPackId)
		{
			throw null;
		}
	}
	public sealed class DisableShopAlertsRequestResult : BaseResult
	{
		public DisableShopAlertsRequestResult()
		{
			throw null;
		}
	}
	public class PurchaseShopRewardRequest : BaseRewardClaimRequest<PurchaseShopRewardRequest, PurchaseShopRewardRequestResult>
	{
		public bool IsAdReward;

		public int Amount;

		public string PackId;

		public NetworkInventoryItem NetworkInventoryItem
		{
			get
			{
				throw null;
			}
		}

		public PurchaseShopRewardRequest(SourceData source, NetworkInventoryItem networkInventoryItem = null)
		{
			throw null;
		}
	}
	public sealed class PurchaseShopRewardRequestResult : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Reward;

		public PurchaseShopRewardRequestResult()
		{
			throw null;
		}
	}
	public sealed class SummonCardRequest : BaseRequest<SummonCardRequest, SummonCardResult>
	{
		public string SummonType;

		public int Amount;

		public bool IsChipsAndGems;

		public bool IsRewardAd;

		public string EventId;

		public string TutorialStageId;

		public override string OperationId
		{
			get
			{
				throw null;
			}
		}

		public SummonCardRequest()
		{
			throw null;
		}
	}
	public sealed class SummonCardResult : BaseResult
	{
		public IReadOnlyList<SummonCardItem> SummonedItems
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<string, int> SummonIndexHistory
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public SummonCardResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestTempleRaidingDestroyCell : BaseRequest<DataRequestTempleRaidingDestroyCell, DataResultTempleRaidingDestroyCell>
	{
		public string EventId;

		public int Stage;

		public Vector2Int Position;

		public bool IsGenerateRandomLoot;

		public bool IsContainItem;

		public IEnumerable<RectInt> Items;

		public int UnlockedStones;

		public DataRequestTempleRaidingDestroyCell()
		{
			throw null;
		}

		public DataRequestTempleRaidingDestroyCell(string eventId, int stage, Vector2Int position, bool isContainItem, IEnumerable<RectInt> items, int unlockedStones)
		{
			throw null;
		}
	}
	public sealed class DataResultTempleRaidingDestroyCell : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Loot
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataResultTempleRaidingDestroyCell()
		{
			throw null;
		}
	}
	public sealed class DataRequestTempleRaidingInitState : BaseRequest<DataRequestTempleRaidingInitState, DataResultTempleRaidingInitState>
	{
		public string LiveOpsId;

		public int Level;

		public Vector2Int[] Items;

		public string LootPackage;

		public IEnumerable<RectInt> PreviousItemsField;

		public DataRequestTempleRaidingInitState()
		{
			throw null;
		}

		public DataRequestTempleRaidingInitState(string liveOpsId, int level, Vector2Int[] items, string lootPackage, IEnumerable<RectInt> previousItemsField)
		{
			throw null;
		}
	}
	public sealed class DataResultTempleRaidingInitState : BaseResult
	{
		public IReadOnlyList<IDataModelItem> Loot
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public DataResultTempleRaidingInitState()
		{
			throw null;
		}
	}
	public class DataRequestTempleRaidingReshuffle : BaseRequest<DataRequestTempleRaidingReshuffle, DataResultTempleRaidingReshuffle>
	{
		public Vector2Int[] Items;

		public Vector2Int FieldSize;

		public DataRequestTempleRaidingReshuffle()
		{
			throw null;
		}

		public DataRequestTempleRaidingReshuffle(Vector2Int fieldSize, Vector2Int[] items)
		{
			throw null;
		}
	}
	public sealed class DataResultTempleRaidingReshuffle : BaseResult
	{
		public DataResultTempleRaidingReshuffle()
		{
			throw null;
		}
	}
	public class DataRequestSetTimer : BaseRequest<DataRequestSetTimer, DataResultSetTimer>
	{
		public TimersType TimersType
		{
			get
			{
				throw null;
			}
		}

		public DateTime Value
		{
			get
			{
				throw null;
			}
		}

		public DataRequestSetTimer(TimersType timersType, DateTime value)
		{
			throw null;
		}
	}
	public sealed class DataResultSetTimer : BaseResult
	{
		public DataResultSetTimer()
		{
			throw null;
		}
	}
	public class DataRequestUpdateCircleTimer : BaseRequest<DataRequestUpdateCircleTimer, DataResultUpdateCircleTimer>
	{
		public TimersType TimersType
		{
			get
			{
				throw null;
			}
		}

		public DateTime ServerTime
		{
			get
			{
				throw null;
			}
		}

		public DataRequestUpdateCircleTimer(TimersType timersType, DateTime serverTime)
		{
			throw null;
		}
	}
	public sealed class DataResultUpdateCircleTimer : BaseResult
	{
		public DataResultUpdateCircleTimer()
		{
			throw null;
		}
	}
	public struct UpdateResourceTimerRequestData
	{
		public DateTime timerValue;

		public ConfigEnums.ResourceType resourceType;

		public int addValue;
	}
	public class DataRequestUpdateResourceTimer : BaseRequest<DataRequestUpdateResourceTimer, DataResultUpdateResourceTimer>
	{
		public ICollection<UpdateResourceTimerRequestData> UpdateData
		{
			get
			{
				throw null;
			}
		}

		public DataRequestUpdateResourceTimer(ICollection<UpdateResourceTimerRequestData> updateData)
		{
			throw null;
		}
	}
	public sealed class DataResultUpdateResourceTimer : BaseResult
	{
		public DataResultUpdateResourceTimer()
		{
			throw null;
		}
	}
	public class UpdateServerCheatTimeShiftRequest : BaseRequest<UpdateServerCheatTimeShiftRequest, UpdateServerCheatTimeShiftResult>
	{
		public TimeSpan TimeShift;

		public UpdateServerCheatTimeShiftRequest()
		{
			throw null;
		}
	}
	public sealed class UpdateServerCheatTimeShiftResult : BaseResult
	{
		public UpdateServerCheatTimeShiftResult()
		{
			throw null;
		}
	}
	public sealed class DataRequestSetUnlockFeatureState : BaseRequest<DataRequestSetUnlockFeatureState, DataResultSetUnlockFeatureState>
	{
		public ConfigEnums.UnlockFeature Feature;

		public bool IsUnlocked;

		public DataRequestSetUnlockFeatureState()
		{
			throw null;
		}

		public DataRequestSetUnlockFeatureState(ConfigEnums.UnlockFeature feature, bool isUnlocked)
		{
			throw null;
		}
	}
	public sealed class DataResultSetUnlockFeatureState : BaseResult
	{
		public DataResultSetUnlockFeatureState()
		{
			throw null;
		}
	}
	public sealed class DataRequestWheelOfFortuneSpin : BaseRequest<DataRequestWheelOfFortuneSpin, WheelOfFortuneSpinResult>
	{
		public bool IsGoldSpin;

		public DataRequestWheelOfFortuneSpin()
		{
			throw null;
		}

		public DataRequestWheelOfFortuneSpin(bool isGoldSpin)
		{
			throw null;
		}
	}
	public sealed class WheelOfFortuneSpinResult : BaseResult
	{
		public int RewardId
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataModelItem> Reward
		{
			get
			{
				throw null;
			}
			set
			{
				throw null;
			}
		}

		public WheelOfFortuneSpinResult()
		{
			throw null;
		}
	}
}
namespace BlackDeck.Analytics
{
	public interface IAnalytics : IModuleInitialize, IModule, IModuleDestroy, IDataAnalytics
	{
		bool Initialized { get; }

		int CountUsualSteps { get; }

		int CountStepsAutoPlay { get; }

		void SetPlayerId(string playerId);

		void AutoPlayPower(bool autoPlayEnable);

		void AutoPlayMode(int speed);

		void LogStageStart(float aiLevel);

		void LogStageWin(int revivesCount, float aiLevel, int stars);

		void LogStageExit(int revivesCount, float aiLevel, string exitReason);

		void ArenaStart(string listId, bool isEnemyTurn = false);

		void ArenaExit(string exitReason, string listId, bool isEnemyTurn = false, int cupsDelta = 0);

		void ArenaWin(string listId, bool isEnemyTurn = false, int cupsDelta = 0);

		void LogUITap(string ui);

		void ShowScreen(ICleanNameProvider window, IReadOnlyList<ICleanNameProvider> openedWindows);

		void ShowPopup(string type, Dictionary<string, object> data);

		void LogCardEvolved(IDeckCard card);

		void LogCardLevelUp(IDeckCard card, string source);

		void LogCardSacrificed(IDeckCard card, string target);

		void SkipBattle(int count);

		void ClaimReward(int id, string type);

		void LeagueChanged();

		void PitLevelUpAvailable(IDeckCard card, int expDiff, int currentExp, int slotIndex, int slotLevel, int timeToLevelUp);

		void PitSlotUpgrade(int slotId, int level);

		void MarketSlotUnlock(int number);

		void MarketPurchase(ConfigEnums.ResourceType spendResource, int spendAmount, IDataModelItem buyItems);

		void MarketRefresh(int secTimer, bool isBuy);

		void GemMineUpgrade(int level);

		void DailyRewardClaimed(int day);

		void LogMissinSkip(string missionName, int difficulty);

		void OnLogout(ConfigEnums.LoginSourceType source, IAuthProvider provider);

		void PopupAttackTypes(bool isBattle);

		void PopupUnequip(bool isSolo);

		void PopupSacrificeUnequip();

		void PopupChapter();

		void InitiatePayment(decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string placement, string storeId = null);

		void RealPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null);

		void ValidatePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null);

		void ApplyPaymentItems(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null);

		void ConsumePayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, IapTransaction? transaction, string storeId = null);

		void FailedPayment(string paymentId, decimal inAppPrice, string inAppName, string inAppCurrencyISOCode, string offerId, string error, string message = null, string storeId = null);

		void RankUp(int level);

		void TutorialStart();

		void TutorialCompleteMain();

		void TutorialStartStage(int stage, string tutorialId);

		void TutorialCompleteStage(int stage, string tutorialId);

		void TutorialStartStep(int stage, int step, string tutorialId);

		void TutorialCompleteStep(int stage, int step, string tutorialId);

		void TutorialStep(int state, string tutorialId);

		void ShopPackPurchase(IDataEventShopPackPurchase dataEvent);

		void CardMissed(List<IDataModelItem> lostCards);

		void EventStart(string eventName, float aiLevel, double levelShift);

		void EventWin(string eventName, float aiLevel, double levelShift);

		void EventExit(string eventName, float aiLevel, double levelShift, string exitReason);

		void HeroSuicide(int playerTurns, int autoPlayTurns, BigNumber deckPower, BigNumber deckPowerEnemy, int duration);

		void AvatarChangeTap(int oldAvatarIndex, int newAvatarIndex);

		void TapUI(string name);

		void SummonmenuTap(string summonId);

		void SummonSkipTap(int shown, int skipped);

		void Summon(string summonType, int summonCounter, IReadOnlyDictionary<string, int> summonIndexHistory, IReadOnlyList<ISummonItem> summonedItems, string error);

		void BundlesRequested();

		void BundlesDownloaded(int group, string bundle);

		void SettingsTapCustomEvent();

		void SettingsSoundsCustomEvent(bool isEnable);

		void SettingsMusicCustomEvent(bool isEnable);

		void SettingsHapticCustomEvent(bool isEnable);

		void SettingsNotificationCustomEvent(bool isEnable);

		void GemsPurchase(int priceInGems, string packId);

		void XpBoostTurn(bool isEnable);

		void GenerageGameHash();

		void Fusion(IDataFuseEvent dataFuseEvent);

		void EquipmentDrop(IDataModelEquipment equipEquipment, SourceData source);

		void Click(string name);

		void SendBattleLog(ConfigEnums.GameMode mode, string placeId, string levelId, BattleResult battleResult, Dictionary<string, object> battleLog);

		void SendBattleInfo(Dictionary<string, object> battleInfo);

		void ClaimMissionReward(IConfigMission configMission, IReadOnlyList<IDataModelItem> loot, bool isRewardFromAd);

		bool ProcessDataLogicAnalytics(List<IDataAnalyticsEventCustom> events);

		void ClaimActivityReward(int index);

		void GoldenPassActivation();

		void GoldenPassCheck(bool isSubscribed, bool isExpired, bool isCancelled, bool isFreeTrial, bool isAutoRenewing);

		void SkipBattleStart(int countFights, bool continueMaxLvl, bool continueLose, bool useGems, IReadOnlyList<int> ranks);

		void SkipBattleEnd(int countFights, int factFights, int staminaUsed);

		void ScreenClose(ICleanNameProvider window, int windowLiveTimeSeconds);

		void OnScreenClosed(IReadOnlyList<ICleanNameProvider> openedWindows);

		void ArenaRefresh(int isAutoRefresh, int league, IReadOnlyList<IDataModelArenaPlayer> enemies, string listId, string refreshType);

		void UpgradeFactionStrength(int level, ConfigEnums.FractionType fractionType);

		void LogErrorSayKitValidate(InAppError error);

		void LiveopsEnd(List<ISummonLiveOpsAnalytics> analyticsList);

		void EquipmentOfferPick(ConfigEnums.FractionType fractionType, EquipmentAttributeType attributeType);

		void ShardsIncome(IFragmentSummonLoot loot, SourceData source);

		void MailRead(IDataModelLetter mail, SourceData source);

		void LiveOpsGetPoints(int count, string id);

		void LiveOpsNewTier(int tier, string id);

		void LiveOpsGetLoot(string id, int tier, List<IDataModelItem> loot);

		void RateUsShow();

		void PopUpAction(ICleanNameProvider window, string popUpAction);

		void PopUpAction(string windowName, string popUpAction);

		void PopUpAction(string windowName, KeyValuePair<string, string> arg);

		void CheatDetected(AntiCheatState antiCheatState, string reason);

		void TrackLoaded();

		void MinigameUnlocked();

		void TapOnMinigame();

		void MinigameStart(MiniGameMode mode);

		void MinigameWin(IMinigameLogs minigameLogs);

		void MinigameFail(IMinigameLogs minigameLogs);

		void MinigameFailTap(bool isReplay);

		void MinigameExit(IMinigameLogs minigameLogs);

		void EventWindowOpen(string eventId, ConfigEnums.LiveOpsEventType eventType);

		void EventsStatusInfo(string eventId);

		void EventsTap();

		void EventParticipationWarning(string eventId, LiveOpsLockStatus lockStatus);

		void LeaderboardRefresh(string eventId, int position);

		void ClaimTournamentReward(string eventId, IReadOnlyList<IDataModelItem> loot);

		void TournamentFinished(string eventId, int position, int points);

		void AutoEquipDeck(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter);

		void UndoAutoEquipDeck(string deckId, ConfigEnums.DeckType deckType, IReadOnlyList<IDeckCard> cardsBefore, IReadOnlyList<IDeckCard> cardsAfter);

		void AutoEquipCard(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource);

		void UndoAutoEquip(IDeckCard card, double powerBefore, ConfigEnums.EquipUnEquipEquipmentEventSource eventSource);

		void InterstitialOffer(string place);

		void ClaimRewardedVideoLoot(IReadOnlyList<IDataModelItem> rewards, string lootTag);

		void ClaimRewardedVideoStamina(int refillAmount);

		void RewardedVideoAvailableBattleFinished(string placement, string lootTag);

		void RewardedVideoAvailablePreBattle();

		void RewardedVideoAvailableSummon(bool isResultSummon);

		void RewardedVideoAvailebleClaimQuestLoot();

		void RewardedVideoAvailableRedeal();

		void RewardedVideoAvailable(string placement);

		void CollectionLimitReached(bool isOverflowUnitsSlots, bool isOverflowHeroSlots);

		void ClaimArenaDailyMilestoneReward(int lostBattles, int milestoneTire, bool isAutoCollect);

		void TimerAcceleration(IDataEventTimeReduced data);

		void TapOnButton(ICleanNameProvider window, string buttonName);

		void TapOnButton(string screenId, string buttonName);

		void LogConfigUpdate(bool isReady, int configIDFrom, int configIDTo);

		void SetCustomValue(string key, string value);

		void PlayerNameChanged(string oldName, string newName);

		void LanguageChanged(string oldLanguage, string newLanguage);

		void DeviceIdSwap(string deviceIdInUse, string realDeviceId);

		void LinkDeviceId(string userId, string authToken, string deviceId, bool linkResult);

		void CardFoil(IDataModelCard cardModel, bool isMigration, string source, int foilCardsCount);

		void ArenaSeasonComplete(DataTypes.Leagues oldLeague, DataTypes.Leagues newLeague, int oldCups, int newCups, bool isChest, string leagueSeasonChestId, int position);

		void ArenaSeasonStarted(DataTypes.Leagues league, int cups, string leagueSeasonChestId);

		void ArenaChestClaim(DataTypes.Leagues league, IReadOnlyList<IDataModelItem> loot, bool isAutoClaim, int crystalLeagueRewardPosition);

		ITransactionTracer StartTrackingExecutionTime(string stepName);

		void TrackExecutionTime(string stepName, float stepDuration);

		void LogPushNotificationReceived(string data);

		void LogPushNotificationSend(string data);

		void LogPushNotificationOpen(string data);

		void RewardedVideoSkip(string placement);

		void BattleChangedXpCard(IDeckCard card, string source, int gainedCardExp, bool isBattleWin);

		void BrewChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<ConfigEnums.ResourceType, (int, int)> resourceSpendDict);

		void CardChangedXpCard(IDeckCard card, int gainedCardExp, IReadOnlyDictionary<IDeckCard, int> cardSpendDict);

		void PitChangedXpCard(IDeckCard card, int gainedCardExp, int slotIndex, int slotLevel, int timeToLevelUp, int timeFromPrevious, bool isLevelUp);

		void GuildCreate(NetworkGuildInfo guildInfo);

		void GuildStats(NetworkGuildInfo guildInfo, GuildChangeStatsType guildChangeType, string exceptUser = null);

		void GuildChange(NetworkGuildInfo guildInfo, string name, string description, string avatarUrl, bool isOpen, int minRank, string language, bool isDescriptionChanged, bool isIconChanged, bool isIntroTypeChanged, bool isLanguageChanged, bool isMinRankChanged, bool isNameChanged);

		void GuildSearch(string inputText, int introType, string language, bool isUseFilters, IReadOnlyList<NetworkGuildInfo> guilds);

		void GuildChangeRoleType(NetworkGuildInfo guildInfo, string userId, GuildRole roleOld, GuildRole roleNew);

		void GuildJoin(NetworkGuildInfo guildInfo, GuildJoinType guildJoinType);

		void GuildLeave(NetworkGuildInfo guildInfo, GuildRole role);

		void GuildKick(NetworkGuildInfo guildInfo, string userId);

		void GuildRequestJoin(NetworkGuildInfo guildInfo);

		void GuildRequestJoinReply(NetworkGuildInfo guildInfo, bool isReject);

		void GuildFragmentsHelpRequest(NetworkGuildInfo guildInfo, int requestFragmentsCount, string messageId, string cardId);

		void GuildFragmentsHelpRequestDonate(NetworkGuildInfo guildInfo, int sendCount, int leftCount, string messageId, string cardId);

		void GuildMessage(NetworkGuildInfo guildInfo, int sentMessagesCount);

		void GuildUpdateAnnouncement(NetworkGuildInfo guildInfo);

		void GuildXpIncome(NetworkGuildInfo guildInfo, int addExp, SourceData source);

		void GuildLevelUp(NetworkGuildInfo guildInfo);

		void ClaimGuildQuestReward(string questId, IReadOnlyList<IDataModelItem> rewards);

		void GuildShopRefresh(GuildShopChangedType guildShopChangedType);

		void GuildShopPurchase(IDataEventGuildShopItemPurchased dataEvent);

		void ClaimGuildBossReward(IDataEventGuildBossChestClaimed dataEvent);

		void GuildBossStart(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty);

		void GuildBossWin(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage);

		void GuildBossExit(IConfigGuildBoss bossConfig, IConfigGuildBossDifficulty configGuildBossDifficulty, long damage);

		void GuildBossDifficultyUnlocked(IDataEventGuildBossDifficultyUnlocked dataEvent);

		void GuildBossChestUnlocked(IDataEventGuildBossChestUnlocked dataEvent);

		void BattleLogGuildBoss(BattleResult battleResult, Dictionary<string, object> battleLog, IConfigGuildBossDifficulty configGuildBossDifficulty);

		void GuildChangeChampionStatus(bool isActiveChampion, int championsCount, NetworkGuildWarChampion selectedChampion);

		void GuildLoseChampionStatus(NetworkGuildInfo guildInfo, GuildRole role, GuildLoseChampionStatusType reason);

		void ClaimGuildWarsReward(IDataEventGuildWarRewardClaimed eventData);

		void GuildWarsSeasonComplete();

		void GuildWarsOffenseDeck(string vsGuildId, ConfigEnums.GuildWarPosition warPosition, int slotIndex, bool isGods);

		void GuildWarsDefenseDeck(ConfigEnums.GuildWarPosition warPosition, int slotIndex, int deckIndex, bool isRemove, bool isGods);

		void GuildWarsFightStart(NetworkGuildWarChampion vsChampion, int rawPosition, double vsDeckpower, int aliveCards, bool isGods);

		void GuildWarsFightWin(NetworkGuildWarAction action, int cardsCount, double vsDeckpower, bool isGods);

		void GuildWarsFightExit(NetworkGuildWarAction action, int cardsCount, int aliveCardsCount, double vsDeckpower, bool isLeave, bool isGods);

		void GuildWarsFightEmptySlot(List<NetworkGuildWarAction> actions);

		void WheelOfFortuneSpin(IDataEventWheelOfFortuneSpin data, AnalyticsCurrency analyticsCurrency);

		void PiggyBankCompleted();

		void ClaimCodexReward(IDataAnalyticsEventCustom value, string source, string source_class);

		void RequestSend(string requestId, long time);

		void RequestComplete(string requestId, long time, bool isSuccess);

		void LuckyBoardShow(string luckyBoardGuid, string luckyBoardId);

		void LuckyBoardSpin(string luckyBoardGuid, string luckyBoardId, IReadOnlyList<IGameItemWeight> items, int rewardId, bool isFreeSpin, int counter);

		void OfferwallAction(string actionName);

		void OfferwallRevenue(int cents, string offerwallId);

		void BattlePassExpIncome(string battlePassId, int expCount, SourceData source);

		void BattlePassChestClaim(int level, IReadOnlyList<IDataModelItem> reward);

		void BattlePassTournamentWindowOpen(IDataModelLiveOps tournamentData, IConfigLiveOpsEvent tournamentConfig);

		void ProgressionOfferStats(IReadOnlyList<IDataOfferActive> offers);

		void LogSubscriptionsInfo(string activeSubscription, string[] subscriptionsNetwork, string networkError);

		void TempleRaidingUpdate(IDataEventTempleRaiding data);

		void FoilLevelPurchase(IDataEventCardFoilLevelPurchased data);

		void CardFoilUndo(IDataEventCardFoilReset data);

		void SetOverrideAnalytics(int abGroup);

		void LogAbTest(int abTest);

		void LogRemoteConfigUpdate(int updateTime, int variation);

		void LogOperation(string operationId, IReadOnlyDictionary<string, long> operationValues);

		void GodsDeckCreate(string deckId);

		void GodCardCollect(IDataEventGodsCardCollected data);

		void GodCardLevelUp(string cardName);

		void GodCardPromotion(string cardName);

		void UpgradeClassStrength(IDataEventTownHallCardClassUpgraded dataEvent);

		void UpgradeCardMaxLevel();

		void UpgradeCardClassLevel(IDataEventCardTraitify data);

		JObject GetCardStats(IDeckCard card, bool isAddSkills = false, bool isAddEquipment = false);

		void ShowAdReward(string place, bool isSuccess, float time);

		void TrophyRoadRewardStatusChanged(string trophyRoadId, IDataModelMission modelMission);

		void DeepLink(ICleanNameProvider baseWindow);

		void PurchaseTap(string productId, string offerId = null);

		void PaymentScreenOpen(string productId, string source);

		void PaymentTypeSelected(string productId, string paymentType, string source);

		void SkinObtain(IDataEventCardSkinAdded data);

		void SkinUpgrade(IDataEventCardSkinUpgraded data);

		void SkinAssign(IDataEventCardSkinAssigned data);

		void SkinReset(IDataEventCardSkinReset data);

		void SkinViewChange(IDataEventCardSkinSelected data);

		void CollectionsFetch(Dictionary<string, ulong> remote, Dictionary<string, ulong> local);

		void CollectionsSync(Dictionary<string, ulong> collection, bool isOk);
	}
	public interface IAnalyticService
	{
		bool Initialized { get; }

		int ArenaCount { get; }

		void SetPlayerId(string playerId);

		void ArenaStart();

		void CompanyStart(int stage);

		void EventStart(int number);

		void TowerStart(int startFloor);

		void CompanyComplete(int stage);

		void ArenaComplete();

		void EventComplete(int number);

		void TowerComplete(int startFloor);

		void CompanyFailed(int stage);

		void ArenaFailed();

		void EventFailed(int number);

		void TowerFailed(int startFloor);

		void TrackCustomEvent(string key, string id, Dictionary<string, object> eventData);

		void TrackCustomEvent(string key, Dictionary<string, object> eventData);

		void SetOverrideAnalytics(int ABTestsVersion);

		void TrackEvent(string eventId, string stringParam1, string stringParam2);

		void TrackSoftIncome(int amount, int total, string place);

		void TrackHardIncome(int amount, int total, string place);

		void TrackSoftOutcome(int amount, int total, string place);

		void TrackHardOutcome(int amount, int total, string place);

		void Click(string click);

		void TrackCustomEvent(string key, int param1, int param2, Dictionary<string, object> extra, Dictionary<string, object> extra2, string tag);

		void TrackCustomEvent(string key, int param1, int param2, int param3, Dictionary<string, object> extra, Dictionary<string, object> extra2, string tag);

		void TrackCustomEvent0(string key, int param1, int param2, int param3, string extra, Dictionary<string, object> extra2, string tag);

		void TrackCustomEventSimple(string key, int param1, int param2, string extra, string extra2, string tag);

		void LogStartResources(int gems, int coins);

		void TrackErrorEvent(string name, string condition, string message);

		void TrackErrorEvent(string name, string message);

		void TrackApplicationLoaded();

		void TrackRewardedOffer(string place, string extra = "");

		void TrackInterstitialOffer(string place, string extra = "");
	}
	public interface IAnalyticsWindow
	{
		IReadOnlyDictionary<string, object> ScreenShowAnalytics { get; }
	}
	public struct InAppError
	{
		public string PaymentId;

		public decimal InAppPrice;

		public string InAppName;

		public string InAppCurrencyIsoCode;

		public string Error;

		public string OfferId;

		public bool SeenBefore;
	}
}
namespace BlackDeck.TMProAddressable
{
	internal class TMProAddressable : MonoBehaviour, ITMProAddressable, IModule
	{
		[StructLayout((LayoutKind)3)]
		private struct <InitRemoteFont>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public TMProAddressable <>4__this;

			public AssetReferenceT<TMP_FontAsset> font;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <InitRemoteFontSprite>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public TMProAddressable <>4__this;

			public AssetReferenceT<TMP_SpriteAsset> fontSprite;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private TMP_Settings settings;

		private TMP_SpriteAsset _defaultSpriteAsset;

		private TMP_FontAsset _defaultFontAsset;

		private List<TMP_SpriteCharacter> _mockCharacters;

		private bool _isRemoteFontSprite;

		private AsyncOperationHandle<TMP_SpriteAsset> _spriteAssetHandle;

		private AsyncOperationHandle<TMP_FontAsset> _fontAssetHandle;

		private TMP_SpriteAsset DefaultSpriteAsset
		{
			get
			{
				throw null;
			}
		}

		private TMP_FontAsset DefaultFontAsset
		{
			get
			{
				throw null;
			}
		}

		public int Order
		{
			get
			{
				throw null;
			}
		}

		private void Awake()
		{
			throw null;
		}

		public void InitLocalMock(bool force = false)
		{
			throw null;
		}

		public void RemoveLocalMock()
		{
			throw null;
		}

		public UniTask InitRemoteFontSprite(AssetReferenceT<TMP_SpriteAsset> fontSprite, CancellationToken token)
		{
			throw null;
		}

		public UniTask InitRemoteFont(AssetReferenceT<TMP_FontAsset> font, CancellationToken token)
		{
			throw null;
		}

		public bool HasCharacters(string text)
		{
			throw null;
		}

		private void OnDestroy()
		{
			throw null;
		}

		private void ClearSpriteCharacterTable()
		{
			throw null;
		}

		private TMP_SpriteAsset GetDefaultSpriteAsset()
		{
			throw null;
		}

		private TMP_FontAsset GetDefaultFontAsset()
		{
			throw null;
		}

		private TMP_Settings GetSettings()
		{
			throw null;
		}

		public TMProAddressable()
		{
			throw null;
		}

		private bool <InitRemoteFontSprite>b__16_0(TMP_SpriteAsset x)
		{
			throw null;
		}
	}
}
namespace BlackDeck.Config
{
	public class ModuleRemoteConfigOverwrite : MonoBehaviour, IRemoteConfigOverwrite, IModule
	{
		private RemoteConfigOverwrite remoteConfigOverwrite;

		public int Order
		{
			get
			{
				throw null;
			}
		}

		public string OverwriteIdPrefsKey
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<string> ConfigsName
		{
			get
			{
				throw null;
			}
		}

		public string GetOverwriteId(int index)
		{
			throw null;
		}

		public void Apply(SayKitRemoteConfig remoteConfig)
		{
			throw null;
		}

		public ModuleRemoteConfigOverwrite()
		{
			throw null;
		}
	}
	public class RemoteConfigOverwrite : ScriptableObject
	{
		private const string OVERWRITE_ID_PREFS_KEY = "RemoteConfigOverwriteId";

		private TextAsset[] localRemoteConfigOverrides;

		public string OverwriteIdPrefsKey
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<string> ConfigsName
		{
			get
			{
				throw null;
			}
		}

		public string GetOverwriteId(int index)
		{
			throw null;
		}

		public void Apply(SayKitRemoteConfig remoteConfig)
		{
			throw null;
		}

		private bool TryGetOverwrite(int index, out TextAsset overwrite)
		{
			throw null;
		}

		public RemoteConfigOverwrite()
		{
			throw null;
		}
	}
	public class ConfigCache
	{
		private readonly FileCache _fileCache;

		public ConfigCache()
		{
			throw null;
		}

		public void Clear(IEnumerable<string> excludeHashes)
		{
			throw null;
		}

		public bool HasData(string name, string hash)
		{
			throw null;
		}

		public bool TryGetValue(string name, string hash, out EntityPack entityPack)
		{
			throw null;
		}

		public EntityPack LoadPack(string name, string hash)
		{
			throw null;
		}

		public void SavePack(EntityPack entityPack, string name, string hash)
		{
			throw null;
		}
	}
	[Serializable]
	public class AvatarConfig : IAvatarConfig
	{
		private int id;

		private SerializableDateTimeUtc unlockTime;

		public int Id
		{
			get
			{
				throw null;
			}
		}

		public DateTime UnlockTime
		{
			get
			{
				throw null;
			}
		}

		public bool IsAvailable(DateTime current)
		{
			throw null;
		}

		public AvatarConfig()
		{
			throw null;
		}
	}
	public enum MonolithBonusType
	{
		Heal,
		Buff,
		Fire,
		Poison
	}
	public interface IConfigTextInputValidator
	{
		string ValidateInputString(string checkedInput);

		bool IsInputContainDomain(string checkedInput);

		char ValidateInputChar(char checkedChar, TextInputType inputType, IFontAsset fontAsset);
	}
	public interface IFontAsset
	{
		bool HasCharacter(char character, bool searchFallbacks = false, bool tryAddCharacter = false);
	}
}
namespace BlackDeck.Editor.Login
{
	[Serializable]
	public class AccountCollection
	{
		public Dictionary<string, AccountData> Accounts;

		public AccountCollection()
		{
			throw null;
		}
	}
	[Serializable]
	public class AccountData : ScriptableObject
	{
		public string Id;

		public string Comment;

		public string Version;

		public AccountDetails Details;

		public AccountData()
		{
			throw null;
		}
	}
	[Serializable]
	public class AccountDetails
	{
		public BackendType BackendType;

		public ConfigEnums.LoginProviderType AuthType;

		public bool IsTestDevAndStageSwitch;

		public bool IsLocalConfigs;

		public bool IgnoreBundleValidation;

		public bool AntiCheatImmuneNewUser;

		public bool IsUseFakeConfigID;

		public int FakeConfigID;

		public bool OverrideNetworkMode;

		public NetworkMode NetworkMode;

		public bool OverrideNakamaSettings;

		public string NakamaScheme;

		public string NakamaServerKey;

		public string NakamaServerAddress;

		public int NakamaServerPort;

		public bool NakamaSecure;

		public bool AutoCreate;

		public int RankMin;

		public int RankMax;

		public int CupsMin;

		public int CupsMax;

		public AutoCreateResource[] Resource;

		public bool IsSaveRequestsResult;

		public bool IsLoadRequestsResult;

		public AccountDetails()
		{
			throw null;
		}
	}
}

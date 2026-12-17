using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using BlackDeck.Config;
using CodeStage.AntiCheat.ObscuredTypes;
using Core5;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using UnityEngine;
using UnityEngine.Localization.SmartFormat.Core.Parsing;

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
public class MapGeneration : MonoBehaviour
{
	public MapGeneration()
	{
		throw null;
	}
}
public class JsonSplitter
{
	private sealed class <CollectRefs>d__12 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private string <>2__current;

		private int <>l__initialThreadId;

		private JToken token;

		public JToken <>3__token;

		public JsonSplitter <>4__this;

		private IEnumerator<JProperty> <>7__wrap1;

		private IEnumerator<string> <>7__wrap2;

		private IEnumerator<JToken> <>7__wrap3;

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

		public <CollectRefs>d__12(int <>1__state)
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

		private void <>m__Finally3()
		{
			throw null;
		}

		private void <>m__Finally4()
		{
			throw null;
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

	private readonly string[] _idFields;

	private readonly string _outputDir;

	private readonly string _inputDir;

	public JsonSplitter(string inputDir, string outputDir, string[] idFields = null)
	{
		throw null;
	}

	public void SplitJson(string json)
	{
		throw null;
	}

	private bool TryGetId(JObject jObject, out string id)
	{
		throw null;
	}

	private void SwitchRef(JObject jObject, Dictionary<string, string> pathById, Dictionary<string, JObject> objectsById)
	{
		throw null;
	}

	private Dictionary<string, JObject> GetJsonMap(JObject root)
	{
		throw null;
	}

	private Dictionary<string, int> GetReferenceCount(IEnumerable<JObject> objects)
	{
		throw null;
	}

	private void FindObjectsWithId(JToken token, Dictionary<string, JObject> result)
	{
		throw null;
	}

	private static void PreserveExternalRefs(JToken oldToken, JToken newToken)
	{
		throw null;
	}

	public HashSet<string> GetAllRefs(string path, Dictionary<string, JObject> objectByPath)
	{
		throw null;
	}

	private IEnumerable<string> CollectRefs(JToken token)
	{
		throw null;
	}

	private string FormatRef(string path)
	{
		throw null;
	}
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
namespace BlackDeck
{
	[Serializable]
	public class SeasonCardSchedule : ISeasonCardSchedule
	{
		internal SerializableDictionary<string, SerializedList<int>> cardIdToWeeksMap;

		public SerializableDictionary<string, SerializedList<int>> CardIdToWeeksMap
		{
			get
			{
				throw null;
			}
		}

		public int? GetClosestWeekForCard(string cardId, int currentWeek)
		{
			throw null;
		}

		public SeasonCardSchedule()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigSubscription : IConfigSubscription, ISerializationCallbackReceiver
	{
		private string id;

		private int priority;

		private string icon;

		private string purchaseOption1;

		private string purchaseOption2;

		private int isInstantBattles;

		private int isExclusiveAvatar;

		private int skipTicketsPerDay;

		private int adTicketsPerDay;

		private int freeChipFactor;

		private float coinsBoost;

		private float xpBoost;

		private float guildCoinBoost;

		private float fragmentRequestsBoost;

		private float staminaRegenerationBoost;

		private int isPremiumLabel;

		private ObscuredInt _obscuredSkipTicketsPerDay;

		private ObscuredInt _obscuredAdTicketsPerDay;

		private ObscuredInt _obscuredFreeChipFactor;

		private ObscuredFloat _obscuredCoinsBoost;

		private ObscuredFloat _obscuredXpBoost;

		private ObscuredFloat _obscuredGuildCoinBoost;

		private ObscuredFloat _obscuredFragmentRequestsBoost;

		private ObscuredFloat _obscuredStaminaRegenerationBoost;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public int Priority
		{
			get
			{
				throw null;
			}
		}

		public string Icon
		{
			get
			{
				throw null;
			}
		}

		public string PurchaseOption1
		{
			get
			{
				throw null;
			}
		}

		public string PurchaseOption2
		{
			get
			{
				throw null;
			}
		}

		public bool IsInstantBattles
		{
			get
			{
				throw null;
			}
		}

		public bool IsExclusiveAvatar
		{
			get
			{
				throw null;
			}
		}

		public bool IsPremiumLabel
		{
			get
			{
				throw null;
			}
		}

		public int SkipTicketsPerDay
		{
			get
			{
				throw null;
			}
		}

		public int AdTicketsPerDay
		{
			get
			{
				throw null;
			}
		}

		public int FreeChipFactor
		{
			get
			{
				throw null;
			}
		}

		public float CoinsBoost
		{
			get
			{
				throw null;
			}
		}

		public float XpBoost
		{
			get
			{
				throw null;
			}
		}

		public float GuildCoinBoost
		{
			get
			{
				throw null;
			}
		}

		public float FragmentRequestsBoost
		{
			get
			{
				throw null;
			}
		}

		public float StaminaRegenerationBoost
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

		public ConfigSubscription()
		{
			throw null;
		}
	}
	[Serializable]
	internal class DataPlayerRank : IDataPlayerRank, ISerializationCallbackReceiver
	{
		private int stamina;

		private int staminaRefill;

		private int exp;

		private int expSum;

		private int unitSlots;

		private int heroSlots;

		private DataLootConfig progressReward;

		private List<DataLootConfig> rewards;

		private ObscuredInt _obscuredStamina;

		private ObscuredInt _obscuredStaminaRefill;

		private ObscuredInt _obscuredExp;

		private ObscuredInt _obscuredExpSum;

		private ObscuredInt _obscuredUnitSlots;

		private ObscuredInt _obscuredHeroSlots;

		public int Stamina
		{
			get
			{
				throw null;
			}
		}

		public int StaminaRefill
		{
			get
			{
				throw null;
			}
		}

		public int Exp
		{
			get
			{
				throw null;
			}
		}

		public int ExpSum
		{
			get
			{
				throw null;
			}
		}

		public int UnitSlots
		{
			get
			{
				throw null;
			}
		}

		public int HeroSlots
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> Rewards
		{
			get
			{
				throw null;
			}
		}

		public IDataLootConfig ProgressReward
		{
			get
			{
				throw null;
			}
		}

		public DataPlayerRank(DataLootConfig progressReward, List<DataLootConfig> rewards)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
}
namespace BlackDeck.Config
{
	public abstract class BaseConfig : ScriptableObject
	{
		protected BaseConfig()
		{
			throw null;
		}
	}
	public class CodeContainerJint : BaseConfig, ICodeContainerJint
	{
		private string code;

		public string Code
		{
			get
			{
				throw null;
			}
		}

		public CodeContainerJint()
		{
			throw null;
		}
	}
	public static class LiveOpsSchemaUtils
	{
		public static void SaveSchemes(ICollection<SheetScheme> sheetSchemes)
		{
			throw null;
		}

		public static string GetRangeFromCoordinates(int x, int y, int width, int height)
		{
			throw null;
		}

		private static string GetColumnLetter(int columnIndex)
		{
			throw null;
		}
	}
	internal class LiveOpsSummonCommonData
	{
		public string localizationKey;

		public string spacialTileBackground;

		public string spacialIcon;

		public string spacialBackground;

		public Color backgroundColor;

		public Color shadowColor;

		public Color imageShadowColor;

		public int price1;

		public int price10;

		public string summonResourceType;

		public string featuredCurrencyCategory;

		public int featuredCurrencyPrice;

		public string chip3DName;

		public string goPlaces;

		public LiveOpsSummonCommonData()
		{
			throw null;
		}
	}
	public class SmartFormatChecker
	{
		public class Error
		{
			public enum ErrorType
			{
				SelectorMismatch,
				NamedSelectorMismatch,
				SelectorTypeMismatch,
				SpriteMismatch,
				LinkMismatch,
				Exception,
				NoTranslation,
				UnknownLiteral
			}

			public ErrorType Type;

			public string Language;

			public string Key;

			public string EngRaw;

			public string TranslationRaw;

			public string Description;

			public override string ToString()
			{
				throw null;
			}

			public Error()
			{
				throw null;
			}
		}

		public class ParsedTranslation
		{
			public string Lang;

			public string Key;

			public string Raw;

			public SortedSet<string> TopSelectors;

			public SortedSet<string> AllNamedSelectors;

			public SortedSet<string> AllSelectorsWithTypes;

			public SortedSet<string> AllSprites;

			public SortedSet<string> AllLinks;

			public ParsedTranslation()
			{
				throw null;
			}
		}

		public List<Error> Errors
		{
			get
			{
				throw null;
			}
		}

		public void Analyze(Dictionary<string, Dictionary<string, ILocalizationLanguageData>> translations)
		{
			throw null;
		}

		public ParsedTranslation Parse(string lang, string key, string translation)
		{
			throw null;
		}

		private void FindTags(string translation, string tag, SortedSet<string> foundTags)
		{
			throw null;
		}

		private void ValidateTagClosed(string tagName, string translation)
		{
			throw null;
		}

		private void AddError(Error error)
		{
			throw null;
		}

		private string SetCompare(SortedSet<string> en, SortedSet<string> notEn)
		{
			throw null;
		}

		private void CompareToEnglish(ParsedTranslation english, ParsedTranslation otherLang)
		{
			throw null;
		}

		public void PrintErrors()
		{
			throw null;
		}

		private void ParseSmart(Format format, ParsedTranslation result)
		{
			throw null;
		}

		public SmartFormatChecker()
		{
			throw null;
		}
	}
	internal static class SummonConfigEditorUtils
	{
		internal static List<string> GetAllCardConfigs(string rootConfigs)
		{
			throw null;
		}

		internal static void UpdateSummonConfig(ref ConfigLiveOpsSummon config, string rawData, string path)
		{
			throw null;
		}

		internal static void EDITOR_UpdatePanels(DataSummonPanels panel, DataSummonPanelConfig config, IReadOnlyList<string> allCardConfigs)
		{
			throw null;
		}
	}
	public static class HardLocalization
	{
		public static string Get(string language, string localizationKey)
		{
			throw null;
		}
	}
	public class ColorConverter : JsonConverter
	{
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			throw null;
		}

		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public override bool CanConvert(Type objectType)
		{
			throw null;
		}

		public ColorConverter()
		{
			throw null;
		}
	}
	public class ConfigContractResolver : DefaultContractResolver
	{
		public enum TechFields
		{
			None = 0,
			Type = 1,
			Name = 2,
			Path = 4,
			All = 15
		}

		private class TypeValueProvider : IValueProvider
		{
			private readonly bool _isFullName;

			public TypeValueProvider(bool isFullName)
			{
				throw null;
			}

			public void SetValue(object target, object value)
			{
				throw null;
			}

			public object GetValue(object target)
			{
				throw null;
			}
		}

		private TechFields _techFields;

		public ConfigContractResolver(TechFields techFields)
		{
			throw null;
		}

		protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
		{
			throw null;
		}

		private JsonProperty <CreateProperties>b__4_0(FieldInfo p)
		{
			throw null;
		}
	}
	public static class ConfigConverterUtils
	{
		private sealed class <GetSerializeFilds>d__0 : IEnumerable<FieldInfo>, IEnumerable, IEnumerator<FieldInfo>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private FieldInfo <>2__current;

			private int <>l__initialThreadId;

			private Type type;

			public Type <>3__type;

			private FieldInfo[] <>7__wrap1;

			private int <>7__wrap2;

			FieldInfo IEnumerator<FieldInfo>.Current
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

			public <GetSerializeFilds>d__0(int <>1__state)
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

			IEnumerator<FieldInfo> IEnumerable<FieldInfo>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		public static IEnumerable<FieldInfo> GetSerializeFilds(Type type)
		{
			throw null;
		}
	}
	public static class ConfigJsonConverter
	{
		private static JsonSerializerSettings GetJsonSerializerSettings(PreserveReferencesHandling referencesHandling, ConfigContractResolver.TechFields techFields)
		{
			throw null;
		}

		public static string ToJson(object obj, PreserveReferencesHandling referencesHandling = PreserveReferencesHandling.None, ConfigContractResolver.TechFields techFields = ConfigContractResolver.TechFields.All)
		{
			throw null;
		}
	}
	public class EntitySerializer
	{
		private struct EntityData
		{
			public uint key;

			public Entity entity;

			public object instance;

			public string typeName;
		}

		[StructLayout((LayoutKind)3)]
		private struct <Init>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public EntitySerializer <>4__this;

			public IDictionary<string, Entity> collections;

			private List<EntityData[]> <results>5__2;

			private IAsyncEnumerator<WhenEachResult<EntityData[]>> <>7__wrap2;

			private object <>7__wrap3;

			private int <>7__wrap4;

			private ValueTaskAwaiter<bool> <>u__1;

			private ValueTaskAwaiter <>u__2;

			private TaskAwaiter <>u__3;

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

		private readonly List<BaseConfig> _scriptableObjects;

		private readonly NamingStrategy _namingStrategy;

		private readonly Dictionary<Type, long> _timeLog;

		private readonly uint typeFullNameKey;

		private readonly uint nameKey;

		private readonly uint nameRef;

		private readonly uint nameValue;

		private readonly ConcurrentDictionary<Type, KeyValuePair<uint, FieldInfo>[]> _fields;

		private Dictionary<long, (Entity, string)> _collections;

		private readonly Dictionary<long, object> _instanceMap;

		public IReadOnlyList<BaseConfig> ScriptableObjects
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyDictionary<Type, long> TimeLog
		{
			get
			{
				throw null;
			}
		}

		public EntitySerializer(NamingStrategy namingStrategy)
		{
			throw null;
		}

		public EntitySerializer(NamingStrategy namingStrategy, IDictionary<string, Entity> collections)
		{
			throw null;
		}

		public Task Init(IDictionary<string, Entity> collections)
		{
			throw null;
		}

		public T ToObject<T>(Entity entity)
		{
			throw null;
		}

		private object ToObject(Entity entity, Type type, string typeName = null)
		{
			throw null;
		}

		private object CreateObject(Entity entity, Type type, string typeName = null)
		{
			throw null;
		}

		private void InitObject(Entity entity, object result)
		{
			throw null;
		}

		private object ChangeType(object obj, Type type)
		{
			throw null;
		}

		private object ChangeType(DateTime dateTime, Type type)
		{
			throw null;
		}

		private object ChangeType(List list, Type type)
		{
			throw null;
		}

		private object CreateInstance(Type type, Entity entity, string typeName)
		{
			throw null;
		}

		private bool TryApplyRef(Entity entity, Type type, out object result)
		{
			throw null;
		}

		private object ApplyRef(long reference, Type type)
		{
			throw null;
		}

		private KeyValuePair<uint, FieldInfo>[] GetSerializeFilds(Type type)
		{
			throw null;
		}

		private KeyValuePair<uint, FieldInfo> GetFieldInfoWithKey(FieldInfo fieldInfo)
		{
			throw null;
		}

		private bool IsCollection(Type type)
		{
			throw null;
		}

		private object ParsEnum(Type enumType, string value)
		{
			throw null;
		}

		private Type GetType(string typeName)
		{
			throw null;
		}

		private EntityData[] ParseCollection(string typeName, Entity entity)
		{
			throw null;
		}

		private void InitInstance(EntityData[] entityData)
		{
			throw null;
		}

		private void CallAfterDeserialize(object instance)
		{
			throw null;
		}
	}
	public class JsonSchemaCreator
	{
		private sealed class <GetAllJsonFiles>d__20 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			public JsonSchemaCreator <>4__this;

			private string[] <>7__wrap1;

			private int <>7__wrap2;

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

			public <GetAllJsonFiles>d__20(int <>1__state)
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

		private sealed class <GetAllTypes>d__26 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			private IEnumerable<string> filePaths;

			public IEnumerable<string> <>3__filePaths;

			private IEnumerator<string> <>7__wrap1;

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

			public <GetAllTypes>d__26(int <>1__state)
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

			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private readonly NamingStrategy _namingStrategy;

		private readonly Dictionary<Type, KeyValuePair<string, FieldInfo>[]> _fields;

		private readonly HashSet<Type> _allTypes;

		private readonly HashSet<Type> _generatedTypes;

		private readonly Dictionary<string, Type> _availableTypes;

		private readonly Dictionary<string, string> _typesMap;

		private readonly HashSet<string> _allJsonFileTypes;

		private string _env;

		public JsonSchemaCreator(NamingStrategy namingStrategy)
		{
			throw null;
		}

		public void Run()
		{
			throw null;
		}

		private void GenerateSchema(Dictionary<string, Dictionary<uint, JObject>> jsonData, string[] files)
		{
			throw null;
		}

		private void CreteSchemaFile(string jsonName, ICollection<JObject> objects)
		{
			throw null;
		}

		private void SetSchemaForJson()
		{
			throw null;
		}

		private JObject GenerateSchema(string typeName, ICollection<JObject> objects)
		{
			throw null;
		}

		private JToken MapJsonTypes(HashSet<JTokenType> types)
		{
			throw null;
		}

		private static string MapType(Type type)
		{
			throw null;
		}

		private JObject GetSchemaForUnknownType(string typeName, Dictionary<string, HashSet<JTokenType>> props = null)
		{
			throw null;
		}

		private JObject GetSchemaForType(Type type, Dictionary<string, HashSet<JTokenType>> props = null)
		{
			throw null;
		}

		private JObject GetPropertiesForType(Type type, Dictionary<string, HashSet<JTokenType>> jsonProps = null)
		{
			throw null;
		}

		private JObject GetPropSchema(Type fieldType)
		{
			throw null;
		}

		private IEnumerable<string> GetAllJsonFiles()
		{
			throw null;
		}

		private string[] GetAllInternalJsonFiles()
		{
			throw null;
		}

		private string[] GetAllExternalJsonFiles()
		{
			throw null;
		}

		private KeyValuePair<string, FieldInfo>[] GetSerializeFields(Type type)
		{
			throw null;
		}

		private KeyValuePair<string, FieldInfo> GetFieldInfoWithKey(FieldInfo fieldInfo)
		{
			throw null;
		}

		private string GetRefPath(string typeName)
		{
			throw null;
		}

		private IEnumerable<string> GetAllTypes(IEnumerable<string> filePaths)
		{
			throw null;
		}

		private bool <GenerateSchema>b__10_0(Type x)
		{
			throw null;
		}
	}
	public class LocalJsonConfigParser
	{
		public Dictionary<string, Dictionary<uint, JObject>> ReadAll(IEnumerable<string> files)
		{
			throw null;
		}

		public JObject ReadJson(string json)
		{
			throw null;
		}

		private JToken ReplaceRefs(JToken token)
		{
			throw null;
		}

		public LocalJsonConfigParser()
		{
			throw null;
		}
	}
	public class NaturalComparer : Comparer<string>
	{
		private readonly Dictionary<string, string[]> table;

		public override int Compare(string x, string y)
		{
			throw null;
		}

		private static int PartCompare(string left, string right)
		{
			throw null;
		}

		public NaturalComparer()
		{
			throw null;
		}
	}
	public class SerializableDateTimeUtcConverter : JsonConverter<SerializableDateTimeUtc>
	{
		public override void WriteJson(JsonWriter writer, SerializableDateTimeUtc value, JsonSerializer serializer)
		{
			throw null;
		}

		public override SerializableDateTimeUtc ReadJson(JsonReader reader, Type objectType, SerializableDateTimeUtc existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			throw null;
		}

		public SerializableDateTimeUtcConverter()
		{
			throw null;
		}
	}
	internal class ModuleConfig : MonoBehaviour, IConfig, IModule
	{
		[StructLayout((LayoutKind)3)]
		private struct <Initialize>d__147 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public ModuleConfig <>4__this;

			public IDictionary<string, Entity> entityData;

			private UniTask<GlobalConfig>.Awaiter <>u__1;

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
		private struct <ParseGlobalConfig>d__148 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<GlobalConfig> <>t__builder;

			public IDictionary<string, Entity> entityData;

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

		private static ILogger _logger;

		private IConfigGlobal _globalConfig;

		private Func<bool> _isLoadFunc;

		private Action m_OnInitialized;

		private static readonly ConfigEnums.ResourceType[] ResourceOrderList;

		private readonly Dictionary<ConfigEnums.ResourceType, int> _resourceOrderDictionary;

		private readonly Dictionary<string, int> _cardUnitsOrderDictionary;

		private readonly Dictionary<string, int> _cardHeroesOrderDictionary;

		private readonly Dictionary<string, int> _equipmentSetsOrderDictionary;

		private readonly Dictionary<string, int> _lootPackagesOrderDictionary;

		public IReadOnlyList<IConfigTutorialStage> TutorialStages
		{
			get
			{
				throw null;
			}
		}

		public IConfigMain Main
		{
			get
			{
				throw null;
			}
		}

		public IConfigAI AI
		{
			get
			{
				throw null;
			}
		}

		public IConfigDailyRewards DailyRewards
		{
			get
			{
				throw null;
			}
		}

		public IConfigActivityRewards ActivityRewards
		{
			get
			{
				throw null;
			}
		}

		public IConfigDailyEvents Events
		{
			get
			{
				throw null;
			}
		}

		public IConfigLoot Loot
		{
			get
			{
				throw null;
			}
		}

		public IConfigOffersData Offers
		{
			get
			{
				throw null;
			}
		}

		public IConfigPVP PVP
		{
			get
			{
				throw null;
			}
		}

		public IConfigShopPacks ShopPacks
		{
			get
			{
				throw null;
			}
		}

		public IConfigSummon Summon
		{
			get
			{
				throw null;
			}
		}

		public IConfigCardUpgrade CardUpgrade
		{
			get
			{
				throw null;
			}
		}

		public IConfigGodsUpgrade GodsUpgrade
		{
			get
			{
				throw null;
			}
		}

		public IConfigGodsUpgrade AltarsUpgrade
		{
			get
			{
				throw null;
			}
		}

		public IConfigConverter Converter
		{
			get
			{
				throw null;
			}
		}

		public IConfigRankLocks RankLocks
		{
			get
			{
				throw null;
			}
		}

		public IConfigMiniGames MiniGames
		{
			get
			{
				throw null;
			}
		}

		public IConfigGodsSummon GodsSummon
		{
			get
			{
				throw null;
			}
		}

		public IConfigDataSegments SegmentsConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigEquipment ConfigEquipment
		{
			get
			{
				throw null;
			}
		}

		public ILootPackages LootPackages
		{
			get
			{
				throw null;
			}
		}

		public IConfigGameData GameData
		{
			get
			{
				throw null;
			}
		}

		public IConfigAbilities Abilities
		{
			get
			{
				throw null;
			}
		}

		public IConfigTags Tags
		{
			get
			{
				throw null;
			}
		}

		public IConfigTribes Tribes
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards Heroes
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards Units
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards GodCards
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards AltarCards
		{
			get
			{
				throw null;
			}
		}

		public IConfigTownHall TownHall
		{
			get
			{
				throw null;
			}
		}

		public IPassiveIncomeBuildingsConfig PassiveIncomeBuildings
		{
			get
			{
				throw null;
			}
		}

		public IConfigMarket Market
		{
			get
			{
				throw null;
			}
		}

		public IConfigNotifications ConfigNotifications
		{
			get
			{
				throw null;
			}
		}

		public IFragmentSummonConfig FragmentSummon
		{
			get
			{
				throw null;
			}
		}

		public IConfigFusion Fuse
		{
			get
			{
				throw null;
			}
		}

		public IConfigLoreViewRewards LoreViewRewards
		{
			get
			{
				throw null;
			}
		}

		public IConfigLiveOps LiveOpsConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigAdRewards AdRewards
		{
			get
			{
				throw null;
			}
		}

		public IConfigAdInterstitial AdInterstitial
		{
			get
			{
				throw null;
			}
		}

		public IConfigCampaign Campaign
		{
			get
			{
				throw null;
			}
		}

		public IConfigData Data
		{
			get
			{
				throw null;
			}
		}

		public IConfigDungeons Dungeons
		{
			get
			{
				throw null;
			}
		}

		public IConfigMissions Missions
		{
			get
			{
				throw null;
			}
		}

		public IConfigFoil ConfigFoil
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuilds ConfigGuilds
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildDonationLimits ConfigGuildDonationLimits
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildShop ConfigGuildShop
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildLevel ConfigGuildLevel
		{
			get
			{
				throw null;
			}
		}

		public IConfigTextInputValidator ConfigTextInputValidator
		{
			get
			{
				throw null;
			}
		}

		public IConfigWheelOfFortune WheelOfFortune
		{
			get
			{
				throw null;
			}
		}

		public IConfigRemoteAssets RemoteAssets
		{
			get
			{
				throw null;
			}
		}

		public IConfigSubscribe SubscribeData
		{
			get
			{
				throw null;
			}
		}

		public IConfigLuckyBoard LuckyBoard
		{
			get
			{
				throw null;
			}
		}

		public IConfigAvatars Avatars
		{
			get
			{
				throw null;
			}
		}

		public IConfigCompensations Compensations
		{
			get
			{
				throw null;
			}
		}

		public IConfigGods Gods
		{
			get
			{
				throw null;
			}
		}

		public IConfigTraits Traits
		{
			get
			{
				throw null;
			}
		}

		public IConfigSoftCurrency SoftCurrency
		{
			get
			{
				throw null;
			}
		}

		public ICodeContainerJint CodeContainerJint
		{
			get
			{
				throw null;
			}
		}

		public IConfigDecks ConfigDecks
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

		public IConfigGuildWar DefaultConfigGuildWar
		{
			get
			{
				throw null;
			}
		}

		public IConfigCardSkins CardSkins
		{
			get
			{
				throw null;
			}
		}

		public bool IsInitialize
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

		public IModuleConfigCards Cards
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

		public IModuleConfigCreator Creator
		{
			get
			{
				throw null;
			}
		}

		public bool IsLoad
		{
			get
			{
				throw null;
			}
		}

		public event Action OnInitialized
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

		public IConfigGuildWar GetConfigGuildWar(string shard)
		{
			throw null;
		}

		public void Initialize(IConfigGlobal globalConfig, Func<bool> isLoad)
		{
			throw null;
		}

		public UniTask Initialize(IDictionary<string, Entity> entityData)
		{
			throw null;
		}

		private UniTask<GlobalConfig> ParseGlobalConfig(IDictionary<string, Entity> entityData)
		{
			throw null;
		}

		private void Awake()
		{
			throw null;
		}

		private void InitRewardOrders()
		{
			throw null;
		}

		public int CalculateRewardOrder(IDataModelItem item)
		{
			throw null;
		}

		public ModuleConfig()
		{
			throw null;
		}

		static ModuleConfig()
		{
			throw null;
		}
	}
	internal class ModuleConfigCards : IModuleConfigCards
	{
		private readonly IConfigGlobal _configGlobal;

		private readonly string _simpleCardInfoTag;

		private readonly string _hideUiTag;

		private readonly Dictionary<string, IConfigCard> _cardsById;

		private readonly Dictionary<string, IConfigCard> _cardsByLowerId;

		private readonly Dictionary<string, IConfigCard> _bossesById;

		private readonly Dictionary<string, IConfigCard> _heroesById;

		private readonly Dictionary<string, IConfigCard> _unitsById;

		private readonly Dictionary<string, IConfigCard> _campaignSpecialUnitsById;

		private readonly Dictionary<string, IConfigCard> _towerSpecialUnitsId;

		private readonly Dictionary<string, IConfigCard> _transformationsById;

		private readonly Dictionary<string, IConfigCard> _godsById;

		private readonly Dictionary<string, IConfigCard> _altarsById;

		private readonly List<IConfigCard> _configCards;

		public IReadOnlyList<IConfigCard> GetCardsConfigs
		{
			get
			{
				throw null;
			}
		}

		public ModuleConfigCards(ref IConfigGlobal configGlobal)
		{
			throw null;
		}

		private void SetCards()
		{
			throw null;
		}

		private void AddCardData(Dictionary<string, IConfigCard> dictionary, IReadOnlyList<IConfigCard> cards)
		{
			throw null;
		}

		public IConfigCard GetCardData(string id)
		{
			throw null;
		}

		public IConfigCard GetCardDataByLowerId(string id)
		{
			throw null;
		}

		public IConfigCard GetTowerSpecialUnitCardData(string id)
		{
			throw null;
		}

		public IConfigCard GetTransformationCardData(string id)
		{
			throw null;
		}

		public bool IsShowSpecialCardInfo(IConfigCard configCard)
		{
			throw null;
		}

		public bool IsHideUI(IConfigCard configCard)
		{
			throw null;
		}

		private IConfigCard GetCardDataByListDictionary(IReadOnlyDictionary<string, IConfigCard> dictionary, string id)
		{
			throw null;
		}
	}
	internal class ModuleConfigCreator : IModuleConfigCreator
	{
		public ITowerCardID TowerCardID(string cardId, int level, int cagedLevel)
		{
			throw null;
		}

		public IAbilitiesTargetTags AbilitiesTargetTags(List<string> tags)
		{
			throw null;
		}

		public ModuleConfigCreator()
		{
			throw null;
		}
	}
	internal class AbilitiesConfigs : BaseConfig, IConfigAbilities, IAutoConfigurable
	{
		private List<AbilityBaseObject> specialAbilities;

		private CardAbilityConfig foilAbilityConfig;

		private CardAbilityConfig warriorEpicAbilityConfig;

		private CardAbilityConfig warriorLegendaryAbilityConfig;

		private CardAbilityConfig supportEpicAbilityConfig;

		private CardAbilityConfig supportLegendaryAbilityConfig;

		private CardAbilityConfig mageEpicAbilityConfig;

		private CardAbilityConfig mageLegendaryAbilityConfig;

		private CardAbilityConfig rogueEpicAbilityConfig;

		private CardAbilityConfig rogueLegendaryAbilityConfig;

		private CardAbilityConfig tankEpicAbilityConfig;

		private CardAbilityConfig tankLegendaryAbilityConfig;

		private readonly Dictionary<ConfigEnums.SpecialAbilities, IConfigAbilityBase> _specialAbilities;

		private readonly Dictionary<(ConfigEnums.CardClassType, ConfigEnums.RarityType), IConfigCardAbility> _classAbilitiesCache;

		public IConfigCardAbility FoilAbilityConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigAbilityBase GetSpecialAbilitiesByName(ConfigEnums.SpecialAbilities abilityType)
		{
			throw null;
		}

		public IConfigCardAbility GetClassAbilityConfig(ConfigEnums.CardClassType classType, ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public AbilitiesConfigs()
		{
			throw null;
		}
	}
	internal class AbilityActiveHealObject : AbilityBaseObject, IConfigAbilityHeal
	{
		private bool isSkipMaxHealthCheck;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public bool IsSkipMaxHealthCheck
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityActiveHealObject()
		{
			throw null;
		}
	}
	internal class AbilityAttackObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityAttackObject()
		{
			throw null;
		}
	}
	public abstract class AbilityBaseObject : BaseConfig, IConfigAbilityBase
	{
		protected List<string> tags;

		protected string selfIconString;

		protected string afflictedIconString;

		protected string statusIconString;

		protected ConfigEnums.AbilityIconType selfIcon;

		protected ConfigEnums.AbilityIconType afflictedIcon;

		protected ConfigEnums.AbilityIconType statusIcon;

		protected ConfigEnums.AbilityRarityType abilityRarityType;

		protected string localizationKey;

		protected List<PropertyLocalizationKey> propertyLocalizationKeys;

		protected string shortLocalizationKey;

		protected string effectLocalizationKey;

		protected float localizationCustomValue;

		protected ConfigEnums.AbilityEffectQualityType effectQuality;

		protected float powerPoints;

		protected float balance;

		protected bool useStrength;

		protected List<ConfigEnums.AbilityTriggerType> triggerType;

		protected int targetCount;

		protected ConfigEnums.AbilityTargetType targetType;

		protected ConfigEnums.AbilityTargetFilterType targetFilterType;

		protected ConfigEnums.AbilityTargetPriorityMode targetPriorityMode;

		protected List<AbilitiesTargetTags> targetTags;

		protected bool calculateTurnsBeforeGiftCards;

		protected int turns;

		protected int limit;

		protected int limitTriggersPerTurn;

		protected int limitPerTurn;

		protected int targetLimit;

		protected int duration;

		protected bool removeOnDeath;

		protected float chanceOfTrigger;

		protected bool useAccuracy;

		protected bool checkChanceOnTrigger;

		protected ConfigEnums.AbilityDurationType durationType;

		protected float value;

		protected bool staticValue;

		protected ConfigEnums.AbilityValueType valueType;

		protected bool extraSuppressCheck;

		protected bool mirrorToOpposingSide;

		protected bool increaseLimitWithoutTarget;

		public IReadOnlyList<string> Tags
		{
			get
			{
				throw null;
			}
		}

		public string SelfIcon
		{
			get
			{
				throw null;
			}
		}

		public string AfflictedIcon
		{
			get
			{
				throw null;
			}
		}

		public string StatusIcon
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityRarityType AbilityRarityType
		{
			get
			{
				throw null;
			}
		}

		public string LocalizationKey
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IPropertyLocalizationKey> PropertyLocalizationKeys
		{
			get
			{
				throw null;
			}
		}

		public string ShortLocalizationKey
		{
			get
			{
				throw null;
			}
		}

		public string EffectLocalizationKey
		{
			get
			{
				throw null;
			}
		}

		public float CustomValue
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityEffectQualityType EffectQuality
		{
			get
			{
				throw null;
			}
		}

		public float PowerPoints
		{
			get
			{
				throw null;
			}
		}

		public float Balance
		{
			get
			{
				throw null;
			}
		}

		public bool UseStrength
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ConfigEnums.AbilityTriggerType> TriggerType
		{
			get
			{
				throw null;
			}
		}

		public int TargetCount
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityTargetType TargetType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityTargetFilterType TargetFilterType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityTargetPriorityMode TargetPriorityMode
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesTargetTags> TargetTags
		{
			get
			{
				throw null;
			}
		}

		public bool CalculateTurnsBeforeGiftCards
		{
			get
			{
				throw null;
			}
		}

		public int Turns
		{
			get
			{
				throw null;
			}
		}

		public int Limit
		{
			get
			{
				throw null;
			}
		}

		public int LimitTriggersPerTurn
		{
			get
			{
				throw null;
			}
		}

		public int LimitPerTurn
		{
			get
			{
				throw null;
			}
		}

		public int TargetLimit
		{
			get
			{
				throw null;
			}
		}

		public int Duration
		{
			get
			{
				throw null;
			}
		}

		public bool RemoveOnDeath
		{
			get
			{
				throw null;
			}
		}

		public float ChanceOfTrigger
		{
			get
			{
				throw null;
			}
		}

		public bool UseAccuracy
		{
			get
			{
				throw null;
			}
		}

		public bool CheckChanceOnTrigger
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityDurationType DurationType
		{
			get
			{
				throw null;
			}
		}

		public float Value
		{
			get
			{
				throw null;
			}
		}

		public bool StaticValue
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityValueType ValueType
		{
			get
			{
				throw null;
			}
		}

		public bool ExtraSuppressCheck
		{
			get
			{
				throw null;
			}
		}

		public bool MirrorToOpposingSide
		{
			get
			{
				throw null;
			}
		}

		public bool IncreaseLimitWithoutTarget
		{
			get
			{
				throw null;
			}
		}

		public string NameLocKey
		{
			get
			{
				throw null;
			}
		}

		public string ChangedProperty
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

		public string Name
		{
			get
			{
				throw null;
			}
		}

		public int ID
		{
			get
			{
				throw null;
			}
		}

		public abstract ConfigEnums.AbilityType AbilityType { get; }

		public string GetPropertyLocKey(string key)
		{
			throw null;
		}

		public BigNumber GetEffectValue(BigNumber strength)
		{
			throw null;
		}

		private string GetIcon(string iconName, ConfigEnums.AbilityIconType iconType)
		{
			throw null;
		}

		protected virtual void OnValidate()
		{
			throw null;
		}

		public float GetValueForCardPropertyType(CardPropertyType type)
		{
			throw null;
		}

		protected AbilityBaseObject()
		{
			throw null;
		}
	}
	[Serializable]
	public class AbilitiesTargetTags : IAbilitiesTargetTags
	{
		private List<string> tags;

		public List<string> Tags
		{
			get
			{
				throw null;
			}
		}

		public AbilitiesTargetTags()
		{
			throw null;
		}
	}
	[Serializable]
	public class AbilitiesWeightTags : IAbilitiesWeightTags
	{
		private int weight;

		private List<string> tags;

		public int Weight
		{
			get
			{
				throw null;
			}
		}

		public List<string> Tags
		{
			get
			{
				throw null;
			}
		}

		public AbilitiesWeightTags()
		{
			throw null;
		}
	}
	[Serializable]
	public class AbilitiesObjects : IAbilitiesObjects
	{
		private int level;

		private int ascension;

		private List<AbilityBaseObject> abilities;

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public int Ascension
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigAbilityBase> Abilities
		{
			get
			{
				throw null;
			}
		}

		public string ID
		{
			get
			{
				throw null;
			}
		}

		public AbilitiesObjects()
		{
			throw null;
		}
	}
	[Serializable]
	public class PropertyLocalizationKey : IPropertyLocalizationKey
	{
		private CardPropertyType property;

		private string key;

		private string leftValue;

		private string rightValue;

		public CardPropertyType Property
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

		public string LeftValue
		{
			get
			{
				throw null;
			}
		}

		public string RightValue
		{
			get
			{
				throw null;
			}
		}

		public PropertyLocalizationKey()
		{
			throw null;
		}
	}
	internal class AbilityBossShieldObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityBossShieldObject()
		{
			throw null;
		}
	}
	internal class AbilityBuffObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityBuffObject()
		{
			throw null;
		}
	}
	internal class AbilityChainDamageObject : AbilityBaseObject, IConfigAbilityChainDamage
	{
		protected int maxBounces;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public int MaxBounces
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityChainDamageObject()
		{
			throw null;
		}
	}
	internal class AbilityChangeControlObject : AbilityBaseObject, IConfigAbilityChangeControl
	{
		private bool exchange;

		private bool allowDeck;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public bool Exchange
		{
			get
			{
				throw null;
			}
		}

		public bool AllowDeck
		{
			get
			{
				throw null;
			}
		}

		public AbilityChangeControlObject()
		{
			throw null;
		}
	}
	public class AbilityChargeAltarObject : AbilityBaseObject, IConfigAbilityChargeAltar
	{
		private bool isNegativeValue;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public bool IsNegativeValue
		{
			get
			{
				throw null;
			}
		}

		public AbilityChargeAltarObject()
		{
			throw null;
		}
	}
	internal class AbilityDamageMultiplierObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityDamageMultiplierObject()
		{
			throw null;
		}
	}
	internal class AbilityDamageObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityDamageObject()
		{
			throw null;
		}
	}
	internal class AbilityDebuffObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityDebuffObject()
		{
			throw null;
		}
	}
	internal class AbilityDestroyObject : AbilityBaseObject, IConfigAbilityDestroy
	{
		private bool exile;

		private ConfigEnums.CardParticleEffectsType abilityFxType;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public bool Exile
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardParticleEffectsType AbilityFxType
		{
			get
			{
				throw null;
			}
		}

		public AbilityDestroyObject()
		{
			throw null;
		}
	}
	internal class AbilityDispelObject : AbilityBaseObject, IConfigAbilityDispel
	{
		protected bool isShowFX;

		protected List<AbilitiesTargetTags> dispelTargetTags;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesTargetTags> DispelTargetTags
		{
			get
			{
				throw null;
			}
		}

		public bool IsShowFX
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityDispelObject()
		{
			throw null;
		}
	}
	internal class AbilityDistributeObject : AbilityBaseObject, IConfigAbilityDistribute
	{
		private List<AbilityBaseObject> abilities;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigAbilityBase> Abilities
		{
			get
			{
				throw null;
			}
		}

		public AbilityDistributeObject()
		{
			throw null;
		}
	}
	internal class AbilityEvasionObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityEvasionObject()
		{
			throw null;
		}
	}
	internal class AbilityFireObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityFireObject()
		{
			throw null;
		}
	}
	public class AbilityFocusObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityFocusObject()
		{
			throw null;
		}
	}
	public class AbilityForceMeleeObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityForceMeleeObject()
		{
			throw null;
		}
	}
	internal class AbilityFrostObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityFrostObject()
		{
			throw null;
		}
	}
	public class AbilityGodPhaseOutObject : AbilityPhaseOutObject
	{
		public override ConfigEnums.AbilityPhaseOutType PhaseOutType
		{
			get
			{
				throw null;
			}
		}

		public AbilityGodPhaseOutObject()
		{
			throw null;
		}
	}
	internal class AbilityHealObject : AbilityBaseObject, IConfigAbilityHeal
	{
		private bool isSkipMaxHealthCheck;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public bool IsSkipMaxHealthCheck
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityHealObject()
		{
			throw null;
		}
	}
	internal class AbilityIdleObject : AbilityBaseObject, IConfigAbilityIdle
	{
		private bool canAttack;

		private bool showUI;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public bool CanAttack
		{
			get
			{
				throw null;
			}
		}

		public bool ShowUI
		{
			get
			{
				throw null;
			}
		}

		public AbilityIdleObject()
		{
			throw null;
		}
	}
	internal class AbilityLightningObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityLightningObject()
		{
			throw null;
		}
	}
	public class AbilityLimitEffectValueObject : AbilityBaseObject, IConfigAbilityLimitEffectValue
	{
		protected List<AbilitiesTargetTags> limitTargetTags;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesTargetTags> LimitTargetTags
		{
			get
			{
				throw null;
			}
		}

		public AbilityLimitEffectValueObject()
		{
			throw null;
		}
	}
	internal class AbilityMageLuck : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityMageLuck()
		{
			throw null;
		}
	}
	public class AbilityModifyAltarDamageObject : AbilityBaseObject, IConfigAbilityModifyAltarDamage
	{
		private bool isNegativeValue;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public bool IsNegativeValue
		{
			get
			{
				throw null;
			}
		}

		public AbilityModifyAltarDamageObject()
		{
			throw null;
		}
	}
	internal class AbilityModifyAttackPatternObject : AbilityBaseObject, IConfigAbilityModifyAttackPattern
	{
		private int additionalTargets;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public int AdditionalTargets
		{
			get
			{
				throw null;
			}
		}

		public AbilityModifyAttackPatternObject()
		{
			throw null;
		}
	}
	internal class AbilityModifyDurationObject : AbilityBaseObject, IConfigAbilityModifyDuration
	{
		protected List<AbilitiesTargetTags> abilityTargetTags;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityModifyDurationObject()
		{
			throw null;
		}
	}
	internal class AbilityModifyValueObject : AbilityBaseObject, IConfigAbilityModifyValue
	{
		protected List<AbilitiesTargetTags> abilityTargetTags;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityModifyValueObject()
		{
			throw null;
		}
	}
	internal class AbilityNoneObject : AbilityBaseObject, IConfigAbilityNone
	{
		private bool isResolveImmediately;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public bool IsResolveImmediately
		{
			get
			{
				throw null;
			}
		}

		public AbilityNoneObject()
		{
			throw null;
		}
	}
	public class AbilityPhaseOutObject : AbilityBaseObject, IAbilityPhaseOutObject, IConfigAbilityBase
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public virtual ConfigEnums.AbilityPhaseOutType PhaseOutType
		{
			get
			{
				throw null;
			}
		}

		public AbilityPhaseOutObject()
		{
			throw null;
		}
	}
	internal class AbilityPiercingObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityPiercingObject()
		{
			throw null;
		}
	}
	internal class AbilityPoisonObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityPoisonObject()
		{
			throw null;
		}
	}
	internal class AbilityProtectionObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityProtectionObject()
		{
			throw null;
		}
	}
	internal class AbilityResistObject : AbilityBaseObject, IConfigAbilityResist
	{
		protected List<AbilitiesTargetTags> resistTargetTags;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesTargetTags> ResistTargetTags
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityResistObject()
		{
			throw null;
		}
	}
	internal class AbilityResurrectionObject : AbilityBaseObject, IConfigAbilityResurrection
	{
		private int resurrectionTurns;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public int ResurrectionTurns
		{
			get
			{
				throw null;
			}
		}

		public AbilityResurrectionObject()
		{
			throw null;
		}
	}
	public class AbilityRogueDagger : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityRogueDagger()
		{
			throw null;
		}
	}
	internal class AbilityShieldObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityShieldObject()
		{
			throw null;
		}
	}
	internal class AbilityStatBuffObject : AbilityBaseObject, IConfigAbilityStatBuff
	{
		private ConfigEnums.AbilityStatsType statsType;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityStatsType StatsType
		{
			get
			{
				throw null;
			}
		}

		public AbilityStatBuffObject()
		{
			throw null;
		}
	}
	internal class AbilityStatDebuffObject : AbilityBaseObject, IConfigAbilityStatDebuff
	{
		private ConfigEnums.AbilityStatsType statsType;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityStatsType StatsType
		{
			get
			{
				throw null;
			}
		}

		public AbilityStatDebuffObject()
		{
			throw null;
		}
	}
	internal class AbilityStatEffectObject : AbilityBaseObject, IConfigAbilityStatEffect
	{
		private ConfigEnums.AbilityStatsType statsType;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityStatsType StatsType
		{
			get
			{
				throw null;
			}
		}

		public AbilityStatEffectObject()
		{
			throw null;
		}
	}
	internal class AbilityStealthObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityStealthObject()
		{
			throw null;
		}
	}
	internal class AbilitySummoningObject : AbilityBaseObject, IConfigAbilitySummoning
	{
		private ConfigEnums.AbilitySkillsInheritSource skillsInheritSource;

		private ConfigEnums.AbilitySummonSource summonSource;

		private CardConfig summonCard;

		private int summonCount;

		private bool opponentSide;

		private bool allowDeck;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilitySummonSource SummonSource
		{
			get
			{
				throw null;
			}
		}

		public IConfigCard SummonCard
		{
			get
			{
				throw null;
			}
		}

		public int SummonCount
		{
			get
			{
				throw null;
			}
		}

		public bool OpponentSide
		{
			get
			{
				throw null;
			}
		}

		public bool AllowDeck
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilitySkillsInheritSource SkillsInheritSource
		{
			get
			{
				throw null;
			}
		}

		public AbilitySummoningObject()
		{
			throw null;
		}
	}
	internal class AbilitySupportBuff : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilitySupportBuff()
		{
			throw null;
		}
	}
	public class AbilitySupportParry : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilitySupportParry()
		{
			throw null;
		}
	}
	internal class AbilitySupportPurify : AbilitySuppressEffectObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilitySupportPurify()
		{
			throw null;
		}
	}
	internal class AbilitySuppressAbilityObject : AbilitySuppressEffectObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilitySuppressAbilityObject()
		{
			throw null;
		}
	}
	internal class AbilitySuppressEffectObject : AbilityBaseObject, IConfigAbilitySuppress
	{
		protected bool isShowFX;

		protected List<AbilitiesTargetTags> suppressTargetTags;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesTargetTags> SuppressTargetTags
		{
			get
			{
				throw null;
			}
		}

		public bool IsShowFX
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilitySuppressEffectObject()
		{
			throw null;
		}
	}
	internal class AbilityTankArmor : AbilityBaseObject, IConfigAbilityTankArmor
	{
		internal float armorChance;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public float ArmorChance
		{
			get
			{
				throw null;
			}
		}

		public AbilityTankArmor()
		{
			throw null;
		}
	}
	public class AbilityTrampleObject : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityTrampleObject()
		{
			throw null;
		}
	}
	internal class AbilityTransformationObject : AbilityBaseObject, IConfigAbilityTransformation
	{
		private ConfigEnums.AbilitySkillsInheritSource skillsInheritSource;

		private bool inheritEffects;

		private bool inheritDamage;

		private ConfigEnums.TransformMode transformInto;

		private CardConfig transformationCard;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.TransformMode TransformInto
		{
			get
			{
				throw null;
			}
		}

		public IConfigCard TransformationCard
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilitySkillsInheritSource SkillsInheritSource
		{
			get
			{
				throw null;
			}
		}

		public bool InheritEffects
		{
			get
			{
				throw null;
			}
		}

		public bool InheritDamage
		{
			get
			{
				throw null;
			}
		}

		public AbilityTransformationObject()
		{
			throw null;
		}
	}
	internal class AbilityTriggerObject : AbilityBaseObject, IConfigAbilityTrigger
	{
		protected List<AbilitiesWeightTags> triggerTags;

		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesWeightTags> WeightTags
		{
			get
			{
				throw null;
			}
		}

		protected override void OnValidate()
		{
			throw null;
		}

		public AbilityTriggerObject()
		{
			throw null;
		}
	}
	internal class AbilityWarriorSecondWind : AbilityBaseObject
	{
		public override ConfigEnums.AbilityType AbilityType
		{
			get
			{
				throw null;
			}
		}

		public AbilityWarriorSecondWind()
		{
			throw null;
		}
	}
	public class ConfigAdInterstitial : BaseConfig, IConfigAdInterstitial, IAutoConfigurable
	{
		internal List<ConfigAdInterstitialPlace> places;

		private Dictionary<string, ConfigAdInterstitialPlace> _placesCache;

		public IConfigAdInterstitialPlace GetPlace(string placeId)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigAdInterstitial()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigAdInterstitialPlace : IConfigAdInterstitialPlace
	{
		internal string placeId;

		internal bool isActive;

		public string PlaceId
		{
			get
			{
				throw null;
			}
		}

		public bool IsActive
		{
			get
			{
				throw null;
			}
		}

		public ConfigAdInterstitialPlace()
		{
			throw null;
		}
	}
	public class ConfigAdRewards : BaseConfig, IConfigAdRewards, IAutoConfigurable
	{
		internal List<ConfigAdRewardsPlace> places;

		internal List<ConfigAdRewardsBattleRewardCategory> battleRewardCategories;

		internal List<ConfigAdRewardsBattleRewardLoot> battleRewardLoots;

		private Dictionary<string, IConfigAdRewardsPlace> _placesCache;

		private Dictionary<string, IConfigAdRewardsBattleRewardCategory> _battleRewardCategoriesCache;

		private Dictionary<string, Dictionary<string, List<IConfigAdRewardsBattleRewardLoot>>> _battleRewardLootsCache;

		private Dictionary<string, IConfigAdRewardsPlace> PlacesCache
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigAdRewardsBattleRewardCategory> BattleRewardCategories
		{
			get
			{
				throw null;
			}
		}

		public IConfigAdRewardsPlace GetPlace(string placeId)
		{
			throw null;
		}

		public bool HasPlace(string placeId)
		{
			throw null;
		}

		public IConfigAdRewardsBattleRewardCategory GetCategory(string category)
		{
			throw null;
		}

		public IReadOnlyList<IConfigAdRewardsBattleRewardLoot> GetBattleRewardLoots(string placeId, string category)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigAdRewards()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigAdRewardsBattleRewardCategory : IConfigAdRewardsBattleRewardCategory
	{
		internal string category;

		internal int maxDailyRewards;

		internal int maxConsecutiveRewards;

		internal int cooldown;

		internal int skipCooldown;

		public string Category
		{
			get
			{
				throw null;
			}
		}

		public int MaxDailyRewards
		{
			get
			{
				throw null;
			}
		}

		public int MaxConsecutiveRewards
		{
			get
			{
				throw null;
			}
		}

		public int Cooldown
		{
			get
			{
				throw null;
			}
		}

		public int SkipCooldown
		{
			get
			{
				throw null;
			}
		}

		public ConfigAdRewardsBattleRewardCategory()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigAdRewardsBattleRewardLoot : IConfigAdRewardsBattleRewardLoot
	{
		internal string placeId;

		internal string category;

		internal string tag;

		internal DataLootConfig loot;

		public string PlaceId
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

		public string Tag
		{
			get
			{
				throw null;
			}
		}

		public IDataLootConfig Loot
		{
			get
			{
				throw null;
			}
		}

		public ConfigAdRewardsBattleRewardLoot()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigAdRewardsPlace : IConfigAdRewardsPlace
	{
		internal string placeId;

		internal bool isActive;

		internal int videoCount;

		internal int rewardParam;

		internal int extraParam;

		public string PlaceId
		{
			get
			{
				throw null;
			}
		}

		public bool IsActive
		{
			get
			{
				throw null;
			}
		}

		public int VideoCount
		{
			get
			{
				throw null;
			}
		}

		public int RewardParam
		{
			get
			{
				throw null;
			}
		}

		public int ExtraParam
		{
			get
			{
				throw null;
			}
		}

		public ConfigAdRewardsPlace()
		{
			throw null;
		}
	}
	public class AntiCheatConfig : BaseConfig, IAntiCheatConfig, IAutoConfigurable, IConfigServer
	{
		internal List<AntiCheatGroupConfig> groups;

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public JToken GetServerJson()
		{
			throw null;
		}

		public AntiCheatConfig()
		{
			throw null;
		}
	}
	public class AntiCheatIntervalConfig : BaseConfig, IAntiCheatIntervalConfig, IAutoConfigurable
	{
		internal List<ItemMap> items;

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public AntiCheatIntervalConfig()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ItemMap
	{
		private string Item;

		private int Quantity;

		private int day_1;

		private int day_2;

		private int day_3;

		private int day_4;

		private int day_5;

		private int day_6;

		private int day_7;

		private int day_14;

		private int day_30;

		private int allTime;

		public ItemMap()
		{
			throw null;
		}
	}
	[Serializable]
	public class AntiCheatGroupConfig
	{
		private string group;

		private float activeDayMult;

		private float activityTimeMult;

		private float ltvUsdMult;

		private float adMult;

		private float multiplierMistrust;

		private float multiplierCheater;

		private float addValue;

		public string Group
		{
			get
			{
				throw null;
			}
		}

		public float ActiveDayMult
		{
			get
			{
				throw null;
			}
		}

		public float ActivityTimeMult
		{
			get
			{
				throw null;
			}
		}

		public float LtvUsdMult
		{
			get
			{
				throw null;
			}
		}

		public float AdMult
		{
			get
			{
				throw null;
			}
		}

		public float MultiplierMistrust
		{
			get
			{
				throw null;
			}
		}

		public float MultiplierCheater
		{
			get
			{
				throw null;
			}
		}

		public float AddValue
		{
			get
			{
				throw null;
			}
		}

		public AntiCheatGroupConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class AssetBundlesConfigLegacy : IAssetBundles
	{
		[Serializable]
		public class BundlesLinks
		{
			public string version;

			public string link;

			public BundlesLinks()
			{
				throw null;
			}
		}

		[Serializable]
		public class Bundles : IBundles
		{
			private string _id;

			private List<Bundle> _bundle;

			private List<string> _removeBundle;

			public string Id
			{
				get
				{
					throw null;
				}
			}

			public IReadOnlyList<IBundle> Bundle
			{
				get
				{
					throw null;
				}
			}

			public IReadOnlyList<string> RemoveBundle
			{
				get
				{
					throw null;
				}
			}

			public Bundles(string id, List<Bundle> bundle, List<string> removeBundle)
			{
				throw null;
			}
		}

		[Serializable]
		public class Bundle : IBundle
		{
			private string _name;

			private int _size;

			private string _hash;

			private int _abGroup;

			public string Name
			{
				get
				{
					throw null;
				}
			}

			public int Size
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

			public int AbGroup
			{
				get
				{
					throw null;
				}
			}

			public Bundle(string name, int size, string hash, int abGroup)
			{
				throw null;
			}

			public Bundle()
			{
				throw null;
			}
		}

		private List<VersionConfig> versionConfigs;

		private List<Bundles> androidBundles;

		private List<Bundles> iosBundles;

		private List<string> actualVersions;

		public List<BundlesLinks> links;

		public IReadOnlyList<IVersionConfig> VersionConfigs
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IBundles> AndroidBundles
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IBundles> IOSBundles
		{
			get
			{
				throw null;
			}
		}

		public IBundles GetBundlesByID(string id, RuntimePlatform platform)
		{
			throw null;
		}

		public AssetBundlesConfigLegacy()
		{
			throw null;
		}
	}
	[Serializable]
	public class AvatarGroup : IAvatarGroup
	{
		private AvatarGroupType groupType;

		private string groupName;

		private AvatarConfig[] avatarConfigs;

		public AvatarGroupType GroupType
		{
			get
			{
				throw null;
			}
		}

		public string GroupName
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAvatarConfig> AvatarConfigs
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> AvatarIds
		{
			get
			{
				throw null;
			}
		}

		public AvatarGroup()
		{
			throw null;
		}
	}
	internal class ConfigAvatars : BaseConfig, IConfigAvatars
	{
		private AvatarGroup[] avatarGroups;

		public IReadOnlyList<IAvatarGroup> AvatarGroups
		{
			get
			{
				throw null;
			}
		}

		public ConfigAvatars()
		{
			throw null;
		}
	}
	public class ConfigBeta : BaseConfig, IConfigBeta, IConfigServer, IAutoConfigurable
	{
		internal bool isBetaAvailable;

		internal string betaAvailableVersion;

		internal List<string> deviceIds;

		public JToken GetServerJson()
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigBeta()
		{
			throw null;
		}
	}
	internal class CampaignChapter : BaseConfig, IConfigCampaignChapter
	{
		private bool complete;

		private string background;

		private string imageMapID;

		private string chapterBannerID;

		private List<int> levelsID;

		public bool Complete
		{
			get
			{
				throw null;
			}
		}

		public string Background
		{
			get
			{
				throw null;
			}
		}

		public string ImageID
		{
			get
			{
				throw null;
			}
		}

		public string ChapterBannerID
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> GetLevelsID
		{
			get
			{
				throw null;
			}
		}

		public CampaignChapter()
		{
			throw null;
		}
	}
	internal class CampaignConfig : BaseConfig, IConfigCampaign, IAutoConfigurable
	{
		private bool onlyNextVictoryBtn;

		private List<CampaignChapter> chapters;

		private List<Vector2> chaptersPositions;

		private List<ListVector2> dotsPositions;

		private List<DataLootStages> items;

		private List<CampaignStages> campaignStages;

		private readonly List<Dictionary<int, IConfigCampaignStage>> _stagesById;

		public bool OnlyNextVictoryBtn
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCampaignChapter> GetChapters
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<Vector2> GetChaptersPositions
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ListVector2> GetDotsPositions
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ICampaignStages> GetCampaignStages
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootStages> Items
		{
			get
			{
				throw null;
			}
		}

		public int Difficulty
		{
			get
			{
				throw null;
			}
		}

		private void DifficultClamp(ref int difficultClamp)
		{
			throw null;
		}

		public virtual void Init()
		{
			throw null;
		}

		public IConfigCampaignChapter GetChapter(int num)
		{
			throw null;
		}

		public IConfigCampaignStage GetStageData(int id, int difficult = -1)
		{
			throw null;
		}

		public IConfigCampaignStage GetStage(int episodeNum, int id, int difficult = -1)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCampaignStage> GetStages(int difficult = -1)
		{
			throw null;
		}

		public int DifficultyByStage(IConfigCampaignStage stage)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public CampaignConfig()
		{
			throw null;
		}
	}
	[Serializable]
	internal class CampaignStages : ICampaignStages
	{
		private List<CampaignStage> stages;

		public IReadOnlyList<IConfigCampaignStage> GetStages
		{
			get
			{
				throw null;
			}
		}

		public CampaignStages(List<CampaignStage> stages)
		{
			throw null;
		}
	}
	[Serializable]
	public class StageCardsConfig : IStageCardsConfig
	{
		private string name;

		private int level;

		private int count;

		private int rank;

		private int ascension;

		private int accuracyModifier;

		private int spellBlockModifier;

		private int criticalChanceModifier;

		private int criticalDamageModifier;

		private int antiCriticalChanceModifier;

		private int antiCriticalDamageModifier;

		private bool isLeader;

		private int godDeckPosition;

		public string Name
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

		public int Count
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

		public int Ascension
		{
			get
			{
				throw null;
			}
		}

		public int AccuracyModifier
		{
			get
			{
				throw null;
			}
		}

		public int SpellBlockModifier
		{
			get
			{
				throw null;
			}
		}

		public int CriticalChanceModifier
		{
			get
			{
				throw null;
			}
		}

		public int CriticalDamageModifier
		{
			get
			{
				throw null;
			}
		}

		public int AntiCriticalChanceModifier
		{
			get
			{
				throw null;
			}
		}

		public int AntiCriticalDamageModifier
		{
			get
			{
				throw null;
			}
		}

		public bool IsLeader
		{
			get
			{
				throw null;
			}
		}

		public int GodDeckPosition
		{
			get
			{
				throw null;
			}
		}

		public StageCardsConfig(string name)
		{
			throw null;
		}
	}
	public class CampaignStage : BaseConfig, IConfigCampaignStage
	{
		private int stageID;

		private bool randomPosition;

		private float powerDifferenceExponent;

		private List<StageCardsConfig> stageCardsConfigs;

		private int cardsForStars2;

		private int cardsForStars3;

		public int StageID
		{
			get
			{
				throw null;
			}
		}

		public bool RandomPosition
		{
			get
			{
				throw null;
			}
		}

		public float PowerDifferenceExponent
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IStageCardsConfig> StageCards
		{
			get
			{
				throw null;
			}
		}

		public int CardsForStars2
		{
			get
			{
				throw null;
			}
		}

		public int CardsForStars3
		{
			get
			{
				throw null;
			}
		}

		public CampaignStage()
		{
			throw null;
		}
	}
	[Serializable]
	public class AscensionConfig : IConfigAscension
	{
		public float StrengthMultiplier;

		public float AccuracyModifier;

		public float SpellBlockModifier;

		public float CritChanceModifier;

		public float CritDamageModifier;

		public float AntiCritChanceModifier;

		public float AntiCritDamageModifier;

		float IConfigAscension.StrengthMultiplier
		{
			get
			{
				throw null;
			}
		}

		float IConfigAscension.AccuracyModifier
		{
			get
			{
				throw null;
			}
		}

		float IConfigAscension.SpellBlockModifier
		{
			get
			{
				throw null;
			}
		}

		float IConfigAscension.CritChanceModifier
		{
			get
			{
				throw null;
			}
		}

		float IConfigAscension.CritDamageModifier
		{
			get
			{
				throw null;
			}
		}

		float IConfigAscension.AntiCritChanceModifier
		{
			get
			{
				throw null;
			}
		}

		float IConfigAscension.AntiCritDamageModifier
		{
			get
			{
				throw null;
			}
		}

		public AscensionConfig()
		{
			throw null;
		}
	}
	public class CardAbilityConfig : BaseConfig, IConfigCardAbility
	{
		private List<AbilitiesObjects> abilitiesObjects;

		public IReadOnlyList<IAbilitiesObjects> Abilities
		{
			get
			{
				throw null;
			}
		}

		public CardAbilityConfig()
		{
			throw null;
		}
	}
	public class CardConfig : BaseConfig, IConfigCard, IConfigServer
	{
		private bool complete;

		private string cardName;

		private string cardImage;

		private string cardImageUrl;

		private ConfigEnums.FractionType fractionType;

		private ConfigEnums.RarityType rarityType;

		private ConfigEnums.CardTypes cardType;

		private ConfigEnums.AttackTypes attackType;

		private int attackTargetCount;

		private ConfigEnums.AttackPattern attackPattern;

		private ConfigEnums.CardClassType classType;

		private int powerPoints;

		private int strength;

		private float strengthMod;

		private float accuracy;

		private float spellBlock;

		private float criticalChance;

		private float criticalDamage;

		private float antiCriticalChance;

		private float antiCriticalDamage;

		private int maxResurrectionCount;

		private SerializableDateTimeUtc unlockTime;

		private SerializableDateTimeUtc newTime;

		private string sources;

		private List<string> tags;

		private List<AbilitiesObjects> attackAbility;

		private List<AbilitiesObjects> passiveAbility1;

		private List<AbilitiesObjects> passiveAbility2;

		private List<AbilitiesObjects> leaderAbility;

		private List<AscensionConfig> ascensionInfo;

		public bool Complete
		{
			get
			{
				throw null;
			}
		}

		public string CardName
		{
			get
			{
				throw null;
			}
		}

		public string CardImage
		{
			get
			{
				throw null;
			}
		}

		public string CardImageUrl
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.FractionType FractionType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.RarityType RarityType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardTypes CardType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AttackTypes AttackType
		{
			get
			{
				throw null;
			}
		}

		public int AttackTargetCount
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AttackPattern AttackPattern
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardClassType ClassType
		{
			get
			{
				throw null;
			}
		}

		public int PowerPoints
		{
			get
			{
				throw null;
			}
		}

		public int Strength
		{
			get
			{
				throw null;
			}
		}

		public float StrengthMod
		{
			get
			{
				throw null;
			}
		}

		public float Accuracy
		{
			get
			{
				throw null;
			}
		}

		public float SpellBlock
		{
			get
			{
				throw null;
			}
		}

		public float CriticalChance
		{
			get
			{
				throw null;
			}
		}

		public float CriticalDamage
		{
			get
			{
				throw null;
			}
		}

		public float AntiCriticalChance
		{
			get
			{
				throw null;
			}
		}

		public float AntiCriticalDamage
		{
			get
			{
				throw null;
			}
		}

		public int MaxResurrectionCount
		{
			get
			{
				throw null;
			}
		}

		public string GetLocalizedName
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> Tags
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesObjects> AttackAbility
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesObjects> PassiveAbility1
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesObjects> PassiveAbility2
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAbilitiesObjects> LeaderAbility
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigAscension> AscensionInfo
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

		public string Sources
		{
			get
			{
				throw null;
			}
		}

		public bool IsNew(DateTime currentTime)
		{
			throw null;
		}

		public bool IsAvailable(DateTime currentTime)
		{
			throw null;
		}

		public IReadOnlyList<IAbilitiesObjects> GetAbilitiesBySlot(ConfigEnums.AbilitySlot slot, IConfig config)
		{
			throw null;
		}

		public IAbilitiesObjects GetAbilitiesByLevel(IReadOnlyList<IAbilitiesObjects> abilitiesObjects, int level, int ascension)
		{
			throw null;
		}

		private void OnValidate()
		{
			throw null;
		}

		public JToken GetServerJson()
		{
			throw null;
		}

		public CardConfig()
		{
			throw null;
		}
	}
	public class CardsConfigs : BaseConfig, IConfigCards, IAutoConfigurable
	{
		private List<CardConfig> cardsConfigs;

		public IReadOnlyList<IConfigCard> GetCardsConfigs
		{
			get
			{
				throw null;
			}
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public CardsConfigs()
		{
			throw null;
		}
	}
	public sealed class ConfigCardSkin : BaseConfig, IConfigCardSkin
	{
		private string skinId;

		private string cardId;

		private string spriteId;

		private int avatarId;

		private SerializableDateTimeUtc unlockTime;

		private ConfigEnums.RarityType rarityType;

		private List<ConfigCardSkinStatLevel> statLevels;

		public string SkinId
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

		public string SpriteId
		{
			get
			{
				throw null;
			}
		}

		public int AvatarId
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

		public ConfigEnums.RarityType RarityType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCardSkinStatLevel> StatLevels
		{
			get
			{
				throw null;
			}
		}

		public ConfigCardSkin()
		{
			throw null;
		}
	}
	public sealed class ConfigCardSkins : BaseConfig, IConfigCardSkins
	{
		private List<ConfigCardSkin> skins;

		private List<ConfigCardSkinUpgradeLevel> rareUpgradeLevels;

		private List<ConfigCardSkinUpgradeLevel> epicUpgradeLevels;

		private List<ConfigCardSkinUpgradeLevel> legendaryUpgradeLevels;

		private string rareSkinColorHex;

		private string epicSkinColorHex;

		private string legendarySkinColorHex;

		private ConfigEnums.ResourceType resetResourceType;

		private int resetResourcePrice;

		private int resourceConversionRate;

		private bool isCardSkinsLocked;

		private int avatarSkinUnlockLevel;

		public IReadOnlyList<IConfigCardSkin> Skins
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCardSkinUpgradeLevel> RareUpgradeLevels
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCardSkinUpgradeLevel> EpicUpgradeLevels
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCardSkinUpgradeLevel> LegendaryUpgradeLevels
		{
			get
			{
				throw null;
			}
		}

		public string RareSkinColorHex
		{
			get
			{
				throw null;
			}
		}

		public string EpicSkinColorHex
		{
			get
			{
				throw null;
			}
		}

		public string LegendarySkinColorHex
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType ResetResourceType
		{
			get
			{
				throw null;
			}
		}

		public int ResetResourcePrice
		{
			get
			{
				throw null;
			}
		}

		public int ResourceConversionRate
		{
			get
			{
				throw null;
			}
		}

		public bool IsCardSkinsLocked
		{
			get
			{
				throw null;
			}
		}

		public int AvatarSkinUnlockLevel
		{
			get
			{
				throw null;
			}
		}

		public ConfigCardSkins()
		{
			throw null;
		}
	}
	public sealed class ConfigCardSkinStatLevel : BaseConfig, IConfigCardSkinStatLevel
	{
		private int level;

		private ConfigEnums.AbilityStatsType primaryStatType;

		private float primaryStatValue;

		private ConfigEnums.AbilityStatsType bonusStatType;

		private float bonusStatValue;

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityStatsType PrimaryStatType
		{
			get
			{
				throw null;
			}
		}

		public float PrimaryStatValue
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.AbilityStatsType BonusStatType
		{
			get
			{
				throw null;
			}
		}

		public float BonusStatValue
		{
			get
			{
				throw null;
			}
		}

		public ConfigCardSkinStatLevel()
		{
			throw null;
		}
	}
	public sealed class ConfigCardSkinUpgradeLevel : BaseConfig, IConfigCardSkinUpgradeLevel
	{
		private int level;

		private int price;

		private ConfigEnums.ResourceType resourceType;

		public int Level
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

		public ConfigEnums.ResourceType ResourceType
		{
			get
			{
				throw null;
			}
		}

		public ConfigCardSkinUpgradeLevel()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigCompensation : IConfigCompensation
	{
		private string letterId;

		private SerializableDateTimeUtc startDate;

		private SerializableDateTimeUtc endDate;

		private ConfigCompensationGlobal globalCompensation;

		private List<ConfigCompensationCard> cardCompensations;

		private List<ConfigCompensationSetBonus> setBonusCompensations;

		private List<ConfigCompensationArtifact> artifactCompensations;

		public string LetterId
		{
			get
			{
				throw null;
			}
		}

		public DateTime? StartDate
		{
			get
			{
				throw null;
			}
		}

		public DateTime? EndDate
		{
			get
			{
				throw null;
			}
		}

		public IConfigCompensationGlobal GlobalCompensation
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCompensationCard> CardCompensations
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCompensationSetBonus> SetBonusCompensations
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCompensationArtifact> ArtifactCompensations
		{
			get
			{
				throw null;
			}
		}

		public ConfigCompensation()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigCompensationArtifact : ConfigCompensationBase, IConfigCompensationArtifact, IConfigCompensationBase
	{
		private string setId;

		private int countForCompensation;

		private bool isEquipped;

		public string SetId
		{
			get
			{
				throw null;
			}
		}

		public int CountForCompensation
		{
			get
			{
				throw null;
			}
		}

		public bool IsEquipped
		{
			get
			{
				throw null;
			}
		}

		public ConfigCompensationArtifact()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigCompensationBase : IConfigCompensationBase
	{
		private List<MailLootConfig> loot;

		private float ltv;

		public IReadOnlyList<IDataLootConfig> Loot
		{
			get
			{
				throw null;
			}
		}

		public float Ltv
		{
			get
			{
				throw null;
			}
		}

		public ConfigCompensationBase()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigCompensationCard : ConfigCompensationBase, IConfigCompensationCard, IConfigCompensationBase
	{
		private string cardId;

		private List<ConfigCompensationCardSkill> skillCompensations;

		public string CardId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCompensationCardSkill> SkillCompensations
		{
			get
			{
				throw null;
			}
		}

		public ConfigCompensationCard()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigCompensationCardSkill : ConfigCompensationBase, IConfigCompensationCardSkill, IConfigCompensationBase
	{
		private ConfigEnums.AbilitySlot skillSlot;

		private bool resetSkill;

		public ConfigEnums.AbilitySlot SkillSlot
		{
			get
			{
				throw null;
			}
		}

		public bool ResetSkill
		{
			get
			{
				throw null;
			}
		}

		public ConfigCompensationCardSkill()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigCompensationGlobal : ConfigCompensationBase, IConfigCompensationGlobal, IConfigCompensationBase
	{
		private int minRank;

		public int MinRank
		{
			get
			{
				throw null;
			}
		}

		public ConfigCompensationGlobal()
		{
			throw null;
		}
	}
	public class ConfigCompensations : BaseConfig, IConfigCompensations
	{
		private List<ConfigCompensation> compensations;

		public IReadOnlyList<IConfigCompensation> Compensations
		{
			get
			{
				throw null;
			}
		}

		public ConfigCompensations()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigCompensationSetBonus : ConfigCompensationBase, IConfigCompensationSetBonus, IConfigCompensationBase
	{
		private string setId;

		public string SetId
		{
			get
			{
				throw null;
			}
		}

		public ConfigCompensationSetBonus()
		{
			throw null;
		}
	}
	internal class ConfigLuckyBoard : BaseConfig, IConfigLuckyBoard
	{
		private int[] bestRewardSlots;

		public IReadOnlyList<int> BestRewardSlots
		{
			get
			{
				throw null;
			}
		}

		public ConfigLuckyBoard()
		{
			throw null;
		}
	}
	public class ConverterConfig : BaseConfig, IConfigConverter, IAutoConfigurable, ISerializationCallbackReceiver
	{
		private List<int> rarityToSunShardsAmounts;

		private List<int> rarityToSunShardsPrices;

		private List<ConverterItemConfig> items;

		private ConverterRankRarity[] converterRankRarities;

		private List<ObscuredInt> _obscuredRarityToSunShardsAmounts;

		private List<ObscuredInt> _obscuredRarityToSunShardsPrices;

		public string ShardFoodCategory
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigConverterItem> Items
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ObscuredInt> RarityToSunShardsAmounts
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ObscuredInt> RarityToSunShardsPrices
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

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConverterConfig()
		{
			throw null;
		}
	}
	internal class ActivityRewardsConfig : BaseConfig, IConfigActivityRewards, IAutoConfigurable
	{
		private List<ActivityRewardConfig> rewards;

		public IReadOnlyList<IActivityRewardConfig> Rewards
		{
			get
			{
				throw null;
			}
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ActivityRewardsConfig()
		{
			throw null;
		}
	}
	internal class AIConfig : BaseConfig, IConfigAI
	{
		private DataAI botCampaign;

		private DataAI playerCampaign;

		private List<AIDungeonConfig> dungeons;

		private DataAI botTower;

		private DataAI playerTower;

		private DataAI botPVP;

		private DataAI playerPVP;

		private DataAI botGuildBoss;

		private DataAI playerGuildBoss;

		private DataAI botGuildWar;

		private DataAI playerGuildWar;

		public IDataAI GetDataAI(ConfigEnums.GameMode mode, bool isBot, string dungeonId = "")
		{
			throw null;
		}

		public IDataAI CreateDataAI(ConfigEnums.AIMode mode, float difficulty, float perfectChance, float errorChance)
		{
			throw null;
		}

		public AIConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class AIDungeonConfig
	{
		private string id;

		private DataAI bot;

		private DataAI player;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public IDataAI Bot
		{
			get
			{
				throw null;
			}
		}

		public IDataAI Player
		{
			get
			{
				throw null;
			}
		}

		public AIDungeonConfig()
		{
			throw null;
		}
	}
	internal class CardUpgradeConfig : BaseConfig, IConfigCardUpgrade, IAutoConfigurable, ISerializationCallbackReceiver
	{
		private List<LevelExpList> cardLevelExp;

		private List<int> levelUpSacrificePrices;

		private List<int> levelUpSacrificeExp;

		private List<float> levelUpSacrificeExpMultByLevel;

		private List<int> evolveSacrificePrices;

		private List<int> abilityUpgradeSacrificePrices;

		private List<AscensionPrice> ascensionPrices;

		private List<SoulCraftPrice> soulCraftPrices;

		private List<EvolveClassPointsBonus> evolveClassPointsBonuses;

		private List<ObscuredInt> _obscuredLevelUpSacrificePrices;

		private List<ObscuredInt> _obscuredEvolveSacrificePrices;

		private List<ObscuredInt> _obscuredAbilityUpgradeSacrificePrices;

		private Dictionary<ConfigEnums.RarityType, EvolveClassPointsBonus> _evolveClassPointsBonuses;

		private const int brewIndex = 17;

		private List<int> _cardMaxLevel;

		public IReadOnlyList<int> CardMaxLevel
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ILevelExpList> CardLevelExp
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> LevelUpSacrificeExp
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<float> LevelUpSacrificeExpMultByLevel
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IAscensionPrice> AscensionPrices
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ISoulCraftPrice> SoulCraftPrices
		{
			get
			{
				throw null;
			}
		}

		public int GetBrewIndex
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ObscuredInt> LevelUpSacrificePrices
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ObscuredInt> EvolveSacrificePrices
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ObscuredInt> AbilityUpgradeSacrificePrices
		{
			get
			{
				throw null;
			}
		}

		public int CardBaseMaxLevel(IConfigTownHallCardLevelsCap capConfig)
		{
			throw null;
		}

		public int GetCardMaxLevel(int rank, ConfigEnums.RarityType rarityType, IConfigTownHallCardLevelsCap capConfig)
		{
			throw null;
		}

		public int GetCardLevelExp(int level, int rank)
		{
			throw null;
		}

		public void GetCardLevelByExp(int exp, int rank, int maxLevel, out int level, out int excessExp)
		{
			throw null;
		}

		public void GetCardLevelByExpClampToMaxLevel(int exp, int rank, int maxLevel, ConfigEnums.RarityType rarityType, IConfigTownHallCardLevelsCap capConfig, out int level, out int excessExp)
		{
			throw null;
		}

		public int GetEvolveClassPointsBonus(ConfigEnums.RarityType rarityType, int rank)
		{
			throw null;
		}

		public virtual void OnBeforeSerialize()
		{
			throw null;
		}

		public virtual void OnAfterDeserialize()
		{
			throw null;
		}

		protected void SetAscensionPricesRawData(List<List<int>> data)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public CardUpgradeConfig()
		{
			throw null;
		}
	}
	[Serializable]
	internal class LevelExpList : ILevelExpList
	{
		internal List<int> Values;

		IReadOnlyList<int> ILevelExpList.Values
		{
			get
			{
				throw null;
			}
		}

		public LevelExpList()
		{
			throw null;
		}
	}
	[Serializable]
	internal class AscensionPrice : IAscensionPrice, ISerializationCallbackReceiver
	{
		internal ConfigEnums.AttackTypes AttackType;

		internal bool IsHero;

		internal ConfigEnums.RarityType Rarity;

		internal int Ascension;

		internal List<ResourcePrice> PriceItems;

		private ObscuredInt _obscuredAscension;

		ConfigEnums.AttackTypes IAscensionPrice.AttackType
		{
			get
			{
				throw null;
			}
		}

		bool IAscensionPrice.IsHero
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.RarityType IAscensionPrice.Rarity
		{
			get
			{
				throw null;
			}
		}

		int IAscensionPrice.Ascension
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IResourcePrice> IAscensionPrice.PriceItems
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

		public AscensionPrice()
		{
			throw null;
		}
	}
	[Serializable]
	internal class SoulCraftPrice : ISoulCraftPrice, ISerializationCallbackReceiver
	{
		internal ConfigEnums.ResourceType TargetResourceType;

		internal int Price;

		private ObscuredInt _obscuredTargetResourceType;

		private ObscuredInt _obscuredPrice;

		ConfigEnums.ResourceType ISoulCraftPrice.TargetResourceType
		{
			get
			{
				throw null;
			}
		}

		int ISoulCraftPrice.Price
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

		public SoulCraftPrice()
		{
			throw null;
		}
	}
	[Serializable]
	internal class EvolveClassPointsBonus : IEvolveClassPointsBonus, ISerializationCallbackReceiver
	{
		internal ConfigEnums.RarityType RarityType;

		internal int Rank2;

		internal int Rank3;

		internal int Rank4;

		internal int Rank5;

		internal int Rank6;

		private ObscuredInt _obscuredRarityType;

		private ObscuredInt _obscuredRank2;

		private ObscuredInt _obscuredRank3;

		private ObscuredInt _obscuredRank4;

		private ObscuredInt _obscuredRank5;

		private ObscuredInt _obscuredRank6;

		ConfigEnums.RarityType IEvolveClassPointsBonus.RarityType
		{
			get
			{
				throw null;
			}
		}

		public int GetBonus(int rank)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public EvolveClassPointsBonus()
		{
			throw null;
		}
	}
	internal class CardUpgradeConfigRaw : CardUpgradeConfig
	{
		private List<List<int>> ascensionPricesRaw;

		public override void OnAfterDeserialize()
		{
			throw null;
		}

		public CardUpgradeConfigRaw()
		{
			throw null;
		}
	}
	public class ConfigAltarsUpgrade : ConfigGodsUpgrade
	{
		public ConfigAltarsUpgrade()
		{
			throw null;
		}
	}
	public class ConfigGodsUpgrade : BaseConfig, IConfigGodsUpgrade, IAutoConfigurable
	{
		private sealed class <GetAbilityRanks>d__13 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private int <>2__current;

			private int <>l__initialThreadId;

			public ConfigGodsUpgrade <>4__this;

			private string cardName;

			public string <>3__cardName;

			private ConfigEnums.AbilitySlot slot;

			public ConfigEnums.AbilitySlot <>3__slot;

			private RankData[] <rankData>5__2;

			private int <level>5__3;

			private int <i>5__4;

			int IEnumerator<int>.Current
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

			public <GetAbilityRanks>d__13(int <>1__state)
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

			IEnumerator<int> IEnumerable<int>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private List<RankData> strengthByRank;

		private List<ConfigGodsUpgradeLevel> levels;

		private List<InfoData> infos;

		private Dictionary<string, RankData[]> _godsLevelsConfig;

		private Dictionary<string, RankData[]> GodsLevelsConfig
		{
			get
			{
				throw null;
			}
		}

		public int GetStrength(string cardName, int rank, int level)
		{
			throw null;
		}

		public float GetGlobalStrengthMultipl(int level)
		{
			throw null;
		}

		public int GetAbilityLevel(string cardName, int rank, ConfigEnums.AbilitySlot slot)
		{
			throw null;
		}

		public int GetPromotePrice(int rank)
		{
			throw null;
		}

		public int GetPromoteReward(int rank)
		{
			throw null;
		}

		public int GetLevelUpPrice(int level)
		{
			throw null;
		}

		public int GetLevelUpReward(int level)
		{
			throw null;
		}

		public IEnumerable<int> GetAbilityRanks(string cardName, ConfigEnums.AbilitySlot slot)
		{
			throw null;
		}

		private Dictionary<string, RankData[]> CreateGodsLevelsConfig()
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigGodsUpgrade()
		{
			throw null;
		}
	}
	[Serializable]
	internal class RankData
	{
		public string Name;

		public int Rank;

		public int Strength;

		public int Attack;

		public int Passive1;

		public RankData()
		{
			throw null;
		}
	}
	[Serializable]
	internal class InfoData
	{
		public int Rank;

		public int Price;

		public int Reward;

		public InfoData()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGodsUpgradeLevel
	{
		private int level;

		private int price;

		private int reward;

		private float strengthMultiplier;

		private float globalStrengthMultiplier;

		public int Price
		{
			get
			{
				throw null;
			}
		}

		public int Reward
		{
			get
			{
				throw null;
			}
		}

		public float StrengthMultiplier
		{
			get
			{
				throw null;
			}
		}

		public float GlobalStrengthMultipl
		{
			get
			{
				throw null;
			}
		}

		public ConfigGodsUpgradeLevel()
		{
			throw null;
		}
	}
	public class ConfigLoreViewRewards : BaseConfig, IConfigLoreViewRewards, IAutoConfigurable
	{
		private List<LoreViewRewardConfig> loots;

		public ILoreViewRewardConfig GetRewardAtRank(int rank)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigLoreViewRewards()
		{
			throw null;
		}
	}
	internal class DailyEventsConfigs : BaseConfig, IConfigDailyEvents, IAutoConfigurable
	{
		private int towerFirstConst;

		private int towerSecondConst;

		private List<UnitsBucket> towerBuckets;

		private List<EventTowerFloor> towerFloors;

		private List<EventTowerCheckPoint> towerCheckPoints;

		private List<EventTowerFloor> _towerFloors;

		public int TowerFirstConst
		{
			get
			{
				throw null;
			}
		}

		public int TowerSecondConst
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IUnitsBucket> TowerBuckets
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IEventTowerFloor> TowerFloors
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IEventTowerCheckPoint> TowerCheckPoints
		{
			get
			{
				throw null;
			}
		}

		public IEventTowerFloor TowerLastFloorEndless
		{
			get
			{
				throw null;
			}
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public DailyEventsConfigs()
		{
			throw null;
		}
	}
	internal class DailyRewardsConfig : BaseConfig, IConfigDailyRewards, IAutoConfigurable
	{
		private int lineDays;

		private int blockDays;

		private List<DataLoot> rewards;

		public int LineDays
		{
			get
			{
				throw null;
			}
		}

		public int BlockDays
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLoot> Rewards
		{
			get
			{
				throw null;
			}
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public DailyRewardsConfig()
		{
			throw null;
		}
	}
	internal class DataConfig : BaseConfig, IConfigData, IAutoConfigurable
	{
		private List<InAppPrices> inAppPricesList;

		private List<string> inSubscribePricesList;

		private ExternalPurchaseBonus[] externalPurchaseBonusData;

		private List<DataPlayerRank> ranksData;

		private List<string> defaultCardIds;

		private List<DataDeckDefault> defaultDeck;

		private int defaultLevelOpen;

		private List<DataResource> defaultResources;

		private IReadOnlyList<IDataResource> _defaultResources;

		private IReadOnlyList<IDataDeckDefault> _defaultDeck;

		public IReadOnlyList<IDataPlayerRank> RanksData
		{
			get
			{
				throw null;
			}
		}

		public int DefaultLevelOpen
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> DefaultCardIds
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataResource> ResourceData
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataDeckDefault> DefaultDeck
		{
			get
			{
				throw null;
			}
		}

		public int GetResourceStartValue(ConfigEnums.ResourceType type)
		{
			throw null;
		}

		public int GetExpToRank(int rank)
		{
			throw null;
		}

		public int GetExpSumToRank(int rank)
		{
			throw null;
		}

		public int ClampExpToRank(int exp, out int reachedRank)
		{
			throw null;
		}

		public int GetRank(int rank, int exp)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public IInAppProductsConfig CreateInAppProductsConfig()
		{
			throw null;
		}

		public bool IsExternalShopAvailable(string productId, out IDataLootConfig bonus)
		{
			throw null;
		}

		public DataConfig()
		{
			throw null;
		}
	}
	public class DataSegmentsConfig : BaseConfig, IConfigDataSegments
	{
		private List<DataSegment> segments;

		public IReadOnlyList<IDataSegment> Segments
		{
			get
			{
				throw null;
			}
		}

		public DataSegmentsConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataSegment : IDataSegment
	{
		private string id;

		private List<DataSegmentConditionsGroup> groups;

		private List<SegmentAction> onSegmetnEnterActions;

		private List<SegmentAction> onSegmetnLeftActions;

		private bool isPaymentSegment;

		public string ID
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataSegmentConditionsGroup> Groups
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ISegmentAction> OnSegmetnEnterActions
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ISegmentAction> OnSegmetnLeftActions
		{
			get
			{
				throw null;
			}
		}

		public bool IsPaymentSegment
		{
			get
			{
				throw null;
			}
		}

		public DataSegment()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataSegmentConditionsGroup : IDataSegmentConditionsGroup
	{
		private List<DataSegmentCondition> conditionsions;

		public IReadOnlyList<IDataSegmentCondition> Conditionsions
		{
			get
			{
				throw null;
			}
		}

		public DataSegmentConditionsGroup()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataSegmentCondition : IDataSegmentCondition
	{
		private ConfigEnums.ConditionCompare segmentConditionCompare;

		private string statistic;

		private string value;

		public string Statistic
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ConditionCompare Operation
		{
			get
			{
				throw null;
			}
		}

		public string Value
		{
			get
			{
				throw null;
			}
		}

		public DataSegmentCondition()
		{
			throw null;
		}
	}
	[Serializable]
	public class SegmentAction : ISegmentAction
	{
		private ESegmentActionType actionType;

		private string modifierID;

		private string offerName;

		private float weightModifier;

		private int delay;

		private string triggerID;

		private string statistic;

		private int statisitcValue;

		private string offerGroup;

		public ESegmentActionType ActionType
		{
			get
			{
				throw null;
			}
		}

		public string ModifierID
		{
			get
			{
				throw null;
			}
		}

		public string OfferName
		{
			get
			{
				throw null;
			}
		}

		public float WeightModifier
		{
			get
			{
				throw null;
			}
		}

		public int Delay
		{
			get
			{
				throw null;
			}
		}

		public string TriggerID
		{
			get
			{
				throw null;
			}
		}

		public string Statistic
		{
			get
			{
				throw null;
			}
		}

		public int StatisticValue
		{
			get
			{
				throw null;
			}
		}

		public string OfferGroup
		{
			get
			{
				throw null;
			}
		}

		public SegmentAction()
		{
			throw null;
		}
	}
	[Serializable]
	public class ExternalPurchaseBonus
	{
		private string id;

		private DataLootConfig bonus;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public IDataLootConfig Bonus
		{
			get
			{
				throw null;
			}
		}

		public ExternalPurchaseBonus()
		{
			throw null;
		}
	}
	public class FusionConfig : BaseConfig, IConfigFusion, IAutoConfigurable
	{
		private List<FuseCardConfig> fusionCardConfig;

		IReadOnlyList<IConfigFuseCard> IConfigFusion.ConfigFuseCards
		{
			get
			{
				throw null;
			}
		}

		public IConfigFuseCard Get(string id)
		{
			throw null;
		}

		public IReadOnlyList<IConfigFuseCard> GetAllMainFuses()
		{
			throw null;
		}

		public IReadOnlyList<IConfigFuseCard> GetSubFuses(string id)
		{
			throw null;
		}

		public bool HaseFuseWithId(string id)
		{
			throw null;
		}

		public IConfigFuseResources GetResources(string fuseId, int slotIndex)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public FusionConfig()
		{
			throw null;
		}
	}
	public class AdConfig : BaseConfig, IAdConfig
	{
		private int afterBattleButtonsDelayMilliseconds;

		private int redealHideAutoplayDelayMilliseconds;

		private int adResurrectAutoplayDelayMilliseconds;

		private float adResurrectMaxCardPowerRatio;

		public int AfterBattleButtonsDelayMilliseconds
		{
			get
			{
				throw null;
			}
		}

		public int RedealHideAutoplayDelayMilliseconds
		{
			get
			{
				throw null;
			}
		}

		public int AdResurrectAutoplayDelayMilliseconds
		{
			get
			{
				throw null;
			}
		}

		public float AdResurrectMaxCardPowerRatio
		{
			get
			{
				throw null;
			}
		}

		public AdConfig()
		{
			throw null;
		}
	}
	public class ArenaPresetConfig : BaseConfig, IArenaPresetConfig
	{
		private int presetBattlesCount;

		private List<string> presetDecksJson;

		public int PresetBattlesCount
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> PresetDecksJson
		{
			get
			{
				throw null;
			}
		}

		public ArenaPresetConfig()
		{
			throw null;
		}
	}
	public class FightAnimationDataConfig : BaseConfig, IConfigFightAnimationData
	{
		private float speedForward_M;

		private float speedBack_M;

		private float scaleForward_M;

		private float scaleBack_M;

		private Ease easeForward_M;

		private Ease easeBack_M;

		private float speed_R;

		private Ease ease_R;

		private float scale_R;

		private float scaleTimeForward_R;

		private float scaleTimeBack_R;

		private float scaleDelay_R;

		private float scaleTarget;

		private float scaleTimeTarget;

		private float shakeTimeTarget;

		private float shakePowerTarget;

		private int shakeVibrateTarget;

		private float shakeDurationUI;

		private float shakeStrengthUI;

		private int shakeVibrateUI;

		private float guildBossShakeDurationUI;

		private float guildBossShakeStrengthUI;

		private int guildBossShakeVibrateUI;

		private float guildBossShakeRandomnessUI;

		public float SpeedForward_M
		{
			get
			{
				throw null;
			}
		}

		public float SpeedBack_M
		{
			get
			{
				throw null;
			}
		}

		public float ScaleForward_M
		{
			get
			{
				throw null;
			}
		}

		public float ScaleBack_M
		{
			get
			{
				throw null;
			}
		}

		public Ease EaseForward_M
		{
			get
			{
				throw null;
			}
		}

		public Ease EaseBack_M
		{
			get
			{
				throw null;
			}
		}

		public float Speed_R
		{
			get
			{
				throw null;
			}
		}

		public Ease Ease_R
		{
			get
			{
				throw null;
			}
		}

		public float Scale_R
		{
			get
			{
				throw null;
			}
		}

		public float ScaleTimeForward_R
		{
			get
			{
				throw null;
			}
		}

		public float ScaleTimeBack_R
		{
			get
			{
				throw null;
			}
		}

		public float ScaleDelay_R
		{
			get
			{
				throw null;
			}
		}

		public float ScaleTarget
		{
			get
			{
				throw null;
			}
		}

		public float ScaleTimeTarget
		{
			get
			{
				throw null;
			}
		}

		public float ShakeTimeTarget
		{
			get
			{
				throw null;
			}
		}

		public float ShakePowerTarget
		{
			get
			{
				throw null;
			}
		}

		public int ShakeVibrateTarget
		{
			get
			{
				throw null;
			}
		}

		public float ShakeDurationUI
		{
			get
			{
				throw null;
			}
		}

		public float ShakeStrengthUI
		{
			get
			{
				throw null;
			}
		}

		public int ShakeVibrateUI
		{
			get
			{
				throw null;
			}
		}

		public float GuildBossShakeDurationUI
		{
			get
			{
				throw null;
			}
		}

		public float GuildBossShakeStrengthUI
		{
			get
			{
				throw null;
			}
		}

		public int GuildBossShakeVibrateUI
		{
			get
			{
				throw null;
			}
		}

		public float GuildBossShakeRandomnessUI
		{
			get
			{
				throw null;
			}
		}

		public FightAnimationDataConfig()
		{
			throw null;
		}
	}
	internal class GameDataConfig : BaseConfig, IConfigGameData
	{
		private AdConfig adConfig;

		private FightAnimationDataConfig fightAnimationDataConfig;

		private ArenaPresetConfig arenaPresetConfig;

		public IConfigFightAnimationData FightAnimationDataConfig
		{
			get
			{
				throw null;
			}
		}

		public IAdConfig AdConfig
		{
			get
			{
				throw null;
			}
		}

		public IArenaPresetConfig ArenaPresetConfig
		{
			get
			{
				throw null;
			}
		}

		public GameDataConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class InAppPrices : IInAppPrices, ISerializationCallbackReceiver
	{
		private string id;

		private float price;

		private ObscuredFloat _obscuredPrice;

		string IInAppPrices.Id
		{
			get
			{
				throw null;
			}
		}

		float IInAppPrices.Price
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

		public InAppPrices()
		{
			throw null;
		}
	}
	[Serializable]
	public class InAppProductsConfig : IInAppProductsConfig, IConfigServer
	{
		private InAppPrices[] inAppPricesList;

		private string[] inSubscribePricesList;

		private HashSet<string> _subscriptionHashSet;

		public IReadOnlyList<IInAppPrices> InAppPricesList
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<string> SubscriptionProductsId
		{
			get
			{
				throw null;
			}
		}

		public bool IsSubscriptionProduct(string productId)
		{
			throw null;
		}

		public InAppProductsConfig()
		{
			throw null;
		}

		public InAppProductsConfig(IEnumerable<InAppPrices> inAppPrices, IEnumerable<string> inSubscribePrices)
		{
			throw null;
		}

		public JToken GetServerJson()
		{
			throw null;
		}
	}
	internal class LootConfig : BaseConfig, IConfigLoot, IAutoConfigurable
	{
		private List<GameItemGroup> groups;

		public IReadOnlyList<IGameItemGroup> Groups
		{
			get
			{
				throw null;
			}
		}

		public IGameItemGroup GetGroup(string groupId)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public LootConfig()
		{
			throw null;
		}
	}
	public class LootPackagesConfig : BaseConfig, ILootPackages, IAutoConfigurable
	{
		private List<LootPackageConfig> lootPackageConfig;

		private readonly Dictionary<string, ILootPackage> _lootPackageCache;

		public IReadOnlyList<ILootPackage> LootPackageConfigs
		{
			get
			{
				throw null;
			}
		}

		public ILootPackage Get(string id)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public LootPackagesConfig()
		{
			throw null;
		}
	}
	internal class MainConfig : BaseConfig, IConfigMain
	{
		public int maxPackageSize;

		public int maxPackageSizeNakama;

		public int syncDelayPassive;

		public int syncDelayActive;

		public int deckSyncDelay;

		public bool activeOnPay;

		public bool activeOnLink;

		public bool activeOnArena;

		private List<string> units;

		private List<DataRedirect> redirectsData;

		private List<ConfigEnums.ResourceType> possibleLootArena;

		private List<ConfigEnums.ResourceType> possibleLootDungeons;

		private List<string> possibleLootDungeonsCustom;

		private List<string> possibleLootTowerCustom;

		private bool useLegacyGetProfileLogic;

		private int changeNamePrice;

		private int minNameCharacters;

		private int maxNameCharacters;

		private int startCoins;

		private int skipCraftGems;

		private float towerCloseDelay;

		private float towerSkipDelay;

		private float maxDynamicPowerShift;

		private float strengthMultiplier;

		private float strengthMultiplierEpic;

		private float strengthMultiplierLegendary;

		private bool staminaCanOverflow;

		private int staminaRegenBaseValue;

		private int staminaArenaRegenBaseValue;

		private int commonChipRegenBaseValue;

		private int towerStaminaRegenBaseValue;

		private int arenaFreeRefreshBaseValue;

		private int fortuneSpinRefreshBaseValue;

		private int maxUnitsSlots;

		private int maxHeroesSlots;

		private int autoplayAvailableStartChapter;

		private int regenerationSkipTicketsCount;

		private float xpBoostProc;

		private int maxStaminaArena;

		private DataPrice towerPriceData;

		private int activeDaysHistoryLength;

		private int maxDungeonsAllEnergy;

		private int maxDungeonsFactionEnergy;

		private float modifierA;

		private float modifierB;

		private float modifierC;

		private float evolutionRatio;

		private string supportMail;

		private string subjectMail;

		private Color whiteColor;

		private Color greenColor;

		private Color redColor;

		private Color blackColor;

		private Color yellowColor;

		private Color violetColor;

		private Color missionOpenColor;

		private Color missionCompleteColor;

		private Color missionPreview;

		private Color defaultAbilityColor;

		private Color epicAbilityColor;

		private Color legendaryAbilityColor;

		private Color foilAbilityColor;

		private List<Color> rarityColors;

		private ConfigEnums.CardInfoPage codexWindow;

		private ConfigEnums.CardInfoPage summonWindow;

		private ConfigEnums.CardInfoPage liveOpsRewardWindow;

		private ConfigEnums.CardInfoPage offerWindow;

		private ConfigEnums.CardInfoPage fragmentWindow;

		private ConfigEnums.CardInfoPage possibleLoot;

		private ConfigEnums.CardInfoPage receivedLoot;

		private ConfigEnums.CardInfoPage summonResult;

		private ConfigEnums.CardInfoPage guildWindow;

		private List<GroupUpdateTime> groupUpdateTimes;

		private Dictionary<string, DateTime> _groupUpdateTimes;

		public int MaxPackageSize
		{
			get
			{
				throw null;
			}
		}

		public int MaxPackageSizeNakama
		{
			get
			{
				throw null;
			}
		}

		public int DeckSyncDelay
		{
			get
			{
				throw null;
			}
		}

		public bool ActiveOnPay
		{
			get
			{
				throw null;
			}
		}

		public bool ActiveOnLink
		{
			get
			{
				throw null;
			}
		}

		public bool ActiveOnArena
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> Units
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ConfigEnums.ResourceType> PossibleLootArena
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ConfigEnums.ResourceType> PossibleLootDungeons
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> PossibleLootDungeonsCustom
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> PossibleLootTowerCustom
		{
			get
			{
				throw null;
			}
		}

		public bool UseLegacyGetProfileLogic
		{
			get
			{
				throw null;
			}
		}

		public int MaxStaminaArena
		{
			get
			{
				throw null;
			}
		}

		public int RegenerationSkipTicketsCount
		{
			get
			{
				throw null;
			}
		}

		public float XPBoostProc
		{
			get
			{
				throw null;
			}
		}

		public int ChangeNamePrice
		{
			get
			{
				throw null;
			}
		}

		public int MinNameCharacters
		{
			get
			{
				throw null;
			}
		}

		public int MaxNameCharacters
		{
			get
			{
				throw null;
			}
		}

		public int StartCoins
		{
			get
			{
				throw null;
			}
		}

		public int SkipCraftGems
		{
			get
			{
				throw null;
			}
		}

		public float TowerCloseDelay
		{
			get
			{
				throw null;
			}
		}

		public float TowerSkipDelay
		{
			get
			{
				throw null;
			}
		}

		public float MaxDynamicPowerShift
		{
			get
			{
				throw null;
			}
		}

		public float StrengthMultiplier
		{
			get
			{
				throw null;
			}
		}

		public float StrengthMultiplierEpic
		{
			get
			{
				throw null;
			}
		}

		public float StrengthMultiplierLegendary
		{
			get
			{
				throw null;
			}
		}

		public bool StaminaCanOverflow
		{
			get
			{
				throw null;
			}
		}

		public int StaminaRegenBaseValue
		{
			get
			{
				throw null;
			}
		}

		public int StaminaArenaRegenBaseValue
		{
			get
			{
				throw null;
			}
		}

		public int FreeCommonChipRegenBaseValue
		{
			get
			{
				throw null;
			}
		}

		public int TowerStaminaRegenBaseValue
		{
			get
			{
				throw null;
			}
		}

		public int ArenaFreeRefreshBaseValue
		{
			get
			{
				throw null;
			}
		}

		public int FortuneSpinRefreshBaseValue
		{
			get
			{
				throw null;
			}
		}

		public int MaxUnitsSlots
		{
			get
			{
				throw null;
			}
		}

		public int MaxHeroesSlots
		{
			get
			{
				throw null;
			}
		}

		public int AutoplayAvailableStartChapter
		{
			get
			{
				throw null;
			}
		}

		public IDataPrice TowerPriceData
		{
			get
			{
				throw null;
			}
		}

		public int ActiveDaysHistoryLength
		{
			get
			{
				throw null;
			}
		}

		public int MaxDungeonsAllEnergy
		{
			get
			{
				throw null;
			}
		}

		public int MaxDungeonsFactionEnergy
		{
			get
			{
				throw null;
			}
		}

		public float ModifierA
		{
			get
			{
				throw null;
			}
		}

		public float ModifierB
		{
			get
			{
				throw null;
			}
		}

		public float ModifierC
		{
			get
			{
				throw null;
			}
		}

		public float EvolutionRatio
		{
			get
			{
				throw null;
			}
		}

		public string SupportMail
		{
			get
			{
				throw null;
			}
		}

		public string SubjectMail
		{
			get
			{
				throw null;
			}
		}

		public Color MissionOpenColor
		{
			get
			{
				throw null;
			}
		}

		public Color MissionCompleteColor
		{
			get
			{
				throw null;
			}
		}

		public Color MissionPreview
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<Color> RarityColors
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardInfoPage CodexWindow
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardInfoPage SummonWindow
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardInfoPage LiveOpsRewardWindow
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardInfoPage OfferWindow
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardInfoPage FragmentWindow
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardInfoPage PossibleLoot
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardInfoPage ReceivedLoot
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardInfoPage SummonResult
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.CardInfoPage GuildWindow
		{
			get
			{
				throw null;
			}
		}

		public IDataRedirect RedirectData(ConfigEnums.RedirectZone zone)
		{
			throw null;
		}

		public Color GetColor(ConfigEnums.ColorType colorType)
		{
			throw null;
		}

		public Color GetSkillColor(ConfigEnums.AbilityRarityType abilityRarityType)
		{
			throw null;
		}

		public DateTime GetGroupUpdateTime(string tag)
		{
			throw null;
		}

		public MainConfig()
		{
			throw null;
		}
	}
	public class MarketConfig : BaseConfig, IConfigMarket, IAutoConfigurable
	{
		private MarketRefreshConfig refreshConfig;

		private List<MarketSlotConfig> marketSlotsConfigs;

		private List<MarketGenerationConfig> marketGenerationConfigs;

		private List<MarketPriceSelectorConfig> priceSelectorConfigs;

		public int GetRefreshPrice
		{
			get
			{
				throw null;
			}
		}

		public int GetRefreshTimeMinutes
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigMarketSlot> MarketSlotsConfigs
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigMarketGeneration> MarketGenerationConfigs
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigMarketPriceSelector> PriceSelectorConfigs
		{
			get
			{
				throw null;
			}
		}

		public IConfigMarketGeneration GetGenerationMinMaxSlot(int slot, Dictionary<string, int> generatedLoot, IReadOnlyDictionary<string, int> buyCap)
		{
			throw null;
		}

		public int GetPrice(string priceSelector)
		{
			throw null;
		}

		private int GetRandomValue(List<int> weights)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public MarketConfig()
		{
			throw null;
		}
	}
	internal class OffersDataConfig : BaseConfig, IConfigOffersData, IAutoConfigurable, ISerializationCallbackReceiver
	{
		private int popUpShowCooldownMinutes;

		private int xpBoostPopupShowCooldownMinutes;

		private int showFirstPopUps;

		private int showSecondPopUps;

		private int showAfterPopUps;

		private int showMainMenuOffers;

		private int showGuildLobbyOffers;

		private List<OfferConfig> offersItemsConfigs;

		private List<OfferDynamicDataConfig> offerDynamicDataConfigs;

		private Dictionary<string, OfferConfig> _configsByID;

		private Dictionary<string, OfferConfig> _configsByProductID;

		private List<OfferConfig> _eventOffers;

		public int PopUpShowCooldownMinutes
		{
			get
			{
				throw null;
			}
		}

		public int XpBoostPopupShowCooldownMinutes
		{
			get
			{
				throw null;
			}
		}

		public int ShowFirstPopUps
		{
			get
			{
				throw null;
			}
		}

		public int ShowSecondPopUps
		{
			get
			{
				throw null;
			}
		}

		public int ShowAfterPopUps
		{
			get
			{
				throw null;
			}
		}

		public int ShowMainMenuOffers
		{
			get
			{
				throw null;
			}
		}

		public int ShowGuildLobbyOffers
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IOfferConfig> OffersItemsConfigs
		{
			get
			{
				throw null;
			}
		}

		public bool IsConfig(string id)
		{
			throw null;
		}

		public bool IsConfigFromTriggerId(string triggerId)
		{
			throw null;
		}

		public IOfferConfig GetConfig(string id)
		{
			throw null;
		}

		public IOfferConfig GetConfigByProductId(string productId)
		{
			throw null;
		}

		public IReadOnlyList<IOfferConfig> GetEventOffers()
		{
			throw null;
		}

		public string GetOfferIdByProductId(string productId)
		{
			throw null;
		}

		public void Initialize()
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public OffersDataConfig()
		{
			throw null;
		}
	}
	[Serializable]
	internal sealed class ConfigArenaLeagueDp : IConfigArenaLeagueDp
	{
		private DataTypes.Leagues league;

		private int[] deckPower;

		private int[] cups;

		private int dailyLossesCount;

		public DataTypes.Leagues League
		{
			get
			{
				throw null;
			}
		}

		public int[] DeckPower
		{
			get
			{
				throw null;
			}
		}

		public int[] Cups
		{
			get
			{
				throw null;
			}
		}

		public int DailyLossesCount
		{
			get
			{
				throw null;
			}
		}

		public ConfigArenaLeagueDp()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigArenaLeague : IConfigArenaLeague
	{
		internal DataTypes.Leagues league;

		internal int cups;

		internal int playerSpeed;

		internal int playerShift;

		internal int playerCurveMultiplier;

		internal int minRatingChange;

		internal float winMult;

		internal int deckBonus;

		internal int enemiesCount;

		internal float minRatingIncrementHard;

		internal float maxRatingIncrementHard;

		internal float minDPIncrementHard;

		internal float maxDPIncrementHard;

		internal float ratingStepHard;

		internal float dpStepHard;

		internal float minRatingIncrementMedium;

		internal float maxRatingIncrementMedium;

		internal float minDPMedium;

		internal float maxDPMedium;

		internal float ratingStepMedium;

		internal float dpStepMedium;

		internal float minRatingDecrementEasy;

		internal float maxRatingDecrementEasy;

		internal float minDPEasy;

		internal float maxDPEasy;

		internal float ratingStepEasy;

		internal float dpStepEasy;

		internal int rankSearchStep;

		internal string lootPackageRanking;

		internal string lootPackageTop100;

		internal string missionPrefix;

		internal List<DataLootConfig> rewardWin;

		DataTypes.Leagues IConfigArenaLeague.League
		{
			get
			{
				throw null;
			}
		}

		int IConfigArenaLeague.Cups
		{
			get
			{
				throw null;
			}
		}

		int IConfigArenaLeague.PlayerSpeed
		{
			get
			{
				throw null;
			}
		}

		int IConfigArenaLeague.PlayerShift
		{
			get
			{
				throw null;
			}
		}

		int IConfigArenaLeague.PlayerCurveMultiplier
		{
			get
			{
				throw null;
			}
		}

		int IConfigArenaLeague.MinRatingChange
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.WinMult
		{
			get
			{
				throw null;
			}
		}

		int IConfigArenaLeague.DeckBonus
		{
			get
			{
				throw null;
			}
		}

		int IConfigArenaLeague.EnemiesCount
		{
			get
			{
				throw null;
			}
		}

		int IConfigArenaLeague.RankSearchStep
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataLootConfig> IConfigArenaLeague.RewardWin
		{
			get
			{
				throw null;
			}
		}

		string IConfigArenaLeague.MissionPrefix
		{
			get
			{
				throw null;
			}
		}

		string IConfigArenaLeague.LootPackageRanking
		{
			get
			{
				throw null;
			}
		}

		string IConfigArenaLeague.LootPackageTop100
		{
			get
			{
				throw null;
			}
		}

		string IConfigArenaLeague.NameKey
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MinRatingIncrementHard
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MaxRatingIncrementHard
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MinDPIncrementHard
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MaxDPIncrementHard
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.RatingStepHard
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.DPStepHard
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MinRatingIncrementMedium
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MaxRatingIncrementMedium
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MinDPMedium
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MaxDPMedium
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.RatingStepMedium
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.DPStepMedium
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MinRatingDecrementEasy
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MaxRatingDecrementEasy
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MinDPEasy
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.MaxDPEasy
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.RatingStepEasy
		{
			get
			{
				throw null;
			}
		}

		float IConfigArenaLeague.DPStepEasy
		{
			get
			{
				throw null;
			}
		}

		public ConfigArenaLeague(List<DataLootConfig> rewardWin)
		{
			throw null;
		}

		public void UpdateFrom(ConfigArenaLeague originalLeague)
		{
			throw null;
		}
	}
	internal class PVPConfig : BaseConfig, IConfigPVP, IAutoConfigurable
	{
		private float minPowerMultiplier;

		private float maxPowerMultiplier;

		private float lowerShiftLimit;

		private float upperShiftLimit;

		private int enemyIdsBufferCount;

		private int ratingBottomLine;

		private List<int> leaguePoints;

		private int startCups;

		private int refreshCost;

		private List<ConfigArenaLeague> leagues;

		private ConfigArenaLeagueDp[] arenaLeagueDps;

		private int durationRanking;

		private bool separateRanking;

		private int separateRankingSeconds;

		private int refreshHistoryCount;

		private int leagueLastCount;

		private int maxLogsCount;

		private int dailyLossesCount;

		private float generateBotBasePower;

		private float generateBotTransitionValue;

		private float firstMult;

		private float secondMult;

		private int arenaRankingUpdateHours;

		private float enemiesRefreshDelay;

		private string matchmakingStart;

		private int matchmakingCount;

		private List<int> leaguesLevel;

		private List<int> leaguesRating;

		private List<double> leaguesPower;

		private List<string> userNames;

		private List<PVPFakeCardRarities> fakeCardRarities;

		private List<string> fakeSets;

		private float fakeLevelRandomFactor;

		private int fakeEquipmentLevelValue;

		private float fakeEquipmentLevelFactor;

		private float fakeEquipmentRarityFactor;

		private float fakeEquipmentRankFactor;

		private DataLoots leaguesLoot;

		public float MinPowerMultiplier
		{
			get
			{
				throw null;
			}
		}

		public float MaxPowerMultiplier
		{
			get
			{
				throw null;
			}
		}

		public float LowerShiftLimit
		{
			get
			{
				throw null;
			}
		}

		public float UpperShiftLimit
		{
			get
			{
				throw null;
			}
		}

		public int EnemyIdsBufferCount
		{
			get
			{
				throw null;
			}
		}

		public int RatingBottomLine
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> LeaguePoints
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigArenaLeague> Leagues
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigArenaLeagueDp> ArenaLeagueDps
		{
			get
			{
				throw null;
			}
		}

		public int MaxLogsCount
		{
			get
			{
				throw null;
			}
		}

		public int DailyLossesCount
		{
			get
			{
				throw null;
			}
		}

		float IConfigPVP.GenerateBotBasePower
		{
			get
			{
				throw null;
			}
		}

		float IConfigPVP.GenerateBotTransitionValue
		{
			get
			{
				throw null;
			}
		}

		float IConfigPVP.FirstMult
		{
			get
			{
				throw null;
			}
		}

		float IConfigPVP.SecondMult
		{
			get
			{
				throw null;
			}
		}

		int IConfigPVP.ArenaRankingUpdateHours
		{
			get
			{
				throw null;
			}
		}

		float IConfigPVP.EnemiesRefreshDelay
		{
			get
			{
				throw null;
			}
		}

		bool IConfigPVP.SeparateRanking
		{
			get
			{
				throw null;
			}
		}

		int IConfigPVP.SeparateRankingSeconds
		{
			get
			{
				throw null;
			}
		}

		public string MatchmakingStart
		{
			get
			{
				throw null;
			}
		}

		public int MatchmakingCount
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> LeaguesLevel
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> LeaguesRating
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<double> LeaguesPower
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> UserNames
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IPVPFakeCardRarities> FakeCardRarities
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> FakeSets
		{
			get
			{
				throw null;
			}
		}

		public float FakeLevelRandomFactor
		{
			get
			{
				throw null;
			}
		}

		public int FakeEquipmentLevelValue
		{
			get
			{
				throw null;
			}
		}

		public float FakeEquipmentLevelFactor
		{
			get
			{
				throw null;
			}
		}

		public float FakeEquipmentRarityFactor
		{
			get
			{
				throw null;
			}
		}

		public float FakeEquipmentRankFactor
		{
			get
			{
				throw null;
			}
		}

		public IDataLoots LeaguesLoot
		{
			get
			{
				throw null;
			}
		}

		public int StartCups
		{
			get
			{
				throw null;
			}
		}

		int IConfigPVP.DurationRanking
		{
			get
			{
				throw null;
			}
		}

		int IConfigPVP.RefreshHistoryCount
		{
			get
			{
				throw null;
			}
		}

		int IConfigPVP.RefreshCost
		{
			get
			{
				throw null;
			}
		}

		int IConfigPVP.LeagueLastCount
		{
			get
			{
				throw null;
			}
		}

		public IConfigArenaLeague GetLeague(DataTypes.Leagues league)
		{
			throw null;
		}

		public string GetArenaSeasonChest(DataTypes.Leagues league)
		{
			throw null;
		}

		public DataTypes.Leagues GetLeague(int cups)
		{
			throw null;
		}

		public JToken GetServerJson(string type = null)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public PVPConfig()
		{
			throw null;
		}
	}
	internal class RankLocksConfig : BaseConfig, IConfigRankLocks
	{
		private RankLock[] locks;

		private SerializableDateTimeUtc newbieUnclockDate;

		private bool isDeepLinkingEnabled;

		public IRankLock[] Locks
		{
			get
			{
				throw null;
			}
		}

		public DateTime NewbieUnlockDate
		{
			get
			{
				throw null;
			}
		}

		public bool IsDeepLinkingEnabled
		{
			get
			{
				throw null;
			}
		}

		public IRankLock Get(ConfigEnums.LockFeature feature)
		{
			throw null;
		}

		public RankLocksConfig()
		{
			throw null;
		}
	}
	[Serializable]
	internal class RankLock : IRankLock
	{
		private ConfigEnums.LockFeature lockFeature;

		private int rank;

		private int stage;

		private int visibleRank;

		private int visibleStage;

		private bool isShowWindow;

		private bool isShowAtRankUpWindow;

		private bool isCheckBanned;

		private string image;

		private string label;

		private string description;

		private string popUpTag;

		public ConfigEnums.LockFeature LockFeature
		{
			get
			{
				throw null;
			}
		}

		public LockMode Mode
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

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public int Stage
		{
			get
			{
				throw null;
			}
		}

		public int VisibleRank
		{
			get
			{
				throw null;
			}
		}

		public int VisibleStage
		{
			get
			{
				throw null;
			}
		}

		public bool IsShowWindow
		{
			get
			{
				throw null;
			}
		}

		public bool IsShowAtRankUpWindow
		{
			get
			{
				throw null;
			}
		}

		public bool IsCheckBanned
		{
			get
			{
				throw null;
			}
		}

		public string Image
		{
			get
			{
				throw null;
			}
		}

		public string Label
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

		public string PopUpTag
		{
			get
			{
				throw null;
			}
		}

		public RankLock()
		{
			throw null;
		}
	}
	internal class SummonConfig : BaseConfig, IConfigSummon, IAutoConfigurable
	{
		private sealed class <>c__DisplayClass14_0
		{
			public IModuleConfigCards configCards;

			public Func<string, CardConfig> <>9__0;

			public <>c__DisplayClass14_0()
			{
				throw null;
			}

			internal CardConfig <GetCards>b__0(string x)
			{
				throw null;
			}
		}

		private sealed class <GetCards>d__14 : IEnumerable<DataSummonCard>, IEnumerable, IEnumerator<DataSummonCard>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private DataSummonCard <>2__current;

			private int <>l__initialThreadId;

			private IModuleConfigCards configCards;

			public IModuleConfigCards <>3__configCards;

			private IDataSummonPanelConfig summonPanelConfig;

			public IDataSummonPanelConfig <>3__summonPanelConfig;

			private <>c__DisplayClass14_0 <>8__1;

			private IEnumerator<IDataSummonItem> <>7__wrap1;

			DataSummonCard IEnumerator<DataSummonCard>.Current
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

			public <GetCards>d__14(int <>1__state)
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

			IEnumerator<DataSummonCard> IEnumerable<DataSummonCard>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private sealed class <GetGuaranteedSummonRarity>d__13 : IEnumerable<ConfigEnums.SummonRarityType>, IEnumerable, IEnumerator<ConfigEnums.SummonRarityType>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ConfigEnums.SummonRarityType <>2__current;

			private int <>l__initialThreadId;

			private string summonType;

			public string <>3__summonType;

			ConfigEnums.SummonRarityType IEnumerator<ConfigEnums.SummonRarityType>.Current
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

			public <GetGuaranteedSummonRarity>d__13(int <>1__state)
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

			IEnumerator<ConfigEnums.SummonRarityType> IEnumerable<ConfigEnums.SummonRarityType>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		protected List<DataSummonPanelConfig> summonPanelConfigs;

		protected List<DataSummonPanels> summoningPanels;

		private List<DataSummonEvent> summonEvents;

		private bool _is3DChip;

		private bool _canPurchaseChipsViaGems;

		public IReadOnlyList<IDataSummonPanelConfig> SummonPanelConfigs
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataSummonPanel> SummonPanels
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataSummonEvent> SummonEvents
		{
			get
			{
				throw null;
			}
		}

		public void InitSummonPanelConfigs(IDataSummonPanel summonPanel, IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards)
		{
			throw null;
		}

		public IDataSummonEvent GetSummonEvent(string id)
		{
			throw null;
		}

		public IEnumerable<ConfigEnums.SummonRarityType> GetGuaranteedSummonRarity(string summonType)
		{
			throw null;
		}

		private IEnumerable<DataSummonCard> GetCards(IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public SummonConfig()
		{
			throw null;
		}
	}
	internal class SummonConfigRaw : SummonConfig, ISerializationCallbackReceiver
	{
		private const string HERO = "Hero";

		private const string REGULAR = "Regular";

		private const string ELITE = "Elite";

		private const string PREMIUM = "Premium";

		private SummonProbabilityRaw[] summonProbabilityRegular;

		private SummonProbabilityRaw[] summonProbabilityElite;

		private SummonProbabilityRaw[] summonProbabilityHero;

		private SummonProbabilityRaw[] summonProbabilityPremium;

		private SummonCardsRaw[] summonCardsRegular;

		private SummonCardsRaw[] summonCardsElite;

		private SummonCardsRaw[] summonCardsHero;

		private SummonCardsRaw[] summonCardsPremium;

		private SummonPriceRaw summonPrice;

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		private DataSummonPanelConfig CreteSummonPanels(string name, SummonProbabilityRaw[] probabilitys, SummonCardsRaw[] cards, string price)
		{
			throw null;
		}

		private DataSummonItem CreteSummonPanel(SummonProbabilityRaw probability, SummonCardsRaw card, ConfigEnums.SummonRarityType summonRarityType)
		{
			throw null;
		}

		private ConfigEnums.SummonRarityType GetSummonRarityType(string name, ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		public SummonConfigRaw()
		{
			throw null;
		}
	}
	[Serializable]
	internal class SummonProbabilityRaw
	{
		public ConfigEnums.RarityType rarity;

		public float firstCycleMult;

		public float[] probability;

		public SummonProbabilityRaw()
		{
			throw null;
		}
	}
	[Serializable]
	internal class SummonCardsRaw
	{
		public ConfigEnums.RarityType rarity;

		public List<string> cards;

		public SummonCardsRaw()
		{
			throw null;
		}
	}
	[Serializable]
	internal class SummonPriceRaw
	{
		public bool isPriceGem;

		public string regularPrice;

		public string elitePrice;

		public string heroPrice;

		public string premiumPrice;

		public SummonPriceRaw()
		{
			throw null;
		}
	}
	public class ConfigDecks : BaseConfig, IConfigDecks, IConfigServer
	{
		internal List<string> decks;

		internal bool isGodDeckFull;

		public bool IsGodDeckFull
		{
			get
			{
				throw null;
			}
		}

		public JToken GetServerJson()
		{
			throw null;
		}

		public ConfigDecks()
		{
			throw null;
		}
	}
	internal class DungeonChapter : CampaignChapter, IConfigDungeonChapter, IConfigCampaignChapter
	{
		private string id;

		private string mapIconId;

		private Color mapIconColor;

		internal string hubId;

		internal List<string> cardTags;

		internal ConfigEnums.ResourceType energy;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public string MapIconId
		{
			get
			{
				throw null;
			}
		}

		public Color MapIconColor
		{
			get
			{
				throw null;
			}
		}

		public string HubId
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> CardTags
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType Energy
		{
			get
			{
				throw null;
			}
		}

		public DungeonChapter()
		{
			throw null;
		}
	}
	internal class DungeonsConfig : CampaignConfig, IConfigDungeons, IConfigCampaign
	{
		internal List<DungeonConfig> dungeonsData;

		private bool isDungeonFactionsLocked;

		private readonly List<Dictionary<int, IConfigCampaignStage>> _stagesById;

		private Dictionary<string, IDungeonConfig> dungeonsDataCache;

		private readonly List<ICampaignStages> _dungeonStages;

		IReadOnlyList<IDungeonConfig> IConfigDungeons.DungeonsData
		{
			get
			{
				throw null;
			}
		}

		public new IReadOnlyList<IConfigDungeonChapter> GetChapters
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDungeonConfig> GetDungeonData
		{
			get
			{
				throw null;
			}
		}

		public bool IsDungeonFactionsLocked
		{
			get
			{
				throw null;
			}
		}

		public IDungeonConfig GetDungeonDataById(string id)
		{
			throw null;
		}

		public new IConfigDungeonChapter GetChapter(int num)
		{
			throw null;
		}

		public override void Init()
		{
			throw null;
		}

		public IConfigCampaignStage GetStageData(int id)
		{
			throw null;
		}

		public IConfigCampaignStage GetStage(int episodeNum, int id)
		{
			throw null;
		}

		public IReadOnlyList<IConfigCampaignStage> GetStages()
		{
			throw null;
		}

		public DungeonsConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigEquipment : BaseConfig, IConfigEquipment
	{
		private SetEquipmentConfigs setEquipmentConfig;

		private EquipmentPrimaryStatGenerationConfig equipmentPrimaryStatGenerationConfig;

		private EquipmentSecondaryStatGenerationConfig equipmentSecondaryStatGenerationConfig;

		private ItemGenerationDefinitionsConfig itemGenerationDefinitionsConfig;

		private ItemGenerationWeightsConfig itemGenerationWeights;

		private EquipmentTableConfig equipmentTableConfig;

		private int maxSlots;

		private List<string> notStackTags;

		private List<string> notHeroTags;

		private List<EquipmentRarityConfig> rarityConfigs;

		private List<EquipmentLockSlotConfig> lockSlotConfigs;

		private List<int> upgradeOptionsLockByRank;

		public IConfigsSetEquipment SetEquipmentConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigEquipmentPrimaryStatGeneration EquipmentPrimaryStatGenerationConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigEquipmentSecondaryStatGeneration EquipmentSecondaryStatGenerationConfigs
		{
			get
			{
				throw null;
			}
		}

		public IConfigItemGenerationDefinitions ItemGenerationDefinitionsConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigItemGenerationWeights ItemGenerationWeights
		{
			get
			{
				throw null;
			}
		}

		public IConfigEquipmentTable EquipmentTableConfig
		{
			get
			{
				throw null;
			}
		}

		public int MaxSlots
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> NotStackTags
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> NotHeroTags
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> UpgradeOptionsLockByRank
		{
			get
			{
				throw null;
			}
		}

		public IEquipmentRarityConfig GetRarityConfig(EquipmentRarity rarity)
		{
			throw null;
		}

		public IConfigEquipmentLockSlot GetLockSlotInfo(EquipmentSlot slot)
		{
			throw null;
		}

		public ConfigEquipment()
		{
			throw null;
		}
	}
	public class EquipmentPrimaryStatGenerationConfig : BaseConfig, IConfigEquipmentPrimaryStatGeneration, IAutoConfigurable
	{
		private List<EquipmentPrimaryStatConfig> equipmentPrimaryStatConfigs;

		private List<EquipmentPrimaryStatConfig>[,,] _statsMap;

		private List<EquipmentPrimaryStatConfig>[,,] StatsMap
		{
			get
			{
				throw null;
			}
		}

		public float GetValue(int rank, int level, EquipmentSlot slot, EquipmentAttributeType attributeType)
		{
			throw null;
		}

		private EquipmentPrimaryStatConfig GetEquipmentPrimaryStatConfig(int rank, int level, EquipmentSlot slot, EquipmentAttributeType attributeType)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public EquipmentPrimaryStatGenerationConfig()
		{
			throw null;
		}
	}
	public class EquipmentSecondaryStatGenerationConfig : BaseConfig, IConfigEquipmentSecondaryStatGeneration, IAutoConfigurable
	{
		private List<RandomMultiplier> randomMultipliers;

		private List<EquipmentSecondaryStatConfig> equipmentSecondaryStatConfigs;

		private List<EquipmentSecondaryStatLevelConfig> equipmentSecondaryStatLevelConfigs;

		private List<EquipmentSecondaryStatLevelConfig>[,,] _levelMap;

		private List<EquipmentSecondaryStatConfig>[,] _statsMap;

		private List<EquipmentSecondaryStatConfig>[,] StatsMap
		{
			get
			{
				throw null;
			}
		}

		private List<EquipmentSecondaryStatLevelConfig>[,,] LevelMap
		{
			get
			{
				throw null;
			}
		}

		public int GetLevel(EquipmentRarity rarity, int level, int index, EquipmentSlot slot)
		{
			throw null;
		}

		public float GetValue(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, int attributeLevel, IGameRandom random)
		{
			throw null;
		}

		private EquipmentSecondaryStatLevelConfig GetEquipmentSecondaryStatLevelConfig(EquipmentRarity rarity, int level, int index, EquipmentSlot slot)
		{
			throw null;
		}

		private EquipmentSecondaryStatConfig GetEquipmentSecondaryStatConfigs(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType)
		{
			throw null;
		}

		private float GetValue(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, IGameRandom random)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public EquipmentSecondaryStatGenerationConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class BasePriceConfig : ISerializationCallbackReceiver
	{
		private int sellCoin;

		private int buyCoin;

		private ObscuredInt _obscuredSellCoin;

		private ObscuredInt _obscuredBuyCoin;

		public int SellCoin
		{
			get
			{
				throw null;
			}
		}

		public int BuyCoin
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

		public BasePriceConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class CounterWeightsConfig
	{
		private int level;

		private List<int> weights;

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public List<int> Weights
		{
			get
			{
				throw null;
			}
		}

		public void Add(int weight)
		{
			throw null;
		}

		public CounterWeightsConfig()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ExtraSellPriceByLevelConfig : ISerializationCallbackReceiver
	{
		private int level;

		private int price;

		private ObscuredInt _obscuredLevel;

		private ObscuredInt _obscuredPrice;

		public int Level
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

		public ExtraSellPriceByLevelConfig(int level, int price)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ExtraSellPriceByRankAndLevelConfig
	{
		private int rank;

		private List<ExtraSellPriceByLevelConfig> prices;

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public List<ExtraSellPriceByLevelConfig> Prices
		{
			get
			{
				throw null;
			}
		}

		public void Add(ExtraSellPriceByLevelConfig upgradePriceByLevelConfig)
		{
			throw null;
		}

		public ExtraSellPriceByRankAndLevelConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class RankMultiplierConfig
	{
		private int rank;

		private float multiplier;

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public float Multiplier
		{
			get
			{
				throw null;
			}
		}

		public RankMultiplierConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class RarityMultiplierConfig
	{
		private EquipmentRarity rarity;

		private float multiplier;

		public EquipmentRarity Rarity
		{
			get
			{
				throw null;
			}
		}

		public float Multiplier
		{
			get
			{
				throw null;
			}
		}

		public RarityMultiplierConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class SetMultiplierConfig
	{
		private string setId;

		private float multiplier;

		public string SetId
		{
			get
			{
				throw null;
			}
		}

		public float Multiplier
		{
			get
			{
				throw null;
			}
		}

		public SetMultiplierConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class SlotMultiplierConfig
	{
		private EquipmentSlot slot;

		private float multiplier;

		public EquipmentSlot Slot
		{
			get
			{
				throw null;
			}
		}

		public float Multiplier
		{
			get
			{
				throw null;
			}
		}

		public SlotMultiplierConfig()
		{
			throw null;
		}
	}
	[Serializable]
	internal class UpgradePriceByLevelConfig : ISerializationCallbackReceiver
	{
		private int level;

		private int price;

		private ObscuredInt _obscuredLevel;

		private ObscuredInt _obscuredPrice;

		public int Level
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

		public UpgradePriceByLevelConfig(int level, int price)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	internal class UpgradePriceByRankAndLevelConfig
	{
		private int rank;

		private List<UpgradePriceByLevelConfig> prices;

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public List<UpgradePriceByLevelConfig> Prices
		{
			get
			{
				throw null;
			}
		}

		public void Add(UpgradePriceByLevelConfig upgradePriceByLevelConfig)
		{
			throw null;
		}

		public UpgradePriceByRankAndLevelConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class EquipmentTableConfig : BaseConfig, IConfigEquipmentTable, IAutoConfigurable
	{
		private List<UpgradePriceByRankAndLevelConfig> upgradePriceByRankAndLevels;

		private List<RarityMultiplierConfig> rarityMultipliers;

		private List<SetMultiplierConfig> setMultipliers;

		private List<RankMultiplierConfig> rankMultipliers;

		private List<SlotMultiplierConfig> slotMultipliers;

		private BasePriceConfig basePrices;

		private List<CounterWeightsConfig> counterWeights;

		private List<ExtraSellPriceByRankAndLevelConfig> extraSellPriceByRankAndLevels;

		private Dictionary<EquipmentRarity, int[]> _attributeLevelBuyRarity;

		public int GetAttributeLevelByRarity(EquipmentRarity rarity, int number)
		{
			throw null;
		}

		public int GetSellPrice(IDataModelEquipment equipment)
		{
			throw null;
		}

		public int GetBuyPrice(IDataModelEquipment equipment)
		{
			throw null;
		}

		private (float, float, float, float) GetEquipmentMultiplier(IDataModelEquipment equipment)
		{
			throw null;
		}

		public int GetPriceLevelUp(IDataModelEquipment equipment)
		{
			throw null;
		}

		public int GetRandomWeightsValue(int level, IGameRandom random)
		{
			throw null;
		}

		private int GetRandomValue(List<int> weights, IGameRandom random)
		{
			throw null;
		}

		private int GetExtraSellPrice(IDataModelEquipment equipment)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public EquipmentTableConfig()
		{
			throw null;
		}
	}
	public class ItemGenerationDefinitionsConfig : BaseConfig, IConfigItemGenerationDefinitions, IAutoConfigurable
	{
		private List<ItemGenerationDefinitionConfig> _itemGenerationDefinitionConfig;

		public IReadOnlyList<IConfigItemGenerationDefinition> ItemGenerationDefinitionConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigItemGenerationDefinition Get(string id)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ItemGenerationDefinitionsConfig()
		{
			throw null;
		}
	}
	public class ItemGenerationWeightsConfig : BaseConfig, IConfigItemGenerationWeights, IAutoConfigurable
	{
		private List<ItemGenerationWeightConfig> itemGenerationWeight;

		public IReadOnlyList<IConfigItemGenerationWeight> ItemGenerationWeight
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigItemGenerationWeight> Get(string id, ConfigEnums.WeightItemType type)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ItemGenerationWeightsConfig()
		{
			throw null;
		}
	}
	[Serializable]
	internal sealed class SetEquipmentAutoEquipTag : IConfigSetEquipmentAutoEquipTag
	{
		private string tag;

		private float weight;

		string IConfigSetEquipmentAutoEquipTag.Tag
		{
			get
			{
				throw null;
			}
		}

		float IConfigSetEquipmentAutoEquipTag.Weight
		{
			get
			{
				throw null;
			}
		}

		public SetEquipmentAutoEquipTag()
		{
			throw null;
		}
	}
	public class SetEquipmentConfig : BaseConfig, IConfigSetEquipment
	{
		private string id;

		private string iconName;

		private string textIconName;

		private Color iconColor;

		private ConfigEnums.FractionType fraction;

		private int countToBonus;

		private List<EquipmentEffectConfig> effectConfigs;

		private List<AbilityBaseObject> abilities;

		private List<EquipmentElementConfig> equipmentElement;

		private float autoEquipWeight;

		private List<SetEquipmentAutoEquipTag> autoEquipTags;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		string IConfigSetEquipment.IconName
		{
			get
			{
				throw null;
			}
		}

		string IConfigSetEquipment.TextIconName
		{
			get
			{
				throw null;
			}
		}

		Color IConfigSetEquipment.IconColor
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.FractionType IConfigSetEquipment.Fraction
		{
			get
			{
				throw null;
			}
		}

		int IConfigSetEquipment.CountToBonus
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigEquipmentEffect> IConfigSetEquipment.Effects
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigAbilityBase> IConfigSetEquipment.Abilities
		{
			get
			{
				throw null;
			}
		}

		float IConfigSetEquipment.AutoEquipWeight
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigSetEquipmentAutoEquipTag> IConfigSetEquipment.AutoEquipTags
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigEquipmentElement> IConfigSetEquipment.EquipmentElement
		{
			get
			{
				throw null;
			}
		}

		public string NameLocKey
		{
			get
			{
				throw null;
			}
		}

		public string DescriptionLocKey
		{
			get
			{
				throw null;
			}
		}

		public IConfigEquipmentElement GetEquipmentElementConfig(EquipmentSlot slot)
		{
			throw null;
		}

		public SetEquipmentConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class SetEquipmentConfigs : BaseConfig, IConfigsSetEquipment
	{
		private Dictionary<string, IConfigSetEquipment> _setsCache;

		private List<SetEquipmentConfig> setEquipmentConfigs;

		IReadOnlyList<IConfigSetEquipment> IConfigsSetEquipment.SetEquipmentConfigs
		{
			get
			{
				throw null;
			}
		}

		public IConfigSetEquipment Get(string setId)
		{
			throw null;
		}

		public SetEquipmentConfigs()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigFoil : BaseConfig, IConfigFoil, IAutoConfigurable
	{
		internal ConfigEnums.ResourceType essenceResourceType;

		internal string essenceShopPackCategory;

		internal List<ConfigFoilLevel> configFoilLevels;

		private ConfigFoilLevel[] _foilLevelConfigsCache;

		public ConfigEnums.ResourceType EssenceResourceType
		{
			get
			{
				throw null;
			}
		}

		public string EssenceShopPackCategory
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigFoilLevel> ConfigFoilLevels
		{
			get
			{
				throw null;
			}
		}

		public int MaxFoilLevel
		{
			get
			{
				throw null;
			}
		}

		private ConfigFoilLevel[] FoilLevelConfigsCache
		{
			get
			{
				throw null;
			}
		}

		public IConfigFoilLevel GetFoilLevelConfigByLevel(int foilLevel)
		{
			throw null;
		}

		public bool IsMaxFoilLevel(int foilLevel)
		{
			throw null;
		}

		public int CalculateReturnEssenceAmount(ConfigEnums.RarityType rarityType, int foilLevel)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigFoil()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigFoilLevel : IConfigFoilLevel, ISerializationCallbackReceiver
	{
		internal int foilLevel;

		internal int legendaryPriceEssence;

		internal int epicPriceEssence;

		internal int rarePriceEssence;

		internal float power;

		internal float criticalChance;

		internal float criticalDamage;

		private ObscuredInt _obscuredLegendaryPriceEssence;

		private ObscuredInt _obscuredEpicPriceEssence;

		private ObscuredInt _obscuredRarePriceEssence;

		public int FoilLevel
		{
			get
			{
				throw null;
			}
		}

		public float Power
		{
			get
			{
				throw null;
			}
		}

		public float CriticalChance
		{
			get
			{
				throw null;
			}
		}

		public float CriticalDamage
		{
			get
			{
				throw null;
			}
		}

		public int GetFoilLevelPrice(ConfigEnums.RarityType rarityType)
		{
			throw null;
		}

		public bool IsValid()
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public ConfigFoilLevel()
		{
			throw null;
		}
	}
	[Serializable]
	public class FragmentSummonCardConfig : IFragmentSummonCardConfig, ISerializationCallbackReceiver
	{
		internal string cardId;

		internal int rank;

		internal int shardPrice;

		internal string shardSources;

		internal bool isEmptyShardSources;

		internal int limit;

		internal int inRarityPool;

		internal int tradable;

		private ObscuredInt _obscuredShardPrice;

		string IFragmentSummonCardConfig.CardId
		{
			get
			{
				throw null;
			}
		}

		int IFragmentSummonCardConfig.Rank
		{
			get
			{
				throw null;
			}
		}

		int IFragmentSummonCardConfig.ShardPrice
		{
			get
			{
				throw null;
			}
		}

		string IFragmentSummonCardConfig.ShardSources
		{
			get
			{
				throw null;
			}
		}

		bool IFragmentSummonCardConfig.IsEmptyShardSources
		{
			get
			{
				throw null;
			}
		}

		int IFragmentSummonCardConfig.Limit
		{
			get
			{
				throw null;
			}
		}

		int IFragmentSummonCardConfig.InRarityPool
		{
			get
			{
				throw null;
			}
		}

		int IFragmentSummonCardConfig.Tradable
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

		public FragmentSummonCardConfig()
		{
			throw null;
		}
	}
	public class FragmentSummonConfig : BaseConfig, IAutoConfigurable, IFragmentSummonConfig, ISerializationCallbackReceiver
	{
		internal List<FragmentSummonCardConfig> fragmentSummon;

		internal List<int> ranksList;

		internal string universalShardSources;

		IReadOnlyList<IFragmentSummonCardConfig> IFragmentSummonConfig.FragmentSummon
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> RanksList
		{
			get
			{
				throw null;
			}
		}

		public string UniversalShardSources
		{
			get
			{
				throw null;
			}
		}

		public IFragmentSummonCardConfig Get(string cardId)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public FragmentSummonConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class FuseCardConfig : IConfigFuseCard
	{
		internal string id;

		internal string cardId;

		internal ConfigEnums.FuseType fusionType;

		internal string mainFusion;

		internal int fusionLimit;

		internal SerializableDateTimeUtc startTime;

		internal int duration;

		internal int minActiveDay;

		internal List<FusionConfigSlots> resourcesList;

		string IConfigFuseCard.Id
		{
			get
			{
				throw null;
			}
		}

		string IConfigFuseCard.CardId
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.FuseType IConfigFuseCard.FusionType
		{
			get
			{
				throw null;
			}
		}

		string IConfigFuseCard.MainFusion
		{
			get
			{
				throw null;
			}
		}

		int IConfigFuseCard.FusionLimit
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigFuseResources> IConfigFuseCard.Slots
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

		public int MinActiveDay
		{
			get
			{
				throw null;
			}
		}

		public FuseCardConfig(List<FusionConfigSlots> value)
		{
			throw null;
		}
	}
	[Serializable]
	public class FusionConfigSlots : IConfigFuseResources
	{
		internal string cardId;

		internal int level;

		internal int rank;

		internal int ascension;

		string IConfigFuseResources.CardId
		{
			get
			{
				throw null;
			}
		}

		int IConfigFuseResources.Level
		{
			get
			{
				throw null;
			}
		}

		int IConfigFuseResources.Rank
		{
			get
			{
				throw null;
			}
		}

		int IConfigFuseResources.Ascension
		{
			get
			{
				throw null;
			}
		}

		public FusionConfigSlots(string cardId, int level, int rank, int ascension)
		{
			throw null;
		}
	}
	internal class GlobalConfig : BaseConfig, IConfigGlobal, IAutoConfigurable
	{
		private sealed class <GetAllShopConfigs>d__199 : IEnumerable<IConfigShop>, IEnumerable, IEnumerator<IConfigShop>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IConfigShop <>2__current;

			private int <>l__initialThreadId;

			public GlobalConfig <>4__this;

			private ConfigShop[] <>7__wrap1;

			private int <>7__wrap2;

			private List<ConfigLiveOpsEvent>.Enumerator <>7__wrap3;

			IConfigShop IEnumerator<IConfigShop>.Current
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

			public <GetAllShopConfigs>d__199(int <>1__state)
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

			IEnumerator<IConfigShop> IEnumerable<IConfigShop>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private bool complete;

		private MainConfig main;

		private DataConfig data;

		private AIConfig ai;

		private DailyRewardsConfig dailyRewards;

		private ActivityRewardsConfig activityRewards;

		private DailyEventsConfigs dailyEvents;

		private LootConfig loot;

		private OffersDataConfig offersData;

		private PVPConfig pvp;

		private SummonConfig summon;

		private CardUpgradeConfig cardUpgrade;

		private FusionConfig fuseConfig;

		private DataSegmentsConfig dataSegmentsConfig;

		private ConfigEquipment configEquipment;

		private LootPackagesConfig lootPackagesConfig;

		private RankLocksConfig rankLocksConfig;

		private ConfigLoreViewRewards configLoreViewRewards;

		private ConfigMiniGames configMiniGames;

		private ConfigGodsSummon configGodsSummon;

		private List<ConfigTutorialStage> tutorialStages;

		private ConfigLiveOps liveOpsConfig;

		private ConfigAdRewards adRewards;

		private ConfigAdInterstitial adInterstitial;

		private ConfigFoil configFoil;

		private ConfigGuilds configGuilds;

		private ConfigWheelOfFortune wheelOfFortune;

		private ConfigRemoteAssets remoteAssets;

		private ConfigSubscribe subscriptions;

		private ConfigLuckyBoard configLuckyBoard;

		private ConfigAvatars avatars;

		private ConfigDecks configDecks;

		private ConfigBeta configBeta;

		private ConfigCompensations compensations;

		private ConfigGods configGods;

		private ConfigTraits configTraits;

		private ConverterConfig converterConfig;

		private ConfigShop[] shops;

		private ConfigCardSkins cardSkins;

		private IConfigShopPacks _shopPacks;

		private CardsConfigs bosses;

		private CardsConfigs heroes;

		private CardsConfigs units;

		private CardsConfigs transformations;

		private CardsConfigs campaignSpecialUnits;

		private CardsConfigs towerSpecialUnits;

		private CardsConfigs gods;

		private CardsConfigs altars;

		private AbilitiesConfigs abilities;

		private CampaignConfig campaign;

		private DungeonsConfig dungeons;

		private MissionsConfigs missionsConfigs;

		private TownHallConfig townHallConfig;

		private PassiveIncomeBuildingsConfig passiveIncomeBuildingsConfig;

		private MarketConfig market;

		private ConfigNotifications notifications;

		private FragmentSummonConfig fragmentSummonConfig;

		private AntiCheatConfig antiCheatConfig;

		private AntiCheatIntervalConfig antiCheatIntervalConfig;

		private ConfigGodsUpgrade configGodsUpgrade;

		private ConfigAltarsUpgrade configAltarsUpgrade;

		private TagsConfig configTags;

		private ConfigTribes configTribes;

		private ConfigTextInputValidator configTextInputValidator;

		private ConfigSoftCurrency configSoftCurrency;

		private CodeContainerJint codeContainerJint;

		private GameDataConfig gameData;

		public bool Complete
		{
			get
			{
				throw null;
			}
		}

		public IConfigMain Main
		{
			get
			{
				throw null;
			}
		}

		public IConfigData Data
		{
			get
			{
				throw null;
			}
		}

		public IConfigAI AI
		{
			get
			{
				throw null;
			}
		}

		public IConfigDailyRewards DailyRewards
		{
			get
			{
				throw null;
			}
		}

		public IConfigActivityRewards ActivityRewards
		{
			get
			{
				throw null;
			}
		}

		public IConfigDailyEvents DailyEvents
		{
			get
			{
				throw null;
			}
		}

		public IConfigLoot Loot
		{
			get
			{
				throw null;
			}
		}

		public IConfigOffersData OffersData
		{
			get
			{
				throw null;
			}
		}

		public IConfigPVP PVP
		{
			get
			{
				throw null;
			}
		}

		public IConfigShopPacks ShopPacks
		{
			get
			{
				throw null;
			}
		}

		public IConfigSummon Summon
		{
			get
			{
				throw null;
			}
		}

		public IConfigCardUpgrade CardUpgrade
		{
			get
			{
				throw null;
			}
		}

		public IConfigDataSegments SegmentsConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigEquipment ConfigEquipment
		{
			get
			{
				throw null;
			}
		}

		public ILootPackages LootPackages
		{
			get
			{
				throw null;
			}
		}

		public IConfigRankLocks RankLocks
		{
			get
			{
				throw null;
			}
		}

		public IConfigLoreViewRewards LoreViewRewards
		{
			get
			{
				throw null;
			}
		}

		public IConfigMiniGames MiniGames
		{
			get
			{
				throw null;
			}
		}

		public IConfigGodsSummon GodsSummon
		{
			get
			{
				throw null;
			}
		}

		public IConfigWheelOfFortune WheelOfFortune
		{
			get
			{
				throw null;
			}
		}

		public IConfigRemoteAssets RemoteAssets
		{
			get
			{
				throw null;
			}
		}

		public IConfigConverter Converter
		{
			get
			{
				throw null;
			}
		}

		public IConfigTags ConfigTags
		{
			get
			{
				throw null;
			}
		}

		public IConfigTribes ConfigTribes
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards Bosses
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards Heroes
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards Units
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards Transformations
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards CampaignSpecialUnits
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards TowerSpecialUnits
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards GodCards
		{
			get
			{
				throw null;
			}
		}

		public IConfigCards AltarCards
		{
			get
			{
				throw null;
			}
		}

		public IConfigAbilities Abilities
		{
			get
			{
				throw null;
			}
		}

		public IConfigCampaign Campaign
		{
			get
			{
				throw null;
			}
		}

		public IConfigDungeons Dungeons
		{
			get
			{
				throw null;
			}
		}

		public IConfigMissions MissionsConfigs
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigTutorialStage> TutorialStages
		{
			get
			{
				throw null;
			}
		}

		public IConfigGameData GameData
		{
			get
			{
				throw null;
			}
		}

		public IConfigTownHall TownHall
		{
			get
			{
				throw null;
			}
		}

		public IPassiveIncomeBuildingsConfig PassiveIncomeBuildings
		{
			get
			{
				throw null;
			}
		}

		public IConfigMarket Market
		{
			get
			{
				throw null;
			}
		}

		public IConfigNotifications ConfigNotifications
		{
			get
			{
				throw null;
			}
		}

		public IFragmentSummonConfig FragmentSummon
		{
			get
			{
				throw null;
			}
		}

		public IConfigFusion Fuse
		{
			get
			{
				throw null;
			}
		}

		public IConfigLiveOps LiveOpsConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigAdRewards AdRewards
		{
			get
			{
				throw null;
			}
		}

		public IConfigAdInterstitial AdInterstitial
		{
			get
			{
				throw null;
			}
		}

		public IAntiCheatConfig AntiCheatConfig
		{
			get
			{
				throw null;
			}
		}

		public IAntiCheatIntervalConfig AntiCheatIntervalConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigFoil ConfigFoil
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuilds ConfigGuilds
		{
			get
			{
				throw null;
			}
		}

		public IConfigDecks ConfigDecks
		{
			get
			{
				throw null;
			}
		}

		public IConfigBeta ConfigBeta
		{
			get
			{
				throw null;
			}
		}

		public IConfigTextInputValidator ConfigTextInputValidator
		{
			get
			{
				throw null;
			}
		}

		public IConfigSubscribe Subscriptions
		{
			get
			{
				throw null;
			}
		}

		public IConfigLuckyBoard LuckyBoard
		{
			get
			{
				throw null;
			}
		}

		public IConfigAvatars Avatars
		{
			get
			{
				throw null;
			}
		}

		public IConfigGods Gods
		{
			get
			{
				throw null;
			}
		}

		public IConfigGodsUpgrade GodsUpgrade
		{
			get
			{
				throw null;
			}
		}

		public IConfigGodsUpgrade AltarsUpgrade
		{
			get
			{
				throw null;
			}
		}

		public IConfigCompensations Compensations
		{
			get
			{
				throw null;
			}
		}

		public IConfigTraits Traits
		{
			get
			{
				throw null;
			}
		}

		public IConfigSoftCurrency SoftCurrency
		{
			get
			{
				throw null;
			}
		}

		public ICodeContainerJint CodeContainerJint
		{
			get
			{
				throw null;
			}
		}

		public IConfigCardSkins CardSkins
		{
			get
			{
				throw null;
			}
		}

		private IEnumerable<IConfigShop> GetAllShopConfigs()
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public GlobalConfig()
		{
			throw null;
		}
	}
	public class ConfigEnemyGods : BaseConfig, IConfigEnemyGods
	{
		internal List<StageCardsConfig> enemyCards;

		public IReadOnlyList<IStageCardsConfig> EnemyCards
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnemyGods()
		{
			throw null;
		}
	}
	public class ConfigGods : BaseConfig, IConfigGods
	{
		internal List<ConfigEnemyGods> enemyGods;

		internal List<FragmentSummonCardConfig> fragments;

		internal BaseConfig outAbility;

		internal bool isTestFight;

		internal bool isPreviewInfoButton;

		public IReadOnlyList<IConfigEnemyGods> EnemyGods
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IFragmentSummonCardConfig> Fragments
		{
			get
			{
				throw null;
			}
		}

		public IConfigAbilityBase OutAbility
		{
			get
			{
				throw null;
			}
		}

		public bool IsTestFight
		{
			get
			{
				throw null;
			}
		}

		public bool IsPreviewInfoButton
		{
			get
			{
				throw null;
			}
		}

		public ConfigGods()
		{
			throw null;
		}
	}
	public class ConfigGodsSummon : BaseConfig, IConfigGodsSummon, IAutoConfigurable
	{
		private ConfigGodsSummonMain main;

		private List<ConfigGodsSummonDropType> dropTypes;

		private List<ConfigGodsSummonItem> existItems;

		private List<ConfigGodsSummonItem> notExistItems;

		public IConfigGodsSummonMain Main
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGodsSummonDropType> DropTypes
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGodsSummonItem> ExistItems
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGodsSummonItem> NotExistItems
		{
			get
			{
				throw null;
			}
		}

		public IConfigGodsSummonItem GetRandomItem(IReadOnlyList<IConfigGodsSummonItem> items, IReadOnlyList<string> topPowerIds, IGameRandom random)
		{
			throw null;
		}

		public int GetRandomAmountFromItem(IConfigGodsSummonItem item, IGameRandom random)
		{
			throw null;
		}

		public IReadOnlyList<(int, float)> GetWeightsRate(IReadOnlyList<IConfigGodsSummonWeight> weights)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigGodsSummon()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGodsSummonDropType : IConfigGodsSummonDropType
	{
		internal ConfigEnums.CardTypes type;

		internal int topX;

		internal int dropWeight;

		internal List<ConfigGodsSummonWeight> weights;

		public ConfigEnums.CardTypes Type
		{
			get
			{
				throw null;
			}
		}

		public int TopX
		{
			get
			{
				throw null;
			}
		}

		public int DropWeight
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGodsSummonWeight> Weights
		{
			get
			{
				throw null;
			}
		}

		public ConfigGodsSummonDropType()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGodsSummonItem : IConfigGodsSummonItem
	{
		internal string id;

		internal int dropWeight;

		internal List<ConfigGodsSummonWeight> weights;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public int DropWeight
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGodsSummonWeight> Weights
		{
			get
			{
				throw null;
			}
		}

		public ConfigGodsSummonItem()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGodsSummonMain : IConfigGodsSummonMain, ISerializationCallbackReceiver
	{
		internal float topDropFactor;

		internal int overheadExp;

		internal int gemPrice1;

		internal int gemPrice10;

		private ObscuredInt _obscuredGemPrice1;

		private ObscuredInt _obscuredGemPrice10;

		public float TopDropFactor
		{
			get
			{
				throw null;
			}
		}

		public int OverheadExp
		{
			get
			{
				throw null;
			}
		}

		public int GemPrice1
		{
			get
			{
				throw null;
			}
		}

		public int GemPrice10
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

		public ConfigGodsSummonMain()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGodsSummonWeight : IConfigGodsSummonWeight, ISerializationCallbackReceiver
	{
		internal int amount;

		internal int weight;

		private ObscuredInt _obscuredAmount;

		private ObscuredInt _obscuredWeight;

		public int Amount
		{
			get
			{
				throw null;
			}
		}

		public int Weight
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

		public ConfigGodsSummonWeight()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildDonation : IConfigGuildDonation
	{
		internal int limitChapter;

		internal int requestLimit;

		internal int donationLimit;

		internal List<DataLootConfig> donationReward;

		internal ConfigEnums.RarityType rarityType;

		public ConfigEnums.RarityType RarityType
		{
			get
			{
				throw null;
			}
		}

		public int LimitChapter
		{
			get
			{
				throw null;
			}
		}

		public int RequestLimit
		{
			get
			{
				throw null;
			}
		}

		public int DonationLimit
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> Loot
		{
			get
			{
				throw null;
			}
		}

		public ConfigGuildDonation(int limitChapter, int requestLimit, int donationLimit, ConfigEnums.RarityType rarity, List<DataLootConfig> loot)
		{
			throw null;
		}
	}
	public class ConfigGuildDonationLimits : BaseConfig, IConfigGuildDonationLimits, IAutoConfigurable
	{
		internal List<ConfigGuildDonation> configGuildDonations;

		private Dictionary<ConfigEnums.RarityType, List<ConfigGuildDonation>> _donationsLimitsDict;

		public int GetDonationHelpLimit(ConfigEnums.RarityType rarityType, int campaingChapter)
		{
			throw null;
		}

		public int GetDonationRequestLimit(ConfigEnums.RarityType rarityType, int campaingChapter)
		{
			throw null;
		}

		public IReadOnlyList<IDataLootConfig> GetDonationLoot(ConfigEnums.RarityType rarityType, int campaingChapter)
		{
			throw null;
		}

		private void Prepare()
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigGuildDonationLimits()
		{
			throw null;
		}
	}
	public class ConfigGuildLevel : BaseConfig, IConfigGuildLevel, IAutoConfigurable
	{
		internal List<ConfigGuildLevelData> configGuildLevelDatas;

		public IReadOnlyList<IConfigGuildLevelData> ConfigGuildLevelDatas
		{
			get
			{
				throw null;
			}
		}

		public int GetGuildLevel(int currentExp)
		{
			throw null;
		}

		public int GetCurrentLevelExp(int currentLevel)
		{
			throw null;
		}

		public bool IsMaxGuildLevel(int currentLevel)
		{
			throw null;
		}

		public int GetNextLevelExp(int currentLevel)
		{
			throw null;
		}

		public int GetMaxExp()
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigGuildLevel()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildLevelData : IConfigGuildLevelData
	{
		internal int guildLevel;

		internal int exp;

		internal List<DataLootConfig> rewards;

		public int GuildLevel
		{
			get
			{
				throw null;
			}
		}

		public int Exp
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> Rewards
		{
			get
			{
				throw null;
			}
		}

		public ConfigGuildLevelData(List<DataLootConfig> rewards)
		{
			throw null;
		}

		public bool IsValid()
		{
			throw null;
		}
	}
	[Serializable]
	internal sealed class ConfigGuildRole
	{
		internal GuildRole role;

		internal List<ConfigEnums.GuildRoleAction> actions;

		public ConfigGuildRole()
		{
			throw null;
		}
	}
	public class ConfigGuilds : BaseConfig, IConfigGuilds, IAutoConfigurable, IConfigServer
	{
		internal List<ConfigGuildRole> roles;

		internal int maxGuildMembers;

		internal int createGuildCostGem;

		internal int iconBackCount;

		internal int iconFrontCount;

		internal int nameMaxCharacters;

		internal int nameMixCharacters;

		internal int changeGuildNamePrice;

		internal int descriptionMaxCharacters;

		internal int joinMessageMaxCharacters;

		internal int announcementMaxCharacters;

		internal int chatMaxCharacters;

		internal int announcementCooldown;

		internal int joinRejectBanDuration;

		internal int killBanDuration;

		internal int chatMessageLimit;

		internal int guildSearchLimit;

		internal int guildEditDelay;

		internal int joinRequestTimeout;

		internal int fragmentsHelpRequestCooldown;

		internal int fragmentsHelpRequestTimeout;

		internal int fragmentsHelpSpeedUpPrice;

		internal ConfigEnums.ResourceType fragmentsHelpSpeedUpResourceType;

		internal string legendarySundayStartTimeString;

		internal string legendarySundayEndTimeString;

		internal DayOfWeek legendarySundayStartDay;

		internal DayOfWeek legendarySundayEndDay;

		internal ConfigGuildDonationLimits configGuildDonationLimits;

		internal ConfigGuildShop configGuildShop;

		internal ConfigGuildBosses guildBosses;

		internal ConfigGuildLevel configGuildLevel;

		internal ConfigGuildWar configGuildWarDefault;

		internal List<ConfigGuildWarShard> configGuildWarShards;

		private Dictionary<GuildRole, List<ConfigEnums.GuildRoleAction>> _rolesDictionary;

		private Dictionary<string, ConfigGuildWarShard> _configGuildWarShardsCache;

		private TimeSpan _legendarySundayStartTime;

		private TimeSpan _legendarySundayEndTime;

		public int MaxGuildMembers
		{
			get
			{
				throw null;
			}
		}

		public int CreateGuildCostGem
		{
			get
			{
				throw null;
			}
		}

		public int IconBackCount
		{
			get
			{
				throw null;
			}
		}

		public int IconFrontCount
		{
			get
			{
				throw null;
			}
		}

		public int NameMaxCharacters
		{
			get
			{
				throw null;
			}
		}

		public int NameMinCharacters
		{
			get
			{
				throw null;
			}
		}

		public int ChangeGuildNamePrice
		{
			get
			{
				throw null;
			}
		}

		public int DescriptionMaxCharacters
		{
			get
			{
				throw null;
			}
		}

		public int JoinMessageMaxCharacters
		{
			get
			{
				throw null;
			}
		}

		public int AnnouncementMaxCharacters
		{
			get
			{
				throw null;
			}
		}

		public int ChatMaxCharacters
		{
			get
			{
				throw null;
			}
		}

		public int JoinRejectBanDuration
		{
			get
			{
				throw null;
			}
		}

		public int AnnouncementCooldown
		{
			get
			{
				throw null;
			}
		}

		public int KillBanDuration
		{
			get
			{
				throw null;
			}
		}

		public int ChatMessageLimit
		{
			get
			{
				throw null;
			}
		}

		public int GuildSearchLimit
		{
			get
			{
				throw null;
			}
		}

		public int GuildEditDelay
		{
			get
			{
				throw null;
			}
		}

		public int JoinRequestTimeout
		{
			get
			{
				throw null;
			}
		}

		public int FragmentsHelpRequestCooldown
		{
			get
			{
				throw null;
			}
		}

		public int FragmentsHelpSpeedUpPrice
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType FragmentsHelpSpeedUpResourceType
		{
			get
			{
				throw null;
			}
		}

		public int FragmentsHelpRequestTimeout
		{
			get
			{
				throw null;
			}
		}

		public int FragmentsHelpRequestTimeoutMilliseconds
		{
			get
			{
				throw null;
			}
		}

		public TimeSpan LegendarySundayStartTime
		{
			get
			{
				throw null;
			}
		}

		public TimeSpan LegendarySundayEndTime
		{
			get
			{
				throw null;
			}
		}

		public DayOfWeek LegendarySundayStartDay
		{
			get
			{
				throw null;
			}
		}

		public DayOfWeek LegendarySundayEndDay
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildBosses GuildBosses
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildLevel ConfigGuildLevel
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildShop ConfigGuildShop
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildDonationLimits ConfigGuildDonationLimits
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildWar ConfigGuildWarDefault
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildWar GetConfigGuildWar(string shard)
		{
			throw null;
		}

		public bool IsGuildWarShardDisable(string shard)
		{
			throw null;
		}

		public bool CheckRoleAction(GuildRole role, ConfigEnums.GuildRoleAction roleAction)
		{
			throw null;
		}

		public bool IsLegendarySundayDay(DayOfWeek currentDay)
		{
			throw null;
		}

		private ConfigGuildWarShard GetConfigGuildWarShard(string shard)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public JToken GetServerJson()
		{
			throw null;
		}

		private JObject GetConfigGuildWarObject(ConfigGuildWar configGuildWar)
		{
			throw null;
		}

		public ConfigGuilds()
		{
			throw null;
		}
	}
	public class ConfigGuildShop : BaseConfig, IConfigGuildShop, IAutoConfigurable
	{
		internal List<ConfigGuildShopSlot> shopSlots;

		private Dictionary<int, List<IConfigGuildShopSlot>> _shopBySlotCache;

		public IReadOnlyList<IConfigGuildShopSlot> ShopSlots
		{
			get
			{
				throw null;
			}
		}

		public int GetShopSlotsCountByLevel(int guildLevel)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigGuildShop()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildShopSlot : IConfigGuildShopSlot, ISerializationCallbackReceiver
	{
		internal string slotId;

		internal int guildLevel;

		internal int limit;

		internal int price;

		internal ConfigEnums.ResourceType payResourceType;

		internal bool isFree;

		internal int freeSlotCooldown;

		internal Color glowColor;

		internal int isHighlight;

		internal int positionOrder;

		internal DataLootConfig lootConfig;

		private ObscuredInt _obscuredLimit;

		private ObscuredInt _obscuredPrice;

		private ObscuredInt _obscuredPayResourceType;

		public string SlotId
		{
			get
			{
				throw null;
			}
		}

		public int GuildLevel
		{
			get
			{
				throw null;
			}
		}

		public int Limit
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

		public ConfigEnums.ResourceType PayResourceType
		{
			get
			{
				throw null;
			}
		}

		public bool IsFree
		{
			get
			{
				throw null;
			}
		}

		public int FreeSlotCooldown
		{
			get
			{
				throw null;
			}
		}

		public IDataLootConfig LootConfig
		{
			get
			{
				throw null;
			}
		}

		public Color GlowColor
		{
			get
			{
				throw null;
			}
		}

		public bool IsHighlight
		{
			get
			{
				throw null;
			}
		}

		public int PositionOrder
		{
			get
			{
				throw null;
			}
		}

		public ConfigGuildShopSlot(DataLootConfig lootConfig)
		{
			throw null;
		}

		public bool IsValid()
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	public class ConfigGuildBoss : BaseConfig, IConfigGuildBoss
	{
		internal ConfigEnums.GuildBossType bossType;

		internal string bigIcon;

		internal string banner;

		internal string back;

		internal List<ConfigGuildBossDifficulty> difficulties;

		internal SerializableDateTimeUtc startTime;

		internal int activeMinutes;

		internal int disableMinutes;

		private Dictionary<ConfigEnums.GuildBossDifficulty, ConfigGuildBossDifficulty> _difficultiesCache;

		public ConfigGuildBossDifficulty GuildBoss
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.GuildBossType BossType
		{
			get
			{
				throw null;
			}
		}

		public string BigIcon
		{
			get
			{
				throw null;
			}
		}

		public string Banner
		{
			get
			{
				throw null;
			}
		}

		public string Back
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGuildBossDifficulty> Difficulties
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

		public int ActiveMinutes
		{
			get
			{
				throw null;
			}
		}

		public int DisableMinutes
		{
			get
			{
				throw null;
			}
		}

		public string NameLocKey
		{
			get
			{
				throw null;
			}
		}

		public string DescriptionLocKey
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildBossDifficulty GetGuildBossDifficulty(ConfigEnums.GuildBossDifficulty guildBossDifficulty)
		{
			throw null;
		}

		public ConfigGuildBoss()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildBossCard : IConfigGuildBossCard
	{
		internal StageCardsConfig card;

		internal int weight;

		internal int limit;

		public IStageCardsConfig Card
		{
			get
			{
				throw null;
			}
		}

		public int Weight
		{
			get
			{
				throw null;
			}
		}

		public int Limit
		{
			get
			{
				throw null;
			}
		}

		public ConfigGuildBossCard(string cardId)
		{
			throw null;
		}
	}
	public class ConfigGuildBossDifficulty : BaseConfig, IConfigGuildBossDifficulty
	{
		internal ConfigEnums.GuildBossDifficulty difficulty;

		internal StageCardsConfig bossCard;

		internal int bossHp;

		internal string cardPoolTag;

		internal List<ConfigGuildBossCard> cards;

		internal ConfigGuildBossReward reward;

		internal Color color;

		internal List<IConfigGuildBossCard> _randomCards;

		public ConfigEnums.GuildBossDifficulty Difficulty
		{
			get
			{
				throw null;
			}
		}

		public int BossHp
		{
			get
			{
				throw null;
			}
		}

		public string CardPoolTag
		{
			get
			{
				throw null;
			}
		}

		public Color Color
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGuildBossCard> Cards
		{
			get
			{
				throw null;
			}
		}

		public IStageCardsConfig BossCard
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildBossReward Reward
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildBossCard GetRandomCard(IReadOnlyList<string> cardNames)
		{
			throw null;
		}

		public ConfigGuildBossDifficulty()
		{
			throw null;
		}
	}
	public class ConfigGuildBosses : BaseConfig, IConfigGuildBosses, IAutoConfigurable
	{
		private List<ConfigGuildBoss> bosses;

		private List<ConfigGuildBossUpgradeAfterBattle> upgradeAfterBattle;

		private int energyCost;

		private int energyCup;

		private int energyRegenBaseValue;

		private Dictionary<ConfigEnums.GuildBossType, ConfigGuildBoss> _bossesCache;

		private Dictionary<ConfigEnums.GuildBossDifficulty, DataCardUpgradeAfterBattleConfig> _upgradeAfterBattleCache;

		public IReadOnlyList<ConfigGuildBoss> Bosses
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGuildBoss> GuildBosses
		{
			get
			{
				throw null;
			}
		}

		public int EnergyCost
		{
			get
			{
				throw null;
			}
		}

		public int EnergyCup
		{
			get
			{
				throw null;
			}
		}

		public int EnergyRegenBaseValue
		{
			get
			{
				throw null;
			}
		}

		public IConfigGuildBoss GetGuildBoss(ConfigEnums.GuildBossType guildBossType)
		{
			throw null;
		}

		public IDataCardUpgradeAfterBattleConfig GetUpgradeAfterBattle(ConfigEnums.GuildBossDifficulty difficulty)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigGuildBosses()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildBossReward : IConfigGuildBossReward
	{
		internal ConfigEnums.GuildBossType guildBossType;

		internal ConfigEnums.GuildBossDifficulty guildBossDifficulty;

		internal int scoreMin;

		private string chestMin;

		internal int scoreNormal;

		internal string chestNormal;

		internal int scoreGood;

		internal string chestGood;

		internal int scoreMax;

		internal string chestMax;

		public int ScoreMin
		{
			get
			{
				throw null;
			}
		}

		public string ChestMin
		{
			get
			{
				throw null;
			}
		}

		public int ScoreNormal
		{
			get
			{
				throw null;
			}
		}

		public string ChestNormal
		{
			get
			{
				throw null;
			}
		}

		public int ScoreGood
		{
			get
			{
				throw null;
			}
		}

		public string ChestGood
		{
			get
			{
				throw null;
			}
		}

		public int ScoreMax
		{
			get
			{
				throw null;
			}
		}

		public string ChestMax
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> Scores
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> Chests
		{
			get
			{
				throw null;
			}
		}

		public string GetChest(long score)
		{
			throw null;
		}

		public ConfigGuildBossReward()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildBossUpgradeAfterBattle
	{
		private ConfigEnums.GuildBossDifficulty difficulty;

		private DataCardUpgradeAfterBattleConfig upgradeAfterBattle;

		public ConfigEnums.GuildBossDifficulty Difficulty
		{
			get
			{
				throw null;
			}
		}

		public DataCardUpgradeAfterBattleConfig UpgradeAfterBattle
		{
			get
			{
				throw null;
			}
		}

		public ConfigGuildBossUpgradeAfterBattle()
		{
			throw null;
		}
	}
	public class ConfigGuildWar : BaseConfig, IConfigGuildWar, IConfigServer
	{
		internal ConfigGuildWarMain main;

		internal List<ConfigGuildWarLeague> leagues;

		internal List<ConfigGuildWarReward> rewards;

		internal List<ConfigGuildWarMapLocation> locations;

		internal List<ConfigGuildWarLeagueMM> leaguesMM;

		internal Color winColor;

		internal Color lossColor;

		internal Color drawColor;

		internal int totalDaysInSeason;

		internal int maxSeasonsCount;

		internal int minDaysForSeasonReward;

		internal int energyCost;

		internal int mvpPlacesCount;

		internal bool isForceTwoDecks;

		internal bool isLockPreviousWeekTab;

		internal int maxAttacksCount;

		private string _winColorHex;

		private string _loseColorHex;

		private Dictionary<ConfigEnums.GuildWarPosition, IConfigGuildWarMapLocation> _locationsCache;

		public IConfigGuildWarMain Main
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGuildWarLeague> Leagues
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGuildWarReward> Rewards
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigGuildWarMapLocation> Locations
		{
			get
			{
				throw null;
			}
		}

		public Color WinColor
		{
			get
			{
				throw null;
			}
		}

		public Color LossColor
		{
			get
			{
				throw null;
			}
		}

		public Color DrawColor
		{
			get
			{
				throw null;
			}
		}

		public string WinColorHex
		{
			get
			{
				throw null;
			}
		}

		public string LossColorHex
		{
			get
			{
				throw null;
			}
		}

		public int TotalDaysInSeason
		{
			get
			{
				throw null;
			}
		}

		public int MaxSeasonsCount
		{
			get
			{
				throw null;
			}
		}

		public int MinDaysForSeasonReward
		{
			get
			{
				throw null;
			}
		}

		public int EnergyCost
		{
			get
			{
				throw null;
			}
		}

		public int MvpPlacesCount
		{
			get
			{
				throw null;
			}
		}

		public bool IsForceTwoDecks
		{
			get
			{
				throw null;
			}
		}

		public bool IsLockPreviousWeekTab
		{
			get
			{
				throw null;
			}
		}

		public int MaxAttacksCount
		{
			get
			{
				throw null;
			}
		}

		public int TotalPoints
		{
			get
			{
				throw null;
			}
		}

		public string GetLeagueSpriteName(ConfigEnums.GuildWarLeague league)
		{
			throw null;
		}

		public IReadOnlyList<IDataLootConfig> GetGuildDailyLootConfig(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType)
		{
			throw null;
		}

		public IReadOnlyList<IDataLootConfig> GetGuildDailyMvpLootConfig(ConfigEnums.GuildWarLeague league, bool isAttack, int position)
		{
			throw null;
		}

		public IReadOnlyList<IConfigGuildWarReward> GetGuildWeeklyRewardConfig(ConfigEnums.GuildWarLeague league)
		{
			throw null;
		}

		public IReadOnlyList<IDataLootConfig> GetGuildWeeklyLootConfig(ConfigEnums.GuildWarLeague league, int position)
		{
			throw null;
		}

		public IConfigGuildWarLeague GetLeagueConfig(ConfigEnums.GuildWarLeague league)
		{
			throw null;
		}

		public IReadOnlyList<IConfigGuildWarReward> GetMvpRewardConfig(ConfigEnums.GuildWarLeague league, ConfigEnums.GuildWarReward rewardType)
		{
			throw null;
		}

		public IConfigGuildWarMapLocation GetMapLocation(ConfigEnums.GuildWarPosition position)
		{
			throw null;
		}

		public JToken GetServerJson()
		{
			throw null;
		}

		public ConfigGuildWar()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildWarLeague : IConfigGuildWarLeague
	{
		internal ConfigEnums.GuildWarLeague league;

		internal int guildCount;

		internal int promotionCount;

		internal int demotionCount;

		internal int pointsMultiplier;

		public ConfigEnums.GuildWarLeague League
		{
			get
			{
				throw null;
			}
		}

		public int GuildCount
		{
			get
			{
				throw null;
			}
		}

		public int PromotionCount
		{
			get
			{
				throw null;
			}
		}

		public int DemotionCount
		{
			get
			{
				throw null;
			}
		}

		public int PointsMultiplier
		{
			get
			{
				throw null;
			}
		}

		public ConfigGuildWarLeague()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildWarLeagueMM
	{
		internal ConfigEnums.GuildWarLeague league;

		internal int day;

		internal int place1;

		internal int place2;

		public ConfigGuildWarLeagueMM()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildWarMain : IConfigGuildWarMain
	{
		internal SerializableDateTimeUtc warCycleTime;

		internal SerializableDateTimeUtc warStartTime;

		internal SerializableDateTimeUtc warEndTime;

		internal SerializableDateTimeUtc leaderboardUpdateTime;

		internal SerializableDateTimeUtc dailyRewardUpdateTime;

		internal int champions;

		internal int minChampsForWar;

		internal int attackCooldown;

		internal int slotPoints;

		internal float initialPowerDiffPercent;

		internal float powerDiffExpandStep;

		internal float maxPowerDiffPercent;

		internal float initialActivityDiffPercent;

		internal float activityDiffExpandStep;

		internal float maxActivityDiffPercent;

		internal float guildScoreCoefficient;

		public long WarCycleTimeTimestamp
		{
			get
			{
				throw null;
			}
		}

		public long WarStartTimeTimestamp
		{
			get
			{
				throw null;
			}
		}

		public long WarEndTimeTimestamp
		{
			get
			{
				throw null;
			}
		}

		public long LeaderboardUpdateTimeTimestamp
		{
			get
			{
				throw null;
			}
		}

		public long DailyRewardUpdateTimeTimestamp
		{
			get
			{
				throw null;
			}
		}

		public DateTime WarCycleTime
		{
			get
			{
				throw null;
			}
		}

		public DateTime WarStartTime
		{
			get
			{
				throw null;
			}
		}

		public DateTime WarEndTime
		{
			get
			{
				throw null;
			}
		}

		public DateTime LeaderboardUpdateTime
		{
			get
			{
				throw null;
			}
		}

		public DateTime DailyRewardUpdateTime
		{
			get
			{
				throw null;
			}
		}

		public int Champions
		{
			get
			{
				throw null;
			}
		}

		public int MinChampsForWar
		{
			get
			{
				throw null;
			}
		}

		public int AttackCooldown
		{
			get
			{
				throw null;
			}
		}

		public int SlotPoints
		{
			get
			{
				throw null;
			}
		}

		public ConfigGuildWarMain()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildWarMapLocation : IConfigGuildWarMapLocation
	{
		internal ConfigEnums.GuildWarPosition position;

		internal string localization;

		internal int captureBonus;

		internal int defenseSlots;

		internal bool isGods;

		internal string prerequisites;

		private List<List<ConfigEnums.GuildWarPosition>> _prerequisitesCache;

		public ConfigEnums.GuildWarPosition Position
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

		public int DefenseSlots
		{
			get
			{
				throw null;
			}
		}

		public bool IsGods
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IReadOnlyList<ConfigEnums.GuildWarPosition>> Prerequisites
		{
			get
			{
				throw null;
			}
		}

		public ConfigGuildWarMapLocation()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildWarReward : IConfigGuildWarReward
	{
		internal ConfigEnums.GuildWarReward reward;

		internal ConfigEnums.GuildWarLeague league;

		internal int minPosition;

		internal int maxPosition;

		internal List<DataLootConfig> loot;

		public ConfigEnums.GuildWarReward Reward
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

		public int MinPosition
		{
			get
			{
				throw null;
			}
		}

		public int MaxPosition
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> Loot
		{
			get
			{
				throw null;
			}
		}

		public ConfigGuildWarReward()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigGuildWarShard
	{
		internal string shard;

		internal string version;

		internal bool isDisable;

		internal ConfigGuildWar configGuildWar;

		public ConfigGuildWarShard()
		{
			throw null;
		}
	}
	public class ConfigLiveOps : BaseConfig, IConfigLiveOps, IAutoConfigurable, IAutoValidatable, IConfigServer
	{
		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass36_0
		{
			public List<ConfigLiveOpsEvent> allEvents;
		}

		private sealed class <GetLiveOpsIdsByGroup>d__32 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private string <>2__current;

			private int <>l__initialThreadId;

			private string groupId;

			public string <>3__groupId;

			public ConfigLiveOps <>4__this;

			private bool <isRegular>5__2;

			private List<ConfigLiveOpsEvent>.Enumerator <>7__wrap2;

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

			public <GetLiveOpsIdsByGroup>d__32(int <>1__state)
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

			IEnumerator<string> IEnumerable<string>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		internal List<ConfigLiveOpsEvent> liveOps;

		internal List<ConfigLiveOpsGroup> groups;

		internal int calculatingMinutes;

		private Dictionary<string, IConfigLiveOpsEvent> _liveOpsCache;

		private Dictionary<string, IConfigMission> _missionsCache;

		private Dictionary<int, IConfigMission> _missionsIndexCache;

		private Dictionary<string, IConfigLiveOpsGroup> _liveOpsGroupCache;

		private Dictionary<string, IConfigLiveOpsGroup> _liveOpsGroupMap;

		private Dictionary<string, List<string>> _groupToLiveOpsIdMap;

		private const string regularGroupId = "Regular";

		public IReadOnlyList<IConfigLiveOpsEvent> LiveOps
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigLiveOpsGroup> Groups
		{
			get
			{
				throw null;
			}
		}

		public int CalculatingMinutes
		{
			get
			{
				throw null;
			}
		}

		public string RegularGroupId
		{
			get
			{
				throw null;
			}
		}

		private IReadOnlyDictionary<string, IConfigLiveOpsGroup> LiveOpsGroupCache
		{
			get
			{
				throw null;
			}
		}

		private IReadOnlyDictionary<string, IConfigLiveOpsGroup> LiveOpsGroupMap
		{
			get
			{
				throw null;
			}
		}

		private IReadOnlyDictionary<string, List<string>> GroupToLiveOpsIdMap
		{
			get
			{
				throw null;
			}
		}

		private IDictionary<string, IConfigLiveOpsEvent> LiveOpsCache
		{
			get
			{
				throw null;
			}
		}

		public void Initialize(IDataPlayer playerData)
		{
			throw null;
		}

		private void ProcessGroups(List<ConfigLiveOpsEvent> configLiveOpsEvents)
		{
			throw null;
		}

		public IConfigLiveOpsEvent GetLiveOps(string eventId)
		{
			throw null;
		}

		public IConfigMission GetMission(string missionId)
		{
			throw null;
		}

		public IConfigMission GetMission(int index)
		{
			throw null;
		}

		public IReadOnlyList<string> GetLiveOpsIdsByGroupId(string groupId)
		{
			throw null;
		}

		public IConfigLiveOpsGroup GetLiveOpsGroup(string eventId)
		{
			throw null;
		}

		public bool IsValidLiveOpsVersion(string subId, int version)
		{
			throw null;
		}

		public IEnumerable<string> GetLiveOpsIdsByGroup(string groupId)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		private void ProcessSeasonEvents(List<ConfigLiveOpsEvent> allEvents)
		{
			throw null;
		}

		public JToken GetServerJson()
		{
			throw null;
		}

		public void OverrideEventsDateTime(IEnumerable<string> eventIds, SerializableDateTimeUtc dateTime, int duration)
		{
			throw null;
		}

		public ConfigLiveOps()
		{
			throw null;
		}

		internal static IEnumerable<ConfigLiveOpsGroup> <ProcessGroups>g__CreateSeasonGroups|19_0(IEnumerable<ConfigLiveOpsEvent> events)
		{
			throw null;
		}

		internal static ConfigLiveOpsGroup <ProcessGroups>g__CreateRegularGroup|19_1()
		{
			throw null;
		}

		internal static void <ProcessSeasonEvents>g__ProcessRelatedEvents|36_1(ConfigLiveOpsEvent seasonEvent, ref <>c__DisplayClass36_0 P_1)
		{
			throw null;
		}

		internal static void <ProcessSeasonEvents>g__ProcessSummonEventWeeks|36_2(ConfigLiveOpsEvent seasonEvent, ref <>c__DisplayClass36_0 P_1)
		{
			throw null;
		}
	}
	internal class ConfigLiveOpsBattlePass : BaseConfig, IConfigLiveOpsBattlePass, ISerializationCallbackReceiver
	{
		private LiveOpsBattlePassCommonData commonData;

		private LiveOpsBattlePassTournamentData tournamentData;

		private ObscuredInt _obscuredLevelUnlockPrice;

		private ObscuredInt _obscuredLevelsUnlockPrice5;

		private ObscuredInt _obscuredLevelsUnlockPrice10;

		public Color BackgroundColor
		{
			get
			{
				throw null;
			}
		}

		public string DefaultOfferId
		{
			get
			{
				throw null;
			}
		}

		public string PremiumOfferId
		{
			get
			{
				throw null;
			}
		}

		public int LevelExp
		{
			get
			{
				throw null;
			}
		}

		public int FirstBonusLevel
		{
			get
			{
				throw null;
			}
		}

		public int BonusLevelRepeat
		{
			get
			{
				throw null;
			}
		}

		public long AdsCooldown
		{
			get
			{
				throw null;
			}
		}

		public int AdsViewExp
		{
			get
			{
				throw null;
			}
		}

		public int LevelUnlockPrice
		{
			get
			{
				throw null;
			}
		}

		public int LevelsUnlockPrice5
		{
			get
			{
				throw null;
			}
		}

		public int LevelsUnlockPrice10
		{
			get
			{
				throw null;
			}
		}

		public string TournamentId
		{
			get
			{
				throw null;
			}
		}

		public int TournamentUnlockLevel
		{
			get
			{
				throw null;
			}
		}

		public bool IsAnyPassTournament
		{
			get
			{
				throw null;
			}
		}

		public bool IsDefaultTournament
		{
			get
			{
				throw null;
			}
		}

		public bool IsPremiumTournament
		{
			get
			{
				throw null;
			}
		}

		public string GetTournamentRulesKey()
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public virtual void OnAfterDeserialize()
		{
			throw null;
		}

		public void UpdateData(LiveOpsBattlePassCommonData common, LiveOpsBattlePassTournamentData tournament)
		{
			throw null;
		}

		public void UpdateData(LiveOpsBattlePassCommonData commonData, LiveOpsBattlePassTournamentData tournamentData, string eventId)
		{
			throw null;
		}

		private void ValidateFields(string eventId)
		{
			throw null;
		}

		public ConfigLiveOpsBattlePass()
		{
			throw null;
		}
	}
	internal class ConfigLiveOpsBotsTable : BaseConfig, IConfigLiveOpsBotsTable
	{
		private int startBotsPointsValue;

		private Vector2 startValueCorrection;

		private Vector2 screenOpenCorrection;

		private float groupFillingStartPercent;

		private int groupFillingTime;

		private int leaderboardRefreshTime;

		private List<int> pointsValues;

		private List<int> pointsWeights;

		public int StartBotsPointsValue
		{
			get
			{
				throw null;
			}
		}

		public Vector2 StartValueCorrection
		{
			get
			{
				throw null;
			}
		}

		public Vector2 ScreenOpenCorrection
		{
			get
			{
				throw null;
			}
		}

		public float GroupFillingStartPercent
		{
			get
			{
				throw null;
			}
		}

		public int GroupFillingTime
		{
			get
			{
				throw null;
			}
		}

		public int LeaderBoardRefreshTime
		{
			get
			{
				throw null;
			}
		}

		public List<int> PointsValues
		{
			get
			{
				throw null;
			}
		}

		public List<int> PointsWeights
		{
			get
			{
				throw null;
			}
		}

		public void UpdateData(LiveOpsBotsTableCommonData commonData)
		{
			throw null;
		}

		public ConfigLiveOpsBotsTable()
		{
			throw null;
		}
	}
	internal class ConfigLiveOpsBotsTableRaw : ConfigLiveOpsBotsTable, ISerializationCallbackReceiver
	{
		private LiveOpsBotsTableCommonData rawData;

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public ConfigLiveOpsBotsTableRaw()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigLiveOpsEvent : IConfigLiveOpsEvent
	{
		internal string eventId;

		internal bool active;

		internal SerializableDateTimeUtc startTime;

		internal int duration;

		internal int announcementTime;

		internal int postLeaderboardDuration;

		internal ConfigEnums.LiveOpsEventType eventType;

		internal string groupId;

		internal bool isGodsEvent;

		internal bool isNewbieEvent;

		internal string configTable;

		internal int minActiveDay;

		internal int minRank;

		internal ConfigLiveOpsEventMetaData metaData;

		internal List<ConfigRulesTableRow> rulesTable;

		internal List<ConfigLiveOpsLeaderboard> leaderboard;

		internal List<MissionConfig> missions;

		internal DataLootConfig loot;

		internal ConfigLiveOpsSummon summon;

		internal ConfigLiveOpsBattlePass battlePass;

		internal ConfigLiveOpsBotsTable botsTable;

		internal ConfigTempleRaiding templeRaiding;

		internal ConfigShop configShop;

		internal ConfigTrophyRoad trophyRoad;

		internal ConfigSeason season;

		internal List<string> popUpBlockingEventIds;

		private DateTime _announcementTime;

		private DateTime _endTime;

		private DateTime _calculatingResultsTime;

		private DateTime _postLeaderboardTime;

		private int _calculatingMinutes;

		private IDataPlayer _playerData;

		private Dictionary<string, MissionConfig> _missionsCache;

		private IReadOnlyDictionary<string, IDataModelLiveOps> DataModelLiveOps
		{
			get
			{
				throw null;
			}
		}

		public string EventId
		{
			get
			{
				throw null;
			}
		}

		public bool IsActive
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.LiveOpsEventType EventType
		{
			get
			{
				throw null;
			}
		}

		public string GroupId
		{
			get
			{
				throw null;
			}
		}

		public bool IsTournament
		{
			get
			{
				throw null;
			}
		}

		public bool IsGodsEvent
		{
			get
			{
				throw null;
			}
		}

		public bool IsNewbieEvent
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigRulesTableRow> RulesTable
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigLiveOpsLeaderboard> Leaderboard
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigMission> Missions
		{
			get
			{
				throw null;
			}
		}

		public IConfigLiveOpsSummon SummonConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigLiveOpsBattlePass BattlePassConfig
		{
			get
			{
				throw null;
			}
		}

		public IConfigLiveOpsBotsTable BotsTableConfig
		{
			get
			{
				throw null;
			}
		}

		public IDataLootConfig Loot
		{
			get
			{
				throw null;
			}
		}

		public IConfigTempleRaiding TempleRaiding
		{
			get
			{
				throw null;
			}
		}

		public IConfigShop Shop
		{
			get
			{
				throw null;
			}
		}

		public IConfigTrophyRoad TrophyRoad
		{
			get
			{
				throw null;
			}
		}

		public IConfigSeason Season
		{
			get
			{
				throw null;
			}
		}

		public string ShopEventId
		{
			get
			{
				throw null;
			}
		}

		public List<string> PopUpBlockingEventIds
		{
			get
			{
				throw null;
			}
		}

		public DateTime AnnouncementTime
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

		public DateTime CalculatingResultsTime
		{
			get
			{
				throw null;
			}
		}

		public DateTime PostLeaderboardTime
		{
			get
			{
				throw null;
			}
		}

		public string LocalizationKey
		{
			get
			{
				throw null;
			}
		}

		public string ListImage
		{
			get
			{
				throw null;
			}
		}

		public string PopupImage
		{
			get
			{
				throw null;
			}
		}

		public string EventIcon
		{
			get
			{
				throw null;
			}
		}

		public string EventPointsIcon
		{
			get
			{
				throw null;
			}
		}

		public string SummonType
		{
			get
			{
				throw null;
			}
		}

		public int MinRank
		{
			get
			{
				throw null;
			}
		}

		public int MinStage
		{
			get
			{
				throw null;
			}
		}

		public int MinDeckPower
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.Leagues MinArenaLeague
		{
			get
			{
				throw null;
			}
		}

		public int LeaderboardSize
		{
			get
			{
				throw null;
			}
		}

		public int MinActiveDay
		{
			get
			{
				throw null;
			}
		}

		public bool Exist6StarsCard
		{
			get
			{
				throw null;
			}
		}

		public Color BackListImageColor
		{
			get
			{
				throw null;
			}
		}

		public int Counter
		{
			get
			{
				throw null;
			}
		}

		public float Multiplier
		{
			get
			{
				throw null;
			}
		}

		public long StartTimeLong
		{
			get
			{
				throw null;
			}
		}

		public long EndTimeLong
		{
			get
			{
				throw null;
			}
		}

		public int PointsLimit
		{
			get
			{
				throw null;
			}
		}

		public string EventCurrencyCategory
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType EventCurrencyResourceType
		{
			get
			{
				throw null;
			}
		}

		public bool TryDelete
		{
			get
			{
				throw null;
			}
		}

		public string SubId
		{
			get
			{
				throw null;
			}
		}

		public int Version
		{
			get
			{
				throw null;
			}
		}

		public string SoftCurrency
		{
			get
			{
				throw null;
			}
		}

		public void Initialize(IDataPlayer playerData, int calculatingMinutes)
		{
			throw null;
		}

		public bool IsPopUpBlocked(IConfigLiveOps configLiveOps)
		{
			throw null;
		}

		public void SetLiveOpsStartEndTime(string startTime, string endTime, int duration)
		{
			throw null;
		}

		public IConfigMission GetMission(string missionId)
		{
			throw null;
		}

		public ConfigLiveOpsEvent()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigLiveOpsEventMetaData
	{
		internal string localizationKey;

		internal string listImage;

		internal string popupImage;

		internal string eventIcon;

		internal string eventPointsIcon;

		internal string summonType;

		internal int counter;

		internal float multiplier;

		internal int minStage;

		internal int minDeckPower;

		internal DataTypes.Leagues minArenaLeague;

		internal int leaderboardSize;

		internal Color backListImageColor;

		internal int pointsLimitMult;

		internal bool exist6StarsCard;

		internal string shopEventId;

		internal string softCurrency;

		internal int minActiveDay;

		internal int minRank;

		private string eventId;

		public ConfigLiveOpsEventMetaData()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigLiveOpsGroup : IConfigLiveOpsGroup
	{
		internal string groupId;

		internal string groupPanelTag;

		internal string backgroundImage;

		internal string tabButtonImage;

		internal string eventButtonImage;

		internal int priority;

		internal bool needShowSingleButton;

		internal List<ConfigEnums.LiveOpsEventType> blockAlertsTypes;

		public string GroupId
		{
			get
			{
				throw null;
			}
		}

		public string GroupPanelTag
		{
			get
			{
				throw null;
			}
		}

		public string BackgroundImage
		{
			get
			{
				throw null;
			}
		}

		public string TabButtonImage
		{
			get
			{
				throw null;
			}
		}

		public string IconName
		{
			get
			{
				throw null;
			}
		}

		public int Priority
		{
			get
			{
				throw null;
			}
		}

		public bool NeedShowSingleButton
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ConfigEnums.LiveOpsEventType> BlockAlertsTypes
		{
			get
			{
				throw null;
			}
		}

		public ConfigLiveOpsGroup(string groupId, string groupPanelTag, string backgroundImage, string tabButtonImage, string eventButtonImage, int priority, bool needShowSingleButton, List<ConfigEnums.LiveOpsEventType> blockAlertsTypes)
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigLiveOpsLeaderboard : IConfigLiveOpsLeaderboard
	{
		internal int minPosition;

		internal int maxPosition;

		internal List<DataLootConfig> loot;

		public int MinPosition
		{
			get
			{
				throw null;
			}
		}

		public int MaxPosition
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> Loot
		{
			get
			{
				throw null;
			}
		}

		public ConfigLiveOpsLeaderboard()
		{
			throw null;
		}
	}
	internal class ConfigLiveOpsSummon : BaseConfig, IConfigLiveOpsSummon, ISerializationCallbackReceiver
	{
		private sealed class <>c__DisplayClass36_0
		{
			public IModuleConfigCards configCards;

			public Func<string, CardConfig> <>9__0;

			public <>c__DisplayClass36_0()
			{
				throw null;
			}

			internal CardConfig <GetCards>b__0(string x)
			{
				throw null;
			}
		}

		private sealed class <GetCards>d__36 : IEnumerable<DataSummonCard>, IEnumerable, IEnumerator<DataSummonCard>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private DataSummonCard <>2__current;

			private int <>l__initialThreadId;

			private IModuleConfigCards configCards;

			public IModuleConfigCards <>3__configCards;

			private IDataSummonPanelConfig summonPanelConfig;

			public IDataSummonPanelConfig <>3__summonPanelConfig;

			private <>c__DisplayClass36_0 <>8__1;

			private IEnumerator<IDataSummonItem> <>7__wrap1;

			DataSummonCard IEnumerator<DataSummonCard>.Current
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

			public <GetCards>d__36(int <>1__state)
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

			IEnumerator<DataSummonCard> IEnumerable<DataSummonCard>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private string spacialTileBackground;

		private string spacialIcon;

		private string spacialBackground;

		protected ConfigEnums.ResourceType summonResource;

		protected string featuredSoftCurrency;

		private int featuredCurrencyPrice;

		private string featuredCurrencyCategory;

		private string goPlaces;

		private string chip3DName;

		protected DataSummonPanelConfig summonPanelsConfig;

		protected DataSummonPanels summonPanels;

		private ObscuredInt _obscuredFeaturedCurrencyPrice;

		public IDataSummonPanelConfig SummonPanelConfig
		{
			get
			{
				throw null;
			}
		}

		public string SpacialTileBackground
		{
			get
			{
				throw null;
			}
		}

		public string SpacialIcon
		{
			get
			{
				throw null;
			}
		}

		public string SpacialBackground
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType SummonResource
		{
			get
			{
				throw null;
			}
		}

		public string FeaturedSoftCurrency
		{
			get
			{
				throw null;
			}
		}

		public string FeaturedCurrencyCategory
		{
			get
			{
				throw null;
			}
		}

		public int FeaturedCurrencyPrice
		{
			get
			{
				throw null;
			}
		}

		public string Chip3DName
		{
			get
			{
				throw null;
			}
		}

		public string GoPlaces
		{
			get
			{
				throw null;
			}
		}

		public IDataSummonPanel GetSummonPanel(IModuleConfigCards configCards)
		{
			throw null;
		}

		public virtual void OnBeforeSerialize()
		{
			throw null;
		}

		public virtual void OnAfterDeserialize()
		{
			throw null;
		}

		public bool HasCard(string cardId)
		{
			throw null;
		}

		private IEnumerable<DataSummonCard> GetCards(IDataSummonPanelConfig summonPanelConfig, IModuleConfigCards configCards)
		{
			throw null;
		}

		public ConfigLiveOpsSummon()
		{
			throw null;
		}
	}
	internal class ConfigLiveOpsSummonRaw : ConfigLiveOpsSummon
	{
		private LiveOpsSummonProbabilityRaw[] summonProbability;

		private LiveOpsSummonCardsRaw[] summonCards;

		private string summonCurrency;

		public override void OnAfterDeserialize()
		{
			throw null;
		}

		private DataSummonPanelConfig CreteSummonPanels(LiveOpsSummonProbabilityRaw[] probabilitys, LiveOpsSummonCardsRaw[] cards)
		{
			throw null;
		}

		private DataSummonItem CreteSummonPanel(LiveOpsSummonProbabilityRaw probability, LiveOpsSummonCardsRaw card)
		{
			throw null;
		}

		public ConfigLiveOpsSummonRaw()
		{
			throw null;
		}
	}
	[Serializable]
	internal class LiveOpsSummonProbabilityRaw
	{
		public ConfigEnums.SummonRarityType rarity;

		public float firstCycleMult;

		public float[] probability;

		public LiveOpsSummonProbabilityRaw()
		{
			throw null;
		}
	}
	[Serializable]
	internal class LiveOpsSummonCardsRaw
	{
		public ConfigEnums.SummonRarityType rarity;

		public List<string> cards;

		public LiveOpsSummonCardsRaw()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigRulesTableRow : IConfigRulesTableRow
	{
		internal ConfigEnums.RulesRowType rowType;

		internal string titleColumnText;

		internal string mergedTitleColumnImageText;

		internal string column1;

		internal string column2;

		internal string column3;

		internal string column4;

		internal string column5;

		internal string column6;

		internal string column7;

		internal string column8;

		internal string column9;

		internal string column10;

		private List<string> columns;

		public ConfigEnums.RulesRowType RowType
		{
			get
			{
				throw null;
			}
		}

		public string TitleColumnText
		{
			get
			{
				throw null;
			}
		}

		public string MergedTitleColumnImageText
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> Columns
		{
			get
			{
				throw null;
			}
		}

		public void ValidateColumns()
		{
			throw null;
		}

		public ConfigRulesTableRow()
		{
			throw null;
		}
	}
	internal class ConfigSeason : BaseConfig, IConfigSeason, ISerializationCallbackReceiver
	{
		public string[] relatedEvents;

		private SeasonCardSchedule seasonCardSchedule;

		public string[] newCards;

		public string[] oldPromoCards;

		public string[] hubPromoCards;

		private string relatedEventsRaw;

		private string newCardsRaw;

		private string oldPromoCardsRaw;

		private string hubPromoCardsRaw;

		public string backgroundImage;

		public string particlesTag;

		public Color backLightColor;

		public ISeasonCardSchedule SeasonCardSchedule
		{
			get
			{
				throw null;
			}
		}

		public string[] RelatedEvents
		{
			get
			{
				throw null;
			}
		}

		public string[] NewCards
		{
			get
			{
				throw null;
			}
		}

		public string[] OldPromoCards
		{
			get
			{
				throw null;
			}
		}

		public string[] HubPromoCards
		{
			get
			{
				throw null;
			}
		}

		public string BackgroundImage
		{
			get
			{
				throw null;
			}
		}

		public string ParticlesTag
		{
			get
			{
				throw null;
			}
		}

		public Color BackLightColor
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

		public void Validate(string eventId)
		{
			throw null;
		}

		public void SetCardsAvailability(ISeasonCardSchedule schedule)
		{
			throw null;
		}

		public ConfigSeason()
		{
			throw null;
		}
	}
	internal class ConfigTrophyRoad : BaseConfig, IConfigTrophyRoad, ISerializationCallbackReceiver
	{
		private Color backgroundColor;

		private Color mainColor;

		private Color extraColor1;

		private Color extraColor2;

		private Color hubPanelColor;

		private Color hubPatternColor;

		private Color hubLightColor;

		private Color hubParticleColor;

		private int[] specialRewards;

		private string progressSoftCurrencyId;

		private int hoursToCollectRewards;

		private string specialRewardsRaw;

		private LootPackageConfig bonusLootConfig;

		public Color BackgroundColor
		{
			get
			{
				throw null;
			}
		}

		public Color MainColor
		{
			get
			{
				throw null;
			}
		}

		public Color ExtraColor1
		{
			get
			{
				throw null;
			}
		}

		public Color ExtraColor2
		{
			get
			{
				throw null;
			}
		}

		public Color HubPanelColor
		{
			get
			{
				throw null;
			}
		}

		public Color HubPatternColor
		{
			get
			{
				throw null;
			}
		}

		public Color HubLightColor
		{
			get
			{
				throw null;
			}
		}

		public Color HubParticleColor
		{
			get
			{
				throw null;
			}
		}

		public int[] SpecialRewards
		{
			get
			{
				throw null;
			}
		}

		public string ProgressSoftCurrencyId
		{
			get
			{
				throw null;
			}
		}

		public int HoursToCollectRewards
		{
			get
			{
				throw null;
			}
		}

		public ILootPackage BonusLootConfig
		{
			get
			{
				throw null;
			}
		}

		public void Setup(LootPackageConfig lootConfig)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public void Validate(string eventId)
		{
			throw null;
		}

		public ConfigTrophyRoad()
		{
			throw null;
		}
	}
	[Serializable]
	internal class LiveOpsBattlePassCommonData
	{
		public Color backgroundColor;

		public string defaultOfferId;

		public string premiumOfferId;

		public int levelExp;

		public int firstBonusLevel;

		public int bonusLevelRepeat;

		public long adsCooldown;

		public int adsViewExp;

		public int levelUnlockPrice;

		public int levelsUnlockPrice5;

		public int levelsUnlockPrice10;

		public LiveOpsBattlePassCommonData()
		{
			throw null;
		}
	}
	[Serializable]
	internal class LiveOpsBattlePassTournamentData
	{
		public string tournamentId;

		public int tournamentUnlockLevel;

		public bool isAnyPassTournament;

		public bool isDefaultTournament;

		public bool isPremiumTournament;

		public LiveOpsBattlePassTournamentData()
		{
			throw null;
		}
	}
	[Serializable]
	internal class LiveOpsBotsTableCommonData
	{
		public int startBotsPointsValue;

		public float startValueCorrectionMin;

		public float startValueCorrectionMax;

		public float screenOpenCorrectionMin;

		public float screenOpenCorrectionMax;

		public float groupFillingStartPercent;

		public int groupFillingTime;

		public int leaderboardRefreshTime;

		public string pointsValues;

		public string pointsWeights;

		public LiveOpsBotsTableCommonData()
		{
			throw null;
		}
	}
	public class ConfigTempleRaiding : BaseConfig, IConfigTempleRaiding
	{
		private string currencyCategory;

		private ConfigEnums.ResourceType currency;

		private string randomLootPackage;

		private float randomLootDropRate;

		private string shopCategory;

		private int startCurrencyValue;

		private ConfigEnums.ResourceType compensationCurrency;

		private float compensationRate;

		private ConfigTempleRaidingStage[] stages;

		public ConfigEnums.ResourceType Currency
		{
			get
			{
				throw null;
			}
		}

		public string CurrencyCategory
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigTempleRaidingStage> Stages
		{
			get
			{
				throw null;
			}
		}

		public string RandomLootPackage
		{
			get
			{
				throw null;
			}
		}

		public float RandomLootDropRate
		{
			get
			{
				throw null;
			}
		}

		public string ShopCategory
		{
			get
			{
				throw null;
			}
		}

		public int StartCurrencyValue
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType CompensationCurrency
		{
			get
			{
				throw null;
			}
		}

		public float CompensationRate
		{
			get
			{
				throw null;
			}
		}

		public ConfigTempleRaiding()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigTempleRaidingStage : IConfigTempleRaidingStage
	{
		private string doorId;

		private int fieldWidth;

		private int fieldHeight;

		private string lootPackage;

		private Color backgroundColor;

		public string DoorId
		{
			get
			{
				throw null;
			}
		}

		public Vector2Int FieldSize
		{
			get
			{
				throw null;
			}
		}

		public string LootPackage
		{
			get
			{
				throw null;
			}
		}

		public Color BackgroundColor
		{
			get
			{
				throw null;
			}
		}

		public ConfigTempleRaidingStage()
		{
			throw null;
		}
	}
	public class DevConfigMailLauncher : BaseConfig
	{
		public MailConfig MailConfig;

		public List<string> Versions;

		public bool IsMailConfigValid()
		{
			throw null;
		}

		public DevConfigMailLauncher()
		{
			throw null;
		}
	}
	public class ProdConfigMailLauncher : BaseConfig
	{
		public MailConfig MailConfig;

		public List<string> Versions;

		public bool IsMailConfigValid()
		{
			throw null;
		}

		public ProdConfigMailLauncher()
		{
			throw null;
		}
	}
	public class StageConfigMailLauncher : BaseConfig
	{
		public MailConfig MailConfig;

		public List<string> Versions;

		public bool IsMailConfigValid()
		{
			throw null;
		}

		public StageConfigMailLauncher()
		{
			throw null;
		}
	}
	[Serializable]
	public class MarketGenerationConfig : IConfigMarketGeneration
	{
		private string id;

		private int minSlot;

		private int maxSlot;

		private int weight;

		private bool isUnique;

		private string priceSelector;

		private int generationCap;

		private int monthlyCap;

		private List<DataLootConfig> loot;

		string IConfigMarketGeneration.Id
		{
			get
			{
				throw null;
			}
		}

		int IConfigMarketGeneration.MinSLot
		{
			get
			{
				throw null;
			}
		}

		int IConfigMarketGeneration.MaxSlot
		{
			get
			{
				throw null;
			}
		}

		int IConfigMarketGeneration.Weight
		{
			get
			{
				throw null;
			}
		}

		bool IConfigMarketGeneration.IsUnique
		{
			get
			{
				throw null;
			}
		}

		string IConfigMarketGeneration.PriceSelector
		{
			get
			{
				throw null;
			}
		}

		int IConfigMarketGeneration.MonthlyCap
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataLootConfig> IConfigMarketGeneration.Loot
		{
			get
			{
				throw null;
			}
		}

		int IConfigMarketGeneration.GenerationCup
		{
			get
			{
				throw null;
			}
		}

		public MarketGenerationConfig(List<DataLootConfig> items)
		{
			throw null;
		}
	}
	[Serializable]
	public class MarketPriceSelectorConfig : IConfigMarketPriceSelector
	{
		internal string id;

		internal List<MarketPriceWeightConfig> priceInfo;

		string IConfigMarketPriceSelector.Id
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigMarketPriceWeight> IConfigMarketPriceSelector.PriceInfo
		{
			get
			{
				throw null;
			}
		}

		public MarketPriceSelectorConfig(List<MarketPriceWeightConfig> priceInfo)
		{
			throw null;
		}
	}
	[Serializable]
	public class MarketPriceWeightConfig : IConfigMarketPriceWeight, ISerializationCallbackReceiver
	{
		private int price;

		private int weight;

		private ObscuredInt _obscuredPrice;

		private ObscuredInt _obscuredWeight;

		public int Price
		{
			get
			{
				throw null;
			}
		}

		public int Weight
		{
			get
			{
				throw null;
			}
		}

		public MarketPriceWeightConfig(int price, int weight)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	public class MarketRefreshConfig : IConfigRefreshMarket, ISerializationCallbackReceiver
	{
		internal int cooldown;

		internal int price;

		private ObscuredInt _obscuredPrice;

		int IConfigRefreshMarket.Cooldown
		{
			get
			{
				throw null;
			}
		}

		int IConfigRefreshMarket.Price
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

		public MarketRefreshConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class MarketSlotConfig : IConfigMarketSlot, ISerializationCallbackReceiver
	{
		private ConfigEnums.ResourceType resourceType;

		private int price;

		private ObscuredInt _obscuredResourceType;

		private ObscuredInt _obscuredPrice;

		ConfigEnums.ResourceType IConfigMarketSlot.ResourceType
		{
			get
			{
				throw null;
			}
		}

		int IConfigMarketSlot.Price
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

		public MarketSlotConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigBattlePuzzle : IConfigBattlePuzzle
	{
		private int _starAmount;

		private ConfigMiniGame _configMiniGame;

		public int StarAmount
		{
			get
			{
				throw null;
			}
		}

		public IConfigMiniGame ConfigMiniGame
		{
			get
			{
				throw null;
			}
		}

		internal ConfigBattlePuzzle(int starAmount, ConfigMiniGame configMiniGame)
		{
			throw null;
		}
	}
	internal class ConfigMiniGames : BaseConfig, IConfigMiniGames, IAutoConfigurable
	{
		private bool _isActive;

		private int _withoutTutorialFingerPuzzleLevel;

		private ConfigMiniGame _configLoadingMiniGameClassic;

		private ConfigMiniGame _configLoadingMiniGameMahjong;

		private List<ConfigBattlePuzzle> _configBattlePuzzles;

		public bool IsActive
		{
			get
			{
				throw null;
			}
		}

		public int WithoutTutorialFingerPuzzleLevel
		{
			get
			{
				throw null;
			}
		}

		public IConfigMiniGame ConfigLoadingMiniGameClassic
		{
			get
			{
				throw null;
			}
		}

		public IConfigMiniGame ConfigLoadingMiniGameMahjong
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigBattlePuzzle> ConfigBattlePuzzles
		{
			get
			{
				throw null;
			}
		}

		internal static List<ConfigStepMiniGame> ReadClassicSteps(IReadOnlyList<string> columns, int gameConfigStartIndex)
		{
			throw null;
		}

		internal static List<ConfigStepMiniGame> ReadMahjongSteps(IReadOnlyList<string> columns, int gameConfigStartIndex)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public ConfigMiniGames()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigCardMiniGame : IConfigCardMiniGame
	{
		private string _cardImage;

		private int _cardPower;

		private List<ConfigLootMiniGame> _loots;

		public string CardImage
		{
			get
			{
				throw null;
			}
		}

		public int CardPower
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigLootMiniGame> Loots
		{
			get
			{
				throw null;
			}
		}

		internal ConfigCardMiniGame(string cardImage, int cardPower, List<ConfigLootMiniGame> loots)
		{
			throw null;
		}

		internal void AddRangeLoot(List<ConfigLootMiniGame> loots)
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigLootFactorMiniGame : IConfigLootFactorMiniGame
	{
		private LootFactorType _factorType;

		private int _factorValue;

		public LootFactorType FactorType
		{
			get
			{
				throw null;
			}
		}

		public int FactorValue
		{
			get
			{
				throw null;
			}
		}

		internal ConfigLootFactorMiniGame(LootFactorType factorType, int factorValue)
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigLootMiniGame : IConfigLootMiniGame
	{
		private string _lootImage;

		private string _transformationImage;

		private ConfigLootFactorMiniGame _lootFactor;

		public string LootImage
		{
			get
			{
				throw null;
			}
		}

		public string TransformationImage
		{
			get
			{
				throw null;
			}
		}

		public IConfigLootFactorMiniGame LootFactor
		{
			get
			{
				throw null;
			}
		}

		internal ConfigLootMiniGame(LootFactorType type, int factorValue)
		{
			throw null;
		}

		internal ConfigLootMiniGame(string lootImage, string transformationImage, string factorType, int factorValue)
		{
			throw null;
		}
	}
	internal class ConfigMiniGame : BaseConfig, IConfigMiniGame, ISerializationCallbackReceiver
	{
		private bool _closable;

		private ConfigCardMiniGame _allyCard;

		private List<ConfigStepMiniGame> _steps;

		private List<DataLootConfig> _reward;

		private MiniGameMode _mode;

		private List<string> _stepsRaw;

		public MiniGameMode Mode
		{
			get
			{
				throw null;
			}
		}

		public bool Closable
		{
			get
			{
				throw null;
			}
		}

		public IConfigCardMiniGame AllyCard
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigStepMiniGame> Steps
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> Reward
		{
			get
			{
				throw null;
			}
		}

		internal void Initialize(ConfigCardMiniGame allyCard, List<ConfigStepMiniGame> steps, List<DataLootConfig> reward, bool closable, MiniGameMode mode)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public ConfigMiniGame()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigStepMiniGame : IConfigStepMiniGame
	{
		private List<ConfigCardMiniGame> _enemies;

		public IReadOnlyList<IConfigCardMiniGame> Enemies
		{
			get
			{
				throw null;
			}
		}

		internal ConfigStepMiniGame(List<ConfigCardMiniGame> enemies)
		{
			throw null;
		}
	}
	[Serializable]
	internal class MissionConditionConfig : IConfigMissionCondition
	{
		internal string key;

		internal ConfigEnums.ConditionCompare condition;

		internal int value;

		internal string stringValue;

		string IConfigMissionCondition.Key
		{
			get
			{
				throw null;
			}
		}

		string IConfigMissionCondition.StringValue
		{
			get
			{
				throw null;
			}
		}

		public MissionConditionConfig()
		{
			throw null;
		}

		public MissionConditionConfig(string conditionRaw)
		{
			throw null;
		}

		internal void SetValue(string sValue)
		{
			throw null;
		}

		internal int GetValue(string sValue)
		{
			throw null;
		}
	}
	internal class MissionConfig : BaseConfig, IConfigMission
	{
		internal string id;

		internal int index;

		internal string title;

		internal string icon;

		internal int tier;

		internal string go;

		internal List<string> eventsId;

		internal DataTypes.MissionType missionType;

		internal MissionTrigger trigger;

		internal List<MissionConditionConfig> conditions;

		public int rank;

		internal string group;

		internal bool countable;

		internal int blockerMissionIndex;

		internal int targetValue;

		internal List<DataLootConfig> loot;

		string IConfigMission.Id
		{
			get
			{
				throw null;
			}
		}

		int IConfigMission.Index
		{
			get
			{
				throw null;
			}
		}

		string IConfigMission.Title
		{
			get
			{
				throw null;
			}
		}

		string IConfigMission.Icon
		{
			get
			{
				throw null;
			}
		}

		int IConfigMission.Tier
		{
			get
			{
				throw null;
			}
		}

		int IConfigMission.Rank
		{
			get
			{
				throw null;
			}
		}

		string IConfigMission.Go
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IConfigMission.EventsId
		{
			get
			{
				throw null;
			}
		}

		bool IConfigMission.Countable
		{
			get
			{
				throw null;
			}
		}

		DataTypes.MissionType IConfigMission.Type
		{
			get
			{
				throw null;
			}
		}

		string IConfigMission.Group
		{
			get
			{
				throw null;
			}
		}

		MissionTrigger IConfigMission.Trigger
		{
			get
			{
				throw null;
			}
		}

		int IConfigMission.TargetValue
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataLootConfig> IConfigMission.Loot
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigMissionCondition> IConfigMission.Conditions
		{
			get
			{
				throw null;
			}
		}

		int IConfigMission.BlockerMissionIndex
		{
			get
			{
				throw null;
			}
		}

		public bool IsMatch(MissionTrigger checkTrigger, DataMissionConditions checkConditions)
		{
			throw null;
		}

		private bool CheckCondition(MissionConditionConfig conditionConfig, DataMissionConditions checkConditions)
		{
			throw null;
		}

		public MissionConfig()
		{
			throw null;
		}
	}
	internal class MissionConfigRaw : MissionConfig, ISerializationCallbackReceiver
	{
		private string type;

		private string triggerType;

		private string[] triggerConditions;

		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			throw null;
		}

		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			throw null;
		}

		public MissionConfigRaw()
		{
			throw null;
		}
	}
	internal class MissionsConfigs : BaseConfig, IConfigMissions, IAutoConfigurable
	{
		private List<MissionConfig> missions;

		private Dictionary<string, IConfigMission> missionsIdCache;

		private Dictionary<int, IConfigMission> missionsIndexCache;

		IReadOnlyList<IConfigMission> IConfigMissions.Missions
		{
			get
			{
				throw null;
			}
		}

		IConfigMission IConfigMissions.GetMission(string missionId)
		{
			throw null;
		}

		IConfigMission IConfigMissions.GetMission(int index)
		{
			throw null;
		}

		public IConfigMission GetMissionPrevious(IConfigMission mission)
		{
			throw null;
		}

		public IEnumerable<IConfigMission> GetMissions(Func<IConfigMission, bool> predicate)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public MissionsConfigs()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigNotification : IConfigNotification
	{
		private ConfigEnums.NotificationType notificationType;

		private string localizeKey;

		private int param;

		private ConfigEnums.NotificationMorningAddiction morningAddiction;

		private ConfigEnums.LockFeature lockFeature;

		public ConfigEnums.NotificationType NotificationType
		{
			get
			{
				throw null;
			}
		}

		public string LocalizeKey
		{
			get
			{
				throw null;
			}
		}

		public int Param
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.NotificationMorningAddiction MorningAddiction
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.LockFeature LockFeature
		{
			get
			{
				throw null;
			}
		}

		public ConfigNotification()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigNotifications : BaseConfig, IConfigNotifications
	{
		private ConfigNotification[] morningNotifications;

		private ConfigNotification[] eveningNotifications;

		private ConfigNotification[] timerNotifications;

		public IReadOnlyList<IConfigNotification> MorningNotifications
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigNotification> EveningNotifications
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigNotification> TimerNotifications
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<IConfigNotification> AllNotifications
		{
			get
			{
				throw null;
			}
		}

		public ConfigNotifications()
		{
			throw null;
		}
	}
	[Serializable]
	public class GemMineLevel : IGemMineLevel
	{
		internal int upgradePrice;

		internal int resourcePerDay;

		internal int resourceCap;

		int IGemMineLevel.UpgradePrice
		{
			get
			{
				throw null;
			}
		}

		int IGemMineLevel.ResourceCap
		{
			get
			{
				throw null;
			}
		}

		public double GetRegenTime()
		{
			throw null;
		}

		public GemMineLevel()
		{
			throw null;
		}
	}
	[Serializable]
	public class PassiveIncomeBuilding : IPassiveIncomeBuilding
	{
		private ConfigEnums.BuildingType type;

		private int slotCount;

		ConfigEnums.BuildingType IPassiveIncomeBuilding.Type
		{
			get
			{
				throw null;
			}
		}

		int IPassiveIncomeBuilding.SlotCount
		{
			get
			{
				throw null;
			}
		}

		public PassiveIncomeBuilding()
		{
			throw null;
		}
	}
	[Serializable]
	public class SparringPitLevel : ISparringPitLevel
	{
		private int upgradePrice;

		private int rank1;

		private int rank2;

		private int rank3;

		private int rank4;

		private int rank5;

		private int rank6;

		int ISparringPitLevel.UpgradePrice
		{
			get
			{
				throw null;
			}
		}

		public int GetSpeedByRank(int rank)
		{
			throw null;
		}

		public double GetRegenTime(int rank)
		{
			throw null;
		}

		public SparringPitLevel()
		{
			throw null;
		}
	}
	public class PassiveIncomeBuildingsConfig : BaseConfig, IAutoConfigurable, IPassiveIncomeBuildingsConfig
	{
		internal List<PassiveIncomeBuilding> passiveIncomeBuildings;

		internal List<GemMineLevel> gemMineLevels;

		internal List<SparringPitLevel> sparringPitLevels;

		private bool isGemMineDisabled;

		IReadOnlyList<IPassiveIncomeBuilding> IPassiveIncomeBuildingsConfig.PassiveIncomeBuildings
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IGemMineLevel> IPassiveIncomeBuildingsConfig.GemMineLevels
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<ISparringPitLevel> IPassiveIncomeBuildingsConfig.SparringPitLevels
		{
			get
			{
				throw null;
			}
		}

		public bool IsGemMineDisabled
		{
			get
			{
				throw null;
			}
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public PassiveIncomeBuildingsConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class AssetLocalLink
	{
		private string remoteAsset;

		private string localAsset;

		public string RemoteAsset
		{
			get
			{
				throw null;
			}
		}

		public string LocalAsset
		{
			get
			{
				throw null;
			}
		}

		public AssetLocalLink()
		{
			throw null;
		}
	}
	public class ConfigRemoteAssets : BaseConfig, IConfigRemoteAssets, IEnumerable<(string, string)>, IEnumerable
	{
		private sealed class <GetEnumerator>d__5 : IEnumerator<(string, string)>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private (string, string) <>2__current;

			public ConfigRemoteAssets <>4__this;

			private Dictionary<string, string>.Enumerator <>7__wrap1;

			(string, string) IEnumerator<(string, string)>.Current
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

			public <GetEnumerator>d__5(int <>1__state)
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

		private AssetLocalLink[] localLinkMap;

		private Dictionary<string, string> _localLinkMap;

		private Dictionary<string, string> LocalLinkMap
		{
			get
			{
				throw null;
			}
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}

		public IEnumerator<(string, string)> GetEnumerator()
		{
			throw null;
		}

		public bool TryGetSpriteMock(string key, out string value)
		{
			throw null;
		}

		public ConfigRemoteAssets()
		{
			throw null;
		}
	}
	public class ConfigShop : BaseConfig, IConfigShop
	{
		private string shopId;

		private string background;

		private string banner;

		private string icon;

		private List<ConfigEnums.ResourceType> topPanelResources;

		private int refreshTime;

		private List<ShopPackConfig> products;

		private bool isFindButtonEnabled;

		private string findButtonIcon;

		private ConfigEnums.ResourceType findButtonResourceType;

		public bool isAutoUpdateFromCSV;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public string Background
		{
			get
			{
				throw null;
			}
		}

		public string Banner
		{
			get
			{
				throw null;
			}
		}

		public string Icon
		{
			get
			{
				throw null;
			}
		}

		public int RefreshTime
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigShopPack> Packs
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ConfigEnums.ResourceType> TopPanelResources
		{
			get
			{
				throw null;
			}
		}

		public bool IsFindButtonEnabled
		{
			get
			{
				throw null;
			}
		}

		public string FindButtonIcon
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType FindButtonResourceType
		{
			get
			{
				throw null;
			}
		}

		public ConfigShop()
		{
			throw null;
		}
	}
	public class ConfigShopPacks : IConfigShopPacks
	{
		private readonly Dictionary<string, IConfigShopPack> _shopPacksMap;

		private readonly Dictionary<string, IConfigShopPack> _shopPacksProductIdMap;

		private readonly Dictionary<string, IConfigShop> _shopConfigMap;

		private readonly Dictionary<string, IConfigShop> _shopByShopPackIdMap;

		public IReadOnlyCollection<IConfigShop> AllShops
		{
			get
			{
				throw null;
			}
		}

		public ConfigShopPacks(IEnumerable<IConfigShop> shopConfigs)
		{
			throw null;
		}

		public IEnumerable<IConfigShopPack> GetPacks(string shopId)
		{
			throw null;
		}

		public IConfigShopPack Get(string id)
		{
			throw null;
		}

		public IConfigShop GetShop(string id)
		{
			throw null;
		}

		public string GetIdForProductId(string productId)
		{
			throw null;
		}

		public IConfigShop GetShopByPackId(string shopPackId)
		{
			throw null;
		}
	}
	[Serializable]
	public class ShopPackConfig : IConfigShopPack, IShopItemConfig, ISerializationCallbackReceiver
	{
		internal string id;

		internal ConfigEnums.ShopTabs tab;

		internal string category;

		internal int openRank;

		internal ConfigEnums.ShopStockLimitType stockLimitType;

		internal int stock;

		internal int cooldown;

		internal string productId;

		internal ConfigEnums.ResourceType resourceType;

		internal string softCurrency;

		internal int price;

		internal string tag;

		internal int profit;

		internal string lootPackageId;

		internal ConfigStatisticCondition[] conditions;

		private string conditionsRaw;

		internal int discount;

		internal string tagSprite;

		internal string[] itemGroupRaw;

		private GameItemGroup gameItemGroup;

		private ObscuredInt _obscuredStockLimitType;

		private ObscuredInt _obscuredStock;

		private ObscuredInt _obscuredCooldown;

		private ObscuredInt _obscuredPrice;

		private ObscuredInt _obscuredResourceType;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.ShopTabs IConfigShopPack.Tab
		{
			get
			{
				throw null;
			}
		}

		string IConfigShopPack.Category
		{
			get
			{
				throw null;
			}
		}

		int IConfigShopPack.OpenRank
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.ResourceType IConfigShopPack.ResourceType
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<IConfigStatisticCondition> Conditions
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.ShopStockLimitType IConfigShopPack.StockLimitType
		{
			get
			{
				throw null;
			}
		}

		int IConfigShopPack.Stock
		{
			get
			{
				throw null;
			}
		}

		int IConfigShopPack.CoolDown
		{
			get
			{
				throw null;
			}
		}

		int IConfigShopPack.Price
		{
			get
			{
				throw null;
			}
		}

		public int Discount
		{
			get
			{
				throw null;
			}
		}

		string IConfigShopPack.TagSprite
		{
			get
			{
				throw null;
			}
		}

		string IConfigShopPack.LootPackageId
		{
			get
			{
				throw null;
			}
		}

		IGameItemGroup IConfigShopPack.GameItemGroup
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

		public int Profit
		{
			get
			{
				throw null;
			}
		}

		string IConfigShopPack.SoftCurrency
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ShopPriceType PriceType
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

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		private void SetTag(string tag)
		{
			throw null;
		}

		public ShopPackConfig()
		{
			throw null;
		}
	}
	public class ConfigSoftCurrency : BaseConfig, IConfigSoftCurrency
	{
		private SoftCurrencyItem[] items;

		private Dictionary<string, SoftCurrencyItem> _itemsMap;

		private Dictionary<string, SoftCurrencyItem> ItemsMap
		{
			get
			{
				throw null;
			}
		}

		public bool HasSoftCurrency(string softCurrency)
		{
			throw null;
		}

		public bool IsHidden(string softCurrency)
		{
			throw null;
		}

		public IEnumerable<PlaceOfReceipt> PlacesOfReceipt(string softCurrency)
		{
			throw null;
		}

		public bool IsSoftCurrencyExpire(string softCurrency, DateTime currentTime, out ResourceExchange resourceExchange)
		{
			throw null;
		}

		public bool TryGetResourceExchange(string softCurrency, out ResourceExchange resourceExchange)
		{
			throw null;
		}

		public ConfigSoftCurrency()
		{
			throw null;
		}
	}
	[Serializable]
	internal class SoftCurrencyItem
	{
		public string id;

		public bool isHidden;

		public PlaceOfReceipt[] places;

		public SerializableDateTimeUtc startTimeUtc;

		public SerializableDateTimeUtc endTimeUtc;

		public ResourceExchange resourceExchange;

		public SoftCurrencyItem()
		{
			throw null;
		}
	}
	public class ConfigSubscribe : BaseConfig, IConfigSubscribe
	{
		private ConfigSubscription[] subscriptions;

		private Dictionary<string, IConfigSubscription> _subscriptionsMap;

		public IReadOnlyList<IConfigSubscription> Subscriptions
		{
			get
			{
				throw null;
			}
		}

		public bool TryGetSubscriptionById(string subscriptionId, out IConfigSubscription configSubscription)
		{
			throw null;
		}

		public ConfigSubscribe()
		{
			throw null;
		}
	}
	internal class TagsConfig : BaseConfig, IConfigTags
	{
		private List<string> cardTags;

		public IReadOnlyList<string> CardTags
		{
			get
			{
				throw null;
			}
		}

		public TagsConfig()
		{
			throw null;
		}
	}
	public class ConfigTextInputValidator : BaseConfig, IConfigTextInputValidator
	{
		private TextInputValidatorData[] validatorDatas;

		private string domainPattern;

		private const string STRING_CHECK_PATTERN = "\\s+";

		public string ValidateInputString(string checkedInput)
		{
			throw null;
		}

		public bool IsInputContainDomain(string checkedInput)
		{
			throw null;
		}

		public char ValidateInputChar(char checkedChar, TextInputType inputType, IFontAsset fontAsset)
		{
			throw null;
		}

		private bool IsValidCharacter(char c, TextInputType inputType, IFontAsset fontAsset)
		{
			throw null;
		}

		private bool IsValidAsianCharacter(char c)
		{
			throw null;
		}

		public ConfigTextInputValidator()
		{
			throw null;
		}
	}
	[Serializable]
	public class TextInputValidatorData
	{
		private TextInputType[] inputTypes;

		private string specialChars;

		private bool isSpaceAllow;

		public TextInputType[] InputTypes
		{
			get
			{
				throw null;
			}
		}

		public string SpecialChars
		{
			get
			{
				throw null;
			}
		}

		public bool IsSpaceAllow
		{
			get
			{
				throw null;
			}
		}

		public TextInputValidatorData()
		{
			throw null;
		}
	}
	[Serializable]
	public class TownHallCardClassConfig : IConfigTownHallCardClass, ISerializationCallbackReceiver
	{
		private int classStrengthBonus;

		private int classPointsPrice;

		private ObscuredInt _classStrengthBonus;

		private ObscuredInt _classPointsPrice;

		int IConfigTownHallCardClass.ClassStrengthBonus
		{
			get
			{
				throw null;
			}
		}

		int IConfigTownHallCardClass.ClassPointsPrice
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

		public bool IsValid()
		{
			throw null;
		}

		public TownHallCardClassConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class TownHallCardLevelCapConfig : IConfigTownHallCardLevelCap, ISerializationCallbackReceiver
	{
		private int cardBonusLevel;

		private int levelPointsPrice;

		private ObscuredInt _cardBonusLevel;

		private ObscuredInt _levelPointsPrice;

		public int CardBonusLevel
		{
			get
			{
				throw null;
			}
		}

		public int LevelPointsPrice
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

		public bool IsValid()
		{
			throw null;
		}

		public TownHallCardLevelCapConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class TownHallCardLevelsCapInfoConfig : IConfigTownHallCardLevelsCap, ISerializationCallbackReceiver
	{
		private int epicCardMaxBonusLevel;

		private int legendaryCardMaxBonusLevel;

		private ObscuredInt _epicCardMaxBonusLevel;

		private ObscuredInt _legendaryCardMaxBonusLevel;

		public int EpicCardMaxBonusLevel
		{
			get
			{
				throw null;
			}
		}

		public int LegendaryCardMaxBonusLevel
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

		public bool IsValid()
		{
			throw null;
		}

		public TownHallCardLevelsCapInfoConfig()
		{
			throw null;
		}
	}
	public class TownHallConfig : BaseConfig, IConfigTownHall, IAutoConfigurable
	{
		private List<TownHallFactionConfig> townHallConfigs;

		private List<TownHallCardClassConfig> townHallCardClassConfigs;

		private List<TownHallCardLevelCapConfig> townHallCardLevelCapConfigs;

		private TownHallCardLevelsCapInfoConfig townHallCardLevelsCapInfoConfig;

		private ConfigEnums.ResourceType cardClassUpgradeResourceType;

		private ConfigEnums.ResourceType cardLevelCapUpgradeResourceType;

		private bool isCardClassLocked;

		private bool isCardLevelCapLocked;

		private bool isCardTraitLocked;

		public IReadOnlyList<IConfigTownHallFaction> ConfigTownHalls
		{
			get
			{
				throw null;
			}
		}

		public IConfigTownHallCardLevelsCap TownHallCardLevelsCapConfig
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigTownHallCardLevelCap> TownHallCardLevelCapConfigs
		{
			get
			{
				throw null;
			}
		}

		public bool IsCardClassLocked
		{
			get
			{
				throw null;
			}
		}

		public bool IsCardLevelCapLocked
		{
			get
			{
				throw null;
			}
		}

		public bool IsCardTraitLocked
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType CardClassUpgradeResourceType
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType CardLevelCapUpgradeResourceType
		{
			get
			{
				throw null;
			}
		}

		public int MaxCardClassLevel
		{
			get
			{
				throw null;
			}
		}

		public IConfigTownHallFaction GetFactionConfigByLevel(int level)
		{
			throw null;
		}

		public IConfigTownHallCardLevelCap GetCardLevelCapConfigByLevel(int level)
		{
			throw null;
		}

		public int GetCardLevelUpgradeCount(int cardLevelPoints, int currentLevel)
		{
			throw null;
		}

		public IConfigTownHallCardClass GetCardClassConfigByLevel(int level)
		{
			throw null;
		}

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public TownHallConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class TownHallFactionConfig : IConfigTownHallFaction, ISerializationCallbackReceiver
	{
		private int strength;

		private int cost;

		private ConfigEnums.ResourceType resourceType;

		private ObscuredInt _obscuredStrength;

		private ObscuredInt _obscuredCost;

		private ObscuredInt _obscuredResourceType;

		int IConfigTownHallFaction.Strength
		{
			get
			{
				throw null;
			}
		}

		int IConfigTownHallFaction.Cost
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.ResourceType IConfigTownHallFaction.ResourceType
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

		public bool IsValid()
		{
			throw null;
		}

		public TownHallFactionConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigTraitLevel : IConfigTraitLevel
	{
		private int level;

		private int coinPrice;

		private int starDustPrice;

		private int cardsCount;

		private int cardRank;

		private int classPoints;

		private int levelPoints;

		private int strengthBonus;

		private int antiCriticalChance;

		private int antiCriticalDamage;

		public int StrengthBonus
		{
			get
			{
				throw null;
			}
		}

		public int LevelPoints
		{
			get
			{
				throw null;
			}
		}

		public int ClassPoints
		{
			get
			{
				throw null;
			}
		}

		public int CardRank
		{
			get
			{
				throw null;
			}
		}

		public int CardsCount
		{
			get
			{
				throw null;
			}
		}

		public int CoinPrice
		{
			get
			{
				throw null;
			}
		}

		public int StarDustPrice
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

		public int AntiCritChance
		{
			get
			{
				throw null;
			}
		}

		public int AntiCritDamage
		{
			get
			{
				throw null;
			}
		}

		public bool IsValid()
		{
			throw null;
		}

		public ConfigTraitLevel()
		{
			throw null;
		}
	}
	public class ConfigTraits : BaseConfig, IConfigTraits, IAutoConfigurable
	{
		private List<ConfigTraitLevel> epicLevels;

		private List<ConfigTraitLevel> legendaryLevels;

		private IConfigTraits configTraitsImplementation;

		public void UpdateConfig(bool strict)
		{
			throw null;
		}

		public bool IsSupportTraits(IConfigCard card)
		{
			throw null;
		}

		public IConfigTraitLevel GetTraitConfig(IConfigCard card, int traitLevelIndex)
		{
			throw null;
		}

		public IReadOnlyList<IConfigTraitLevel> GetTraitConfigs(IConfigCard card)
		{
			throw null;
		}

		public int TraitLevelMax(IConfigCard card)
		{
			throw null;
		}

		public ConfigTraits()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigTribe
	{
		public const string TAG_FIELD = "tag";

		public const string ICON_FIELD = "icon";

		private string tag;

		private string icon;

		public string Tag
		{
			get
			{
				throw null;
			}
		}

		public string Icon
		{
			get
			{
				throw null;
			}
		}

		public ConfigTribe()
		{
			throw null;
		}
	}
	public class ConfigTribes : BaseConfig, IConfigTribes
	{
		private string localizationPrefix;

		private ConfigTribe[] tribes;

		private ITribe[] _allTribes;

		private Dictionary<string, ITribe> _tribeMap;

		public string LocalizationPrefix
		{
			get
			{
				throw null;
			}
		}

		private Dictionary<string, ITribe> TribeMap
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ITribe> AllTribes
		{
			get
			{
				throw null;
			}
		}

		public bool TryGetTribe(string tag, out ITribe tribe)
		{
			throw null;
		}

		public bool TryGetTribe(IEnumerable<string> tags, out ITribe tribe)
		{
			throw null;
		}

		private Dictionary<string, ITribe> CreateTribeMap()
		{
			throw null;
		}

		public ConfigTribes()
		{
			throw null;
		}
	}
	public class Tribe : ITribe
	{
		private readonly ConfigTribe _configTribe;

		public int TribeId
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

		public string Icon
		{
			get
			{
				throw null;
			}
		}

		public Tribe(int id, ConfigTribe configTribe)
		{
			throw null;
		}
	}
	public abstract class ConfigTutorialCustomLogicBase : BaseConfig, IConfigTutorialCustomLogic
	{
		protected ConfigTutorialCustomLogicBase()
		{
			throw null;
		}
	}
	[Serializable]
	internal sealed class ConfigTutorialStageBattleTurn : IConfigTutorialStageBattleTurn
	{
		internal int turn;

		internal int slotSelected;

		internal int slotAttacked;

		int IConfigTutorialStageBattleTurn.Turn
		{
			get
			{
				throw null;
			}
		}

		int IConfigTutorialStageBattleTurn.SlotSelected
		{
			get
			{
				throw null;
			}
		}

		int IConfigTutorialStageBattleTurn.SlotAttacked
		{
			get
			{
				throw null;
			}
		}

		public ConfigTutorialStageBattleTurn()
		{
			throw null;
		}
	}
	[Serializable]
	internal sealed class ConfigTutorialStage : BaseConfig, IConfigTutorialStage, IConfigTutorialBase
	{
		internal bool isMain;

		internal ConfigTutorialStep[] steps;

		internal ConfigTutorialStep[] stepStart;

		internal ConfigTutorialStep stepSave;

		internal CampaignStage stageSettings;

		internal List<DataLootConfig> stageResultLoot;

		internal int stageResultLevel;

		internal List<ConfigTutorialStageBattleTurn> stageTurns;

		internal ConfigEnums.OverrideCardItemId overrideCardItemId;

		internal bool isGuild;

		internal ConfigEnums.GuildRoleAction guildRoleAction;

		public string Name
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
			private set
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigTutorialStep> IConfigTutorialStage.Steps
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigTutorialStep> StepsStart
		{
			get
			{
				throw null;
			}
		}

		IConfigTutorialStep IConfigTutorialStage.StepSave
		{
			get
			{
				throw null;
			}
		}

		IConfigCampaignStage IConfigTutorialStage.StageSettings
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataLootConfig> IConfigTutorialStage.StageResultLoot
		{
			get
			{
				throw null;
			}
		}

		int IConfigTutorialStage.StageResultLevel
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigTutorialStageBattleTurn> IConfigTutorialStage.StageTurns
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.OverrideCardItemId IConfigTutorialStage.OverrideCardItemId
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStage.IsMain
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStage.IsGuild
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.GuildRoleAction IConfigTutorialStage.GuildRoleAction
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

		public void Init()
		{
			throw null;
		}

		public ConfigTutorialStage()
		{
			throw null;
		}
	}
	[Serializable]
	internal sealed class ConfigTutorialStepItem : IConfigTutorialItem
	{
		internal string id;

		internal bool autoPosition;

		internal ConfigEnums.TutorialArrowType arrowType;

		internal ConfigEnums.TutorialArrowDirection arrowDirection;

		internal Vector2 arrowPosition;

		internal string infoText;

		internal Vector2 infoPosition;

		internal bool canInteract;

		internal bool pressToComplete;

		internal bool mayBeMissing;

		string IConfigTutorialItem.ID
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialItem.AutoPosition
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.TutorialArrowType IConfigTutorialItem.ArrowType
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.TutorialArrowDirection IConfigTutorialItem.ArrowDirection
		{
			get
			{
				throw null;
			}
		}

		Vector2 IConfigTutorialItem.ArrowPosition
		{
			get
			{
				throw null;
			}
		}

		string IConfigTutorialItem.InfoText
		{
			get
			{
				throw null;
			}
		}

		Vector2 IConfigTutorialItem.InfoPosition
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialItem.CanInteract
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialItem.PressToComplete
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialItem.MayBeMissing
		{
			get
			{
				throw null;
			}
		}

		public ConfigTutorialStepItem()
		{
			throw null;
		}
	}
	[Serializable]
	internal sealed class ConfigTutorialStep : BaseConfig, IConfigTutorialStep, IConfigTutorialBase
	{
		internal TutorialPlace conditionPlace;

		internal TutorialPhase conditionPhase;

		internal ConfigEnums.LockFeature lockFeature;

		internal ConfigEnums.GameMode conditionGameMode;

		internal int conditionBattleTurn;

		internal int conditionStage;

		internal int conditionRank;

		internal int conditionLastStage;

		internal string conditionClaimMission;

		internal string conditionNotClaimedMission;

		internal string conditionNotCompleteMission;

		internal bool conditionCheckIsBanned;

		internal bool conditionIsHaveGuild;

		internal bool conditionIsAvailableGuildWars;

		internal ConfigEnums.GuildRoleAction conditionGuildRole;

		internal bool conditionIsChampion;

		internal bool conditionIsCurrentWarChampion;

		internal bool conditionIsCheckAutoChampions;

		internal ConditionTutorialCard conditionExistCard;

		internal ConditionTutorialCards conditionCards;

		internal List<string> conditionAutoEquipDecks;

		internal TutorialStepCustomCondition customConditionType;

		internal RenderMode canvasMode;

		internal ConfigTutorialStepItem[] items;

		internal float showDelay;

		internal string infoText;

		internal Vector2 infoPosition;

		internal string tooltipText;

		internal Vector2 tooltipPosition;

		internal Vector3 scaleOverride;

		internal bool battlePause;

		internal float battlePauseDelay;

		internal ConfigTutorialCustomLogicBase customLogic;

		internal bool pressToComplete;

		internal TutorialPlace conditionCompletePlace;

		internal TutorialPhase conditionCompletePhase;

		internal ConfigTutorialStep conditionNotSkipStep;

		internal int skipStep;

		internal bool longTapEnabled;

		internal bool skipIfNoItems;

		internal bool completeAllIfNotError;

		internal bool resetAll;

		TutorialPlace IConfigTutorialStep.ConditionPlace
		{
			get
			{
				throw null;
			}
		}

		TutorialPhase IConfigTutorialStep.ConditionPhase
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.LockFeature IConfigTutorialStep.LockFeature
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.GameMode IConfigTutorialStep.ConditionGameMode
		{
			get
			{
				throw null;
			}
		}

		int IConfigTutorialStep.ConditionBattleTurn
		{
			get
			{
				throw null;
			}
		}

		public int ConditionStage
		{
			get
			{
				throw null;
			}
		}

		public int ConditionRank
		{
			get
			{
				throw null;
			}
		}

		public int ConditionLastStage
		{
			get
			{
				throw null;
			}
		}

		string IConfigTutorialStep.ConditionClaimMission
		{
			get
			{
				throw null;
			}
		}

		string IConfigTutorialStep.ConditionNotClaimedMission
		{
			get
			{
				throw null;
			}
		}

		string IConfigTutorialStep.ConditionNotCompleteMission
		{
			get
			{
				throw null;
			}
		}

		IConditionTutorialCard IConfigTutorialStep.ConditionExistCard
		{
			get
			{
				throw null;
			}
		}

		IConditionTutorialCards IConfigTutorialStep.ConditionCards
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IConfigTutorialStep.ConditionAutoEquipDecks
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.ConditionCheckIsBanned
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.ConditionIsHaveGuild
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.ConditionIsAvailableGuildWars
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.GuildRoleAction IConfigTutorialStep.ConditionGuildRole
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.ConditionIsChampion
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.ConditionIsCurrentWarChampion
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.ConditionIsCheckAutoChampions
		{
			get
			{
				throw null;
			}
		}

		TutorialStepCustomCondition IConfigTutorialStep.CustomConditionType
		{
			get
			{
				throw null;
			}
		}

		float IConfigTutorialStep.ShowDelay
		{
			get
			{
				throw null;
			}
		}

		RenderMode IConfigTutorialStep.CanvasMode
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IConfigTutorialItem> IConfigTutorialStep.Items
		{
			get
			{
				throw null;
			}
		}

		string IConfigTutorialStep.InfoText
		{
			get
			{
				throw null;
			}
		}

		Vector2 IConfigTutorialStep.InfoPosition
		{
			get
			{
				throw null;
			}
		}

		string IConfigTutorialStep.TooltipText
		{
			get
			{
				throw null;
			}
		}

		Vector2 IConfigTutorialStep.TooltipPosition
		{
			get
			{
				throw null;
			}
		}

		Vector3 IConfigTutorialStep.ScaleOverride
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.BattlePause
		{
			get
			{
				throw null;
			}
		}

		float IConfigTutorialStep.BattlePauseDelay
		{
			get
			{
				throw null;
			}
		}

		IConfigTutorialCustomLogic IConfigTutorialStep.CustomLogic
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.PressToComplete
		{
			get
			{
				throw null;
			}
		}

		TutorialPlace IConfigTutorialStep.ConditionCompletePlace
		{
			get
			{
				throw null;
			}
		}

		TutorialPhase IConfigTutorialStep.ConditionCompletePhase
		{
			get
			{
				throw null;
			}
		}

		IConfigTutorialStep IConfigTutorialStep.ConditionNotSkipStep
		{
			get
			{
				throw null;
			}
		}

		int IConfigTutorialStep.SkipStep
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.LongTapEnabled
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.SkipInNoItems
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.CompleteAllIfNotError
		{
			get
			{
				throw null;
			}
		}

		bool IConfigTutorialStep.ResetAll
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

		public void Init()
		{
			throw null;
		}

		public override string ToString()
		{
			throw null;
		}

		public ConfigTutorialStep()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConditionTutorialCard : IConditionTutorialCard
	{
		public string id;

		public bool notMaxLvl;

		public bool notMaxAttackAbility;

		string IConditionTutorialCard.Id
		{
			get
			{
				throw null;
			}
		}

		bool IConditionTutorialCard.NotMaxLvl
		{
			get
			{
				throw null;
			}
		}

		bool IConditionTutorialCard.NotMaxAttackAbility
		{
			get
			{
				throw null;
			}
		}

		public ConditionTutorialCard()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConditionTutorialCards : IConditionTutorialCards
	{
		public ConfigEnums.RarityType rarityAny;

		public int ascendAll;

		public int heroCount;

		ConfigEnums.RarityType IConditionTutorialCards.RarityAny
		{
			get
			{
				throw null;
			}
		}

		int IConditionTutorialCards.AscendAll
		{
			get
			{
				throw null;
			}
		}

		int IConditionTutorialCards.HeroCount
		{
			get
			{
				throw null;
			}
		}

		public ConditionTutorialCards()
		{
			throw null;
		}
	}
	public class ConfigTutorialCustomLogicCompleteStage : ConfigTutorialCustomLogicBase
	{
		private string stageId;

		public string StageId
		{
			get
			{
				throw null;
			}
		}

		public ConfigTutorialCustomLogicCompleteStage()
		{
			throw null;
		}
	}
	public class ConfigTutorialCustomLogicExitToMainMenu : ConfigTutorialCustomLogicBase
	{
		public ConfigTutorialCustomLogicExitToMainMenu()
		{
			throw null;
		}
	}
	public class ConfigTutorialCustomLogicReceiveEssence : ConfigTutorialCustomLogicBase
	{
		public ConfigTutorialCustomLogicReceiveEssence()
		{
			throw null;
		}
	}
	public class ConfigTutorialCustomLogicReceiveResources : ConfigTutorialCustomLogicBase
	{
		private List<ResourceCount> resources;

		public List<ResourceCount> Resources
		{
			get
			{
				throw null;
			}
		}

		public ConfigTutorialCustomLogicReceiveResources()
		{
			throw null;
		}
	}
	public class ConfigTutorialCustomLogicTutorialStage20_EquipmentEquip : ConfigTutorialCustomLogicBase
	{
		public ConfigTutorialCustomLogicTutorialStage20_EquipmentEquip()
		{
			throw null;
		}
	}
	public class ConfigWheelOfFortune : BaseConfig, IConfigWheelOfFortune, ISerializationCallbackReceiver
	{
		private ConfigWheelOfFortuneItem[] goldRewards;

		private ConfigWheelOfFortuneItem[] silverRewards;

		private int goldSpinPrice;

		private int[] firstSilverRewards;

		private int[] firstGoldRewards;

		private ConfigWheelOfFortuneRaw[] rawData;

		private ObscuredInt _obscuredGoldSpinPrice;

		public IReadOnlyList<IConfigWheelOfFortuneItem> GoldRewards
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigWheelOfFortuneItem> SilverRewards
		{
			get
			{
				throw null;
			}
		}

		public int GoldSpinPrice
		{
			get
			{
				throw null;
			}
		}

		public int[] FirstSilverRewards
		{
			get
			{
				throw null;
			}
		}

		public int[] FirstGoldRewards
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

		public ConfigWheelOfFortune()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigWheelOfFortuneItem : IConfigWheelOfFortuneItem, IDataLootConfig, ISerializationCallbackReceiver
	{
		private ConfigEnums.LootMode mode;

		private string parameterA;

		private int parameterB;

		private int parameterC;

		private int weight;

		private ObscuredInt _obscuredMode;

		private ObscuredString _obscuredParameterA;

		private ObscuredInt _obscuredParameterB;

		private ObscuredInt _obscuredParameterC;

		private ObscuredInt _obscuredWeight;

		public int Weight
		{
			get
			{
				throw null;
			}
		}

		public int Quantity
		{
			get
			{
				throw null;
			}
		}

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

		public ConfigWheelOfFortuneItem()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConfigWheelOfFortuneRaw
	{
		public int price;

		public int firstSilverReward;

		public int firstGoldReward;

		public ConfigWheelOfFortuneRaw()
		{
			throw null;
		}
	}
	[Serializable]
	public class ActivityRewardConfig : IActivityRewardConfig
	{
		private int minutes;

		private DataLootConfig loot;

		int IActivityRewardConfig.Minutes
		{
			get
			{
				throw null;
			}
		}

		IDataLootConfig IActivityRewardConfig.Reward
		{
			get
			{
				throw null;
			}
		}

		public ActivityRewardConfig(int minutes, DataLootConfig loot)
		{
			throw null;
		}
	}
	[Serializable]
	internal class ConfigStatisticCondition : IConfigStatisticCondition
	{
		private static readonly Dictionary<string, ConfigEnums.ConditionCompare> Operators;

		private string key;

		private ConfigEnums.ConditionCompare condition;

		private int targetValue;

		public string Key
		{
			get
			{
				throw null;
			}
		}

		public int TargetValue
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ConditionCompare Condition
		{
			get
			{
				throw null;
			}
		}

		internal ConfigStatisticCondition()
		{
			throw null;
		}

		internal ConfigStatisticCondition(string raw)
		{
			throw null;
		}

		public bool Check(int value)
		{
			throw null;
		}

		private string GetOperator(string raw)
		{
			throw null;
		}

		static ConfigStatisticCondition()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConverterItemConfig : IConfigConverterItem, ISerializationCallbackReceiver
	{
		private string id;

		private string category;

		private ConfigEnums.ResourceType inputResource;

		private int inputAmount;

		private ConfigEnums.ResourceType outputResource;

		private int outputAmount;

		private ObscuredInt _obscuredInputResource;

		private ObscuredInt _obscuredInputAmount;

		private ObscuredInt _obscuredOutputResource;

		private ObscuredInt _obscuredOutputAmount;

		public string Id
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

		public ConfigEnums.ResourceType InputResource
		{
			get
			{
				throw null;
			}
		}

		public int InputAmount
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType OutputResource
		{
			get
			{
				throw null;
			}
		}

		public int OutputAmount
		{
			get
			{
				throw null;
			}
		}

		public ConverterItemConfig(string[] value)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	public class ConverterRankRarity
	{
		public string id;

		public List<int> ranks;

		public ConverterRankRarity()
		{
			throw null;
		}
	}
	[Serializable]
	public class DailyEventConfig : IDailyEventConfig
	{
		private string eventID;

		private int unlockAtRank;

		private string startDate;

		private int cycleHrs;

		private int durationHrs;

		private int priority;

		private bool showInactive;

		private string localizeKey;

		private string eventBannerImageID;

		private string backgroundInGameImageID;

		private Color subtitleBackColor;

		private List<string> availableCardTags;

		private List<ConfigEnums.ResourceType> eventIcons;

		private List<ListDeckCardWrapper> enemyCards;

		private List<DataLootEvent> loot;

		private List<int> recommendPower;

		public string EventID
		{
			get
			{
				throw null;
			}
		}

		public int UnlockAtRank
		{
			get
			{
				throw null;
			}
		}

		public string StartDate
		{
			get
			{
				throw null;
			}
		}

		public int CycleHrs
		{
			get
			{
				throw null;
			}
		}

		public int DurationHrs
		{
			get
			{
				throw null;
			}
		}

		public int Priority
		{
			get
			{
				throw null;
			}
		}

		public bool ShowInactive
		{
			get
			{
				throw null;
			}
		}

		public string LocalizeKey
		{
			get
			{
				throw null;
			}
		}

		public string EventBannerImageID
		{
			get
			{
				throw null;
			}
		}

		public string BackgroundInGameImageID
		{
			get
			{
				throw null;
			}
		}

		public Color SubtitleBackColor
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> AvailableCardTags
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ConfigEnums.ResourceType> EventIcons
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IListDeckCardWrapper> EnemyCards
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootEvent> Loot
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> RecommendPower
		{
			get
			{
				throw null;
			}
		}

		public DailyEventConfig(string eventID, int unlockAtRank, string startDate, int cycleHrs, int durationHrs, int priority, bool showInactive, string localizeKey, string eventBannerImageID, string backgroundInGameImageID, Color subtitleBackColor, List<string> availableCardTags, List<ConfigEnums.ResourceType> eventIcons, List<ListDeckCardWrapper> enemyCards, List<DataLootEvent> loot, List<int> recommendPower)
		{
			throw null;
		}
	}
	[Serializable]
	internal class DataAI : IDataAI
	{
		private ConfigEnums.AIMode mode;

		private float level;

		private float perfectChance;

		private float errorChance;

		private float rangedMultiplier;

		private float aggressiveness;

		public ConfigEnums.AIMode Mode
		{
			get
			{
				throw null;
			}
		}

		public float Level
		{
			get
			{
				throw null;
			}
		}

		public float PerfectChance
		{
			get
			{
				throw null;
			}
		}

		public float ErrorChance
		{
			get
			{
				throw null;
			}
		}

		public float RangedMultiplier
		{
			get
			{
				throw null;
			}
		}

		public float Aggressiveness
		{
			get
			{
				throw null;
			}
		}

		public DataAI(ConfigEnums.AIMode mode, float level, float perfectChance, float errorChance)
		{
			throw null;
		}
	}
	[Serializable]
	internal struct DataDeckDefault : IDataDeckDefault
	{
		internal string deckId;

		internal List<string> startCards;

		internal string leaderId;

		string IDataDeckDefault.DeckId
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<string> IDataDeckDefault.StartCards
		{
			get
			{
				throw null;
			}
		}

		string IDataDeckDefault.LeaderId
		{
			get
			{
				throw null;
			}
		}
	}
	[Serializable]
	public class DataLoot : IDataLoot
	{
		protected List<DataLootConfig> loot;

		public IReadOnlyList<IDataLootConfig> Loot
		{
			get
			{
				throw null;
			}
		}

		internal DataLoot(List<DataLootConfig> loot)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataLoots : IDataLoots
	{
		private List<DataLoot> loot;

		public IReadOnlyList<IDataLoot> Loot
		{
			get
			{
				throw null;
			}
		}

		internal DataLoots(List<DataLoot> loot)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataLootStage : DataLoot, IDataLootStage, IDataLoot, ISerializationCallbackReceiver
	{
		private int staminaCost;

		internal DataCardUpgradeAfterBattleConfig cardUpgradeAfterBattle;

		private ObscuredInt _obscuredStaminaCost;

		public int StaminaCost
		{
			get
			{
				throw null;
			}
		}

		IDataCardUpgradeAfterBattleConfig IDataLootStage.CardUpgradeAfterBattle
		{
			get
			{
				throw null;
			}
		}

		internal DataLootStage(int staminaCost, List<DataLootConfig> loot)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataLootEvent : DataLootStage, IDataLootEvent, IDataLootStage, IDataLoot
	{
		private int visibleLootCount;

		public int VisibleLootCount
		{
			get
			{
				throw null;
			}
		}

		internal DataLootEvent(int staminaCost, int visibleLootCount, List<DataLootConfig> loot)
		{
			throw null;
		}
	}
	[Serializable]
	internal class DataLootStages : IDataLootStages
	{
		private List<DataLootStage> loots;

		public IReadOnlyList<IDataLootStage> Loots
		{
			get
			{
				throw null;
			}
		}

		public DataLootStages(List<DataLootStage> loots)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataCardUpgradeAfterBattleConfig : IDataCardUpgradeAfterBattleConfig, ISerializationCallbackReceiver
	{
		internal int winExp;

		internal int looseExp;

		private ObscuredInt _obscuredWinExp;

		private ObscuredInt _obscuredLooseExp;

		int IDataCardUpgradeAfterBattleConfig.WinExp
		{
			get
			{
				throw null;
			}
		}

		int IDataCardUpgradeAfterBattleConfig.LooseExp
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

		public DataCardUpgradeAfterBattleConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataLootConfig : IDataLootConfig, ISerializationCallbackReceiver
	{
		private int limit;

		private ConfigEnums.LootMode mode;

		private string parameterA;

		private int parameterB;

		private int parameterC;

		private ObscuredInt _obscuredMode;

		private ObscuredString _obscuredParameterA;

		private ObscuredInt _obscuredParameterB;

		private ObscuredInt _obscuredParameterC;

		private ObscuredInt _obscuredLimit;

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

		internal static DataLootConfig Create(string[] values)
		{
			throw null;
		}

		internal static DataLootConfig Create(IReadOnlyList<string> dataString, int startIndex)
		{
			throw null;
		}

		internal static List<DataLootConfig> CreateList(IReadOnlyList<string> dataString, int startIndex)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public DataLootConfig Clone()
		{
			throw null;
		}

		private void EncryptData()
		{
			throw null;
		}

		public DataLootConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class GameItemWeight : IGameItemWeight, ISerializationCallbackReceiver
	{
		private float weight;

		private DataLootConfig item;

		private ObscuredFloat _obscuredWeight;

		public float Weight
		{
			get
			{
				throw null;
			}
		}

		public IDataLootConfig Item
		{
			get
			{
				throw null;
			}
		}

		public GameItemWeight(float weight, DataLootConfig item)
		{
			throw null;
		}

		public void SetWeight(float newWeight)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		private void EncryptData()
		{
			throw null;
		}
	}
	[Serializable]
	public class GameItemGroup : IGameItemGroup, ISerializationCallbackReceiver
	{
		private sealed class <GetAllLootItems>d__19 : IEnumerable<IDataLootConfig>, IEnumerable, IEnumerator<IDataLootConfig>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IDataLootConfig <>2__current;

			private int <>l__initialThreadId;

			public GameItemGroup <>4__this;

			private List<GameItemWeight>.Enumerator <>7__wrap1;

			IDataLootConfig IEnumerator<IDataLootConfig>.Current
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

			public <GetAllLootItems>d__19(int <>1__state)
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

			IEnumerator<IDataLootConfig> IEnumerable<IDataLootConfig>.GetEnumerator()
			{
				throw null;
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				throw null;
			}
		}

		private string groupID;

		private ConfigEnums.LootGroupType groupType;

		private int amount;

		private float weight;

		private List<GameItemWeight> items;

		internal string[] itemGroupRaw;

		public string GroupID
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.LootGroupType GroupType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IGameItemWeight> Items
		{
			get
			{
				throw null;
			}
		}

		public bool IsFragmentSummonGroup
		{
			get
			{
				throw null;
			}
		}

		public IEnumerable<IDataLootConfig> GetLootItems(IGameRandom random, int groupRandValue = -1)
		{
			throw null;
		}

		public bool IsContainsCardSkin(string cardSkinId)
		{
			throw null;
		}

		public GameItemGroup(string[] inStr, int startIndex, string groupID, string groupType)
		{
			throw null;
		}

		public GameItemGroup(string[] inStr, int startIndex, string groupID)
		{
			throw null;
		}

		private void Initialize(string[] inStr, int startIndex)
		{
			throw null;
		}

		private IEnumerable<IDataLootConfig> GetAllLootItems()
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	public class DataMoneyBox : IDataMoneyBox
	{
		internal string id;

		internal int startValue;

		internal int capacity;

		internal float campaignReward;

		internal float towerReward;

		internal float dungeonReward;

		internal float arenaReward;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public int StartValue
		{
			get
			{
				throw null;
			}
		}

		public int Capacity
		{
			get
			{
				throw null;
			}
		}

		public float CampaignReward
		{
			get
			{
				throw null;
			}
		}

		public float TowerReward
		{
			get
			{
				throw null;
			}
		}

		public float DungeonReward
		{
			get
			{
				throw null;
			}
		}

		public float ArenaReward
		{
			get
			{
				throw null;
			}
		}

		public DataMoneyBox()
		{
			throw null;
		}
	}
	[Serializable]
	internal class DataPrice : IDataPrice, ISerializationCallbackReceiver
	{
		private string id;

		private ConfigEnums.PurchasedCurrency currency;

		private string price;

		private ConfigEnums.PurchasedProduct product;

		private string amount;

		private string other;

		private List<int> priceList;

		private ObscuredInt _obscuredCurrency;

		private ObscuredString _obscuredPrice;

		private ObscuredString _obscuredAmount;

		public string ID
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.PurchasedCurrency Currency
		{
			get
			{
				throw null;
			}
		}

		public string Price
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.PurchasedProduct Product
		{
			get
			{
				throw null;
			}
		}

		public string Amount
		{
			get
			{
				throw null;
			}
		}

		public string Other
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<int> PriceList
		{
			get
			{
				throw null;
			}
		}

		public DataPrice(string id, ConfigEnums.PurchasedCurrency currency, string price, ConfigEnums.PurchasedProduct product, string amount, string other, List<int> priceList)
		{
			throw null;
		}

		public int GetPriceWithShift(IReadOnlyDictionary<string, int> shifts)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	internal class DataRedirect : IDataRedirect
	{
		private ConfigEnums.RedirectZone redirectZone;

		private List<ConfigEnums.RedirectType> redirectTypes;

		public ConfigEnums.RedirectZone RedirectZone
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<ConfigEnums.RedirectType> RedirectTypes
		{
			get
			{
				throw null;
			}
		}

		public DataRedirect(ConfigEnums.RedirectZone redirectZone, List<ConfigEnums.RedirectType> redirectTypes)
		{
			throw null;
		}
	}
	[Serializable]
	internal class DataResource : IDataResource, ISerializationCallbackReceiver
	{
		internal ConfigEnums.ResourceType resourceType;

		internal int count;

		private ObscuredInt _obscuredResourceType;

		private ObscuredInt _obscuredCount;

		ConfigEnums.ResourceType IDataResource.ResourceType
		{
			get
			{
				throw null;
			}
		}

		int IDataResource.Count
		{
			get
			{
				throw null;
			}
		}

		public DataResource(ConfigEnums.ResourceType resourceType, int count)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataSheet : IDataSheet
	{
		private string name;

		private string tableID;

		private string contentsSheetID;

		public string Name
		{
			get
			{
				throw null;
			}
		}

		public string TableID
		{
			get
			{
				throw null;
			}
		}

		public string ContentsSheetID
		{
			get
			{
				throw null;
			}
		}

		public DataSheet(string name, string tableID, string contentsSheetID)
		{
			throw null;
		}
	}
	[Serializable]
	internal class DataSprite : IDataSprite
	{
		private string id;

		private int index;

		public string ID
		{
			get
			{
				throw null;
			}
		}

		public int Index
		{
			get
			{
				throw null;
			}
		}

		public DataSprite(string id, int index)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataSummonPanelConfig : IDataSummonPanelConfig, ISerializationCallbackReceiver
	{
		private string name;

		private List<DataSummonItem> items;

		private int price;

		private int price10;

		private ObscuredInt _obscuredPrice;

		private ObscuredInt _obscuredPrice10;

		public string Name
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataSummonItem> Items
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

		public int Price10
		{
			get
			{
				throw null;
			}
		}

		public DataSummonPanelConfig()
		{
			throw null;
		}

		internal DataSummonPanelConfig(string name, List<DataSummonItem> items, int price, int price10 = -1)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataSummonItem : IDataSummonItem, ISerializationCallbackReceiver
	{
		[Serializable]
		public class SummonIndex : ISummonIndex, IComparable<SummonIndex>, ISerializationCallbackReceiver
		{
			private float weight;

			private int index;

			private ObscuredFloat _obscuredWeight;

			private ObscuredInt _obscuredIndex;

			public float Weight
			{
				get
				{
					throw null;
				}
			}

			public int Index
			{
				get
				{
					throw null;
				}
			}

			public SummonIndex(float weight, int index)
			{
				throw null;
			}

			public int CompareTo(SummonIndex other)
			{
				throw null;
			}

			public void OnBeforeSerialize()
			{
				throw null;
			}

			public void OnAfterDeserialize()
			{
				throw null;
			}
		}

		private ConfigEnums.SummonRarityType rarity;

		private float firstCycleMultiplier;

		private List<SummonIndex> indexesWeights;

		private List<string> cards;

		private ObscuredFloat _obscuredWeightsSum;

		private ObscuredInt _obscuredRarity;

		public IReadOnlyList<ISummonIndex> IndexWeights
		{
			get
			{
				throw null;
			}
		}

		public float FirstCycleMultiplier
		{
			get
			{
				throw null;
			}
		}

		public float WeightsSum
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.SummonRarityType Rarity
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> Cards
		{
			get
			{
				throw null;
			}
		}

		public void AddIndexWeight(float weight, int index)
		{
			throw null;
		}

		public void SortIndexesWeights()
		{
			throw null;
		}

		public DataSummonItem()
		{
			throw null;
		}

		public DataSummonItem(ConfigEnums.SummonRarityType rarity, float firstCycleMultiplier, List<string> cards)
		{
			throw null;
		}

		public DataSummonItem(float firstCycleMultiplier, List<SummonIndex> indexesWeights, ConfigEnums.SummonRarityType rarity)
		{
			throw null;
		}

		public int GetFirstCycleIndex(IGameRandom random)
		{
			throw null;
		}

		public int GetRandomIndex(IGameRandom random)
		{
			throw null;
		}

		public float GetChance()
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	public class DataSummonCard : IDataSummonCard
	{
		private ConfigEnums.SummonRarityType rarity;

		private List<CardConfig> cards;

		public ConfigEnums.SummonRarityType Rarity
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IConfigCard> Cards
		{
			get
			{
				throw null;
			}
		}

		public DataSummonCard(ConfigEnums.SummonRarityType rarity, List<CardConfig> cards)
		{
			throw null;
		}
	}
	[Serializable]
	public class DataSummonPanels : IDataSummonPanel
	{
		private string namePanel;

		private Color backgroundColor;

		private Color shadowColor;

		private Color imageShadowColor;

		private ConfigEnums.TimerStyleType timerStyleType;

		private List<DataSummonCard> summonCards;

		public string NamePanel
		{
			get
			{
				throw null;
			}
		}

		public Color BackgroundColor
		{
			get
			{
				throw null;
			}
		}

		public Color ShadowColor
		{
			get
			{
				throw null;
			}
		}

		public Color ImageShadowColor
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.TimerStyleType TimerStyleType
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataSummonCard> SummonCards
		{
			get
			{
				throw null;
			}
		}

		internal void SetSummonCards(IEnumerable<DataSummonCard> cards)
		{
			throw null;
		}

		public DataSummonPanels()
		{
			throw null;
		}
	}
	[Serializable]
	internal class DataSummonEvent : IDataSummonEvent
	{
		private string id;

		private string absStartDateStr;

		private int cycleHrs;

		private int durationHrs;

		private string localizeKeyName;

		private string bannerImageID;

		private Color descriptionColor;

		private List<DataSummonCard> summonCard;

		private List<DataSummonItem> summonWeights;

		private DataPrice priceX1;

		private DataPrice priceX10;

		private List<double> groupChances;

		private List<string> groupChancesID;

		public string ID
		{
			get
			{
				throw null;
			}
		}

		public string AbsStartDateStr
		{
			get
			{
				throw null;
			}
		}

		public int CycleHrs
		{
			get
			{
				throw null;
			}
		}

		public int DurationHrs
		{
			get
			{
				throw null;
			}
		}

		public string LocalizeKeyName
		{
			get
			{
				throw null;
			}
		}

		public string BannerImageID
		{
			get
			{
				throw null;
			}
		}

		public Color DescriptionColor
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataSummonCard> SummonCard
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataSummonItem> SummonWeights
		{
			get
			{
				throw null;
			}
		}

		public IDataPrice PriceX1
		{
			get
			{
				throw null;
			}
		}

		public IDataPrice PriceX10
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<double> GroupChances
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> GroupChancesID
		{
			get
			{
				throw null;
			}
		}

		public DataSummonEvent(string id, string absStartDateStr, int cycleHrs, int durationHrs, string localizeKeyName, string bannerImageID, Color descriptionColor, List<DataSummonCard> summonCard, List<DataSummonItem> summonWeights, DataPrice priceX1, DataPrice priceX10, List<double> groupChances, List<string> groupChancesID)
		{
			throw null;
		}
	}
	[Serializable]
	internal class DataSummonEventProgress : IDataSummonEventProgress
	{
		public string ID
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
			private set
			{
				throw null;
			}
		}

		public bool IsActive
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

		public void SetEndTime(DateTime value)
		{
			throw null;
		}

		public void SetState(bool value)
		{
			throw null;
		}

		public DataSummonEventProgress(string id, DateTime endTime, bool isActive)
		{
			throw null;
		}
	}
	[Serializable]
	public class DungeonConfig : IDungeonConfig
	{
		internal DungeonConfigInfo info;

		internal List<DataLootStage> dungeonParams;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public int RankUnlock
		{
			get
			{
				throw null;
			}
		}

		public int InitialUnlock
		{
			get
			{
				throw null;
			}
		}

		public int UnlockGems
		{
			get
			{
				throw null;
			}
		}

		public int UnlockPeriod
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDungeonDurationCycle> DurationCycles
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootStage> DungeonParams
		{
			get
			{
				throw null;
			}
		}

		public string Icon
		{
			get
			{
				throw null;
			}
		}

		public string Image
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

		public string Description
		{
			get
			{
				throw null;
			}
		}

		public DungeonConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class DungeonConfigInfo
	{
		internal string id;

		internal int rankUnlock;

		internal int initialUnlock;

		internal int unlockGems;

		internal int unlockPeriod;

		internal string icon;

		internal string image;

		internal List<DungeonDurationCycle> durationCycles;

		public DungeonConfigInfo()
		{
			throw null;
		}
	}
	[Serializable]
	public class DungeonDurationCycle : IDungeonDurationCycle
	{
		internal SerializableDateTimeUtc startDate;

		internal int cycle;

		internal int duration;

		DateTime IDungeonDurationCycle.StartDate
		{
			get
			{
				throw null;
			}
		}

		int IDungeonDurationCycle.Cycle
		{
			get
			{
				throw null;
			}
		}

		int IDungeonDurationCycle.Duration
		{
			get
			{
				throw null;
			}
		}

		public int GetCountCycles(DateTime now)
		{
			throw null;
		}

		public DateTime CycleStart(DateTime now)
		{
			throw null;
		}

		public (DateTime, DateTime) GetDataCycle(DateTime now)
		{
			throw null;
		}

		public DungeonDurationCycle()
		{
			throw null;
		}
	}
	[Serializable]
	public class EquipmentEffectConfig : IConfigEquipmentEffect
	{
		private EquipmentAttributeType _type;

		private int _value;

		public EquipmentAttributeType Type
		{
			get
			{
				throw null;
			}
		}

		public int Value
		{
			get
			{
				throw null;
			}
		}

		public EquipmentEffectConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class EquipmentElementConfig : IConfigEquipmentElement
	{
		private EquipmentSlot _slot;

		private string _iconName;

		private string _desctiptionLocKey;

		public EquipmentSlot Slot
		{
			get
			{
				throw null;
			}
		}

		public string IconName
		{
			get
			{
				throw null;
			}
		}

		public string NameKey
		{
			get
			{
				throw null;
			}
		}

		public EquipmentElementConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class EquipmentLockSlotConfig : IConfigEquipmentLockSlot
	{
		internal EquipmentSlot slotType;

		internal ConfigEnums.LockSlotType lockSlotType;

		internal int value;

		EquipmentSlot IConfigEquipmentLockSlot.SlotType
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.LockSlotType IConfigEquipmentLockSlot.LockSlotType
		{
			get
			{
				throw null;
			}
		}

		int IConfigEquipmentLockSlot.Value
		{
			get
			{
				throw null;
			}
		}

		public EquipmentLockSlotConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class EquipmentPrimaryStatConfig : EquipmentSecondaryStatConfig, IConfigEquipmentPrimaryStat, IConfigEquipmentSecondaryStat, IEquipmentSlotConfig
	{
		private int level;

		public int Level
		{
			get
			{
				throw null;
			}
		}

		public EquipmentPrimaryStatConfig(int level, int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, float value)
		{
			throw null;
		}
	}
	[Serializable]
	public class EquipmentRarityConfig : IEquipmentRarityConfig
	{
		private EquipmentRarity rarity;

		private Color mainColor;

		private Color backGroundColor;

		public EquipmentRarity Rarity
		{
			get
			{
				throw null;
			}
		}

		public Color MainColor
		{
			get
			{
				throw null;
			}
		}

		public Color BackGroundColor
		{
			get
			{
				throw null;
			}
		}

		public EquipmentRarityConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class EquipmentSecondaryStatConfig : EquipmentSlotConfig, IConfigEquipmentSecondaryStat, IEquipmentSlotConfig
	{
		private int rank;

		private EquipmentAttributeType attributeType;

		private float value;

		public int Rank
		{
			get
			{
				throw null;
			}
		}

		public EquipmentAttributeType AttributeType
		{
			get
			{
				throw null;
			}
		}

		public float Value
		{
			get
			{
				throw null;
			}
		}

		public EquipmentSecondaryStatConfig(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, float value)
		{
			throw null;
		}
	}
	[Serializable]
	public class EquipmentSecondaryStatLevelConfig : EquipmentSlotConfig, IConfigEquipmentSecondaryStatLevel, IEquipmentSlotConfig
	{
		private EquipmentRarity rarity;

		private int level;

		private int index;

		private int attributeLevel;

		public EquipmentRarity Rarity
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

		public int Index
		{
			get
			{
				throw null;
			}
		}

		public int AttributeLevel
		{
			get
			{
				throw null;
			}
		}

		public EquipmentSecondaryStatLevelConfig(EquipmentRarity rarity, int level, int index, EquipmentSlot slot, int attributeLevel)
		{
			throw null;
		}
	}
	[Serializable]
	public abstract class EquipmentSlotConfig : IEquipmentSlotConfig
	{
		private EquipmentSlot slot;

		private bool? _isEquipment;

		public bool IsEquipment
		{
			get
			{
				throw null;
			}
		}

		public EquipmentSlot Slot
		{
			get
			{
				throw null;
			}
		}

		protected EquipmentSlotConfig(EquipmentSlot slot)
		{
			throw null;
		}

		public bool IsCheckSlot(EquipmentSlot checkSlot)
		{
			throw null;
		}
	}
	[Serializable]
	public class ItemGenerationDefinitionConfig : IConfigItemGenerationDefinition
	{
		private string id;

		private string slot;

		private string set;

		private string rarity;

		private string rank;

		private string primaryStat;

		private List<string> stats;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public string SlotKey
		{
			get
			{
				throw null;
			}
		}

		public string SetIdKey
		{
			get
			{
				throw null;
			}
		}

		public string RarityKey
		{
			get
			{
				throw null;
			}
		}

		public string RankKey
		{
			get
			{
				throw null;
			}
		}

		public string PrimaryStatKey
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<string> Stats
		{
			get
			{
				throw null;
			}
		}

		public ItemGenerationDefinitionConfig(string[] value)
		{
			throw null;
		}
	}
	[Serializable]
	public class ItemGenerationWeightConfig : IConfigItemGenerationWeight
	{
		private string id;

		private ConfigEnums.WeightItemType type;

		private ConfigEnums.WeightFilterType filterType;

		private string filter;

		private List<Weight> weights;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.WeightItemType Type
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.WeightFilterType FilterType
		{
			get
			{
				throw null;
			}
		}

		public string Filter
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IWeight> Weights
		{
			get
			{
				throw null;
			}
		}

		public ItemGenerationWeightConfig(string[] value)
		{
			throw null;
		}

		public string GetRandomValue(List<string> ignoreValue, IGameRandom random)
		{
			throw null;
		}
	}
	[Serializable]
	public class Weight : IWeight
	{
		private string type;

		private int weight;

		public string Type
		{
			get
			{
				throw null;
			}
		}

		public int Value
		{
			get
			{
				throw null;
			}
		}

		public Weight()
		{
			throw null;
		}

		public Weight(string type, int value)
		{
			throw null;
		}
	}
	[Serializable]
	public class RandomMultiplier : IConfigRandomMultiplier
	{
		private EquipmentAttributeType attributeType;

		private float min;

		private float max;

		public EquipmentAttributeType AttributeType
		{
			get
			{
				throw null;
			}
		}

		public float Min
		{
			get
			{
				throw null;
			}
		}

		public float Max
		{
			get
			{
				throw null;
			}
		}

		public RandomMultiplier(EquipmentAttributeType attributeType)
		{
			throw null;
		}
	}
	[Serializable]
	public class EventTowerCheckPoint : IEventTowerCheckPoint
	{
		private int fromFloor;

		private int toFloor;

		private int cagedUnitLevel;

		private int monolithHealProgress;

		private int monolithHealFinal;

		private int monolithBuff;

		private int monolithFire;

		private int monolithPoison;

		private List<DataLootConfig> goldReward;

		private List<DataLootConfig> chestReward;

		private List<DataLootConfig> chestFinalReward;

		private List<DataLootConfig> checkPointReward;

		public int FromFloor
		{
			get
			{
				throw null;
			}
		}

		public int ToFloor
		{
			get
			{
				throw null;
			}
		}

		public int CagedUnitLevel
		{
			get
			{
				throw null;
			}
		}

		public int MonolithHealProgress
		{
			get
			{
				throw null;
			}
		}

		public int MonolithHealFinal
		{
			get
			{
				throw null;
			}
		}

		public int MonolithBuff
		{
			get
			{
				throw null;
			}
		}

		public int MonolithFire
		{
			get
			{
				throw null;
			}
		}

		public int MonolithPoison
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> GoldReward
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> ChestReward
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> ChestFinalReward
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> CheckPointReward
		{
			get
			{
				throw null;
			}
		}

		public EventTowerCheckPoint(int fromFloor, int toFloor, int cagedUnitLevel, int monolithHealProgress, int monolithHealFinal, int monolithBuff, int monolithFire, int monolithPoison, List<DataLootConfig> goldReward, List<DataLootConfig> chestReward, List<DataLootConfig> chestFinalReward, List<DataLootConfig> checkPointReward)
		{
			throw null;
		}
	}
	[Serializable]
	public class EventTowerFloor : IEventTowerFloor, ISerializationCallbackReceiver
	{
		private int minBucket;

		private int maxBucket;

		private int unitLevel;

		private ObscuredInt _obscuredMinBucket;

		private ObscuredInt _obscuredMaxBucket;

		private ObscuredInt _obscuredUnitLevel;

		public int MinBucket
		{
			get
			{
				throw null;
			}
		}

		public int MaxBucket
		{
			get
			{
				throw null;
			}
		}

		public int UnitLevel
		{
			get
			{
				throw null;
			}
		}

		public EventTowerFloor(int minBucket, int maxBucket, int unitLevel)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	public class GroupUpdateTime
	{
		private string group;

		private SerializableDateTimeUtc updateTime;

		public string Group
		{
			get
			{
				throw null;
			}
		}

		public DateTime UpdateTime
		{
			get
			{
				throw null;
			}
		}

		public GroupUpdateTime()
		{
			throw null;
		}
	}
	[Serializable]
	public class ItemCraftingMaterials : IItemCraftingMaterials
	{
		private ConfigEnums.ResourceType craftingMaterial;

		private int count;

		public ConfigEnums.ResourceType CraftingMaterial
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

		public int Count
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

		public ItemCraftingMaterials()
		{
			throw null;
		}
	}
	[Serializable]
	public class ListDeckCardWrapper : IListDeckCardWrapper
	{
		private List<IDataModelCard> _cards;

		public IReadOnlyList<IDataModelCard> Cards
		{
			get
			{
				throw null;
			}
		}

		public ListDeckCardWrapper()
		{
			throw null;
		}
	}
	[Serializable]
	public class LootPackageConfig : ILootPackage, ISerializationCallbackReceiver
	{
		internal string id;

		internal string name;

		internal string description;

		internal string icon;

		internal string additionalIcon;

		internal int sortPriority;

		internal Color color;

		internal ConfigEnums.LootGroupType groupMode;

		internal string[] itemGroupRaw;

		private GameItemGroup gameItemGroup;

		string ILootPackage.Id
		{
			get
			{
				throw null;
			}
		}

		string ILootPackage.Name
		{
			get
			{
				throw null;
			}
		}

		string ILootPackage.Description
		{
			get
			{
				throw null;
			}
		}

		string ILootPackage.Icon
		{
			get
			{
				throw null;
			}
		}

		public string AdditionalIcon
		{
			get
			{
				throw null;
			}
		}

		int ILootPackage.SortPriority
		{
			get
			{
				throw null;
			}
		}

		Color ILootPackage.Color
		{
			get
			{
				throw null;
			}
		}

		ConfigEnums.LootGroupType ILootPackage.GroupMode
		{
			get
			{
				throw null;
			}
		}

		IGameItemGroup ILootPackage.GameItemGroup
		{
			get
			{
				throw null;
			}
		}

		public void ParseGameItemGroup(string[] value)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		public LootPackageConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class LoreViewRewardConfig : ILoreViewRewardConfig
	{
		internal int rank;

		internal List<DataLootConfig> loot;

		int ILoreViewRewardConfig.Rank
		{
			get
			{
				throw null;
			}
		}

		IReadOnlyList<IDataLootConfig> ILoreViewRewardConfig.Loot
		{
			get
			{
				throw null;
			}
		}

		public LoreViewRewardConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class OfferConfig : IOfferConfig, IShopItemConfig, ISerializationCallbackReceiver
	{
		private string id;

		private string suffix;

		private string localization;

		private DataTypes.OfferType type;

		private DataTypes.OfferDisplayArea displayArea;

		private int priority;

		private string triggerBy;

		private string segment;

		private float weight;

		private int inStock;

		private DataTypes.CurrencyType priceType;

		private string productId;

		private int resourcePrice;

		private float discountValue;

		private DataTypes.DurationMode durationMode;

		private int duration;

		private SerializableDateTimeUtc startTime;

		private SerializableDateTimeUtc endTime;

		private string cooldownGroup;

		private int cooldown;

		private bool showPopup;

		private string menuIconBack;

		private string menuIcon;

		private bool menuGodFragment;

		private string image;

		private string headerImage;

		private Color color1;

		private Color color2;

		private string format;

		private string offerGroup;

		private bool headOffer;

		private int offerPosition;

		private ConfigEnums.ResourceType _resourceType;

		private List<DataLootConfig> items;

		private ObscuredFloat _obscuredWeight;

		private ObscuredInt _obscuredResourcePrice;

		private ObscuredFloat _obscuredDiscountValue;

		public string Id
		{
			get
			{
				throw null;
			}
		}

		public string Suffix
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.OfferType Type
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.OfferDisplayArea DisplayArea
		{
			get
			{
				throw null;
			}
		}

		public string Segment
		{
			get
			{
				throw null;
			}
		}

		public string TriggerBy
		{
			get
			{
				throw null;
			}
		}

		public float Weight
		{
			get
			{
				throw null;
			}
		}

		public int InStock
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.CurrencyType PriceType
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

		public int ResourcePrice
		{
			get
			{
				throw null;
			}
		}

		public float DiscountValue
		{
			get
			{
				throw null;
			}
		}

		public DataTypes.DurationMode DurationMode
		{
			get
			{
				throw null;
			}
		}

		public int Duration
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

		public string CooldownGroup
		{
			get
			{
				throw null;
			}
		}

		public int Cooldown
		{
			get
			{
				throw null;
			}
		}

		public bool ShowPopup
		{
			get
			{
				throw null;
			}
		}

		public string MenuIcon
		{
			get
			{
				throw null;
			}
		}

		public string MenuIconBack
		{
			get
			{
				throw null;
			}
		}

		public bool MenuGodFragment
		{
			get
			{
				throw null;
			}
		}

		public string Image
		{
			get
			{
				throw null;
			}
		}

		public string HeaderImage
		{
			get
			{
				throw null;
			}
		}

		public Color Color1
		{
			get
			{
				throw null;
			}
		}

		public Color Color2
		{
			get
			{
				throw null;
			}
		}

		public string Format
		{
			get
			{
				throw null;
			}
		}

		public string OfferGroup
		{
			get
			{
				throw null;
			}
		}

		public bool HeadOffer
		{
			get
			{
				throw null;
			}
		}

		public int OfferPosition
		{
			get
			{
				throw null;
			}
		}

		public ConfigEnums.ResourceType ResourceType
		{
			get
			{
				throw null;
			}
		}

		public int Priority
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IDataLootConfig> Items
		{
			get
			{
				throw null;
			}
		}

		public string LocalizationKey
		{
			get
			{
				throw null;
			}
		}

		public string TitleKey
		{
			get
			{
				throw null;
			}
		}

		public string TitleDescriptionKey
		{
			get
			{
				throw null;
			}
		}

		public string ShortNameKey
		{
			get
			{
				throw null;
			}
		}

		public bool NotLimitedInTime
		{
			get
			{
				throw null;
			}
		}

		public bool IsFlash
		{
			get
			{
				throw null;
			}
		}

		public bool IsDailyCircle
		{
			get
			{
				throw null;
			}
		}

		public bool IsCalendar
		{
			get
			{
				throw null;
			}
		}

		public bool IsComplex
		{
			get
			{
				throw null;
			}
		}

		public bool IsEventCalendarOffer
		{
			get
			{
				throw null;
			}
		}

		public bool IsBattlePassOffer
		{
			get
			{
				throw null;
			}
		}

		public OfferConfig(List<DataLootConfig> items)
		{
			throw null;
		}

		public OfferConfig Clone()
		{
			throw null;
		}

		internal void OverrideDynamicData(OfferDynamicDataConfig dynamicData)
		{
			throw null;
		}

		private string CombineId(string dynamicId, string staticSuffix, string instance)
		{
			throw null;
		}

		public void AfterParse()
		{
			throw null;
		}

		public bool Validate()
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}

		private string <OverrideDynamicData>g__CombineOfferGroup|127_0(string staticOfferGroup, string instance)
		{
			throw null;
		}
	}
	[Serializable]
	public class OfferDynamicDataConfig
	{
		private string id;

		private string instance;

		private string priority;

		private string startTime;

		private string endTime;

		public string ID
		{
			get
			{
				throw null;
			}
		}

		public string Instance
		{
			get
			{
				throw null;
			}
		}

		public string Priority
		{
			get
			{
				throw null;
			}
		}

		public string StartTime
		{
			get
			{
				throw null;
			}
		}

		public string EndTime
		{
			get
			{
				throw null;
			}
		}

		public OfferDynamicDataConfig()
		{
			throw null;
		}
	}
	[Serializable]
	public class PVPFakeCardRarities : IPVPFakeCardRarities
	{
		private int deckPower;

		private List<PVPFakeCardRarity> rarities;

		public int DeckPower
		{
			get
			{
				throw null;
			}
		}

		public IReadOnlyList<IPVPFakeCardRarity> Rarities
		{
			get
			{
				throw null;
			}
		}

		public PVPFakeCardRarities()
		{
			throw null;
		}
	}
	[Serializable]
	public class PVPFakeCardRarity : IPVPFakeCardRarity
	{
		private ConfigEnums.RarityType rarity;

		private int weight;

		public ConfigEnums.RarityType Rarity
		{
			get
			{
				throw null;
			}
		}

		public int Weight
		{
			get
			{
				throw null;
			}
		}

		public PVPFakeCardRarity()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ResourceDropValue : IResourceDropValue, ISerializationCallbackReceiver
	{
		private ConfigEnums.ResourceType resourceType;

		private int value;

		private ObscuredInt _obscuredResourceType;

		private ObscuredInt _obscuredValue;

		public ConfigEnums.ResourceType ResourceType
		{
			get
			{
				throw null;
			}
		}

		public int Value
		{
			get
			{
				throw null;
			}
		}

		public ResourceDropValue(ConfigEnums.ResourceType resourceType, int value)
		{
			throw null;
		}

		public ResourceDropValue(ConfigEnums.ResourceType resourceType, string value)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	[Serializable]
	internal class ResourcePrice : IResourcePrice, ISerializationCallbackReceiver
	{
		public ConfigEnums.ResourceType resourceType;

		public int resourceAmount;

		private ObscuredInt _obscuredResourceType;

		private ObscuredInt _obscuredResourceAmount;

		public ConfigEnums.ResourceType ResourceType
		{
			get
			{
				throw null;
			}
		}

		public int ResourceAmount
		{
			get
			{
				throw null;
			}
		}

		internal ResourcePrice(ConfigEnums.ResourceType resourceType, int resourceAmount)
		{
			throw null;
		}

		public IResourcePrice ConvertType(ConfigEnums.ResourceType newType, float amountMultiplier = 1f)
		{
			throw null;
		}

		public void OnBeforeSerialize()
		{
			throw null;
		}

		public void OnAfterDeserialize()
		{
			throw null;
		}
	}
	public class TowerCardID : ITowerCardID
	{
		public string CardID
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
			private set
			{
				throw null;
			}
		}

		public int CagedLevel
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

		public void SetLevel(int level)
		{
			throw null;
		}

		public void SetCagedLevel(int cagedLevel)
		{
			throw null;
		}

		public TowerCardID(string cardID, int level, int cagedLevel)
		{
			throw null;
		}
	}
	[Serializable]
	public class UnitsBucket : IUnitsBucket
	{
		private int bucketShift;

		private string cardId;

		public int BucketShift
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

		public UnitsBucket(int bucketShift, string cardId)
		{
			throw null;
		}
	}
	[Serializable]
	public class VersionConfig : IVersionConfig
	{
		private string _appVersion;

		private string _configVersion;

		public string AppVersion
		{
			get
			{
				throw null;
			}
		}

		public string ConfigVersion
		{
			get
			{
				throw null;
			}
		}

		public VersionConfig(string appVersion, string configVersion)
		{
			throw null;
		}

		public VersionConfig(Version appVersion, string configVersion)
		{
			throw null;
		}
	}
}

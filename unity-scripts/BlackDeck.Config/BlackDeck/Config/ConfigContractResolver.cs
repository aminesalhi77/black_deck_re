using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace BlackDeck.Config;

public class ConfigContractResolver : DefaultContractResolver
{
	[Flags]
	public enum TechFields
	{
		None = 0,
		Type = 1,
		Name = 2,
		Path = 4,
		All = 0xF
	}

	private class TypeValueProvider : IValueProvider
	{
		private readonly bool _isFullName;

		public TypeValueProvider(bool isFullName)
		{
		}

		public void SetValue(object target, object? value)
		{
		}

		public object GetValue(object target)
		{
			return null;
		}
	}

	private TechFields _techFields;

	public ConfigContractResolver(TechFields techFields)
	{
	}

	protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
	{
		return null;
	}
}

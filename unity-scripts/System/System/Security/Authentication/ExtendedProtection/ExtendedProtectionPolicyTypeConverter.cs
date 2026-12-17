using System.ComponentModel;
using System.Globalization;

namespace System.Security.Authentication.ExtendedProtection;

[System.MonoTODO]
public class ExtendedProtectionPolicyTypeConverter : TypeConverter
{
	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		return false;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		return null;
	}
}

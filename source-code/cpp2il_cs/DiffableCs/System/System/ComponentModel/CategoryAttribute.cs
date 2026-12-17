namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public class CategoryAttribute : Attribute
{
	private static CategoryAttribute appearance; //Field offset: 0x0
	private static CategoryAttribute asynchronous; //Field offset: 0x8
	private static CategoryAttribute behavior; //Field offset: 0x10
	private static CategoryAttribute data; //Field offset: 0x18
	private static CategoryAttribute design; //Field offset: 0x20
	private static CategoryAttribute action; //Field offset: 0x28
	private static CategoryAttribute format; //Field offset: 0x30
	private static CategoryAttribute layout; //Field offset: 0x38
	private static CategoryAttribute mouse; //Field offset: 0x40
	private static CategoryAttribute key; //Field offset: 0x48
	private static CategoryAttribute focus; //Field offset: 0x50
	private static CategoryAttribute windowStyle; //Field offset: 0x58
	private static CategoryAttribute dragDrop; //Field offset: 0x60
	private static CategoryAttribute defAttr; //Field offset: 0x68
	private bool localized; //Field offset: 0x10
	private string categoryValue; //Field offset: 0x18

	public static CategoryAttribute Action
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute Appearance
	{
		 get { } //Length: 196
	}

	public static CategoryAttribute Asynchronous
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute Behavior
	{
		 get { } //Length: 188
	}

	public string Category
	{
		 get { } //Length: 88
	}

	public static CategoryAttribute Data
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute Default
	{
		 get { } //Length: 140
	}

	public static CategoryAttribute Design
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute DragDrop
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute Focus
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute Format
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute Key
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute Layout
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute Mouse
	{
		 get { } //Length: 188
	}

	public static CategoryAttribute WindowStyle
	{
		 get { } //Length: 188
	}

	public CategoryAttribute(string category) { }

	public CategoryAttribute() { }

	public virtual bool Equals(object obj) { }

	public static CategoryAttribute get_Action() { }

	public static CategoryAttribute get_Appearance() { }

	public static CategoryAttribute get_Asynchronous() { }

	public static CategoryAttribute get_Behavior() { }

	public string get_Category() { }

	public static CategoryAttribute get_Data() { }

	public static CategoryAttribute get_Default() { }

	public static CategoryAttribute get_Design() { }

	public static CategoryAttribute get_DragDrop() { }

	public static CategoryAttribute get_Focus() { }

	public static CategoryAttribute get_Format() { }

	public static CategoryAttribute get_Key() { }

	public static CategoryAttribute get_Layout() { }

	public static CategoryAttribute get_Mouse() { }

	public static CategoryAttribute get_WindowStyle() { }

	public virtual int GetHashCode() { }

	protected override string GetLocalizedString(string value) { }

	public virtual bool IsDefaultAttribute() { }

}


namespace Aube;

public class FilePathAttribute : PathAttribute
{
	public readonly string extensions;

	public FilePathAttribute()
		: this("")
	{
	}

	public FilePathAttribute(string a_extensions)
	{
		extensions = a_extensions;
	}

	public FilePathAttribute(PathType a_type)
		: this(a_type, "")
	{
	}

	public FilePathAttribute(PathType a_type, string a_extensions)
		: base(a_type)
	{
		extensions = a_extensions;
	}
}

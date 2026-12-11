using Aube;

public class LogTag : AEnum
{
	public static readonly LogTag Default = new LogTag("Default", LogTeam.ANYONE);

	public static readonly LogTag Animation = new LogTag("Animation", LogTeam.ANIM);

	public static readonly LogTag Localization = new LogTag("Localization", LogTeam.LOCALIZATION);

	public static readonly LogTag Aube = new LogTag("Aube", LogTeam.CODE);

	private static AList<LogTag> s_tags = null;

	public static readonly LogTag Cameras = new LogTag("Cameras", LogTeam.ANYONE);

	public static readonly LogTag Checkpoints = new LogTag("Checkpoints", LogTeam.CODE);

	public static readonly LogTag Collisions = new LogTag("Collisions", LogTeam.CODE);

	public static readonly LogTag Net = new LogTag("Net", LogTeam.CODE);

	public static readonly LogTag NetViewId = new LogTag("NetViewId", LogTeam.CODE);

	public static readonly LogTag NetTransformSync = new LogTag("NetTransformSync", LogTeam.CODE);

	public static IReadList<LogTag> Tags
	{
		get
		{
			if (s_tags == null)
			{
				s_tags = new AList<LogTag>();
				foreach (Info @enum in AEnum.GetEnums(typeof(LogTag)))
				{
					s_tags.Add(@enum.Enum as LogTag);
				}
				s_tags.Sort((LogTag x, LogTag y) => string.Compare(x.DisplayName, y.DisplayName));
			}
			return s_tags;
		}
	}

	public string Name { get; private set; }

	public LogTeam Who { get; private set; }

	public string WhoString { get; private set; }

	public string DisplayName => $"{WhoString}: {Name}";

	public LogTag(string name, LogTeam team)
		: base(name.GetHashCode())
	{
		Name = name;
		Who = team;
		WhoString = Who.ToString();
	}

	protected override Mode GetMode()
	{
		return Mode.UNIQUE;
	}
}

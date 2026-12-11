using Aube;
using UnityEngine;

public class UIColors : Aube.Singleton<UIColors>
{
	[Header("Rank colors")]
	[SerializeField]
	private Color m_gold = Color32.op_Implicit(new Color32((byte)245, (byte)170, (byte)13, byte.MaxValue));

	[SerializeField]
	private Color m_silver = Color32.op_Implicit(new Color32((byte)75, (byte)102, (byte)108, byte.MaxValue));

	[SerializeField]
	private Color m_bronze = Color32.op_Implicit(new Color32((byte)242, (byte)105, (byte)23, byte.MaxValue));

	[SerializeField]
	private Color m_otherRankDark = Color32.op_Implicit(new Color32((byte)95, (byte)0, (byte)13, byte.MaxValue));

	[SerializeField]
	private Color m_otherRankLight = Color32.op_Implicit(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));

	[Header("Single player colors")]
	[SerializeField]
	private Color m_singlePlayer = Color32.op_Implicit(new Color32(byte.MaxValue, (byte)189, (byte)18, byte.MaxValue));

	[Header("Split screen colors")]
	[SerializeField]
	private Color[] m_players = new Color[4]
	{
		Color32.op_Implicit(new Color32((byte)38, (byte)130, (byte)17, byte.MaxValue)),
		Color32.op_Implicit(new Color32((byte)214, (byte)45, (byte)13, byte.MaxValue)),
		Color32.op_Implicit(new Color32((byte)13, (byte)71, (byte)171, byte.MaxValue)),
		Color32.op_Implicit(new Color32((byte)247, (byte)163, (byte)29, byte.MaxValue))
	};

	[Header("Online colors")]
	[SerializeField]
	private Color[] m_onlinePlayers = new Color[8]
	{
		new Color(0.063f, 0.78f, 0.678f),
		new Color(0.835f, 0.412f, 0.737f),
		new Color(0.894f, 0.165f, 0.192f),
		new Color(0.969f, 0.58f, 0.125f),
		new Color(0.231f, 0.361f, 0.737f),
		new Color(0.475f, 0.624f, 0.141f),
		new Color(0.541f, 0.306f, 0.675f),
		new Color(0.055f, 0.58f, 0.812f)
	};

	[Header("Leaderboard colors")]
	[SerializeField]
	private Color m_aiText = Color32.op_Implicit(new Color32(byte.MaxValue, (byte)189, (byte)18, byte.MaxValue));

	public static Color Gold
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return Aube.Singleton<UIColors>.Instance.m_gold;
		}
	}

	public static Color Silver
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return Aube.Singleton<UIColors>.Instance.m_silver;
		}
	}

	public static Color Bronze
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return Aube.Singleton<UIColors>.Instance.m_bronze;
		}
	}

	public static Color OtherRankDark
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return Aube.Singleton<UIColors>.Instance.m_otherRankDark;
		}
	}

	public static Color OtherRankLight
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return Aube.Singleton<UIColors>.Instance.m_otherRankLight;
		}
	}

	public static Color SinglePlayer
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return Aube.Singleton<UIColors>.Instance.m_singlePlayer;
		}
	}

	public static Color[] Players => Aube.Singleton<UIColors>.Instance.m_players;

	public static Color[] OnlinePlayers => Aube.Singleton<UIColors>.Instance.m_onlinePlayers;

	public static Color AiText
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			return Aube.Singleton<UIColors>.Instance.m_aiText;
		}
	}

	public static Color GetPlayerColor(int localHumanDriver)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (Singleton<GameConfigurator>.Instance.NbLocalPlayers == 1)
		{
			return SinglePlayer;
		}
		return Players[localHumanDriver];
	}

	public UIColors()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
	}
}

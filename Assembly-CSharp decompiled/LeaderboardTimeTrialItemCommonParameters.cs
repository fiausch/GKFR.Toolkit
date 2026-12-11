using UnityEngine;

public class LeaderboardTimeTrialItemCommonParameters : MonoBehaviour
{
	[Header("Selected (generally Player)")]
	[SerializeField]
	private Color m_selectedBackgroundColor = Color.white;

	[SerializeField]
	private Sprite m_selectedSlotBackground;

	[Header("Other odd")]
	[SerializeField]
	private Color m_oddBackgroundColor = Color.white;

	[SerializeField]
	private Sprite m_oddSlotBackground;

	[Header("Other even")]
	[SerializeField]
	private Color m_evenBackgroundColor = Color.white;

	[SerializeField]
	private Sprite m_evenSlotBackground;

	[Header("Player (Xbox)")]
	[SerializeField]
	private Color m_playerBackgroundColor = Color32.op_Implicit(new Color32((byte)3, (byte)21, (byte)63, byte.MaxValue));

	[SerializeField]
	private Sprite m_playerSlotBackground;

	public void GetPlayerSprites(out Color backgroundColor, out Sprite slotBackground)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		backgroundColor = m_playerBackgroundColor;
		slotBackground = m_playerSlotBackground;
	}

	public void GetSelectedSprites(out Color backgroundColor, out Sprite slotBackground)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		backgroundColor = m_selectedBackgroundColor;
		slotBackground = m_selectedSlotBackground;
	}

	public void GetOddSprites(out Color backgroundColor, out Sprite slotBackground)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		backgroundColor = m_oddBackgroundColor;
		slotBackground = m_oddSlotBackground;
	}

	public void GetEvenSprites(out Color backgroundColor, out Sprite slotBackground)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		backgroundColor = m_evenBackgroundColor;
		slotBackground = m_evenSlotBackground;
	}

	public LeaderboardTimeTrialItemCommonParameters()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
	}
}

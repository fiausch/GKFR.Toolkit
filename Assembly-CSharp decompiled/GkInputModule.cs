using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(GkEventSystem))]
public class GkInputModule : BaseInputModule
{
	public delegate void ActionEvent(int playerId, BaseEventData eventData);

	public delegate void MoveEvent(int playerId, AxisEventData axisEventData);

	private class EventData
	{
		public BaseEventData[] Submit = new BaseEventData[4];

		public BaseEventData[] Cancel = new BaseEventData[4];

		public BaseEventData[] Secondary = new BaseEventData[4];

		public BaseEventData[] Tertiary = new BaseEventData[4];

		public BaseEventData[] Pause = new BaseEventData[4];

		public AxisEventData[] PrimaryMove = new AxisEventData[4];

		public AxisEventData[] SecondaryMove = new AxisEventData[4];
	}

	public static GkInputModule Instance;

	[Header("Rewired Actions")]
	[SerializeField]
	[Tooltip("Main horizontal axis: used to change the selected button horizontally. Generally on Left Stick X")]
	private string m_horizontalAxis = "Horizontal";

	[SerializeField]
	[Tooltip("Main vertical axis: used to change the selected button vertically. Generally on Left Stick Y")]
	private string m_verticalAxis = "Vertical";

	[SerializeField]
	[Tooltip("Secondary horizontal axis: used to change the selected tab horizontally. Generally on LB / RB")]
	private string m_horizontal2Axis = "Horizontal2";

	[SerializeField]
	[Tooltip("Validation button. Generally on A")]
	private string m_submitButton = "Submit";

	[SerializeField]
	[Tooltip("Cancel button. Generally on B")]
	private string m_cancelButton = "Cancel";

	[SerializeField]
	[Tooltip("Pause button used to pause and unpause the game. Generally on Menu")]
	private string m_pauseButton = "Pause";

	[SerializeField]
	[Tooltip("Secondary menu action. Generally on Y")]
	private string m_secondaryButton = "Secondary";

	[SerializeField]
	[Tooltip("Tertiary menu action. Generally on X")]
	private string m_tertiaryButton = "Tertiary";

	[SerializeField]
	[Tooltip("Popup menu action. Generally on X")]
	private string m_popupButton = "Popup";

	[Header("Input parameters")]
	[SerializeField]
	[Tooltip("Delay in seconds before vertical/horizontal movement starts repeating continouously when a movement direction is held.")]
	private float m_repeatDelay = 0.5f;

	[SerializeField]
	[Tooltip("Number of selection changes allowed per second when a movement button/axis is held in a direction.")]
	private float m_inputActionsPerSecond = 10f;

	private int[] m_consecutiveMoveCount = new int[4];

	private float[] m_prevActionTime = new float[4];

	private Vector2[] m_lastMoveVector = new Vector2[4];

	private EventData m_eventData = new EventData();

	public ActionEvent SubmitAction { get; set; }

	public ActionEvent CancelAction { get; set; }

	public ActionEvent SecondaryAction { get; set; }

	public ActionEvent TertiaryAction { get; set; }

	public ActionEvent PauseAction { get; set; }

	public ActionEvent PopupAction { get; set; }

	public MoveEvent PrimaryMove { get; set; }

	public MoveEvent SecondaryMove { get; set; }

	public int NbLocalPlayers { get; set; } = 1;

	public override void Process()
	{
		UpdateEventData();
		for (int i = 0; i < NbLocalPlayers; i++)
		{
			Player player = GetPlayer(i);
			ProcessUpdateEvent(player);
			ProcessPrimaryMove(player, m_horizontalAxis, m_verticalAxis);
			ProcessSecondaryMove(player, m_horizontal2Axis);
			if (player.GetButtonDown(m_submitButton))
			{
				SubmitAction(i, m_eventData.Submit[i]);
			}
			if (player.GetButtonDown(m_cancelButton))
			{
				CancelAction(i, m_eventData.Cancel[i]);
			}
			if (player.GetButtonDown(m_secondaryButton))
			{
				SecondaryAction(i, m_eventData.Secondary[i]);
			}
			if (player.GetButtonDown(m_tertiaryButton))
			{
				TertiaryAction(i, m_eventData.Tertiary[i]);
			}
			if (player.GetButtonDown(m_pauseButton))
			{
				PauseAction(i, m_eventData.Pause[i]);
			}
			if (player.GetButtonDown(m_popupButton))
			{
				PopupAction(i, m_eventData.Pause[i]);
			}
		}
	}

	public void ResetInputs()
	{
		for (int i = 0; i < 4; i++)
		{
			((AbstractEventData)m_eventData.Submit[i]).Use();
			((AbstractEventData)m_eventData.Cancel[i]).Use();
			((AbstractEventData)m_eventData.Secondary[i]).Use();
			((AbstractEventData)m_eventData.Tertiary[i]).Use();
			((AbstractEventData)m_eventData.Pause[i]).Use();
			AxisEventData obj = m_eventData.PrimaryMove[i];
			if (obj != null)
			{
				((AbstractEventData)obj).Use();
			}
			AxisEventData obj2 = m_eventData.SecondaryMove[i];
			if (obj2 != null)
			{
				((AbstractEventData)obj2).Use();
			}
		}
	}

	protected override void Awake()
	{
		((UIBehaviour)this).Awake();
		Instance = this;
	}

	protected AxisEventData GetAxisEventData(MoveDirection direction)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		float num = 0f;
		float num2 = 0f;
		switch ((int)direction)
		{
		case 2:
			num = 1f;
			break;
		case 0:
			num = -1f;
			break;
		case 1:
			num2 = 1f;
			break;
		case 3:
			num2 = -1f;
			break;
		}
		return ((BaseInputModule)this).GetAxisEventData(num, num2, 0f);
	}

	private void UpdateEventData()
	{
		for (int i = 0; i < 4; i++)
		{
			m_eventData.Submit[i] = ((BaseInputModule)this).GetBaseEventData();
			m_eventData.Cancel[i] = ((BaseInputModule)this).GetBaseEventData();
			m_eventData.Secondary[i] = ((BaseInputModule)this).GetBaseEventData();
			m_eventData.Tertiary[i] = ((BaseInputModule)this).GetBaseEventData();
			m_eventData.Pause[i] = ((BaseInputModule)this).GetBaseEventData();
		}
	}

	private Player GetPlayer(int id)
	{
		return ReInput.players.GetPlayer(id);
	}

	private void ProcessUpdateEvent(Player player)
	{
		if (!((Object)(object)GkEventSystem.Current.Selections[player.id].button == (Object)null))
		{
			BaseEventData baseEventData = ((BaseInputModule)this).GetBaseEventData();
			ExecuteEvents.Execute<IUpdateSelectedHandler>(((Component)GkEventSystem.Current.Selections[player.id].button).gameObject, baseEventData, ExecuteEvents.updateSelectedHandler);
		}
	}

	private void ProcessPrimaryMove(Player player, string horizontal, string vertical)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Invalid comparison between Unknown and I4
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I4
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		float unscaledTime = Time.unscaledTime;
		AxisEventData val = null;
		int id = player.id;
		Vector2 axis2D = player.GetAxis2D(horizontal, vertical);
		if (Mathf.Approximately(axis2D.x, 0f) && Mathf.Approximately(axis2D.y, 0f))
		{
			m_consecutiveMoveCount[id] = 0;
			return;
		}
		bool flag = Vector2.Dot(axis2D, m_lastMoveVector[id]) > 0f;
		bool flag2 = player.GetButtonDown(horizontal) || player.GetNegativeButtonDown(horizontal);
		bool flag3 = player.GetButtonDown(vertical) || player.GetNegativeButtonDown(vertical);
		bool flag4 = flag2 | flag3;
		if (flag4)
		{
			val = ((BaseInputModule)this).GetAxisEventData(axis2D.x, axis2D.y, 0.6f);
			MoveDirection moveDir = val.moveDir;
			flag4 = (((int)moveDir == 1 || (int)moveDir == 3) & flag3) || (((int)moveDir == 0 || (int)moveDir == 2) & flag2);
		}
		if (!flag4)
		{
			flag4 = ((!flag || m_consecutiveMoveCount[id] < 1) ? (unscaledTime > m_prevActionTime[id] + 1f / m_inputActionsPerSecond) : (unscaledTime > m_prevActionTime[id] + m_repeatDelay));
		}
		if (!flag4)
		{
			return;
		}
		if (val == null)
		{
			val = ((BaseInputModule)this).GetAxisEventData(axis2D.x, axis2D.y, 0.6f);
		}
		if ((int)val.moveDir != 4)
		{
			m_eventData.PrimaryMove[player.id] = val;
			PrimaryMove(player.id, val);
			if (!flag)
			{
				m_consecutiveMoveCount[id] = 0;
			}
			if (m_consecutiveMoveCount[id] == 0 || !(flag2 | flag3))
			{
				m_consecutiveMoveCount[id]++;
			}
			m_prevActionTime[id] = unscaledTime;
			m_lastMoveVector[id] = axis2D;
		}
		else
		{
			m_consecutiveMoveCount[id] = 0;
		}
	}

	private void ProcessSecondaryMove(Player player, string horizontal)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		bool negativeButtonDown = player.GetNegativeButtonDown(horizontal);
		bool buttonDown = player.GetButtonDown(horizontal);
		if ((negativeButtonDown || buttonDown) && !(negativeButtonDown & buttonDown))
		{
			MoveDirection direction = (MoveDirection)(buttonDown ? 2 : 0);
			m_eventData.SecondaryMove[player.id] = GetAxisEventData(direction);
			SecondaryMove(player.id, m_eventData.SecondaryMove[player.id]);
		}
	}
}

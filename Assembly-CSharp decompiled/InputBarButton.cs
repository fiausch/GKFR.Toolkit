using Aube;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputBarButton : MonoBehaviour
{
	[SerializeField]
	private int m_playerId;

	[Header("Texts")]
	[SerializeField]
	private TextMeshProUGUI m_keyboardTextIcnInput;

	[SerializeField]
	private TextMeshProUGUI m_textIcnInput;

	[SerializeField]
	private TextMeshProUGUI m_textInput;

	[Header("Information")]
	[SerializeField]
	private InputEnums.INPUT_ACTION m_action = InputEnums.INPUT_ACTION.MENU_BACK;

	[SerializeField]
	private string m_localizationKey = "MENU_INPUTBAR_BACK";

	private CanvasGroup m_canvasGroup;

	private Color m_defaultTextColor = Color.yellow;

	private Color m_disabledTextColor = Color.gray;

	public void ShowNormal()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_canvasGroup != (Object)null)
		{
			((Behaviour)m_canvasGroup).enabled = false;
		}
		if ((Object)(object)m_textInput != (Object)null)
		{
			((Graphic)m_textInput).color = m_defaultTextColor;
		}
	}

	public void ShowDisabled()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_canvasGroup != (Object)null)
		{
			((Behaviour)m_canvasGroup).enabled = true;
		}
		if ((Object)(object)m_textInput != (Object)null)
		{
			((Graphic)m_textInput).color = m_disabledTextColor;
		}
	}

	public void ChangeText(string localizationKey)
	{
		m_localizationKey = localizationKey;
		if ((Object)(object)m_textInput != (Object)null)
		{
			((TMP_Text)m_textInput).text = Localization.instance.Get(m_localizationKey);
		}
	}

	private void Awake()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		m_canvasGroup = ((Component)this).GetComponent<CanvasGroup>();
		if ((Object)(object)m_textInput != (Object)null)
		{
			m_defaultTextColor = ((Graphic)m_textInput).color;
		}
	}

	private void OnEnable()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		UpdateTextMeshProInputIcon();
		if ((Object)(object)m_textInput != (Object)null)
		{
			((TMP_Text)m_textInput).text = Localization.instance.Get(m_localizationKey);
		}
		ReInput.players.GetPlayer(m_playerId).controllers.AddLastActiveControllerChangedDelegate((PlayerActiveControllerChangedDelegate)OnLastActiveControllerChanged);
		ReInput.ControllerConnectedEvent += OnControllerConnectedEvent;
	}

	private void OnDisable()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		if (ReInput.isReady)
		{
			ReInput.players.GetPlayer(m_playerId).controllers.RemoveLastActiveControllerChangedDelegate((PlayerActiveControllerChangedDelegate)OnLastActiveControllerChanged);
			ReInput.ControllerConnectedEvent += OnControllerConnectedEvent;
		}
	}

	private void OnLastActiveControllerChanged(Player player, Controller controller)
	{
		if (!(controller is Mouse))
		{
			UpdateTextMeshProInputIcon();
		}
	}

	private void OnControllerConnectedEvent(ControllerStatusChangedEventArgs args)
	{
		Player player = ReInput.players.GetPlayer(m_playerId);
		OnLastActiveControllerChanged(player, args.controller);
	}

	private void UpdateTextMeshProInputIcon()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		string textMeshProSprite = Aube.Singleton<ControllerGlyph>.Instance.GetTextMeshProSprite(m_action, m_playerId, out var type);
		if (!string.IsNullOrWhiteSpace(textMeshProSprite))
		{
			if ((int)type == 2)
			{
				((Component)m_textIcnInput).gameObject.SetActive(true);
				((Component)((TMP_Text)m_keyboardTextIcnInput).transform.parent).gameObject.SetActive(false);
				((TMP_Text)m_textIcnInput).text = textMeshProSprite;
			}
			else if ((int)type == 0)
			{
				((Component)m_textIcnInput).gameObject.SetActive(false);
				((Component)((TMP_Text)m_keyboardTextIcnInput).transform.parent).gameObject.SetActive(true);
				((TMP_Text)m_keyboardTextIcnInput).text = textMeshProSprite;
			}
		}
	}

	public InputBarButton()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
	}
}

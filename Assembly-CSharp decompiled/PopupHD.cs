using System;
using Aube;
using Aube.Relays;
using TMPro;
using UnityEngine;

public class PopupHD : MonoBehaviour, IComparable<PopupHD>
{
	public enum POPUP_TYPE
	{
		LOADING,
		CANCELABLE_LOADING,
		INFORMATION,
		WARNING,
		ERROR,
		YES_NO_QUESTION,
		WARNING_NO_INPUT,
		TIMER_AUTOCLOSE,
		NEWS_LOCK_VALIDATE,
		HACK_RANKING
	}

	public enum CLOSE_REASON
	{
		EVENT,
		VALIDATE,
		CANCEL,
		TIMER,
		OTHER1,
		OTHER2
	}

	public enum POPUP_PRIORITY
	{
		NORMAL,
		NETWORK,
		CONTROLLER
	}

	private enum INPUT_TYPE
	{
		VALIDATE,
		CANCEL,
		FAKE_VALIDATE
	}

	[Serializable]
	private class InputArray : EnumArray<INPUT_TYPE, GameObject>
	{
	}

	[SerializeField]
	private TextMeshProUGUI m_textTitle;

	[SerializeField]
	private TextMeshProUGUI m_validateButtonText;

	[SerializeField]
	private InputBarButton m_validateInputBarButton;

	[SerializeField]
	private InputArray m_inputs;

	[Header("Popup type")]
	[SerializeField]
	private TextMeshProUGUI m_textContent;

	[SerializeField]
	private GameObject m_loadingContent;

	[SerializeField]
	private GameObject m_errorContent;

	[SerializeField]
	private TextMeshProUGUI m_errorTextContent;

	[Header("Anim")]
	[SerializeField]
	private PopupHDAnim m_popupAnim;

	[Header("RankingTableHack")]
	[SerializeField]
	private GameObject m_RankingScorePage1Root;

	[SerializeField]
	private GameObject m_RankingScorePage2Root;

	[SerializeField]
	private GameObject m_RankingScorePage3Root;

	[SerializeField]
	private TextMeshProUGUI[] m_RankingScoreTableTextContentPage1;

	[SerializeField]
	private TextMeshProUGUI[] m_RankingScoreTableTextContentPage2;

	[SerializeField]
	private TextMeshProUGUI[] m_RankingScoreTableTextContentPage3;

	private Canvas m_canvas;

	private POPUP_TYPE m_type;

	private string initialValidateBtnTextContent;

	private Relay m_closeEvent;

	private Action<PopupHD> m_managerCloseCallback;

	private bool m_animInFinished;

	private float m_timer;

	private Relay<CLOSE_REASON> m_onClose { get; set; } = new Relay<CLOSE_REASON>();

	public void Open(string content, POPUP_TYPE type, Relay closeEvent, Action<CLOSE_REASON> closeCallback, float additionalData, string popupTitleLocKey)
	{
		m_animInFinished = false;
		if (!((Behaviour)m_textContent).enabled)
		{
			((Component)m_textContent).gameObject.SetActive(true);
		}
		ApplyPopupType(type, content, additionalData, popupTitleLocKey);
		((TMP_Text)m_textContent).text = content;
		((TMP_Text)m_errorTextContent).text = content;
		m_closeEvent = closeEvent;
		m_closeEvent?.AddOnce(CloseEvent);
		if (closeCallback != null)
		{
			m_onClose.AddOnce(closeCallback);
		}
		((Component)this).gameObject.SetActive(true);
		if (type == POPUP_TYPE.HACK_RANKING)
		{
			SetHackyRankingScoreTableState(b: true, (int)additionalData);
		}
	}

	public void SetCanvasData(Camera cam, int sortingOrder)
	{
		m_canvas.worldCamera = cam;
		m_canvas.planeDistance = 0f;
		m_canvas.sortingOrder = sortingOrder;
	}

	public void AddManagerCallback(Action<PopupHD> closeCallback)
	{
		m_managerCloseCallback = closeCallback;
	}

	public void OnFinishInAnim()
	{
		m_animInFinished = true;
	}

	public void OnFinishOutAnim()
	{
		m_managerCloseCallback(this);
	}

	public void OnSubmitAction()
	{
		if (IsInputTypeActive(INPUT_TYPE.VALIDATE) && !IsInputTypeActive(INPUT_TYPE.FAKE_VALIDATE) && (m_type != POPUP_TYPE.NEWS_LOCK_VALIDATE || IsWaitTimeOver()))
		{
			Close(CLOSE_REASON.VALIDATE);
		}
	}

	public void OnCancelAction()
	{
		if (IsInputTypeActive(INPUT_TYPE.CANCEL))
		{
			Close(CLOSE_REASON.CANCEL);
		}
	}

	public int CompareTo(PopupHD other)
	{
		return m_canvas.sortingOrder.CompareTo(other.m_canvas.sortingOrder);
	}

	public void SetHackyRankingScoreTableState(bool b, int pageToActivate)
	{
		switch (pageToActivate)
		{
		case 0:
			m_RankingScorePage1Root.gameObject.SetActive(b);
			m_RankingScorePage2Root.gameObject.SetActive(!b);
			m_RankingScorePage3Root.gameObject.SetActive(!b);
			break;
		case 1:
			m_RankingScorePage1Root.gameObject.SetActive(!b);
			m_RankingScorePage2Root.gameObject.SetActive(b);
			m_RankingScorePage3Root.gameObject.SetActive(!b);
			break;
		case 2:
			m_RankingScorePage1Root.gameObject.SetActive(!b);
			m_RankingScorePage2Root.gameObject.SetActive(!b);
			m_RankingScorePage3Root.gameObject.SetActive(b);
			break;
		default:
			m_RankingScorePage1Root.gameObject.SetActive(false);
			m_RankingScorePage2Root.gameObject.SetActive(false);
			m_RankingScorePage3Root.gameObject.SetActive(false);
			break;
		}
	}

	private void Awake()
	{
		m_canvas = ((Component)this).GetComponent<Canvas>();
	}

	private void Update()
	{
		switch (m_type)
		{
		case POPUP_TYPE.TIMER_AUTOCLOSE:
			m_timer -= Time.deltaTime;
			if (m_timer <= 0f)
			{
				Close(CLOSE_REASON.TIMER);
			}
			else
			{
				((TMP_Text)m_textContent).text = m_timer.ToString("0.00");
			}
			break;
		case POPUP_TYPE.NEWS_LOCK_VALIDATE:
			m_timer -= Time.deltaTime;
			if (m_timer <= 1f)
			{
				((TMP_Text)m_validateButtonText).text = initialValidateBtnTextContent;
				m_validateInputBarButton.ShowNormal();
			}
			else
			{
				((TMP_Text)m_validateButtonText).text = initialValidateBtnTextContent + " (" + m_timer.ToString("0") + ")";
			}
			break;
		}
	}

	private void CloseEvent()
	{
		Close(CLOSE_REASON.EVENT);
	}

	private void Close(CLOSE_REASON reason)
	{
		if (m_animInFinished)
		{
			m_popupAnim.PlayOutAnim();
		}
		else
		{
			OnFinishOutAnim();
		}
		m_closeEvent?.RemoveOnce(CloseEvent);
		m_onClose.Dispatch(reason);
	}

	private void ApplyPopupType(POPUP_TYPE type, string content, float additionalData, string popupTitleLocKey)
	{
		DeactivateAllContents();
		DeactivateAllInputTypes();
		m_type = type;
		switch (m_type)
		{
		case POPUP_TYPE.LOADING:
			((TMP_Text)m_textTitle).text = Localization.instance.Get((popupTitleLocKey != null) ? popupTitleLocKey : "POPUP_LOADING");
			m_loadingContent.SetActive(true);
			break;
		case POPUP_TYPE.CANCELABLE_LOADING:
			((TMP_Text)m_textTitle).text = Localization.instance.Get((popupTitleLocKey != null) ? popupTitleLocKey : "POPUP_CANCELABLE_LOADING");
			m_loadingContent.SetActive(true);
			ActivateInputType(INPUT_TYPE.CANCEL);
			break;
		case POPUP_TYPE.INFORMATION:
			((TMP_Text)m_textTitle).text = Localization.instance.Get((popupTitleLocKey != null) ? popupTitleLocKey : "POPUP_INFORMATION");
			((Component)m_textContent).gameObject.SetActive(true);
			ActivateInputType(INPUT_TYPE.VALIDATE);
			break;
		case POPUP_TYPE.WARNING:
			((TMP_Text)m_textTitle).text = Localization.instance.Get((popupTitleLocKey != null) ? popupTitleLocKey : "POPUP_WARNING");
			((Component)m_textContent).gameObject.SetActive(true);
			ActivateInputType(INPUT_TYPE.VALIDATE);
			break;
		case POPUP_TYPE.ERROR:
			((TMP_Text)m_textTitle).text = Localization.instance.Get((popupTitleLocKey != null) ? popupTitleLocKey : "POPUP_ERROR");
			m_errorContent.SetActive(true);
			ActivateInputType(INPUT_TYPE.VALIDATE);
			break;
		case POPUP_TYPE.YES_NO_QUESTION:
			((TMP_Text)m_textTitle).text = Localization.instance.Get((popupTitleLocKey != null) ? popupTitleLocKey : "POPUP_YES_NO_QUESTION");
			((Component)m_textContent).gameObject.SetActive(true);
			ActivateInputType(INPUT_TYPE.VALIDATE);
			ActivateInputType(INPUT_TYPE.CANCEL);
			break;
		case POPUP_TYPE.WARNING_NO_INPUT:
			((TMP_Text)m_textTitle).text = Localization.instance.Get((popupTitleLocKey != null) ? popupTitleLocKey : "POPUP_WARNING");
			((Component)m_textContent).gameObject.SetActive(true);
			ActivateInputType(INPUT_TYPE.FAKE_VALIDATE);
			break;
		case POPUP_TYPE.TIMER_AUTOCLOSE:
			((TMP_Text)m_textTitle).text = Localization.instance.Get((popupTitleLocKey != null) ? popupTitleLocKey : "POPUP_TIMER");
			((Component)m_textContent).gameObject.SetActive(true);
			ActivateInputType(INPUT_TYPE.CANCEL);
			m_timer = additionalData;
			break;
		case POPUP_TYPE.NEWS_LOCK_VALIDATE:
			((TMP_Text)m_textTitle).text = Localization.instance.Get((popupTitleLocKey != null) ? popupTitleLocKey : "POPUP_NEWS_TITLE");
			((Component)m_textContent).gameObject.SetActive(true);
			ActivateInputType(INPUT_TYPE.VALIDATE);
			m_validateInputBarButton.ShowDisabled();
			m_timer = additionalData;
			initialValidateBtnTextContent = ((TMP_Text)m_validateButtonText).text;
			break;
		case POPUP_TYPE.HACK_RANKING:
			switch ((int)additionalData)
			{
			case 0:
				if (m_RankingScoreTableTextContentPage3.Length < 5)
				{
					Log.Error("Missing localisation for HD_PopUp::m_RankingScoreTableTextContentPage1");
					break;
				}
				((TMP_Text)m_textTitle).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE1_TITLE");
				((TMP_Text)m_RankingScoreTableTextContentPage1[0]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE1_LINE1");
				((TMP_Text)m_RankingScoreTableTextContentPage1[1]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE1_LINE2");
				((TMP_Text)m_RankingScoreTableTextContentPage1[2]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE1_POSITION");
				((TMP_Text)m_RankingScoreTableTextContentPage1[3]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE1_POINTS");
				((TMP_Text)m_RankingScoreTableTextContentPage1[4]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE1_LINE3");
				break;
			case 1:
				if (m_RankingScoreTableTextContentPage3.Length < 8)
				{
					Log.Error("Missing localisation for HD_PopUp::m_RankingScoreTableTextContentPage2");
					break;
				}
				((TMP_Text)m_textTitle).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE2_TITLE");
				((TMP_Text)m_RankingScoreTableTextContentPage2[0]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE2_LINE1");
				((TMP_Text)m_RankingScoreTableTextContentPage2[1]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE2_LINE2");
				((TMP_Text)m_RankingScoreTableTextContentPage2[2]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE2_LINE3");
				((TMP_Text)m_RankingScoreTableTextContentPage2[3]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE2_LINE4");
				((TMP_Text)m_RankingScoreTableTextContentPage2[4]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE2_LINE5");
				((TMP_Text)m_RankingScoreTableTextContentPage2[5]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE2_LINE6");
				((TMP_Text)m_RankingScoreTableTextContentPage2[6]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE2_LINE7");
				((TMP_Text)m_RankingScoreTableTextContentPage2[7]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE2_LINE8");
				break;
			case 2:
			{
				if (m_RankingScoreTableTextContentPage3.Length < 9)
				{
					Log.Error("Missing localisation for HD_PopUp::m_RankingScoreTableTextContentPage3");
					break;
				}
				((TMP_Text)m_textTitle).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_TITLE");
				((TMP_Text)m_RankingScoreTableTextContentPage3[0]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE1");
				((TMP_Text)m_RankingScoreTableTextContentPage3[1]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE2_PART1");
				((TMP_Text)m_RankingScoreTableTextContentPage3[2]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE2_PART2");
				string text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE2_PART3");
				((TMP_Text)m_RankingScoreTableTextContentPage3[3]).text = ((text == "POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE2_PART3") ? "" : text);
				((TMP_Text)m_RankingScoreTableTextContentPage3[4]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE3");
				((TMP_Text)m_RankingScoreTableTextContentPage3[5]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE4");
				((TMP_Text)m_RankingScoreTableTextContentPage3[6]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE5");
				((TMP_Text)m_RankingScoreTableTextContentPage3[7]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE6");
				((TMP_Text)m_RankingScoreTableTextContentPage3[8]).text = Localization.instance.Get("POPUP_TUTO_RANKING_ONLINE_CONTENT_PAGE3_LINE7");
				break;
			}
			}
			ActivateInputType(INPUT_TYPE.VALIDATE);
			break;
		}
		if (!string.IsNullOrEmpty(content) && ((!((Component)m_textContent).gameObject.activeSelf && !m_errorContent.gameObject.activeSelf) || type == POPUP_TYPE.TIMER_AUTOCLOSE))
		{
			((TMP_Text)m_textTitle).text = content;
		}
	}

	private void DeactivateAllContents()
	{
		((Component)m_textContent).gameObject.SetActive(false);
		m_loadingContent.SetActive(false);
		m_errorContent.SetActive(false);
		m_RankingScorePage1Root.gameObject.SetActive(false);
		m_RankingScorePage2Root.gameObject.SetActive(false);
		m_RankingScorePage3Root.gameObject.SetActive(false);
	}

	private void DeactivateAllInputTypes()
	{
		for (int i = 0; i < m_inputs.RawArray.Length; i++)
		{
			m_inputs.RawArray[i].SetActive(false);
		}
	}

	private void ActivateInputType(INPUT_TYPE type)
	{
		m_inputs[(int)type].SetActive(true);
	}

	private bool IsInputTypeActive(INPUT_TYPE type)
	{
		return m_inputs[(int)type].activeSelf;
	}

	private bool IsWaitTimeOver()
	{
		return m_timer <= 0f;
	}
}

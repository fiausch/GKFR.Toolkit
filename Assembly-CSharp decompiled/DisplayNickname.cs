using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DisplayNickname : MonoBehaviour
{
	[SerializeField]
	private GameObject m_rootImage;

	[SerializeField]
	private TextMeshProUGUI m_nickNameLabel;

	[SerializeField]
	private TMP_InputField m_nickNameInputField;

	[SerializeField]
	private GameObject[] m_computerSpecificDisplay;

	private Selectable m_oldSelection;

	private bool m_changingNickName;

	private void Awake()
	{
		HideComputerSpecificDisplay();
	}

	private void HideComputerSpecificDisplay()
	{
		for (int i = 0; i < m_computerSpecificDisplay.Length; i++)
		{
			m_computerSpecificDisplay[i].SetActive(false);
		}
	}

	private void OnEnable()
	{
		GkInputModule instance = GkInputModule.Instance;
		instance.SecondaryAction = (GkInputModule.ActionEvent)Delegate.Combine(instance.SecondaryAction, new GkInputModule.ActionEvent(OnSecondary));
		((TMP_Text)m_nickNameLabel).text = Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.Nickname;
		m_nickNameInputField.text = ((TMP_Text)m_nickNameLabel).text;
		m_rootImage.SetActive(!string.IsNullOrWhiteSpace(((TMP_Text)m_nickNameLabel).text));
	}

	private void OnDisable()
	{
		GkInputModule instance = GkInputModule.Instance;
		instance.SecondaryAction = (GkInputModule.ActionEvent)Delegate.Remove(instance.SecondaryAction, new GkInputModule.ActionEvent(OnSecondary));
	}

	private void OnSecondary(int playerId, BaseEventData eventData)
	{
		_ = MenuManager.CurrentPage;
		_ = 10;
	}

	private void OnFinishEditingName(int playerId, BaseEventData eventData)
	{
		if (playerId == 0)
		{
			SubmitNickNameInputField();
		}
	}

	private void SubmitNickNameInputField()
	{
		if (!m_changingNickName || m_nickNameInputField.text == "")
		{
			if (m_nickNameInputField.text == "")
			{
				GkEventSystem.Current.SelectButton((Selectable)(object)m_nickNameInputField);
			}
			return;
		}
		GkInputModule instance = GkInputModule.Instance;
		instance.CancelAction = (GkInputModule.ActionEvent)Delegate.Remove(instance.CancelAction, new GkInputModule.ActionEvent(OnFinishEditingName));
		GkInputModule instance2 = GkInputModule.Instance;
		instance2.SubmitAction = (GkInputModule.ActionEvent)Delegate.Remove(instance2.SubmitAction, new GkInputModule.ActionEvent(OnFinishEditingName));
		GkEventSystem.Current.LockAllMoveInputs(lockState: false);
		string text = m_nickNameInputField.text;
		Singleton<GameConfigurator>.Instance.GetPlayerConfig().PlayerHandle.SetNickName(text);
		Singleton<GameSaveManager>.Instance.SetPseudo(text, save: true);
		((TMP_Text)m_nickNameLabel).text = text;
		((Component)m_nickNameLabel).gameObject.SetActive(true);
		((Component)m_nickNameInputField).gameObject.SetActive(false);
		GkEventSystem.Current.SelectButton(m_oldSelection);
		m_changingNickName = false;
	}
}

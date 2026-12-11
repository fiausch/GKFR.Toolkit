using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Aube;

public class UICredits : UIPageBase
{
	[Serializable]
	private class IdentifierParameters
	{
		private GameObject[] m_instances;

		private bool[] m_instanceUsed;

		[SerializeField]
		private int m_poolLength;

		[SerializeField]
		private GameObject m_prefab;

		[SerializeField]
		private float m_spaceAfter;

		[SerializeField]
		private float m_spaceBefore;

		public float SpaceAfter => m_spaceAfter;

		public float SpaceBefore => m_spaceBefore;

		public GameObject AcquireInstance()
		{
			GameObject val = null;
			int num = 0;
			while (num < m_instances.Length && (Object)(object)val == (Object)null)
			{
				if (!m_instanceUsed[num])
				{
					val = m_instances[num];
					m_instanceUsed[num] = true;
				}
				else
				{
					num++;
				}
			}
			if ((Object)(object)val == (Object)null)
			{
				if (m_instances.Length != 0)
				{
					Log.WarningPerf("Credits : a pool of " + m_instances.Length + " is not enough.");
				}
				val = Object.Instantiate<GameObject>(m_prefab);
			}
			val.SetActive(true);
			return val;
		}

		public void InitializePool(Transform a_parent)
		{
			m_instances = new GameObject[Mathf.Max(0, m_poolLength)];
			for (int i = 0; i < m_instances.Length; i++)
			{
				m_instances[i] = Object.Instantiate<GameObject>(m_prefab);
				m_instances[i].transform.SetParent(a_parent);
				m_instances[i].SetActive(false);
			}
			m_instanceUsed = new bool[m_instances.Length];
			m_instanceUsed.Populate(a_value: false);
		}

		public void ReleaseInstance(GameObject a_instance)
		{
			int num = Array.IndexOf(m_instances, a_instance);
			if (num >= 0 && num < m_instances.Length)
			{
				m_instanceUsed[num] = false;
				m_instances[num].SetActive(false);
			}
			else
			{
				Object.Destroy((Object)(object)a_instance);
			}
		}
	}

	[SerializeField]
	private float m_acceleration;

	[SerializeField]
	private GameObject m_beginPlaceholder;

	[SerializeField]
	private TextAsset m_creditsFile;

	[SerializeField]
	private KeyCode m_decreaseSpeedKey;

	[SerializeField]
	private IdentifierParameters m_default;

	[SerializeField]
	private bool m_enableSpeedChange;

	[SerializeField]
	private KeyCode m_endCreditsKey;

	[SerializeField]
	private GameObject m_endPlaceHolder;

	[SerializeField]
	private string[] m_identifiers;

	[SerializeField]
	private IdentifierParameters[] m_idParameters;

	[SerializeField]
	private KeyCode m_increaseSpeedKey;

	private GameObject m_nextElement;

	private IdentifierParameters m_nextElementParameters;

	[SerializeField]
	private UnityEvent[] m_onEndCreditsEvents;

	private StringReader m_reader;

	private float m_spaceAfterLastElement;

	[SerializeField]
	private float m_speed;

	[SerializeField]
	private Vector2 m_speedBounds;

	private List<KeyValuePair<int, GameObject>> m_updatableElements;

	protected override void Awake()
	{
		base.Awake();
		if ((Object)(object)m_creditsFile != (Object)null)
		{
			m_updatableElements = new List<KeyValuePair<int, GameObject>>();
			m_spaceAfterLastElement = 0f;
			m_nextElement = null;
			m_nextElementParameters = null;
			m_default.InitializePool(((Component)this).transform);
			IdentifierParameters[] idParameters = m_idParameters;
			for (int i = 0; i < idParameters.Length; i++)
			{
				idParameters[i].InitializePool(((Component)this).transform);
			}
			if (m_enableSpeedChange)
			{
				m_speedBounds.y = Mathf.Max(m_speedBounds.x, m_speedBounds.y);
				m_speed = Mathf.Clamp(m_speed, m_speedBounds.x, m_speedBounds.y);
				m_acceleration = Mathf.Abs(m_acceleration);
			}
		}
		else
		{
			Log.Error("There is no credits file set in " + ((Object)this).name);
			((Behaviour)this).enabled = false;
		}
	}

	protected void OnDisable()
	{
		while (m_updatableElements.Count > 0)
		{
			int key = m_updatableElements[0].Key;
			GameObject value = m_updatableElements[0].Value;
			m_updatableElements.RemoveAt(0);
			((key >= 0) ? m_idParameters[key] : m_default).ReleaseInstance(value);
		}
		m_nextElement = null;
		m_nextElementParameters = null;
		m_reader.Close();
	}

	protected void OnEnable()
	{
		m_reader = new StringReader(m_creditsFile.text);
		PrepareNextLabel();
	}

	protected override void Update()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		base.Update();
		if (Input.GetKeyDown(m_endCreditsKey))
		{
			NotifyOnEndCredits();
			return;
		}
		if (m_enableSpeedChange)
		{
			if (Input.GetKey(m_increaseSpeedKey))
			{
				m_speed += m_acceleration * Time.deltaTime;
			}
			if (Input.GetKey(m_decreaseSpeedKey))
			{
				m_speed -= m_acceleration * Time.deltaTime;
			}
			m_speed = Mathf.Clamp(m_speed, m_speedBounds.x, m_speedBounds.y);
		}
		foreach (KeyValuePair<int, GameObject> updatableElement in m_updatableElements)
		{
			updatableElement.Value.transform.position = Vector3.MoveTowards(updatableElement.Value.transform.position, m_endPlaceHolder.transform.position, m_speed * Time.deltaTime);
		}
		while (m_updatableElements.Count > 0 && m_updatableElements[0].Value.transform.position == m_endPlaceHolder.transform.position)
		{
			int key = m_updatableElements[0].Key;
			GameObject value = m_updatableElements[0].Value;
			m_updatableElements.RemoveAt(0);
			((key >= 0) ? m_idParameters[key] : m_default).ReleaseInstance(value);
		}
		bool flag = m_updatableElements.Count == 0;
		if (m_updatableElements.Count > 0 && (Object)(object)m_nextElement != (Object)null && Vector3.Magnitude(GetAnchoredPosition(m_updatableElements[m_updatableElements.Count - 1].Value) - GetAnchoredPosition(m_beginPlaceholder)) >= m_spaceAfterLastElement + GetHalfHeight(m_nextElement) + m_nextElementParameters.SpaceBefore)
		{
			flag = true;
		}
		if (flag && (Object)(object)m_nextElement != (Object)null)
		{
			m_updatableElements.Add(new KeyValuePair<int, GameObject>(Array.IndexOf(m_idParameters, m_nextElementParameters), m_nextElement));
			m_spaceAfterLastElement = GetHalfHeight(m_nextElement) + m_nextElementParameters.SpaceAfter;
			m_nextElement = null;
			m_nextElementParameters = null;
			PrepareNextLabel();
		}
		else if (m_updatableElements.Count == 0 && (Object)(object)m_nextElement == (Object)null)
		{
			NotifyOnEndCredits();
		}
	}

	private Vector3 GetAnchoredPosition(GameObject go)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return go.GetComponent<RectTransform>().anchoredPosition3D;
	}

	private float GetHalfHeight(GameObject go)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = go.GetComponent<RectTransform>().rect;
		return rect.height * 0.5f;
	}

	private void NotifyOnEndCredits()
	{
		UnityEvent[] onEndCreditsEvents = m_onEndCreditsEvents;
		for (int i = 0; i < onEndCreditsEvents.Length; i++)
		{
			onEndCreditsEvents[i].Invoke();
		}
	}

	private void PrepareNextLabel()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		string text = m_reader.ReadLine();
		if (text == null)
		{
			return;
		}
		int num = 0;
		bool flag = false;
		while (!flag && num < m_identifiers.Length)
		{
			if (text.StartsWith(m_identifiers[num]))
			{
				flag = true;
			}
			else
			{
				num++;
			}
		}
		IdentifierParameters identifierParameters = (flag ? m_idParameters[num] : m_default);
		string text2 = (flag ? m_identifiers[num] : "");
		string text3 = text.Substring(text2.Length);
		GameObject val = identifierParameters.AcquireInstance();
		val.transform.SetParent(m_beginPlaceholder.transform.parent);
		val.transform.localPosition = m_beginPlaceholder.transform.localPosition;
		val.transform.localRotation = m_beginPlaceholder.transform.localRotation;
		val.transform.localScale = m_beginPlaceholder.transform.localScale;
		Text component = val.GetComponent<Text>();
		if (Object.op_Implicit((Object)(object)component))
		{
			component.text = text3;
		}
		m_nextElement = val;
		m_nextElementParameters = identifierParameters;
	}
}

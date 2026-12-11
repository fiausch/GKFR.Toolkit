using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuHDCredits : AbstractMenuHD
{
	private const string HEADER1_TAG = "[TI1]";

	private const string HEADER2_TAG = "[TI2]";

	private const string NORMAL_TAG = "[ITM]";

	[SerializeField]
	private TextAsset m_creditsFile;

	[SerializeField]
	private Transform m_creditsRoot;

	[Header("Line prefabs")]
	[SerializeField]
	private TextMeshProUGUI m_header1Prefab;

	[SerializeField]
	private TextMeshProUGUI m_header2Prefab;

	[SerializeField]
	private TextMeshProUGUI m_normalPrefab;

	[SerializeField]
	private GameObject m_space;

	[SerializeField]
	private Canvas m_canvas;

	[SerializeField]
	private LayoutGroup m_verticalLayoutGroup;

	[Header("Easter egg")]
	[SerializeField]
	[EditorUnit("secs")]
	private float m_delayBeforeOdiefying = 1000f;

	[SerializeField]
	private Image m_odieImage;

	private List<string> m_lines;

	private List<MonoBehaviour> m_instantiatedLines;

	private string lastTag = "";

	private float m_timeElapsed;

	private bool m_odiefyingCredits;

	public override void Init(int playerId, Camera cam)
	{
		base.Init(playerId, cam);
		m_lines = new List<string>(m_creditsFile.text.Split(new char[1] { '\n' }));
		m_instantiatedLines = new List<MonoBehaviour>(m_lines.Capacity);
		for (int i = 0; i < m_lines.Count; i++)
		{
			string tag = m_lines[i].Substring(0, 5);
			string text = m_lines[i].Substring(5);
			AddSpace(tag);
			TextMeshProUGUI val = Object.Instantiate<TextMeshProUGUI>(GetPrefabToUse(tag), m_creditsRoot);
			((TMP_Text)val).text = text;
			m_instantiatedLines.Add((MonoBehaviour)(object)val);
		}
	}

	public override void Enter(bool useLastSelection)
	{
		base.Enter(useLastSelection);
		m_timeElapsed = 0f;
	}

	public override void OnCancelAction()
	{
		AskPreviousMenu(this);
	}

	private void AddSpace(string tag)
	{
		if (lastTag != tag && (tag == "[TI1]" || tag == "[TI2]"))
		{
			m_instantiatedLines.Add((MonoBehaviour)(object)Object.Instantiate<GameObject>(m_space, m_creditsRoot).GetComponent<Image>());
		}
		lastTag = tag;
	}

	private TextMeshProUGUI GetPrefabToUse(string tag)
	{
		if (tag == "[TI1]")
		{
			return m_header1Prefab;
		}
		if (tag == "[TI2]")
		{
			return m_header2Prefab;
		}
		return m_normalPrefab;
	}

	private void Start()
	{
		((MonoBehaviour)this).StartCoroutine(DisableLayoutForPerformance());
	}

	private void Update()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		RectTransform component = ((Component)((Component)m_instantiatedLines[0]).transform.parent).GetComponent<RectTransform>();
		float num = ((Component)m_canvas).GetComponent<RectTransform>().sizeDelta.y * 1.1f;
		float num2 = 0f - (1f - component.pivot.y) * component.sizeDelta.y;
		float num3 = 0f - num + num2;
		for (int i = 0; i < m_instantiatedLines.Count; i++)
		{
			float y = ((Component)m_instantiatedLines[i]).GetComponent<RectTransform>().anchoredPosition.y;
			((Behaviour)m_instantiatedLines[i]).enabled = y > num3 && y < num2;
		}
		m_timeElapsed += Time.deltaTime;
		if (m_timeElapsed > m_delayBeforeOdiefying && !m_odiefyingCredits)
		{
			OdifyCredits();
		}
	}

	private IEnumerator DisableLayoutForPerformance()
	{
		yield return null;
		((Behaviour)m_verticalLayoutGroup).enabled = false;
	}

	private void OdifyCredits()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		m_odiefyingCredits = true;
		Image odieImage = m_odieImage;
		if (odieImage != null)
		{
			((Component)odieImage).gameObject.SetActive(true);
		}
		Color white = Color.white;
		for (int i = 0; i < m_instantiatedLines.Count; i++)
		{
			MonoBehaviour val = m_instantiatedLines[i];
			TextMeshProUGUI val2 = (TextMeshProUGUI)(object)((val is TextMeshProUGUI) ? val : null);
			if ((Object)(object)val2 != (Object)null && ((Graphic)val2).color == white)
			{
				((TMP_Text)val2).text = "Odie";
			}
		}
	}
}

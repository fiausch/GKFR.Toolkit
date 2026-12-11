using System.Collections.Generic;
using UnityEngine;

public class CreditsScrollingPanel : MonoBehaviour
{
	public Color _colorTI1 = Color.white;

	public Color _colorTI2 = Color.white;

	public Color _colorITM = Color.white;

	public GameObject CreditsPanel;

	public GameObject CreditsFont;

	public float ScrollingSpeed = 5f;

	public TextAsset CreditsFile;

	public int ItemCount = 10;

	public AbstractMenu CreditsMenu;

	public EMenus BackMenu = EMenus.MENU_WELCOME;

	private float _startingOffset = -200f;

	private float _endOffset = 200f;

	private ByteReader Reader;

	private List<CreditsScrollingLabel> ScrollingLabels = new List<CreditsScrollingLabel>();

	private Dictionary<string, CreditsItemDesc> CreditsItemDataBase;

	private UISprite m_pAnimSprite;

	private int m_iEndedLabels;

	public void Awake()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)CreditsMenu))
		{
			CreditsMenu = GameObject.Find("MENU_CREDITS").GetComponent<AbstractMenu>();
		}
		CreditsItemDataBase = new Dictionary<string, CreditsItemDesc>
		{
			{
				"[TI1]",
				new CreditsItemDesc
				{
					FontName = "Chinacat",
					FontSize = 64f,
					Offset = 145f,
					FontColor = _colorTI1
				}
			},
			{
				"[TI2]",
				new CreditsItemDesc
				{
					FontName = "Chinacat",
					FontSize = 64f,
					Offset = 100f,
					FontColor = _colorTI2
				}
			},
			{
				"[ITM]",
				new CreditsItemDesc
				{
					FontName = "Chinacat",
					FontSize = 56f,
					Offset = 55f,
					FontColor = _colorITM
				}
			}
		};
		_endOffset = CreditsPanel.transform.localScale.y / 2f + 50f;
		_startingOffset = 0f - _endOffset;
		GameObject val = null;
		for (int i = 0; i < ItemCount; i++)
		{
			val = new GameObject();
			val.AddComponent<UILabel>();
			val.GetComponent<UILabel>().text = "Bob";
			val.transform.parent = ((Component)this).transform.GetChild(0);
			val.transform.localPosition = new Vector3(465.5f, _startingOffset - (float)i * 45f, -72f);
			val.transform.localScale = new Vector3(64f, 64f, 1f);
			val.AddComponent<CreditsScrollingLabel>();
			val.GetComponent<CreditsScrollingLabel>().Speed = ScrollingSpeed;
			val.GetComponent<CreditsScrollingLabel>().EndOffset = _endOffset;
			val.GetComponent<CreditsScrollingLabel>().OnLabelEnd += ScrollingLabelEndHandler;
			ScrollingLabels.Add(val.GetComponent<CreditsScrollingLabel>());
		}
		GameObject val2 = GameObject.Find("PanelAnimation");
		if ((Object)(object)val2 != (Object)null)
		{
			m_pAnimSprite = val2.GetComponentInChildren<UISprite>();
		}
	}

	public void OnEnable()
	{
		Reset();
		Load();
	}

	private void Load()
	{
		if (Object.op_Implicit((Object)(object)CreditsFile))
		{
			Reader = new ByteReader(CreditsFile);
			for (int i = 0; i < ScrollingLabels.Count; i++)
			{
				UpdateLabel(ScrollingLabels[i]);
			}
		}
	}

	private void UpdateLabelsSpeed()
	{
		if (ScrollingLabels != null)
		{
			for (int i = 0; i < ScrollingLabels.Count; i++)
			{
				ScrollingLabels[i].Speed = ScrollingSpeed;
			}
		}
	}

	private void ScrollingLabelEndHandler(CreditsScrollingLabel Label)
	{
		m_iEndedLabels++;
		if (m_iEndedLabels == ScrollingLabels.Count)
		{
			Reset();
			CreditsMenu.ActSwapMenu(BackMenu);
		}
	}

	private void UpdateLabel(CreditsScrollingLabel Label)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		CreditsScrollingLabel creditsScrollingLabel = FindPreviousLabel(Label);
		float num = _startingOffset;
		if ((Object)(object)creditsScrollingLabel != (Object)null)
		{
			num = ((Component)FindPreviousLabel(Label)).gameObject.transform.localPosition.y;
		}
		text = Reader.ReadLine();
		while (text == null)
		{
			Reader = new ByteReader(CreditsFile);
			text = Reader.ReadLine();
			num -= 450f;
		}
		string key = text.Substring(0, 5);
		if (CreditsItemDataBase.ContainsKey(key))
		{
			num -= CreditsItemDataBase[key].Offset;
			((Component)Label).transform.localPosition = new Vector3(465.5f, num, -72f);
			Label.SetItem(text.Substring(5), CreditsItemDataBase[key], CreditsFont);
		}
	}

	private CreditsScrollingLabel FindPreviousLabel(CreditsScrollingLabel Label)
	{
		int num = -1;
		for (int i = 0; i < ScrollingLabels.Count; i++)
		{
			if ((Object)(object)ScrollingLabels[i] == (Object)(object)Label)
			{
				num = i;
				break;
			}
		}
		int num2 = num - 1;
		if (num2 < 0)
		{
			num2 = ScrollingLabels.Count - 1;
		}
		if (ScrollingLabels[num2].Updating)
		{
			return ScrollingLabels[num2];
		}
		return null;
	}

	public void Reset()
	{
		m_iEndedLabels = 0;
		for (int i = 0; i < ScrollingLabels.Count; i++)
		{
			ScrollingLabels[i].Reset();
		}
	}

	public void OnDestroy()
	{
		Resources.UnloadAsset((Object)(object)m_pAnimSprite.atlas.spriteMaterial.mainTexture);
	}

	public CreditsScrollingPanel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}

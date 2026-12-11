using UnityEngine;

public class CreditsScrollingLabel : MonoBehaviour
{
	public delegate void ScrollingLabelEndHandler(CreditsScrollingLabel Label);

	public float Speed = 5f;

	private UILabel Label;

	public float EndOffset = 200f;

	private bool Updatable;

	public bool Updating
	{
		get
		{
			return Updatable;
		}
		private set
		{
		}
	}

	public event ScrollingLabelEndHandler OnLabelEnd;

	public void Awake()
	{
		Label = ((Component)this).GetComponent<UILabel>();
	}

	public void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!Updatable)
		{
			return;
		}
		Vector3 localPosition = ((Component)this).transform.localPosition;
		localPosition.y += Time.deltaTime * Speed;
		((Component)this).transform.localPosition = localPosition;
		if (localPosition.y >= EndOffset)
		{
			Updatable = false;
			if (OnLabelEnd != null)
			{
				OnLabelEnd(this);
			}
		}
	}

	public void SetItem(string Text, CreditsItemDesc Desc, GameObject pCreditFont)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)Label))
		{
			Label.text = Text;
			((Component)Label).transform.localScale = new Vector3(Desc.FontSize, Desc.FontSize, 1f);
			Label.font = pCreditFont.GetComponent<UIFont>();
			Label.color = Desc.FontColor;
			Label.MarkAsChanged();
			Updatable = true;
		}
	}

	public void Reset()
	{
		Updatable = false;
	}
}

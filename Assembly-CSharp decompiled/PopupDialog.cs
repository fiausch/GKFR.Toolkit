using UnityEngine;

public class PopupDialog : AbstractPopup
{
	public UILocalize ButtonText;

	public TweenScale TextAnimation;

	public virtual void Show(string _TextId, string _ButtonId, bool _TextAnimation)
	{
		base.Show(_TextId);
		if ((Object)(object)ButtonText != (Object)null && _ButtonId != null)
		{
			ButtonText.key = _ButtonId;
		}
		if ((Object)(object)TextAnimation != (Object)null)
		{
			((Behaviour)TextAnimation).enabled = _TextAnimation;
		}
	}
}

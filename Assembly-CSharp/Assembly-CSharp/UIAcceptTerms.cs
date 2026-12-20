using System;
using UnityEngine;

// Token: 0x0200073D RID: 1853
public class UIAcceptTerms : MonoBehaviour
{
	// Token: 0x17000515 RID: 1301
	// (get) Token: 0x0600354F RID: 13647 RVA: 0x00175C3F File Offset: 0x00173E3F
	// (set) Token: 0x06003550 RID: 13648 RVA: 0x00175C46 File Offset: 0x00173E46
	public static UIAcceptTerms Instance { get; protected set; }

	// Token: 0x06003551 RID: 13649 RVA: 0x00175C4E File Offset: 0x00173E4E
	public void onAccepted()
	{
		UIAcceptTerms.handler();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06003552 RID: 13650 RVA: 0x00175C65 File Offset: 0x00173E65
	public void onClose(GameObject go)
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06003553 RID: 13651 RVA: 0x00175C72 File Offset: 0x00173E72
	protected virtual void Awake()
	{
		UIAcceptTerms.Instance = this;
		UIEventListener uieventListener = UIEventListener.Get(this.closeButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onClose));
	}

	// Token: 0x06003554 RID: 13652 RVA: 0x00175CAB File Offset: 0x00173EAB
	protected virtual void OnDestroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.closeButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onClose));
		UIAcceptTerms.Instance = null;
	}

	// Token: 0x06003555 RID: 13653 RVA: 0x00175CE4 File Offset: 0x00173EE4
	public static void Show(UIAcceptTerms.onAcceptedTerms callback)
	{
		if (UIAcceptTerms.Instance == null)
		{
			UIAcceptTerms.handler = callback;
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("TermsAndConditions"), UIManager.Instance.transform);
			gameObject.name = "TermsOfServiceMessageBox";
			UIAcceptTerms.Instance = gameObject.GetComponent<UIAcceptTerms>();
		}
	}

	// Token: 0x06003556 RID: 13654 RVA: 0x00175D32 File Offset: 0x00173F32
	public void openTerms()
	{
		WebView.OpenURL(Main.TermsURL);
	}

	// Token: 0x0400331E RID: 13086
	public UIButton okButton;

	// Token: 0x0400331F RID: 13087
	public UIButton closeButton;

	// Token: 0x04003320 RID: 13088
	private static UIAcceptTerms.onAcceptedTerms handler;

	// Token: 0x02000DEE RID: 3566
	// (Invoke) Token: 0x06004D8B RID: 19851
	public delegate void onAcceptedTerms();
}

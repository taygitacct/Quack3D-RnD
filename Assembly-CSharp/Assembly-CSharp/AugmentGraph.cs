using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000619 RID: 1561
public class AugmentGraph : ModalWindow
{
	// Token: 0x17000480 RID: 1152
	// (get) Token: 0x060027B8 RID: 10168 RVA: 0x000EA1E4 File Offset: 0x000E83E4
	// (set) Token: 0x060027B9 RID: 10169 RVA: 0x000EA1EB File Offset: 0x000E83EB
	public static AugmentGraph Instance { get; protected set; }

	// Token: 0x060027BA RID: 10170 RVA: 0x000EA1F3 File Offset: 0x000E83F3
	protected virtual void Awake()
	{
		AugmentGraph.Instance = this;
	}

	// Token: 0x060027BB RID: 10171 RVA: 0x000EA1FB File Offset: 0x000E83FB
	protected virtual void OnDestroy()
	{
		AugmentGraph.Instance = null;
	}

	// Token: 0x060027BC RID: 10172 RVA: 0x000EA204 File Offset: 0x000E8404
	protected virtual void Start()
	{
		if (this.ButtonClose != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.ButtonClose.gameObject);
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
		}
	}

	// Token: 0x060027BD RID: 10173 RVA: 0x000EA250 File Offset: 0x000E8450
	protected void onCloseClick(GameObject go)
	{
		if (this.callback != null)
		{
			this.callback();
		}
		this.Close();
	}

	// Token: 0x060027BE RID: 10174 RVA: 0x000EA26B File Offset: 0x000E846B
	protected override void Close()
	{
		this.callback = null;
		if (AugmentGraph.Instance != null)
		{
			AugmentGraph.Instance = null;
		}
		base.Close();
	}

	// Token: 0x060027BF RID: 10175 RVA: 0x000EA290 File Offset: 0x000E8490
	public static void Show(ItemModifier mod, Action callback = null)
	{
		if (AugmentGraph.Instance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("AugmentGraph"), UIManager.Instance.transform);
			gameObject.name = "AugmentGraph";
			AugmentGraph.Instance = gameObject.GetComponent<AugmentGraph>();
			AugmentGraph.Instance.Init();
		}
		AugmentGraph.Instance.callback = callback;
		AugmentGraph.Instance.Title.text = mod.name;
		AugmentGraph.Instance.StartCoroutine(AugmentGraph.moveBar((float)Mathf.FloorToInt(161f * mod.maxHealth), AugmentGraph.Instance.healthBar));
		AugmentGraph.Instance.StartCoroutine(AugmentGraph.moveBar((float)Mathf.FloorToInt(161f * mod.attack), AugmentGraph.Instance.attackBar));
		AugmentGraph.Instance.StartCoroutine(AugmentGraph.moveBar((float)Mathf.FloorToInt(161f * mod.armor), AugmentGraph.Instance.armorBar));
		AugmentGraph.Instance.StartCoroutine(AugmentGraph.moveBar((float)Mathf.FloorToInt(161f * mod.evasion), AugmentGraph.Instance.evasionBar));
		AugmentGraph.Instance.StartCoroutine(AugmentGraph.moveBar((float)Mathf.FloorToInt(161f * mod.crit), AugmentGraph.Instance.criticalBar));
		AugmentGraph.Instance.StartCoroutine(AugmentGraph.moveBar((float)Mathf.FloorToInt(161f * mod.haste), AugmentGraph.Instance.hasteBar));
		if (AugmentGraph.Instance.healthBar.width < 5)
		{
			AugmentGraph.Instance.healthBar.gameObject.SetActive(false);
		}
		if (AugmentGraph.Instance.attackBar.width < 5)
		{
			AugmentGraph.Instance.attackBar.gameObject.SetActive(false);
		}
		if (AugmentGraph.Instance.armorBar.width < 5)
		{
			AugmentGraph.Instance.armorBar.gameObject.SetActive(false);
		}
		if (AugmentGraph.Instance.evasionBar.width < 5)
		{
			AugmentGraph.Instance.evasionBar.gameObject.SetActive(false);
		}
		if (AugmentGraph.Instance.criticalBar.width < 5)
		{
			AugmentGraph.Instance.criticalBar.gameObject.SetActive(false);
		}
		if (AugmentGraph.Instance.hasteBar.width < 5)
		{
			AugmentGraph.Instance.hasteBar.gameObject.SetActive(false);
		}
	}

	// Token: 0x060027C0 RID: 10176 RVA: 0x000EA4F4 File Offset: 0x000E86F4
	private static IEnumerator moveBar(float value, UISprite bar)
	{
		int width = bar.width;
		bar.gameObject.SetActive(true);
		while ((float)bar.width < value)
		{
			bar.width = (int)Math.Ceiling((double)Mathf.Lerp((float)bar.width, value, Time.deltaTime * 8f));
			yield return new WaitForSeconds(0.01f);
		}
		yield break;
	}

	// Token: 0x0400259D RID: 9629
	protected Action callback;

	// Token: 0x0400259E RID: 9630
	[Header("Normal Box")]
	public UILabel Title;

	// Token: 0x0400259F RID: 9631
	public UIButton ButtonClose;

	// Token: 0x040025A0 RID: 9632
	public UISprite healthBar;

	// Token: 0x040025A1 RID: 9633
	public UISprite attackBar;

	// Token: 0x040025A2 RID: 9634
	public UISprite armorBar;

	// Token: 0x040025A3 RID: 9635
	public UISprite evasionBar;

	// Token: 0x040025A4 RID: 9636
	public UISprite criticalBar;

	// Token: 0x040025A5 RID: 9637
	public UISprite hasteBar;

	// Token: 0x040025A6 RID: 9638
	private const float speed = 8f;
}

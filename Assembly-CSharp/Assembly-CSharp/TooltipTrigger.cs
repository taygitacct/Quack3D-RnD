using System;
using UnityEngine;

// Token: 0x0200063E RID: 1598
public class TooltipTrigger : MonoBehaviour
{
	// Token: 0x140000CE RID: 206
	// (add) Token: 0x06002905 RID: 10501 RVA: 0x000F053C File Offset: 0x000EE73C
	// (remove) Token: 0x06002906 RID: 10502 RVA: 0x000F0574 File Offset: 0x000EE774
	public event Action<GameObject, bool> ToolTipTriggered;

	// Token: 0x140000CF RID: 207
	// (add) Token: 0x06002907 RID: 10503 RVA: 0x000F05AC File Offset: 0x000EE7AC
	// (remove) Token: 0x06002908 RID: 10504 RVA: 0x000F05E4 File Offset: 0x000EE7E4
	public event Action<GameObject> Clicked;

	// Token: 0x06002909 RID: 10505 RVA: 0x000F0619 File Offset: 0x000EE819
	protected void OnToolTipTriggered(bool show)
	{
		this.isTriggered = show;
		if (this.ToolTipTriggered != null)
		{
			this.ToolTipTriggered(base.gameObject, show);
		}
	}

	// Token: 0x0600290A RID: 10506 RVA: 0x000F063C File Offset: 0x000EE83C
	protected void OnClicked()
	{
		if (this.Clicked != null)
		{
			this.Clicked(base.gameObject);
		}
	}

	// Token: 0x0600290B RID: 10507 RVA: 0x000F0657 File Offset: 0x000EE857
	private void Start()
	{
	}

	// Token: 0x0600290C RID: 10508 RVA: 0x000F0659 File Offset: 0x000EE859
	private void Update()
	{
		if (this.isPressed && !this.isTriggered && RealTime.time > this.mTime + this.tooltipDelay)
		{
			this.OnToolTipTriggered(true);
		}
	}

	// Token: 0x0600290D RID: 10509 RVA: 0x000F0686 File Offset: 0x000EE886
	public void OnPress(bool isDown)
	{
		if (isDown)
		{
			this.isPressed = true;
			this.mTime = RealTime.time;
			return;
		}
		if (!this.isTriggered)
		{
			this.OnClicked();
		}
		this.isPressed = false;
		this.OnToolTipTriggered(false);
	}

	// Token: 0x0600290E RID: 10510 RVA: 0x000F06BA File Offset: 0x000EE8BA
	public void OnClick()
	{
		this.OnClicked();
	}

	// Token: 0x0600290F RID: 10511 RVA: 0x000F06C4 File Offset: 0x000EE8C4
	public void OnTooltip(bool show)
	{
		this.OnToolTipTriggered(show);
		Tooltip.ShowAtMousePosition("This is a test tooltip! This is a test tooltip! This is a test tooltip! This is a test tooltip! This is a test tooltip! This is a test tooltip!", UIWidget.Pivot.TopLeft, null);
	}

	// Token: 0x17000491 RID: 1169
	// (get) Token: 0x06002910 RID: 10512 RVA: 0x000F06EC File Offset: 0x000EE8EC
	public bool Visible
	{
		get
		{
			return this.isTriggered;
		}
	}

	// Token: 0x040026E0 RID: 9952
	private float tooltipDelay = 0.3f;

	// Token: 0x040026E1 RID: 9953
	private bool isPressed;

	// Token: 0x040026E2 RID: 9954
	private bool isTriggered;

	// Token: 0x040026E3 RID: 9955
	private float mTime;
}

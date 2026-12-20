using System;
using System.Collections.Generic;

// Token: 0x020006AC RID: 1708
public class UINPCDialogOptionWorldMap : UINPCDialogOption
{
	// Token: 0x140000E1 RID: 225
	// (add) Token: 0x0600307C RID: 12412 RVA: 0x0014DEF8 File Offset: 0x0014C0F8
	// (remove) Token: 0x0600307D RID: 12413 RVA: 0x0014DF30 File Offset: 0x0014C130
	public override event Action<UINPCDialogOption> Clicked;

	// Token: 0x0600307E RID: 12414 RVA: 0x0014DF65 File Offset: 0x0014C165
	private void Awake()
	{
		this.mapNodeLabel.gameObject.SetActive(false);
	}

	// Token: 0x0600307F RID: 12415 RVA: 0x0014DF78 File Offset: 0x0014C178
	private void OnEnable()
	{
		if (this.npcia != null)
		{
			this.isAvailable = this.npcia.IsAvailable();
		}
	}

	// Token: 0x06003080 RID: 12416 RVA: 0x0014DF93 File Offset: 0x0014C193
	public bool IsAvailable()
	{
		return this.isAvailable;
	}

	// Token: 0x06003081 RID: 12417 RVA: 0x0014DF9C File Offset: 0x0014C19C
	public override void OnClick()
	{
		if (this.isAvailable)
		{
			UINPCDialog.Load(new List<NPCIA>
			{
				this.npcia
			}, "Travel Menu", null, null, false);
		}
		else if (WorldMap.instance.CanAPOPGoBack())
		{
			UINPCDialog.Instance.Back();
		}
		WorldMap.instance.SetMapFocus(this);
	}

	// Token: 0x04002E7A RID: 11898
	public new NPCIA npcia;

	// Token: 0x04002E7C RID: 11900
	public UILabel mapNodeLabel;

	// Token: 0x04002E7D RID: 11901
	public UITexture mapNodeTexture;

	// Token: 0x04002E7E RID: 11902
	public EffectTrigger mapNodeEffects;

	// Token: 0x04002E7F RID: 11903
	private bool isAvailable;
}

using System;
using System.Collections;
using UnityEngine;

// Token: 0x020001A2 RID: 418
[AddComponentMenu("Interactivity/Machines/Switch Machine")]
public class SwitchMachine : ClickMachine
{
	// Token: 0x060006ED RID: 1773 RVA: 0x0002262F File Offset: 0x0002082F
	public override void SetState(byte state, int entityID = 0)
	{
		base.StartCoroutine(this.StartCooldown());
		base.SetState(state, entityID);
	}

	// Token: 0x060006EE RID: 1774 RVA: 0x00022646 File Offset: 0x00020846
	protected override bool IsInteractive()
	{
		return this.IsRequirementMet() && !this.isOnCooldown;
	}

	// Token: 0x060006EF RID: 1775 RVA: 0x0002265B File Offset: 0x0002085B
	private IEnumerator StartCooldown()
	{
		this.isOnCooldown = true;
		base.IsActive = this.IsInteractive();
		yield return new WaitForSeconds(this.Cooldown);
		this.isOnCooldown = false;
		base.IsActive = this.IsInteractive();
		yield break;
	}

	// Token: 0x040005CE RID: 1486
	public float Cooldown;

	// Token: 0x040005CF RID: 1487
	protected bool isOnCooldown;
}

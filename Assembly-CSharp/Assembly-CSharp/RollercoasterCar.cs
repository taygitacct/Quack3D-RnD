using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000338 RID: 824
public class RollercoasterCar : MonoBehaviour
{
	// Token: 0x06001C32 RID: 7218 RVA: 0x000B05AC File Offset: 0x000AE7AC
	private void Update()
	{
		Animator component = base.GetComponent<Animator>();
		float playbackTime = this.GetPlaybackTime();
		float normalizedTime = playbackTime / this.animationLength;
		component.Play(this.animationStateInfo.fullPathHash, 0, normalizedTime);
		if (this.isSeatingAllowed && playbackTime >= this.StationLeaveTime && playbackTime < this.KickOutTime)
		{
			this.isSeatingAllowed = false;
			this.LockSeats();
		}
		else if (!this.isSeatingAllowed && playbackTime >= this.KickOutTime)
		{
			this.isSeatingAllowed = true;
			this.UnlockSeats();
		}
		if (!this.isDangerous && playbackTime >= this.KillTime && playbackTime < this.KillStopTime)
		{
			this.isDangerous = true;
			this.EnableKillCollider();
			return;
		}
		if (this.isDangerous && playbackTime >= this.KillStopTime)
		{
			this.isDangerous = false;
			this.DisableKillCollider();
		}
	}

	// Token: 0x06001C33 RID: 7219 RVA: 0x000B0670 File Offset: 0x000AE870
	private void OnEnable()
	{
		this.Init();
		foreach (OwnerMachine ownerMachine in this.SitMachines)
		{
			ownerMachine.OnOwn = (Action<Entity>)Delegate.Combine(ownerMachine.OnOwn, new Action<Entity>(this.OnSitMachineOwn));
		}
	}

	// Token: 0x06001C34 RID: 7220 RVA: 0x000B06E4 File Offset: 0x000AE8E4
	private void OnDisable()
	{
		foreach (OwnerMachine ownerMachine in this.SitMachines)
		{
			ownerMachine.OnOwn = (Action<Entity>)Delegate.Remove(ownerMachine.OnOwn, new Action<Entity>(this.OnSitMachineOwn));
		}
	}

	// Token: 0x06001C35 RID: 7221 RVA: 0x000B0750 File Offset: 0x000AE950
	private void OnSitMachineOwn(Entity entity)
	{
		if (entity == Entities.Instance.me)
		{
			this.LockSeats();
		}
	}

	// Token: 0x06001C36 RID: 7222 RVA: 0x000B0765 File Offset: 0x000AE965
	private void EnableKillCollider()
	{
		this.KillMachineTrigger.gameObject.SetActive(true);
	}

	// Token: 0x06001C37 RID: 7223 RVA: 0x000B0778 File Offset: 0x000AE978
	private void DisableKillCollider()
	{
		this.KillMachineTrigger.gameObject.SetActive(false);
	}

	// Token: 0x06001C38 RID: 7224 RVA: 0x000B078C File Offset: 0x000AE98C
	private void LockSeats()
	{
		foreach (OwnerMachine ownerMachine in from x in this.SitMachines
		where x.Owner == null
		select x)
		{
			ownerMachine.SetState(0, 0);
		}
		this.NotifyClickTrigger.gameObject.SetActive(false);
	}

	// Token: 0x06001C39 RID: 7225 RVA: 0x000B0810 File Offset: 0x000AEA10
	private void UnlockSeats()
	{
		foreach (OwnerMachine ownerMachine in this.SitMachines)
		{
			ownerMachine.SetState(1, 0);
		}
		this.NotifyClickTrigger.gameObject.SetActive(true);
		this.NotifyClickTrigger.GetComponent<SphereCollider>().enabled = true;
	}

	// Token: 0x06001C3A RID: 7226 RVA: 0x000B0884 File Offset: 0x000AEA84
	public void LoopStart()
	{
		this.SFXTrigger.RestartSound();
	}

	// Token: 0x06001C3B RID: 7227 RVA: 0x000B0894 File Offset: 0x000AEA94
	private float GetPlaybackTime()
	{
		float num = (float)(this.CarNumber - 1) / (float)this.TotalCars * this.animationLength;
		return (GameTime.realtimeSinceServerStartup + num) % this.animationLength;
	}

	// Token: 0x06001C3C RID: 7228 RVA: 0x000B08C8 File Offset: 0x000AEAC8
	private void Awake()
	{
		AnimatorClipInfo[] currentAnimatorClipInfo = base.GetComponent<Animator>().GetCurrentAnimatorClipInfo(0);
		this.animationLength = currentAnimatorClipInfo[0].clip.length;
		this.SFXTrigger.GetOffset = new Func<float>(this.GetPlaybackTime);
		this.SFXTrigger.ForceStop = true;
	}

	// Token: 0x06001C3D RID: 7229 RVA: 0x000B091C File Offset: 0x000AEB1C
	private void Init()
	{
		Animator component = base.GetComponent<Animator>();
		this.animationStateInfo = component.GetCurrentAnimatorStateInfo(0);
	}

	// Token: 0x04001565 RID: 5477
	public int CarNumber = 1;

	// Token: 0x04001566 RID: 5478
	public int TotalCars = 1;

	// Token: 0x04001567 RID: 5479
	public float StationLeaveTime = 5f;

	// Token: 0x04001568 RID: 5480
	public float KickOutTime = 75f;

	// Token: 0x04001569 RID: 5481
	public float KillTime;

	// Token: 0x0400156A RID: 5482
	public float KillStopTime;

	// Token: 0x0400156B RID: 5483
	public bool isSeatingAllowed = true;

	// Token: 0x0400156C RID: 5484
	public bool isDangerous;

	// Token: 0x0400156D RID: 5485
	public EntityCollisionTriggerSFX SFXTrigger;

	// Token: 0x0400156E RID: 5486
	public List<OwnerMachine> SitMachines = new List<OwnerMachine>();

	// Token: 0x0400156F RID: 5487
	public ClickClientTrigger NotifyClickTrigger;

	// Token: 0x04001570 RID: 5488
	public CollideClientTrigger KillMachineTrigger;

	// Token: 0x04001571 RID: 5489
	private float animationLength;

	// Token: 0x04001572 RID: 5490
	private AnimatorStateInfo animationStateInfo;
}

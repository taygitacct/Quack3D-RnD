using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200018E RID: 398
public abstract class BaseMachine : InteractiveObject
{
	// Token: 0x0600065C RID: 1628 RVA: 0x0001D4A4 File Offset: 0x0001B6A4
	public override void Awake()
	{
		base.Awake();
		this.sfxPlayer = base.gameObject.GetComponent<SFXPlayer>();
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x0001D4C0 File Offset: 0x0001B6C0
	protected void playSfx()
	{
		if (this.sfxPlayer != null && this.sfxPlayer.MixerTracks.Count > 0)
		{
			this.sfxPlayer.Play(this.sfxPlayer.MixerTracks[0], base.transform, SFXType.NotClassified, -1f, -1f, -1f, -1f, 0f, -1f, null);
		}
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x0001D531 File Offset: 0x0001B731
	public static int GetMachineIDByID(int ID)
	{
		if (BaseMachine.Map.ContainsKey(ID))
		{
			return BaseMachine.Map[ID].MachineID;
		}
		return -1;
	}

	// Token: 0x0600065F RID: 1631 RVA: 0x0001D554 File Offset: 0x0001B754
	public static int GetIDByMachineID(int machineID)
	{
		if (machineID < 0)
		{
			return -1;
		}
		foreach (BaseMachine baseMachine in BaseMachine.Map.Values)
		{
			if (baseMachine.MachineID == machineID)
			{
				return baseMachine.ID;
			}
		}
		return -1;
	}

	// Token: 0x06000660 RID: 1632 RVA: 0x0001D5C0 File Offset: 0x0001B7C0
	public static BaseMachine GetMachineByID(int ID)
	{
		if (BaseMachine.Map.ContainsKey(ID))
		{
			return BaseMachine.Map[ID];
		}
		return null;
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x0001D5DC File Offset: 0x0001B7DC
	public void AddMachineToMap()
	{
		if (BaseMachine.Map.ContainsKey(this.ID))
		{
			Debug.LogWarning("Warning: Machine ID: " + this.ID.ToString() + " already exists!");
		}
		BaseMachine.Map[this.ID] = this;
		BaseMachine.OnMachineAdded(this);
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x0001D631 File Offset: 0x0001B831
	public override void OnDestroy()
	{
		base.OnDestroy();
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x0001D639 File Offset: 0x0001B839
	protected override bool IsRequirementMet()
	{
		return (!this.IsSingleUse || !Game.Instance.UsedMachines.Contains(this.ID)) && base.IsRequirementMet();
	}

	// Token: 0x14000009 RID: 9
	// (add) Token: 0x06000664 RID: 1636 RVA: 0x0001D664 File Offset: 0x0001B864
	// (remove) Token: 0x06000665 RID: 1637 RVA: 0x0001D698 File Offset: 0x0001B898
	public static event Action<BaseMachine> MachineAdded;

	// Token: 0x06000666 RID: 1638 RVA: 0x0001D6CB File Offset: 0x0001B8CB
	protected static void OnMachineAdded(BaseMachine machine)
	{
		Action<BaseMachine> machineAdded = BaseMachine.MachineAdded;
		if (machineAdded == null)
		{
			return;
		}
		machineAdded(machine);
	}

	// Token: 0x04000534 RID: 1332
	public static Dictionary<int, BaseMachine> Map = new Dictionary<int, BaseMachine>();

	// Token: 0x04000535 RID: 1333
	public int MachineID = -1;

	// Token: 0x04000536 RID: 1334
	protected SFXPlayer sfxPlayer;
}

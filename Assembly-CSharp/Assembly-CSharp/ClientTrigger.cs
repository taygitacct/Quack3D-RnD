using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000EA RID: 234
public class ClientTrigger : InteractiveObject
{
	// Token: 0x060003D4 RID: 980 RVA: 0x000143D8 File Offset: 0x000125D8
	public override void Awake()
	{
		if (this.IsSingleUse)
		{
			this.ChangeState = true;
			this.RespawnTime = 0;
		}
		base.Awake();
		float savedState = this.GetSavedState();
		if (savedState > 0f)
		{
			if (savedState > GameTime.realtimeSinceServerStartup)
			{
				this.State = 0;
				if (this.RespawnTime > 0)
				{
					this.respawnIn = base.StartCoroutine(this.RespawnIn(savedState - GameTime.realtimeSinceServerStartup));
				}
			}
			else
			{
				this.State = 1;
			}
		}
		base.IsActive = this.IsInteractive();
		this.OnInitialize(this.State);
		this.AddAreaIDs();
		while (ClientTrigger.Map.ContainsKey(this.ID))
		{
			this.ID++;
		}
		ClientTrigger.Map[this.ID] = this;
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x0001449B File Offset: 0x0001269B
	public override void OnDestroy()
	{
		ClientTrigger.Map.Remove(this.ID);
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x000144B0 File Offset: 0x000126B0
	private void AddAreaIDs()
	{
		foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
		{
			if (clientTriggerAction is CTATransferMap)
			{
				int mapID = (clientTriggerAction as CTATransferMap).MapID;
				if (!this.Areas.Contains(mapID))
				{
					this.Areas.Add(mapID);
				}
			}
			if (clientTriggerAction is CTANPCIA)
			{
				(clientTriggerAction as CTANPCIA).ApopsLoaded += this.OnApopsLoaded;
			}
		}
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x0001454C File Offset: 0x0001274C
	private void OnApopsLoaded(NPCIA root)
	{
		foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
		{
			if (clientTriggerAction is CTANPCIA)
			{
				CTANPCIA ctanpcia = clientTriggerAction as CTANPCIA;
				if (ctanpcia.Apops != null && ctanpcia.Apops.Count > 0 && ctanpcia.Apops[0] == root)
				{
					ctanpcia.ApopsLoaded -= this.OnApopsLoaded;
					this.RecursiveAddArea(root);
				}
			}
		}
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x000145E8 File Offset: 0x000127E8
	private void RecursiveAddArea(NPCIA npcia)
	{
		if (npcia is NPCIAAction)
		{
			NPCIAAction npciaaction = npcia as NPCIAAction;
			ClientTriggerActionCore action = npciaaction.Action;
		}
		foreach (NPCIA npcia2 in npcia.children)
		{
			this.RecursiveAddArea(npcia2);
		}
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x00014654 File Offset: 0x00012854
	public override void Trigger(bool checkRequirements)
	{
		if (!this.CanInteract())
		{
			return;
		}
		if (checkRequirements)
		{
			if (!this.IsInteractive())
			{
				return;
			}
		}
		else if (this.State == 0)
		{
			return;
		}
		if (this.ChangeState)
		{
			this.SetState((this.State == 1) ? 0 : 1, this.ID);
		}
		foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
		{
			clientTriggerAction.Execute();
		}
		if (this.TriggerAudioSource != null)
		{
			this.TriggerAudioSource.Play();
		}
		else if (!string.IsNullOrEmpty(this.SfxTrigger))
		{
			AudioManager.PlaySfx(this.SfxTrigger);
		}
		if (!string.IsNullOrEmpty(this.Animation))
		{
			Entities.Instance.me.PlayAnimation(EntityAnimations.Get(this.Animation), 0f, true, 1f, -1f);
		}
	}

	// Token: 0x060003DA RID: 986 RVA: 0x00014750 File Offset: 0x00012950
	public override void SetState(byte state, int entityId)
	{
		base.SetState(state, entityId);
		if (state == 1)
		{
			if (this.respawnIn != null)
			{
				base.StopCoroutine(this.respawnIn);
			}
			this.ClearSavedState();
			return;
		}
		if (this.RespawnTime > 0)
		{
			this.respawnIn = base.StartCoroutine(this.RespawnIn((float)this.RespawnTime));
			this.SetSavedState(GameTime.realtimeSinceServerStartup + (float)this.RespawnTime);
			return;
		}
		this.SetSavedState(float.MaxValue);
	}

	// Token: 0x060003DB RID: 987 RVA: 0x000147C5 File Offset: 0x000129C5
	private float GetSavedState()
	{
		if (this.StateType != ClientTriggerStateType.Session)
		{
			return -1f;
		}
		if (!Session.Has(this.GetSessionDataID()))
		{
			return -1f;
		}
		return Session.Get(this.GetSessionDataID());
	}

	// Token: 0x060003DC RID: 988 RVA: 0x000147F3 File Offset: 0x000129F3
	private void SetSavedState(float timestamp)
	{
		if (this.StateType == ClientTriggerStateType.Session)
		{
			Session.Set(this.GetSessionDataID(), timestamp);
		}
	}

	// Token: 0x060003DD RID: 989 RVA: 0x00014809 File Offset: 0x00012A09
	private void ClearSavedState()
	{
		if (this.StateType == ClientTriggerStateType.Session)
		{
			Session.Clear(this.GetSessionDataID());
		}
	}

	// Token: 0x060003DE RID: 990 RVA: 0x0001481E File Offset: 0x00012A1E
	private IEnumerator RespawnIn(float time)
	{
		yield return new WaitForSeconds(time);
		this.SetState(1, this.ID);
		yield break;
	}

	// Token: 0x060003DF RID: 991 RVA: 0x00014834 File Offset: 0x00012A34
	public string GetSessionDataID()
	{
		int num = (this.ID == -1) ? base.GetInstanceID() : this.ID;
		return string.Concat(new string[]
		{
			"Area: ",
			Game.CurrentAreaID.ToString(),
			" Cell: ",
			Game.CurrentCellID.ToString(),
			" ClientTrigger: ",
			num.ToString()
		});
	}

	// Token: 0x04000326 RID: 806
	public List<ClientTriggerAction> CTActions = new List<ClientTriggerAction>();

	// Token: 0x04000327 RID: 807
	public ClientTriggerStateType StateType = ClientTriggerStateType.Cell;

	// Token: 0x04000328 RID: 808
	public static Dictionary<int, ClientTrigger> Map = new Dictionary<int, ClientTrigger>();

	// Token: 0x04000329 RID: 809
	private Coroutine respawnIn;
}

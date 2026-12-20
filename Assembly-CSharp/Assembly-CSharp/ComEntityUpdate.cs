using System;
using System.Collections.Generic;
using AQ3DServer.GameServer.CommClasses;
using Assets.Scripts.Game;
using Newtonsoft.Json;

// Token: 0x020003DF RID: 991
public class ComEntityUpdate
{
	// Token: 0x17000417 RID: 1047
	// (get) Token: 0x06002030 RID: 8240 RVA: 0x000C838D File Offset: 0x000C658D
	// (set) Token: 0x06002031 RID: 8241 RVA: 0x000C839A File Offset: 0x000C659A
	public bool IsAssetUpdate
	{
		get
		{
			return (this.updateType & ComEntityUpdateType.Asset) == ComEntityUpdateType.Asset;
		}
		private set
		{
			if (value)
			{
				this.updateType |= ComEntityUpdateType.Asset;
				return;
			}
			this.updateType &= ~ComEntityUpdateType.Asset;
		}
	}

	// Token: 0x06002032 RID: 8242 RVA: 0x000C83C0 File Offset: 0x000C65C0
	public ComEntityUpdate()
	{
		this.time = DateTime.Now;
		this.seq = ReceiptSequence.Next();
	}

	// Token: 0x17000418 RID: 1048
	// (get) Token: 0x06002033 RID: 8243 RVA: 0x000C8427 File Offset: 0x000C6627
	public bool IsProc
	{
		get
		{
			return this.ProcSpellActionID > 0;
		}
	}

	// Token: 0x17000419 RID: 1049
	// (get) Token: 0x06002034 RID: 8244 RVA: 0x000C8432 File Offset: 0x000C6632
	// (set) Token: 0x06002035 RID: 8245 RVA: 0x000C843A File Offset: 0x000C663A
	public EntityAsset OverrideAsset
	{
		get
		{
			return this.overrideAsset;
		}
		set
		{
			this.overrideAsset = value;
			this.IsAssetUpdate = true;
		}
	}

	// Token: 0x06002036 RID: 8246 RVA: 0x000C844A File Offset: 0x000C664A
	public bool BelongsToSpellAction(int spellActionID)
	{
		return (this.ProcSpellActionID <= 0 && this.spellActionId == spellActionID) || (this.ProcSpellActionID > 0 && this.ProcSpellActionID == spellActionID);
	}

	// Token: 0x06002037 RID: 8247 RVA: 0x000C8474 File Offset: 0x000C6674
	public bool BelongsToProcSpellAction(int procSpellID, int procSpellActionID)
	{
		return this.IsProc && this.SpellID == procSpellID && this.spellActionId == procSpellActionID;
	}

	// Token: 0x040019A0 RID: 6560
	public Entity.Type entityType;

	// Token: 0x040019A1 RID: 6561
	public int entityID;

	// Token: 0x040019A2 RID: 6562
	public int XP;

	// Token: 0x040019A3 RID: 6563
	public bool isCasterUpdate;

	// Token: 0x040019A4 RID: 6564
	public ComEntityUpdateType updateType;

	// Token: 0x040019A5 RID: 6565
	public EntityAsset overrideAsset;

	// Token: 0x040019A6 RID: 6566
	public CombatSolver.SpellResult spellResult;

	// Token: 0x040019A7 RID: 6567
	public int spellActionId;

	// Token: 0x040019A8 RID: 6568
	public int SpellID;

	// Token: 0x040019A9 RID: 6569
	public int ProcSpellActionID;

	// Token: 0x040019AA RID: 6570
	public SpellTemplate SpellT;

	// Token: 0x040019AB RID: 6571
	public SpellAction SpellAction;

	// Token: 0x040019AC RID: 6572
	public List<ComEffect> effects = new List<ComEffect>();

	// Token: 0x040019AD RID: 6573
	public List<Effect.Operation> effectOperations = new List<Effect.Operation>();

	// Token: 0x040019AE RID: 6574
	public bool isEffectsFinal;

	// Token: 0x040019AF RID: 6575
	public List<AuraOperation> auraOperations = new List<AuraOperation>();

	// Token: 0x040019B0 RID: 6576
	public ComDash dash;

	// Token: 0x040019B1 RID: 6577
	public Entity.State state;

	// Token: 0x040019B2 RID: 6578
	public float respawnTime;

	// Token: 0x040019B3 RID: 6579
	public bool spectateLock;

	// Token: 0x040019B4 RID: 6580
	public Entity.Reaction react;

	// Token: 0x040019B5 RID: 6581
	public int stateEmote;

	// Token: 0x040019B6 RID: 6582
	public Entity.Type targetType;

	// Token: 0x040019B7 RID: 6583
	public int targetID = -1;

	// Token: 0x040019B8 RID: 6584
	public bool isStatusUpdate;

	// Token: 0x040019B9 RID: 6585
	public Entity.StatusType statusMap;

	// Token: 0x040019BA RID: 6586
	public bool isCastCancel;

	// Token: 0x040019BB RID: 6587
	public Dictionary<int, float> statDeltas = new Dictionary<int, float>();

	// Token: 0x040019BC RID: 6588
	public Dictionary<int, float> statValues = new Dictionary<int, float>();

	// Token: 0x040019BD RID: 6589
	public float[] statsCurrent;

	// Token: 0x040019BE RID: 6590
	public float[] statsBaseline;

	// Token: 0x040019BF RID: 6591
	public float rawHpDelta;

	// Token: 0x040019C0 RID: 6592
	public DateTime time;

	// Token: 0x040019C1 RID: 6593
	[JsonIgnore]
	public long seq;
}

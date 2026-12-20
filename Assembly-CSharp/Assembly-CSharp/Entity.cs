using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AQ3DServer.GameServer.CommClasses;
using Assets.Scripts.Game;
using PigeonCoopToolkit.Effects.Trails;
using StatCurves;
using UnityEngine;

// Token: 0x020002F9 RID: 761
public abstract class Entity
{
	// Token: 0x170002CF RID: 719
	// (get) Token: 0x060016F0 RID: 5872 RVA: 0x0008E7BB File Offset: 0x0008C9BB
	// (set) Token: 0x060016F1 RID: 5873 RVA: 0x0008E7C3 File Offset: 0x0008C9C3
	public int AccessLevel { get; set; }

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x060016F2 RID: 5874 RVA: 0x0008E7CC File Offset: 0x0008C9CC
	public bool IsInTransform
	{
		get
		{
			return this.overrideAsset != null;
		}
	}

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x060016F3 RID: 5875 RVA: 0x0008E7D7 File Offset: 0x0008C9D7
	public bool IsTransformHumanoidRig
	{
		get
		{
			return this.overrideAsset != null && this.entitycontroller.isStandardRig;
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x060016F4 RID: 5876 RVA: 0x0008E7EE File Offset: 0x0008C9EE
	public CombatClass CombatClass
	{
		get
		{
			return CombatClass.GetClassByID(this.EquippedClassID);
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x060016F5 RID: 5877 RVA: 0x0008E7FB File Offset: 0x0008C9FB
	public int EquippedClassRank
	{
		get
		{
			return ClassRanks.GetRank(this.EquippedClassXP);
		}
	}

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x060016F6 RID: 5878 RVA: 0x0008E808 File Offset: 0x0008CA08
	public int ScaledClassRank
	{
		get
		{
			if (!Game.Instance.AreaData.HasPvp && !Game.Instance.AreaData.IsPvpLobby)
			{
				return this.EquippedClassRank;
			}
			return 10;
		}
	}

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x060016F7 RID: 5879 RVA: 0x0008E835 File Offset: 0x0008CA35
	public bool OwnsMachine
	{
		get
		{
			return this.OwnedMachine != null;
		}
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x060016F8 RID: 5880 RVA: 0x0008E843 File Offset: 0x0008CA43
	// (set) Token: 0x060016F9 RID: 5881 RVA: 0x0008E84B File Offset: 0x0008CA4B
	public GameObject wrapper
	{
		get
		{
			return this._wrapper;
		}
		private set
		{
			this._wrapper = value;
		}
	}

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x060016FA RID: 5882 RVA: 0x0008E854 File Offset: 0x0008CA54
	// (set) Token: 0x060016FB RID: 5883 RVA: 0x0008E85C File Offset: 0x0008CA5C
	public AssetController assetController { get; set; }

	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x060016FC RID: 5884 RVA: 0x0008E865 File Offset: 0x0008CA65
	// (set) Token: 0x060016FD RID: 5885 RVA: 0x0008E86D File Offset: 0x0008CA6D
	public PlayerAssetController playerAssetController { get; private set; }

	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x060016FE RID: 5886 RVA: 0x0008E876 File Offset: 0x0008CA76
	// (set) Token: 0x060016FF RID: 5887 RVA: 0x0008E87E File Offset: 0x0008CA7E
	public NPCAssetController npcAssetController { get; private set; }

	// Token: 0x170002DA RID: 730
	// (get) Token: 0x06001700 RID: 5888 RVA: 0x0008E887 File Offset: 0x0008CA87
	// (set) Token: 0x06001701 RID: 5889 RVA: 0x0008E88F File Offset: 0x0008CA8F
	public Entity target { get; private set; }

	// Token: 0x170002DB RID: 731
	// (get) Token: 0x06001702 RID: 5890 RVA: 0x0008E898 File Offset: 0x0008CA98
	// (set) Token: 0x06001703 RID: 5891 RVA: 0x0008E8A0 File Offset: 0x0008CAA0
	public SpellTemplate lastSpell { get; protected set; }

	// Token: 0x1400002F RID: 47
	// (add) Token: 0x06001704 RID: 5892 RVA: 0x0008E8AC File Offset: 0x0008CAAC
	// (remove) Token: 0x06001705 RID: 5893 RVA: 0x0008E8E4 File Offset: 0x0008CAE4
	public event Action<int> PortraitUpdated;

	// Token: 0x14000030 RID: 48
	// (add) Token: 0x06001706 RID: 5894 RVA: 0x0008E91C File Offset: 0x0008CB1C
	// (remove) Token: 0x06001707 RID: 5895 RVA: 0x0008E954 File Offset: 0x0008CB54
	public event Action<int, string> TitleUpdated;

	// Token: 0x14000031 RID: 49
	// (add) Token: 0x06001708 RID: 5896 RVA: 0x0008E98C File Offset: 0x0008CB8C
	// (remove) Token: 0x06001709 RID: 5897 RVA: 0x0008E9C4 File Offset: 0x0008CBC4
	public event Action<Entity> DeathEvent;

	// Token: 0x14000032 RID: 50
	// (add) Token: 0x0600170A RID: 5898 RVA: 0x0008E9FC File Offset: 0x0008CBFC
	// (remove) Token: 0x0600170B RID: 5899 RVA: 0x0008EA34 File Offset: 0x0008CC34
	public event Action<Entity> TargetUpdateEvent;

	// Token: 0x14000033 RID: 51
	// (add) Token: 0x0600170C RID: 5900 RVA: 0x0008EA6C File Offset: 0x0008CC6C
	// (remove) Token: 0x0600170D RID: 5901 RVA: 0x0008EAA4 File Offset: 0x0008CCA4
	public event Action<Entity> TargetSelected;

	// Token: 0x14000034 RID: 52
	// (add) Token: 0x0600170E RID: 5902 RVA: 0x0008EADC File Offset: 0x0008CCDC
	// (remove) Token: 0x0600170F RID: 5903 RVA: 0x0008EB14 File Offset: 0x0008CD14
	public event Action<Entity> TargetDeselected;

	// Token: 0x14000035 RID: 53
	// (add) Token: 0x06001710 RID: 5904 RVA: 0x0008EB4C File Offset: 0x0008CD4C
	// (remove) Token: 0x06001711 RID: 5905 RVA: 0x0008EB84 File Offset: 0x0008CD84
	public event Action<ResourceNode> TargetNodeUpdated;

	// Token: 0x14000036 RID: 54
	// (add) Token: 0x06001712 RID: 5906 RVA: 0x0008EBBC File Offset: 0x0008CDBC
	// (remove) Token: 0x06001713 RID: 5907 RVA: 0x0008EBF4 File Offset: 0x0008CDF4
	public event Action<ResourceNode> TargetNodeSelected;

	// Token: 0x14000037 RID: 55
	// (add) Token: 0x06001714 RID: 5908 RVA: 0x0008EC2C File Offset: 0x0008CE2C
	// (remove) Token: 0x06001715 RID: 5909 RVA: 0x0008EC64 File Offset: 0x0008CE64
	public event Action<ResourceNode> TargetNodeDeselected;

	// Token: 0x14000038 RID: 56
	// (add) Token: 0x06001716 RID: 5910 RVA: 0x0008EC9C File Offset: 0x0008CE9C
	// (remove) Token: 0x06001717 RID: 5911 RVA: 0x0008ECD4 File Offset: 0x0008CED4
	public event Action StatUpdateEvent;

	// Token: 0x14000039 RID: 57
	// (add) Token: 0x06001718 RID: 5912 RVA: 0x0008ED0C File Offset: 0x0008CF0C
	// (remove) Token: 0x06001719 RID: 5913 RVA: 0x0008ED44 File Offset: 0x0008CF44
	public event Action ClassUpdated;

	// Token: 0x1400003A RID: 58
	// (add) Token: 0x0600171A RID: 5914 RVA: 0x0008ED7C File Offset: 0x0008CF7C
	// (remove) Token: 0x0600171B RID: 5915 RVA: 0x0008EDB4 File Offset: 0x0008CFB4
	public event Action RespawnEvent;

	// Token: 0x1400003B RID: 59
	// (add) Token: 0x0600171C RID: 5916 RVA: 0x0008EDEC File Offset: 0x0008CFEC
	// (remove) Token: 0x0600171D RID: 5917 RVA: 0x0008EE24 File Offset: 0x0008D024
	public event Action<Effect> EffectAdded;

	// Token: 0x1400003C RID: 60
	// (add) Token: 0x0600171E RID: 5918 RVA: 0x0008EE5C File Offset: 0x0008D05C
	// (remove) Token: 0x0600171F RID: 5919 RVA: 0x0008EE94 File Offset: 0x0008D094
	public event Action<Effect> EffectRemoved;

	// Token: 0x1400003D RID: 61
	// (add) Token: 0x06001720 RID: 5920 RVA: 0x0008EECC File Offset: 0x0008D0CC
	// (remove) Token: 0x06001721 RID: 5921 RVA: 0x0008EF04 File Offset: 0x0008D104
	public event Action Destroyed;

	// Token: 0x1400003E RID: 62
	// (add) Token: 0x06001722 RID: 5922 RVA: 0x0008EF3C File Offset: 0x0008D13C
	// (remove) Token: 0x06001723 RID: 5923 RVA: 0x0008EF74 File Offset: 0x0008D174
	public event Action LevelUpdated;

	// Token: 0x1400003F RID: 63
	// (add) Token: 0x06001724 RID: 5924 RVA: 0x0008EFAC File Offset: 0x0008D1AC
	// (remove) Token: 0x06001725 RID: 5925 RVA: 0x0008EFE4 File Offset: 0x0008D1E4
	public event Action<int> ClassRankUpdated;

	// Token: 0x14000040 RID: 64
	// (add) Token: 0x06001726 RID: 5926 RVA: 0x0008F01C File Offset: 0x0008D21C
	// (remove) Token: 0x06001727 RID: 5927 RVA: 0x0008F054 File Offset: 0x0008D254
	public event Action<Entity.State, Entity.State> ServerStateChanged;

	// Token: 0x14000041 RID: 65
	// (add) Token: 0x06001728 RID: 5928 RVA: 0x0008F08C File Offset: 0x0008D28C
	// (remove) Token: 0x06001729 RID: 5929 RVA: 0x0008F0C4 File Offset: 0x0008D2C4
	public event Action PvpStateCheck;

	// Token: 0x14000042 RID: 66
	// (add) Token: 0x0600172A RID: 5930 RVA: 0x0008F0FC File Offset: 0x0008D2FC
	// (remove) Token: 0x0600172B RID: 5931 RVA: 0x0008F134 File Offset: 0x0008D334
	public event Action<Entity> VisualStateChanged;

	// Token: 0x14000043 RID: 67
	// (add) Token: 0x0600172C RID: 5932 RVA: 0x0008F16C File Offset: 0x0008D36C
	// (remove) Token: 0x0600172D RID: 5933 RVA: 0x0008F1A4 File Offset: 0x0008D3A4
	public event Action<SpellTemplate> Cast;

	// Token: 0x14000044 RID: 68
	// (add) Token: 0x0600172E RID: 5934 RVA: 0x0008F1DC File Offset: 0x0008D3DC
	// (remove) Token: 0x0600172F RID: 5935 RVA: 0x0008F214 File Offset: 0x0008D414
	public event Action ChargeEnded;

	// Token: 0x14000045 RID: 69
	// (add) Token: 0x06001730 RID: 5936 RVA: 0x0008F24C File Offset: 0x0008D44C
	// (remove) Token: 0x06001731 RID: 5937 RVA: 0x0008F284 File Offset: 0x0008D484
	public event Action CastCanceled;

	// Token: 0x14000046 RID: 70
	// (add) Token: 0x06001732 RID: 5938 RVA: 0x0008F2BC File Offset: 0x0008D4BC
	// (remove) Token: 0x06001733 RID: 5939 RVA: 0x0008F2F4 File Offset: 0x0008D4F4
	public event Action<SpellTemplate, float> ChargeStarted;

	// Token: 0x14000047 RID: 71
	// (add) Token: 0x06001734 RID: 5940 RVA: 0x0008F32C File Offset: 0x0008D52C
	// (remove) Token: 0x06001735 RID: 5941 RVA: 0x0008F364 File Offset: 0x0008D564
	public event Action<SpellTemplate, int, float> ChannelStarted;

	// Token: 0x14000048 RID: 72
	// (add) Token: 0x06001736 RID: 5942 RVA: 0x0008F39C File Offset: 0x0008D59C
	// (remove) Token: 0x06001737 RID: 5943 RVA: 0x0008F3D4 File Offset: 0x0008D5D4
	public event Action ChannelEnded;

	// Token: 0x14000049 RID: 73
	// (add) Token: 0x06001738 RID: 5944 RVA: 0x0008F40C File Offset: 0x0008D60C
	// (remove) Token: 0x06001739 RID: 5945 RVA: 0x0008F444 File Offset: 0x0008D644
	public event Action<bool> ChangeAFKStatus;

	// Token: 0x1400004A RID: 74
	// (add) Token: 0x0600173A RID: 5946 RVA: 0x0008F47C File Offset: 0x0008D67C
	// (remove) Token: 0x0600173B RID: 5947 RVA: 0x0008F4B4 File Offset: 0x0008D6B4
	public event Action<int> AoeDestroyed;

	// Token: 0x0600173C RID: 5948 RVA: 0x0008F4EC File Offset: 0x0008D6EC
	public Entity()
	{
		this.baseAsset = new EntityAsset();
		this.statsBaseline = new EntityStats();
		this.statsCurrent = new EntityStats();
		this.resists = new EntityResists();
	}

	// Token: 0x0600173D RID: 5949 RVA: 0x0008F610 File Offset: 0x0008D810
	public Entity(ComEntity comEntity)
	{
		this.statsBaseline = new EntityStats();
		this.statsCurrent = new EntityStats();
		this.resists = new EntityResists();
		this.ComSync(comEntity);
	}

	// Token: 0x0600173E RID: 5950 RVA: 0x0008F730 File Offset: 0x0008D930
	public virtual void ComSync(ComEntity comEntity)
	{
		this.ID = comEntity.ID;
		Player player = this as Player;
		if (player != null)
		{
			player.IsGuardian = comEntity.IsGuardian;
		}
		this.name = comEntity.name;
		this.Description = comEntity.Description;
		this.EquippedClassID = comEntity.ClassID;
		this.EquippedClassXP = comEntity.ClassXP;
		this.TotalClassRank = comEntity.TotalClassRank;
		this.level = comEntity.Level;
		this.XP = comEntity.XP;
		this.scaledLevel = comEntity.ScaledLevel;
		this.ExpectedTotalStat = comEntity.ExpectedStat;
		this.AccessLevel = comEntity.AccessLevel;
		this.Portrait = comEntity.Portrait;
		this.Title = comEntity.Title;
		this.TitleName = comEntity.TitleName;
		this.baseAsset = comEntity.baseAsset;
		if (this.baseAsset != null && this.baseAsset.NPCID == 0)
		{
			this.baseAsset.NPCID = comEntity.NPCID;
		}
		this.overrideAsset = comEntity.overrideAsset;
		this.LiveEventID = comEntity.LiveEventID;
		this.SpawnAnimation = comEntity.SpawnAnimation;
		this.AnimatorController = comEntity.AnimatorController;
		this.LiveEventSpawnTag = comEntity.LiveEventSpawnTag;
		if (!string.IsNullOrEmpty(this.LiveEventSpawnTag))
		{
			Game.Instance.LiveEventMonobehaviour.AddSpawn(this);
		}
		this.IsSheathed = comEntity.IsSheathed;
		this.combatRadius = comEntity.combatRadius;
		this.IsTargetReticleHidden = comEntity.IsTargetReticleHidden;
		this.areaID = comEntity.areaID;
		this.cellID = comEntity.cellID;
		this.position = new Vector3(comEntity.posX, comEntity.posY, comEntity.posZ);
		this.rotation = Quaternion.Euler(new Vector3(0f, comEntity.rotY, 0f));
		this.statsBaseline.SetValues(comEntity.statsBaseline);
		this.statsCurrent.SetValues(comEntity.statsCurrent);
		this.MarkAllStatsSynced(comEntity.seq);
		if (comEntity.resists != null)
		{
			this.resists.SetValues(comEntity.resists);
		}
		this.elements = comEntity.elements;
		this.isPvPFlagged = comEntity.isPvPFlagged;
		this.teamID = comEntity.teamID;
		this.visualState = comEntity.state;
		this.serverState = comEntity.state;
		this.react = comEntity.react;
		this.stateEmote = comEntity.stateEmote;
		this.phaseState = comEntity.phaseState;
		this.statusMap = comEntity.statusMap;
		this.spellCastData = comEntity.spellCastData;
		this.isAFK = comEntity.isAFK;
		this.isBoss = comEntity.IsBoss;
		this.SyncServerEffects(comEntity);
		this.RemoveAllEffects();
		if (comEntity.effects != null)
		{
			foreach (ComEffect e in comEntity.effects)
			{
				this.AddEffect(new Effect(e));
			}
		}
		this.RemoveAllAuras();
		if (comEntity.auras != null)
		{
			foreach (ComAura comAura in comEntity.auras)
			{
				this.AddAura(comAura);
			}
		}
		this.OnLevelUpdated();
		this.OnClassRankUpdated();
		this.OnStatUpdate();
	}

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x0600173F RID: 5951 RVA: 0x0008FA9C File Offset: 0x0008DC9C
	public string ElementString
	{
		get
		{
			return string.Join(",", (from p in this.elements
			select p.ToString()).ToArray<string>());
		}
	}

	// Token: 0x170002DD RID: 733
	// (get) Token: 0x06001740 RID: 5952 RVA: 0x0008FAD7 File Offset: 0x0008DCD7
	public virtual bool IsNamePlateHidden
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x06001741 RID: 5953 RVA: 0x0008FADA File Offset: 0x0008DCDA
	public virtual bool CanRotate
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x06001742 RID: 5954 RVA: 0x0008FADD File Offset: 0x0008DCDD
	public virtual bool CanMove
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002E0 RID: 736
	// (get) Token: 0x06001743 RID: 5955 RVA: 0x0008FAE0 File Offset: 0x0008DCE0
	public float WalkSpeed
	{
		get
		{
			return 0.25f * this.RunSpeed;
		}
	}

	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x06001744 RID: 5956 RVA: 0x0008FAEE File Offset: 0x0008DCEE
	public float BackpedalSpeed
	{
		get
		{
			return 0.6f * this.RunSpeed;
		}
	}

	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x06001745 RID: 5957 RVA: 0x0008FAFC File Offset: 0x0008DCFC
	public float SideSpeed
	{
		get
		{
			return 0.9f * this.RunSpeed;
		}
	}

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06001746 RID: 5958 RVA: 0x0008FB0A File Offset: 0x0008DD0A
	public float RunSpeed
	{
		get
		{
			return this.statsCurrent[Stat.RunSpeed];
		}
	}

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x06001747 RID: 5959 RVA: 0x0008FB1C File Offset: 0x0008DD1C
	public Transform CastSpot
	{
		get
		{
			if (this.entitySpots != null && this.entitySpots.CastSpot != null)
			{
				return this.entitySpots.CastSpot;
			}
			if (this.wrapper != null)
			{
				return this.wrapper.transform;
			}
			return null;
		}
	}

	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x06001748 RID: 5960 RVA: 0x0008FB71 File Offset: 0x0008DD71
	public Transform HitSpot
	{
		get
		{
			if (this.entitySpots != null && this.entitySpots.HitSpot != null)
			{
				return this.entitySpots.HitSpot;
			}
			return this.wrapper.transform;
		}
	}

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06001749 RID: 5961 RVA: 0x0008FBAB File Offset: 0x0008DDAB
	public virtual Transform HeadSpot
	{
		get
		{
			if (this.entitySpots != null && this.entitySpots.HeadSpot != null)
			{
				return this.entitySpots.HeadSpot;
			}
			return this.wrapper.transform;
		}
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x0600174A RID: 5962 RVA: 0x0008FBE5 File Offset: 0x0008DDE5
	public virtual Transform RightHandMount
	{
		get
		{
			if (this.entitySpots != null && this.entitySpots.RightWeaponMount != null)
			{
				return this.entitySpots.RightWeaponMount;
			}
			return this.wrapper.transform;
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x0600174B RID: 5963 RVA: 0x0008FC1F File Offset: 0x0008DE1F
	public virtual Transform LeftHandMount
	{
		get
		{
			if (this.entitySpots != null && this.entitySpots.LeftWeaponMount != null)
			{
				return this.entitySpots.LeftWeaponMount;
			}
			return this.wrapper.transform;
		}
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x0600174C RID: 5964 RVA: 0x0008FC59 File Offset: 0x0008DE59
	public virtual Transform CameraSpot
	{
		get
		{
			if (this.entitySpots != null && this.entitySpots.CameraSpot != null)
			{
				return this.entitySpots.CameraSpot;
			}
			return null;
		}
	}

	// Token: 0x0600174D RID: 5965 RVA: 0x0008FC89 File Offset: 0x0008DE89
	public Transform GetAttachPoint(Spellfx.AttachSpot spot)
	{
		switch (spot)
		{
		case Spellfx.AttachSpot.Head:
			return this.HeadSpot;
		case Spellfx.AttachSpot.Cast:
			return this.CastSpot;
		case Spellfx.AttachSpot.Hit:
			return this.HitSpot;
		default:
			return this.wrapper.transform;
		}
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x0600174E RID: 5966 RVA: 0x0008FCC1 File Offset: 0x0008DEC1
	// (set) Token: 0x0600174F RID: 5967 RVA: 0x0008FCC9 File Offset: 0x0008DEC9
	public int ScaledLevel
	{
		get
		{
			return this.scaledLevel;
		}
		set
		{
			this.scaledLevel = value;
		}
	}

	// Token: 0x170002EB RID: 747
	// (get) Token: 0x06001750 RID: 5968 RVA: 0x0008FCD2 File Offset: 0x0008DED2
	// (set) Token: 0x06001751 RID: 5969 RVA: 0x0008FCDA File Offset: 0x0008DEDA
	public int Level
	{
		get
		{
			return this.level;
		}
		set
		{
			this.level = value;
		}
	}

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x06001752 RID: 5970 RVA: 0x0008FCE4 File Offset: 0x0008DEE4
	public int DisplayLevel
	{
		get
		{
			int num = Entities.Instance.me.Level;
			int num2 = Entities.Instance.me.ScaledLevel;
			if (this.type == Entity.Type.NPC && num2 < num)
			{
				return this.Level + num - num2;
			}
			if (this.type == Entity.Type.Player && (Entities.Instance.me.DuelOpponentID == this.ID || Game.Instance.AreaData.HasPvp || Game.Instance.AreaData.IsPvpLobby))
			{
				return num;
			}
			return this.Level;
		}
	}

	// Token: 0x170002ED RID: 749
	// (get) Token: 0x06001753 RID: 5971 RVA: 0x0008FD73 File Offset: 0x0008DF73
	public Entity.Resource resource
	{
		get
		{
			if (this.CombatClass != null)
			{
				return this.CombatClass.Resource;
			}
			return Entity.Resource.None;
		}
	}

	// Token: 0x06001754 RID: 5972 RVA: 0x0008FD8A File Offset: 0x0008DF8A
	public int GetRelativeLevel(int areaScaleLevel, int referenceLevel)
	{
		if (areaScaleLevel < this.Level)
		{
			return (this.Level - areaScaleLevel + referenceLevel).Clamp(1, this.Level - 1);
		}
		return referenceLevel;
	}

	// Token: 0x06001755 RID: 5973 RVA: 0x0008FDAF File Offset: 0x0008DFAF
	public float GetStatModValue(StatMod mod)
	{
		return mod.flat + mod.percent * this.statsBaseline[mod.stat];
	}

	// Token: 0x170002EE RID: 750
	// (get) Token: 0x06001756 RID: 5974
	public abstract string ClassIcon { get; }

	// Token: 0x06001757 RID: 5975 RVA: 0x0008FDD0 File Offset: 0x0008DFD0
	public void SetClass(int classID)
	{
		this.EquippedClassID = classID;
		Action classUpdated = this.ClassUpdated;
		if (classUpdated != null)
		{
			classUpdated();
		}
		SpellFXContainer.mInstance.HandleImpactFX(this, "Beast_Bamf_Purple", this.isMe, null);
	}

	// Token: 0x06001758 RID: 5976 RVA: 0x0008FE04 File Offset: 0x0008E004
	private float GetDerivedStatValue(Stat baseStat, Stat bonusStat)
	{
		float derivedStartingValue = GameCurves.GetDerivedStartingValue(baseStat);
		float num = this.statsCurrent[bonusStat];
		float statWeight = GameCurves.GetStatWeight(baseStat);
		float extraStatWeight = GameCurves.GetExtraStatWeight(baseStat);
		float dynamicStatAmount = this.GetDynamicStatAmount(baseStat);
		float dynamicStatAmount2 = this.GetDynamicStatAmount(bonusStat);
		float num2 = this.statsCurrent[baseStat] + dynamicStatAmount;
		if (baseStat == Stat.Attack)
		{
			return derivedStartingValue + num2 * statWeight + num + dynamicStatAmount2;
		}
		float num3 = (this.type == Entity.Type.NPC) ? 0f : GameCurves.GetExpectedStatFromLevel((float)this.ScaledLevel);
		float num4 = (this.type == Entity.Type.NPC) ? 1f : 0.5f;
		float num5 = (float)this.ExpectedTotalStat * num4;
		float num6 = (num2 - num3) / num5;
		float num7 = (num6 > 1f) ? statWeight : (num6 * statWeight);
		float num8 = (num6 > 1f) ? ((num6 - 1f) * extraStatWeight) : 0f;
		return derivedStartingValue + num + dynamicStatAmount2 + num7 + num8;
	}

	// Token: 0x06001759 RID: 5977 RVA: 0x0008FEEC File Offset: 0x0008E0EC
	public float GetDynamicStatAmount(Stat stat)
	{
		List<StatMod> list = (from mod in this.effects.SelectMany((Effect e) => e.template.statMods)
		where mod.stat == stat && mod.IsDynamic
		select mod).ToList<StatMod>();
		if (list.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		float num2 = 1f - this.HealthPercent;
		foreach (StatMod statMod in list)
		{
			if (statMod.useInverseHealth)
			{
				num += this.GetStatModValue(statMod) * num2;
			}
		}
		return num;
	}

	// Token: 0x170002EF RID: 751
	// (get) Token: 0x0600175A RID: 5978 RVA: 0x0008FFBC File Offset: 0x0008E1BC
	public float Damage
	{
		get
		{
			return this.GetDerivedStatValue(Stat.Attack, Stat.DamageBonus);
		}
	}

	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x0600175B RID: 5979 RVA: 0x0008FFC7 File Offset: 0x0008E1C7
	public float Defense
	{
		get
		{
			return this.GetDerivedStatValue(Stat.Armor, Stat.DefenseBonus);
		}
	}

	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x0600175C RID: 5980 RVA: 0x0008FFD2 File Offset: 0x0008E1D2
	public float DodgeChance
	{
		get
		{
			return this.GetDerivedStatValue(Stat.Evasion, Stat.DodgeBonus);
		}
	}

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x0600175D RID: 5981 RVA: 0x0008FFDD File Offset: 0x0008E1DD
	public float CritChance
	{
		get
		{
			return this.GetDerivedStatValue(Stat.Crit, Stat.CritBonus);
		}
	}

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x0600175E RID: 5982 RVA: 0x0008FFE8 File Offset: 0x0008E1E8
	public float CastSpeed
	{
		get
		{
			return (1f - this.GetDerivedStatValue(Stat.Haste, Stat.CastSpeedBonus)).Clamp(0.1f, 10f);
		}
	}

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x0600175F RID: 5983 RVA: 0x00090009 File Offset: 0x0008E209
	public float SkillSpeed
	{
		get
		{
			return (1f - this.GetDerivedStatValue(Stat.Haste, Stat.SkillSpeedBonus)).Clamp(0.1f, 10f);
		}
	}

	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x06001760 RID: 5984 RVA: 0x0009002A File Offset: 0x0008E22A
	public float AASpeed
	{
		get
		{
			return (1f - this.GetDerivedStatValue(Stat.Haste, Stat.AASpeedBonus)).Clamp(0.1f, 10f);
		}
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x06001761 RID: 5985 RVA: 0x0009004C File Offset: 0x0008E24C
	public float HealthPercent
	{
		get
		{
			float num = this.statsCurrent[Stat.Health] / this.statsCurrent[Stat.MaxHealth];
			if (num <= 1f)
			{
				return num;
			}
			return 1f;
		}
	}

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x06001762 RID: 5986 RVA: 0x00090082 File Offset: 0x0008E282
	public float ResourcePercent
	{
		get
		{
			if (this.statsCurrent[Stat.MaxResource] == 0f)
			{
				return 1f;
			}
			return this.statsCurrent[Stat.Resource] / this.statsCurrent[Stat.MaxResource];
		}
	}

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x06001763 RID: 5987 RVA: 0x000900B6 File Offset: 0x0008E2B6
	// (set) Token: 0x06001764 RID: 5988 RVA: 0x000900C0 File Offset: 0x0008E2C0
	public Entity.State serverState
	{
		get
		{
			return this._serverState;
		}
		set
		{
			if (this._serverState != value)
			{
				Entity.State serverState = this._serverState;
				this._serverState = value;
				this.OnServerStateChanged(serverState, value);
			}
		}
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x06001765 RID: 5989 RVA: 0x000900EC File Offset: 0x0008E2EC
	// (set) Token: 0x06001766 RID: 5990 RVA: 0x000900F4 File Offset: 0x0008E2F4
	public Entity.State visualState
	{
		get
		{
			return this._visualState;
		}
		protected set
		{
			if (this._visualState != value)
			{
				this._visualState = value;
				this.OnVisualStateChanged();
			}
		}
	}

	// Token: 0x06001767 RID: 5991 RVA: 0x0009010C File Offset: 0x0008E30C
	protected virtual void OnServerStateChanged(Entity.State previousState, Entity.State newState)
	{
		Action<Entity.State, Entity.State> serverStateChanged = this.ServerStateChanged;
		if (serverStateChanged == null)
		{
			return;
		}
		serverStateChanged(previousState, newState);
	}

	// Token: 0x06001768 RID: 5992 RVA: 0x00090120 File Offset: 0x0008E320
	protected virtual void OnVisualStateChanged()
	{
		if (this.isMe && this.visualState == Entity.State.Dead)
		{
			AudioManager.PlaySfx("UI_Death");
		}
		Action<Entity> visualStateChanged = this.VisualStateChanged;
		if (visualStateChanged == null)
		{
			return;
		}
		visualStateChanged(this);
	}

	// Token: 0x06001769 RID: 5993 RVA: 0x0009014E File Offset: 0x0008E34E
	public void CheckPvpState()
	{
		Action pvpStateCheck = this.PvpStateCheck;
		if (pvpStateCheck == null)
		{
			return;
		}
		pvpStateCheck();
	}

	// Token: 0x0600176A RID: 5994
	public abstract bool CanAttack(Entity target);

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x0600176B RID: 5995
	public abstract bool IsInPvp { get; }

	// Token: 0x0600176C RID: 5996 RVA: 0x00090160 File Offset: 0x0008E360
	public bool CanAttackWithSpell(Entity spellTarget, SpellTemplate spellT)
	{
		foreach (SpellAction spellAction in spellT.GetStartingActions())
		{
			if (spellAction.IsCastable(this))
			{
				if (((this.CanAttack(spellTarget) && spellAction.isHarmful) || (!this.CanAttack(spellTarget) && !spellAction.isHarmful)) && spellAction.targetType != CombatSolver.TargetType.Self)
				{
					return true;
				}
				if (spellAction.stopIfReqsMet)
				{
					break;
				}
			}
		}
		return false;
	}

	// Token: 0x170002FB RID: 763
	// (get) Token: 0x0600176D RID: 5997 RVA: 0x000901FC File Offset: 0x0008E3FC
	// (set) Token: 0x0600176E RID: 5998 RVA: 0x00090204 File Offset: 0x0008E404
	public Entity Target
	{
		get
		{
			return this.target;
		}
		set
		{
			if (this.target == value)
			{
				if (this.target == null)
				{
					this.OnTargetUpdateEvent(this.target);
				}
				return;
			}
			if (this.target != null)
			{
				Action<Entity> targetDeselected = this.TargetDeselected;
				if (targetDeselected != null)
				{
					targetDeselected(this.target);
				}
				this.target.DeathEvent -= this.OnTargetDeath;
				this.target.Destroyed -= this.OnTargetDestroyed;
				if (this.isMe)
				{
					Entity target = this.target;
					target.ReactUpdated = (Action<Entity>)Delegate.Remove(target.ReactUpdated, new Action<Entity>(Game.Instance.UpdateTargetPortrait));
				}
				this.target = null;
				this.targetTransform = null;
			}
			if (value != null)
			{
				this.target = value;
				this.targetNode = null;
				this.targetTransform = this.target.wrapperTransform;
				this.target.DeathEvent += this.OnTargetDeath;
				this.target.Destroyed += this.OnTargetDestroyed;
				if (this.isMe)
				{
					Entity target2 = this.target;
					target2.ReactUpdated = (Action<Entity>)Delegate.Combine(target2.ReactUpdated, new Action<Entity>(Game.Instance.UpdateTargetPortrait));
				}
				this.ClearCombatEvents();
				Action<Entity> targetSelected = this.TargetSelected;
				if (targetSelected != null)
				{
					targetSelected(this.target);
				}
			}
			this.OnTargetUpdateEvent(this.target);
		}
	}

	// Token: 0x170002FC RID: 764
	// (get) Token: 0x0600176F RID: 5999 RVA: 0x0009036F File Offset: 0x0008E56F
	// (set) Token: 0x06001770 RID: 6000 RVA: 0x00090378 File Offset: 0x0008E578
	public ResourceNode TargetNode
	{
		get
		{
			return this.targetNode;
		}
		set
		{
			if (this.targetNode == value)
			{
				if (this.targetNode != null)
				{
					((ClientMovementController)Entities.Instance.me.moveController).TargetAutoRun(this.targetTransform, 6f, AutoRun.ResourceInteract);
				}
				return;
			}
			if (this.targetNode != null)
			{
				Action<ResourceNode> targetNodeDeselected = this.TargetNodeDeselected;
				if (targetNodeDeselected != null)
				{
					targetNodeDeselected(this.targetNode);
				}
				this.targetNode = null;
				this.targetTransform = null;
			}
			if (value != null)
			{
				this.target = null;
				this.targetNode = value;
				this.targetTransform = this.targetNode.transform;
				((ClientMovementController)Entities.Instance.me.moveController).TargetAutoRun(this.targetTransform, 6f, AutoRun.ResourceInteract);
				Action<ResourceNode> targetNodeSelected = this.TargetNodeSelected;
				if (targetNodeSelected != null)
				{
					targetNodeSelected(this.targetNode);
				}
			}
			Action<ResourceNode> targetNodeUpdated = this.TargetNodeUpdated;
			if (targetNodeUpdated == null)
			{
				return;
			}
			targetNodeUpdated(this.targetNode);
		}
	}

	// Token: 0x170002FD RID: 765
	// (get) Token: 0x06001771 RID: 6001 RVA: 0x00090474 File Offset: 0x0008E674
	// (set) Token: 0x06001772 RID: 6002 RVA: 0x0009047C File Offset: 0x0008E67C
	public Transform TargetTransform
	{
		get
		{
			return this.targetTransform;
		}
		private set
		{
			this.targetTransform = value;
		}
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x00090485 File Offset: 0x0008E685
	private void OnTargetDestroyed()
	{
		this.Target = null;
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x0009048E File Offset: 0x0008E68E
	private void OnTargetDeath(Entity _)
	{
		this.Target = null;
	}

	// Token: 0x06001775 RID: 6005 RVA: 0x00090498 File Offset: 0x0008E698
	public void SelectedByPlayer()
	{
		if (SettingsManager.IsTargetHighlightOn)
		{
			this.Highlight(this.GetReactionColor(Entities.Instance.me));
		}
		if (this.namePlate != null)
		{
			this.namePlate.SetMyTarget(true);
		}
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x000904E6 File Offset: 0x0008E6E6
	public void DeselectedByPlayer()
	{
		this.Unhighlight();
		if (this.namePlate != null)
		{
			this.namePlate.SetMyTarget(false);
		}
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x00090508 File Offset: 0x0008E708
	public void OnDeathEvent()
	{
		Action<Entity> deathEvent = this.DeathEvent;
		if (deathEvent == null)
		{
			return;
		}
		deathEvent(this);
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x0009051B File Offset: 0x0008E71B
	protected void OnTargetUpdateEvent(Entity e)
	{
		Action<Entity> targetUpdateEvent = this.TargetUpdateEvent;
		if (targetUpdateEvent == null)
		{
			return;
		}
		targetUpdateEvent(e);
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x0009052E File Offset: 0x0008E72E
	public void OnStatUpdate()
	{
		Action statUpdateEvent = this.StatUpdateEvent;
		if (statUpdateEvent == null)
		{
			return;
		}
		statUpdateEvent();
	}

	// Token: 0x0600177A RID: 6010 RVA: 0x00090540 File Offset: 0x0008E740
	public void OnLevelUpdated()
	{
		Action levelUpdated = this.LevelUpdated;
		if (levelUpdated == null)
		{
			return;
		}
		levelUpdated();
	}

	// Token: 0x0600177B RID: 6011 RVA: 0x00090552 File Offset: 0x0008E752
	public void OnClassRankUpdated()
	{
		Action<int> classRankUpdated = this.ClassRankUpdated;
		if (classRankUpdated == null)
		{
			return;
		}
		classRankUpdated(this.EquippedClassRank);
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x0009056A File Offset: 0x0008E76A
	public void OnDestroy()
	{
		Action destroyed = this.Destroyed;
		if (destroyed == null)
		{
			return;
		}
		destroyed();
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x0009057C File Offset: 0x0008E77C
	protected void OnChargeStart(SpellTemplate spellT, float chargeTime)
	{
		Action<SpellTemplate, float> chargeStarted = this.ChargeStarted;
		if (chargeStarted == null)
		{
			return;
		}
		chargeStarted(spellT, chargeTime);
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x00090590 File Offset: 0x0008E790
	protected void OnChargeEnd()
	{
		Action chargeEnded = this.ChargeEnded;
		if (chargeEnded == null)
		{
			return;
		}
		chargeEnded();
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x000905A2 File Offset: 0x0008E7A2
	protected void OnChannelStart(SpellTemplate spellT, int channelTicks, float channelTime)
	{
		Action<SpellTemplate, int, float> channelStarted = this.ChannelStarted;
		if (channelStarted == null)
		{
			return;
		}
		channelStarted(spellT, channelTicks, channelTime);
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x000905B7 File Offset: 0x0008E7B7
	protected void OnChannelEnd()
	{
		Action channelEnded = this.ChannelEnded;
		if (channelEnded == null)
		{
			return;
		}
		channelEnded();
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x000905C9 File Offset: 0x0008E7C9
	protected void OnCastCancel()
	{
		Action castCanceled = this.CastCanceled;
		if (castCanceled == null)
		{
			return;
		}
		castCanceled();
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x000905DC File Offset: 0x0008E7DC
	protected void OnRespawn()
	{
		PlayerAssetController playerAssetController = this.assetController as PlayerAssetController;
		if (playerAssetController != null)
		{
			playerAssetController.IsBlinking = true;
			playerAssetController.SetWeaponsMounted(this.IsSheathed);
		}
		Action respawnEvent = this.RespawnEvent;
		if (respawnEvent == null)
		{
			return;
		}
		respawnEvent();
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x00090621 File Offset: 0x0008E821
	protected void OnCast(SpellTemplate spellT)
	{
		Action<SpellTemplate> cast = this.Cast;
		if (cast == null)
		{
			return;
		}
		cast(spellT);
	}

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x06001784 RID: 6020 RVA: 0x00090634 File Offset: 0x0008E834
	public bool isMe
	{
		get
		{
			return this.entities.me == this;
		}
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x00090644 File Offset: 0x0008E844
	public virtual void Interact()
	{
		Entities.Instance.me.Target = this;
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x00090656 File Offset: 0x0008E856
	public void SetLevel(int level, int scaledLevel, int expectedTotalStat)
	{
		this.level = level;
		this.scaledLevel = scaledLevel;
		this.ExpectedTotalStat = expectedTotalStat;
		this.OnLevelUpdated();
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x00090673 File Offset: 0x0008E873
	public void SetClassXPAndTotalClassRank(int classXP, int totalClassRank)
	{
		this.EquippedClassXP = classXP;
		this.TotalClassRank = totalClassRank;
		this.OnClassRankUpdated();
	}

	// Token: 0x06001788 RID: 6024 RVA: 0x00090689 File Offset: 0x0008E889
	public void SetStats(int level, int scaledLevel, int expectedTotalStat, float[] statsBaseline, float[] statsCurrent)
	{
		this.level = level;
		this.scaledLevel = scaledLevel;
		this.OnLevelUpdated();
		this.ExpectedTotalStat = expectedTotalStat;
		this.statsBaseline.SetValues(statsBaseline);
		this.statsCurrent.SetValues(statsCurrent);
		this.OnStatUpdate();
	}

	// Token: 0x06001789 RID: 6025 RVA: 0x000906C6 File Offset: 0x0008E8C6
	public virtual void Dispose()
	{
		Debug.Log(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>close for '" + this.name + "'");
		this.Destroy();
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x000906E8 File Offset: 0x0008E8E8
	protected virtual void Destroy()
	{
		this.Target = null;
		this.TargetNode = null;
		if (this.assetController != null)
		{
			this.assetController.AssetUpdated -= this.OnAssetUpdated;
			this.assetController.OrbCreated -= this.OnOrbCreated;
		}
		Util.SafeDestroy(this.wrapper);
		this.wrapperTransform = null;
		this.wrapper = null;
		this.aaSmoothTrail = null;
		this.spellSmoothTrail = null;
		this.RemoveAllAuras();
		this.OnDestroy();
		this.DestroyNamePlate();
		if (this.baseAsset.equips.ContainsKey(EquipItemSlot.Pet))
		{
			this.UnequipPet();
		}
		SettingsManager.OtherPetsVisibleUpdated -= this.OnOtherPetsVisibleUpdated;
	}

	// Token: 0x170002FF RID: 767
	// (get) Token: 0x0600178B RID: 6027 RVA: 0x000907A5 File Offset: 0x0008E9A5
	public EntityAsset currentAsset
	{
		get
		{
			if (this.overrideAsset == null)
			{
				return this.baseAsset;
			}
			return this.overrideAsset;
		}
	}

	// Token: 0x0600178C RID: 6028 RVA: 0x000907BC File Offset: 0x0008E9BC
	private void _setupAssetController(AssetController aCont, EntityAsset asset)
	{
		aCont.Init(asset, this);
		aCont.SetRandomizedBones(this.effects.Any((Effect e) => e.template.randomizeBones));
		aCont.ApplyShaderFxAndParticles(this.CurrentShaderFx, this.CurrentEffectParticles);
		aCont.SetEntityScaleFactor(this.CurrentScaleFactor);
	}

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x0600178D RID: 6029 RVA: 0x00090820 File Offset: 0x0008EA20
	public bool shouldShowRider
	{
		get
		{
			return this.overrideAsset != null && this.overrideAsset.CastItem != null && this.overrideAsset.CastItem.Type == ItemType.Mount && (!SettingsManager.HideOtherRiders || (SettingsManager.HideOtherRiders && this == Entities.Instance.me));
		}
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x00090880 File Offset: 0x0008EA80
	public void SetupAssetController()
	{
		if (this.currentAsset.gender == "N")
		{
			UnityEngine.Object.Destroy(this.npcAssetController);
			this.npcAssetController = this.wrapper.AddComponent<NPCAssetController>();
			this.assetController = this.npcAssetController;
			if (this.shouldShowRider)
			{
				if (this.playerAssetController == null)
				{
					this.playerAssetController = this.wrapper.AddComponent<PlayerAssetController>();
					this._setupAssetController(this.playerAssetController, this.baseAsset);
				}
				if (this.overrideAsset.CastItem.IsRiderSheathed)
				{
					if (this.playerAssetController.CanSheathe())
					{
						this.playerAssetController.SetWeaponsMounted(true);
					}
					else
					{
						this.playerAssetController.HideWeaponGos(false);
					}
				}
				else
				{
					this.playerAssetController.SetWeaponsMounted(false);
				}
			}
			else
			{
				UnityEngine.Object.Destroy(this.playerAssetController);
			}
		}
		else
		{
			UnityEngine.Object.Destroy(this.npcAssetController);
			UnityEngine.Object.Destroy(this.playerAssetController);
			this.playerAssetController = this.wrapper.AddComponent<PlayerAssetController>();
			this.assetController = this.playerAssetController;
		}
		this._setupAssetController(this.assetController, this.currentAsset);
		this.assetController.AssetUpdated += this.OnAssetUpdated;
		this.assetController.OrbCreated += this.OnOrbCreated;
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x000909D3 File Offset: 0x0008EBD3
	public virtual void OnOrbCreated(GameObject asset)
	{
		this.entitySpots = asset.GetComponentInChildren<EntityAssetData>();
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x000909E4 File Offset: 0x0008EBE4
	public virtual void OnAssetUpdated(GameObject asset)
	{
		if (this.entitySpots != null)
		{
			EntityAssetData entityAssetData = this.entitySpots;
			entityAssetData.RunStepLand = (Action)Delegate.Remove(entityAssetData.RunStepLand, new Action(this.OnRunStepLand));
			EntityAssetData entityAssetData2 = this.entitySpots;
			entityAssetData2.JumpBegin = (Action)Delegate.Remove(entityAssetData2.JumpBegin, new Action(this.OnJumpBegin));
			EntityAssetData entityAssetData3 = this.entitySpots;
			entityAssetData3.JumpLand = (Action)Delegate.Remove(entityAssetData3.JumpLand, new Action(this.OnJumpLand));
			EntityAssetData entityAssetData4 = this.entitySpots;
			entityAssetData4.SpellImpact = (Action<int, int, float>)Delegate.Remove(entityAssetData4.SpellImpact, new Action<int, int, float>(this.HandleSpellImpactFrame));
			EntityAssetData entityAssetData5 = this.entitySpots;
			entityAssetData5.CastFx = (Action)Delegate.Remove(entityAssetData5.CastFx, new Action(this.OnSpellCastFXFrame));
			EntityAssetData entityAssetData6 = this.entitySpots;
			entityAssetData6.MakeProjectile = (Action<int, int, float>)Delegate.Remove(entityAssetData6.MakeProjectile, new Action<int, int, float>(this.HandleSpellProjectileFrame));
			EntityAssetData entityAssetData7 = this.entitySpots;
			entityAssetData7.TrailStart = (Action)Delegate.Remove(entityAssetData7.TrailStart, new Action(this.OnStartTrail));
			EntityAssetData entityAssetData8 = this.entitySpots;
			entityAssetData8.TrailEnd = (Action)Delegate.Remove(entityAssetData8.TrailEnd, new Action(this.OnEndTrail));
			EntityAssetData entityAssetData9 = this.entitySpots;
			entityAssetData9.Sheathe = (Action)Delegate.Remove(entityAssetData9.Sheathe, new Action(this.OnSheathe));
			EntityAssetData entityAssetData10 = this.entitySpots;
			entityAssetData10.Unsheathe = (Action)Delegate.Remove(entityAssetData10.Unsheathe, new Action(this.OnUnsheathe));
			this.entitySpots.UnsubcribeAllEventsFromEffectTriggerActions();
		}
		this.entitycontroller.SetAsset(asset);
		this.entitySpots = asset.GetComponentInChildren<EntityAssetData>();
		if (this.entitySpots == null)
		{
			Debug.LogError("EntitySpots not found on Entity: " + this.name, asset);
		}
		else
		{
			EntityAssetData entityAssetData11 = this.entitySpots;
			entityAssetData11.RunStepLand = (Action)Delegate.Combine(entityAssetData11.RunStepLand, new Action(this.OnRunStepLand));
			EntityAssetData entityAssetData12 = this.entitySpots;
			entityAssetData12.JumpBegin = (Action)Delegate.Combine(entityAssetData12.JumpBegin, new Action(this.OnJumpBegin));
			EntityAssetData entityAssetData13 = this.entitySpots;
			entityAssetData13.JumpLand = (Action)Delegate.Combine(entityAssetData13.JumpLand, new Action(this.OnJumpLand));
			EntityAssetData entityAssetData14 = this.entitySpots;
			entityAssetData14.SpellImpact = (Action<int, int, float>)Delegate.Combine(entityAssetData14.SpellImpact, new Action<int, int, float>(this.HandleSpellImpactFrame));
			EntityAssetData entityAssetData15 = this.entitySpots;
			entityAssetData15.CastFx = (Action)Delegate.Combine(entityAssetData15.CastFx, new Action(this.OnSpellCastFXFrame));
			EntityAssetData entityAssetData16 = this.entitySpots;
			entityAssetData16.MakeProjectile = (Action<int, int, float>)Delegate.Combine(entityAssetData16.MakeProjectile, new Action<int, int, float>(this.HandleSpellProjectileFrame));
			EntityAssetData entityAssetData17 = this.entitySpots;
			entityAssetData17.TrailStart = (Action)Delegate.Combine(entityAssetData17.TrailStart, new Action(this.OnStartTrail));
			EntityAssetData entityAssetData18 = this.entitySpots;
			entityAssetData18.TrailEnd = (Action)Delegate.Combine(entityAssetData18.TrailEnd, new Action(this.OnEndTrail));
			EntityAssetData entityAssetData19 = this.entitySpots;
			entityAssetData19.Sheathe = (Action)Delegate.Combine(entityAssetData19.Sheathe, new Action(this.OnSheathe));
			EntityAssetData entityAssetData20 = this.entitySpots;
			entityAssetData20.Unsheathe = (Action)Delegate.Combine(entityAssetData20.Unsheathe, new Action(this.OnUnsheathe));
			EntityAssetData entityAssetData21 = this.entitySpots;
			entityAssetData21.Animation3DSoundEventAction = (Action)Delegate.Combine(entityAssetData21.Animation3DSoundEventAction, new Action(this.HandleAnimation3DSoundEvent));
			EntityAssetData entityAssetData22 = this.entitySpots;
			entityAssetData22.Animation2DSoundEventAction = (Action)Delegate.Combine(entityAssetData22.Animation2DSoundEventAction, new Action(this.HandleAnimation2DSoundEvent));
			this.entitySpots.SubscribeEffectTriggerHandlers(this);
		}
		PlayerAssetController playerAssetController = this.playerAssetController;
		bool flag = playerAssetController != null && playerAssetController.IsEquipBestInProgress;
		if (this.stateEmote != 0 && !flag)
		{
			this.PlayEmote(this.stateEmote);
		}
		if (this.isAssetTransforming)
		{
			SpellFXContainer.mInstance.HandleImpactFX(this, "Beast_Bamf_Purple", this.isMe, null);
			SFXType sfxType = this.isMe ? SFXType.Me : SFXType.NotMe;
			if (this.entitycontroller.customSFXPlayer != null && this.entitycontroller.customSFXPlayer.HasTrackWithTag(MixerTrack.TagType.TRAVELFORM))
			{
				this.PlaySound(MixerTrack.TagType.TRAVELFORM, asset.transform, sfxType);
			}
			else
			{
				AudioManager.PlaySfx(new AudioClipSettings((this.overrideAsset != null) ? "sfx_engine_dragon_roar2" : "SFX_Engine_impact_magic", sfxType, 0f, null, asset.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
			}
			if (this.overrideAsset == null)
			{
				this.isAssetTransforming = false;
			}
		}
		this.BuildWeaponTrails();
		this.BuildNamePlate();
		this.PlayDelayedAnimation();
	}

	// Token: 0x17000301 RID: 769
	// (get) Token: 0x06001791 RID: 6033 RVA: 0x00090EB4 File Offset: 0x0008F0B4
	private float CurrentScaleFactor
	{
		get
		{
			List<float> list = (from e in this.effects
			where e.template.entityScaleFactor > 0f
			select 1f + (e.template.entityScaleFactor - 1f) * (float)e.stacks).ToList<float>();
			float num = 1f;
			foreach (float num2 in list)
			{
				num *= num2;
			}
			return Mathf.Max(num, 0.25f);
		}
	}

	// Token: 0x17000302 RID: 770
	// (get) Token: 0x06001792 RID: 6034 RVA: 0x00090F64 File Offset: 0x0008F164
	public Hashtable CurrentShaderFx
	{
		get
		{
			List<Hashtable> list = (from p in this.effects
			where p.template.shaderFX != null
			select p.template.shaderFX).ToList<Hashtable>();
			EffectTemplate.ShaderFxType shaderFxType = EffectTemplate.ShaderFxType.None;
			Hashtable result = null;
			if (list != null && list.Count > 0)
			{
				foreach (Hashtable hashtable in list)
				{
					try
					{
						EffectTemplate.ShaderFxType shaderFxType2 = (EffectTemplate.ShaderFxType)Enum.Parse(typeof(EffectTemplate.ShaderFxType), (string)hashtable["Type"]);
						if (shaderFxType2 > shaderFxType)
						{
							shaderFxType = shaderFxType2;
							result = hashtable;
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
			}
			return result;
		}
	}

	// Token: 0x17000303 RID: 771
	// (get) Token: 0x06001793 RID: 6035 RVA: 0x00091058 File Offset: 0x0008F258
	public List<string> CurrentEffectParticles
	{
		get
		{
			return (from p in this.effects
			where p.template.type != EffectTemplate.EffectType.Passive && !string.IsNullOrEmpty(p.template.particleFX)
			select p.template.particleFX).Distinct<string>().ToList<string>();
		}
	}

	// Token: 0x06001794 RID: 6036 RVA: 0x000910BD File Offset: 0x0008F2BD
	public bool HasStatus(Entity.StatusType statusType)
	{
		return (this.statusMap & statusType) > Entity.StatusType.None;
	}

	// Token: 0x06001795 RID: 6037 RVA: 0x000910CC File Offset: 0x0008F2CC
	public Vector3 GetWeaponDirection()
	{
		Vector3 a = Game.Instance.cam.transform.InverseTransformPoint(this.assetController.GetWeaponTipLocation());
		Vector3 b = Game.Instance.cam.transform.InverseTransformPoint(this.assetController.GetWeaponTipLastLocation());
		return a - b;
	}

	// Token: 0x06001796 RID: 6038 RVA: 0x00091120 File Offset: 0x0008F320
	private void BuildWeaponTrails()
	{
		PlayerAssetController playerAssetController = this.assetController as PlayerAssetController;
		if (playerAssetController != null && playerAssetController.weaponGO != null && this.currentAsset.WeaponRequired == EquipItemSlot.Weapon)
		{
			Mesh mesh = null;
			MeshFilter component = playerAssetController.weaponGO.GetComponent<MeshFilter>();
			if (component != null)
			{
				mesh = component.sharedMesh;
			}
			else
			{
				SkinnedMeshRenderer component2 = playerAssetController.weaponGO.GetComponent<SkinnedMeshRenderer>();
				if (component2 != null)
				{
					mesh = component2.sharedMesh;
				}
			}
			if (mesh != null)
			{
				Vector3 a = new Vector3(mesh.bounds.center.x, mesh.bounds.center.y, mesh.bounds.center.z + mesh.bounds.extents.z);
				float valueStart = Mathf.Clamp(a.magnitude, 0.1f, 0.9f);
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("TrailAA"));
				gameObject.transform.SetParent(playerAssetController.weaponGO.transform, false);
				gameObject.transform.localPosition = a * 1.2f;
				this.aaSmoothTrail = gameObject.GetComponent<SmoothTrail>();
				this.aaSmoothTrail.TrailData.SizeOverLife = AnimationCurve.EaseInOut(0f, valueStart, 1f, 0f);
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("TrailSpell"));
				gameObject2.transform.SetParent(playerAssetController.weaponGO.transform, false);
				gameObject2.transform.localPosition = a * 1.2f;
				this.spellSmoothTrail = gameObject2.GetComponent<SmoothTrail>();
				this.spellSmoothTrail.TrailData.SizeOverLife = AnimationCurve.EaseInOut(0f, valueStart, 1f, 0f);
			}
		}
	}

	// Token: 0x06001797 RID: 6039 RVA: 0x00091308 File Offset: 0x0008F508
	public virtual void BuildNamePlate()
	{
		if (this.namePlate != null)
		{
			NamePlates.Destroy(this.namePlate);
		}
		this.namePlate = NamePlates.Create(this);
	}

	// Token: 0x06001798 RID: 6040 RVA: 0x0009132F File Offset: 0x0008F52F
	public void DestroyNamePlate()
	{
		if (this.namePlate != null)
		{
			NamePlates.Destroy(this.namePlate);
			this.namePlate = null;
		}
	}

	// Token: 0x06001799 RID: 6041
	protected abstract string GetChargeAnimationBySpell(SpellTemplate spellT, SpellAction spellAction);

	// Token: 0x0600179A RID: 6042
	protected abstract List<string> GetSpellAnimations(SpellTemplate spellT, SpellAction spellAction);

	// Token: 0x0600179B RID: 6043 RVA: 0x00091354 File Offset: 0x0008F554
	private void OnSheathe()
	{
		PlayerAssetController playerAssetController = this.assetController as PlayerAssetController;
		if (playerAssetController != null)
		{
			playerAssetController.SetWeaponsMounted(true);
		}
	}

	// Token: 0x0600179C RID: 6044 RVA: 0x00091378 File Offset: 0x0008F578
	private void OnUnsheathe()
	{
		PlayerAssetController playerAssetController = this.assetController as PlayerAssetController;
		if (playerAssetController != null)
		{
			playerAssetController.SetWeaponsMounted(false);
		}
	}

	// Token: 0x0600179D RID: 6045 RVA: 0x0009139B File Offset: 0x0008F59B
	private void OnRunStepLand()
	{
		this.PlayFootStepSfx();
	}

	// Token: 0x0600179E RID: 6046 RVA: 0x000913A3 File Offset: 0x0008F5A3
	private void OnJumpBegin()
	{
		this.PlayFootStepSfx();
	}

	// Token: 0x0600179F RID: 6047 RVA: 0x000913AC File Offset: 0x0008F5AC
	private void OnJumpLand()
	{
		AudioManager.PlaySfx(new AudioClipSettings("Player_Jump", AudioClipSettings.CombatSfxType(this.isMe), 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x060017A0 RID: 6048 RVA: 0x00091400 File Offset: 0x0008F600
	private void PlayFootStepSfx()
	{
		AudioManager.PlaySfx(new AudioClipSettings(ArtixRandom.GetElementOfList<string>(this.stepSounds), AudioClipSettings.CombatSfxType(this.isMe), 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x060017A1 RID: 6049 RVA: 0x00091458 File Offset: 0x0008F658
	public void SetPosRot(float x, float y, float z, float rotY)
	{
		this.position = new Vector3(x, y, z);
		this.rotation = Quaternion.Euler(0f, rotY, 0f);
		if (this.wrapper != null)
		{
			this.wrapper.transform.position = this.position;
			this.wrapper.transform.rotation = this.rotation;
		}
	}

	// Token: 0x060017A2 RID: 6050 RVA: 0x000914C4 File Offset: 0x0008F6C4
	public void Teleport(float x, float y, float z, float rotY)
	{
		if (this.wrapper != null)
		{
			AudioManager.PlaySfx(new AudioClipSettings("sfx_engine_teleport", AudioClipSettings.CombatSfxType(this.isMe), 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
		}
		this.SetPosRot(x, y, z, rotY);
		if (this.moveController != null)
		{
			this.moveController.Stop();
		}
		if (this.entitycontroller != null)
		{
			this.entitycontroller.StopDash();
		}
	}

	// Token: 0x060017A3 RID: 6051 RVA: 0x00091560 File Offset: 0x0008F760
	public void UpdateCustomization(string hairColor, string skinColorA, string skinColorB, string eyeColor, string lipColor, string browColor, int hair, int braid, int stache, int beard)
	{
		this.UpdateAsset(new EntityAsset(this.baseAsset)
		{
			ColorHair = hairColor,
			ColorSkinA = skinColorA,
			ColorSkinB = skinColorB,
			ColorEye = eyeColor,
			ColorLip = lipColor,
			ColorBrow = browColor,
			Hair = hair,
			Braid = braid,
			Stache = stache,
			Beard = beard
		});
	}

	// Token: 0x060017A4 RID: 6052 RVA: 0x000915D0 File Offset: 0x0008F7D0
	public void UpdateGender(string gender)
	{
		this.UpdateAsset(new EntityAsset(this.baseAsset)
		{
			gender = gender
		});
	}

	// Token: 0x1400004B RID: 75
	// (add) Token: 0x060017A5 RID: 6053 RVA: 0x000915F8 File Offset: 0x0008F7F8
	// (remove) Token: 0x060017A6 RID: 6054 RVA: 0x00091630 File Offset: 0x0008F830
	public event Action BaseAssetChanged;

	// Token: 0x060017A7 RID: 6055 RVA: 0x00091668 File Offset: 0x0008F868
	public void UpdateAsset(EntityAsset asset)
	{
		this.baseAsset = asset;
		Action baseAssetChanged = this.BaseAssetChanged;
		if (baseAssetChanged != null)
		{
			baseAssetChanged();
		}
		this.InterruptKeyframeSpell();
		EntityAsset entityAsset = this.overrideAsset;
		bool flag;
		if (entityAsset == null)
		{
			flag = false;
		}
		else
		{
			Item castItem = entityAsset.CastItem;
			if (castItem == null)
			{
				flag = false;
			}
			else
			{
				ItemType itemType = castItem.Type;
				flag = true;
			}
		}
		if (flag && this.overrideAsset.CastItem.Type != ItemType.Mount)
		{
			return;
		}
		if (asset.gender != "N" && this.playerAssetController != null)
		{
			this.playerAssetController.RequestLook(this.baseAsset);
			return;
		}
		this.assetController.Init(this.baseAsset, this);
		this.assetController.Load();
	}

	// Token: 0x060017A8 RID: 6056 RVA: 0x0009171C File Offset: 0x0008F91C
	public void UpdateWeaponAsset(EquipItem equipItem)
	{
		this.baseAsset.equips[equipItem.EquipSlot] = equipItem;
		Action baseAssetChanged = this.BaseAssetChanged;
		if (baseAssetChanged != null)
		{
			baseAssetChanged();
		}
		AssetController assetController;
		if (this.playerAssetController != null)
		{
			assetController = this.playerAssetController;
		}
		else
		{
			assetController = this.assetController;
		}
		if (assetController == null)
		{
			return;
		}
		assetController.RequestHand(EquipItemSlot.Weapon, this.baseAsset);
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x00091788 File Offset: 0x0008F988
	public void UpdateToolAsset(EquipItem equipItem)
	{
		this.baseAsset.equips[equipItem.EquipSlot] = equipItem;
		Action baseAssetChanged = this.BaseAssetChanged;
		if (baseAssetChanged != null)
		{
			baseAssetChanged();
		}
		if (this.assetController != null && this.overrideAsset == null)
		{
			this.assetController.RequestHand(equipItem.EquipSlot, this.baseAsset);
		}
	}

	// Token: 0x060017AA RID: 6058 RVA: 0x000917EA File Offset: 0x0008F9EA
	public void UpdateOverrideAsset(EntityAsset asset)
	{
		EntityController entityController = this.entitycontroller;
		if (entityController == null)
		{
			return;
		}
		entityController.UpdateOverrideAsset(asset);
	}

	// Token: 0x060017AB RID: 6059 RVA: 0x00091800 File Offset: 0x0008FA00
	public void BuildController()
	{
		this.entitycontroller = this.wrapper.AddComponent<EntityController>();
		this.entitycontroller.Init(this);
		if (this.isMe)
		{
			this.moveController = this.wrapper.AddComponent<OmniMovementController>();
		}
		else if (this.type == Entity.Type.Player)
		{
			this.moveController = this.wrapper.AddComponent<RemoteMovementController>();
		}
		else
		{
			this.moveController = this.wrapper.AddComponent<NPCMovementController>();
		}
		this.SetupAssetController();
		if (this.baseAsset.equips.ContainsKey(EquipItemSlot.Pet))
		{
			this.EquipPet(this.baseAsset.equips[EquipItemSlot.Pet]);
		}
		SettingsManager.OtherPetsVisibleUpdated += this.OnOtherPetsVisibleUpdated;
		NPCAssetController npcAssetController = this.npcAssetController;
		if (npcAssetController != null)
		{
			npcAssetController.Load();
		}
		PlayerAssetController playerAssetController = this.playerAssetController;
		if (playerAssetController == null)
		{
			return;
		}
		playerAssetController.Load();
	}

	// Token: 0x060017AC RID: 6060 RVA: 0x000918D8 File Offset: 0x0008FAD8
	public void SetWrapper(GameObject newWrapper)
	{
		this.wrapper = newWrapper;
		this.wrapperTransform = newWrapper.transform;
		int layer;
		if (this.type == Entity.Type.NPC)
		{
			layer = Layers.NPCS;
		}
		else if (this.isMe)
		{
			layer = Layers.PLAYER_ME;
		}
		else
		{
			layer = Layers.OTHER_PLAYERS;
		}
		newWrapper.SetLayerRecursively(layer);
	}

	// Token: 0x060017AD RID: 6061 RVA: 0x00091926 File Offset: 0x0008FB26
	public void SetCamera(Camera mainCamera)
	{
		this.mainCamera = mainCamera;
	}

	// Token: 0x060017AE RID: 6062 RVA: 0x0009192F File Offset: 0x0008FB2F
	public void UpdatePortrait(int portrait)
	{
		this.Portrait = portrait;
		Action<int> portraitUpdated = this.PortraitUpdated;
		if (portraitUpdated == null)
		{
			return;
		}
		portraitUpdated(this.Portrait);
	}

	// Token: 0x060017AF RID: 6063 RVA: 0x0009194E File Offset: 0x0008FB4E
	public void UpdateTitle(int badgeID, string titleName)
	{
		this.Title = badgeID;
		this.TitleName = titleName;
		Action<int, string> titleUpdated = this.TitleUpdated;
		if (titleUpdated == null)
		{
			return;
		}
		titleUpdated(this.Title, this.TitleName);
	}

	// Token: 0x060017B0 RID: 6064 RVA: 0x0009197A File Offset: 0x0008FB7A
	public void setSpawnPosRot(Vector3 pos, float rotY)
	{
		this.position = pos;
		this.rotation = Quaternion.AngleAxis(rotY, Vector3.up);
	}

	// Token: 0x060017B1 RID: 6065 RVA: 0x00091994 File Offset: 0x0008FB94
	public void setSpawnPosRot(Vector3 pos, Quaternion qrotation)
	{
		this.position = pos;
		this.rotation = qrotation;
	}

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x060017B2 RID: 6066 RVA: 0x000919A4 File Offset: 0x0008FBA4
	public Vector3 spawnPostion
	{
		get
		{
			return this.position;
		}
	}

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x060017B3 RID: 6067 RVA: 0x000919AC File Offset: 0x0008FBAC
	public Quaternion spawnRotation
	{
		get
		{
			return this.rotation;
		}
	}

	// Token: 0x17000306 RID: 774
	// (get) Token: 0x060017B4 RID: 6068 RVA: 0x000919B4 File Offset: 0x0008FBB4
	public bool IsCharging
	{
		get
		{
			SpellCastData spellCastData = this.spellCastData;
			return spellCastData != null && spellCastData.state == SpellCastData.State.Charging;
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x060017B5 RID: 6069 RVA: 0x000919CC File Offset: 0x0008FBCC
	public bool IsChargingAoe
	{
		get
		{
			SpellCastData spellCastData = this.spellCastData;
			if (((spellCastData != null) ? spellCastData.spellT : null) == null)
			{
				return false;
			}
			SpellAction firstCastableAction = this.spellCastData.spellT.GetFirstCastableAction(this);
			return (firstCastableAction.isAoe || firstCastableAction.makesAura) && this.IsCharging;
		}
	}

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x060017B6 RID: 6070 RVA: 0x00091A19 File Offset: 0x0008FC19
	public bool IsChanneling
	{
		get
		{
			SpellCastData spellCastData = this.spellCastData;
			return spellCastData != null && spellCastData.state == SpellCastData.State.Channeling;
		}
	}

	// Token: 0x060017B7 RID: 6071 RVA: 0x00091A30 File Offset: 0x0008FC30
	public void StartCharge(SpellTemplate spellT, SpellAction spellAction, float chargeTime)
	{
		if (this.stateEmote != 0)
		{
			this.ClearEmoteFx();
		}
		if (chargeTime > 0f)
		{
			ProjectionController.ShowSpellProjections(this, spellT, ProjectionController.TelegraphType.SpellCharge, chargeTime);
		}
		this.OnChargeStart(spellT, chargeTime);
		this.ClearCombatEvents();
		if (this.wrapper == null)
		{
			return;
		}
		EntityAnimation entityAnimation = EntityAnimations.Get(this.GetChargeAnimationBySpell(spellT, spellAction));
		entityAnimation.priority = 10;
		entityAnimation.blockMovement = spellT.blockMove;
		this.PlayAnimation(entityAnimation, 0f, false, this.CastSpeed, -1f);
		this.chargeProjectile = SpellFXContainer.mInstance.CreateCastSpotFX(this, spellT, chargeTime);
		if (!string.IsNullOrEmpty(spellT.chargeFX))
		{
			SpellFXContainer.mInstance.CreateEntityFX(this, this.isMe, spellT.chargeFX, null, spellT, spellAction, true);
		}
		SFXType sfxType = (this.isMe || (this.Target != null && this.Target.isMe)) ? SFXType.MyCombat : SFXType.Combat;
		if (this.isBoss)
		{
			sfxType = SFXType.Boss;
		}
		AudioManager.PlaySfx(new AudioClipSettings(spellT.chargeSFX, sfxType, 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x060017B8 RID: 6072 RVA: 0x00091B60 File Offset: 0x0008FD60
	public void HandleCast(SpellTemplate spellT, SpellAction spellAction, List<Entity> targets)
	{
		if (this.spellCastData != null)
		{
			try
			{
				if (this.spellCastData.spellTemplateID == spellT.ID && this.IsCharging)
				{
					this.OnChargeEnd();
				}
				else
				{
					ProjectionController.ShowSpellProjections(this, spellT, ProjectionController.TelegraphType.SpellCast, 0f);
				}
				if (this.IsChanneling)
				{
					this.OnChannelStart(spellT, spellAction.channel.tickCount, this.spellCastData.channelTime);
				}
			}
			finally
			{
				if (!this.IsChanneling)
				{
					this.spellCastData = null;
				}
			}
		}
		this.OnCast(spellT);
		if (this.wrapper == null || this.assetController.IsOrb)
		{
			this.InterruptKeyframeSpell();
			return;
		}
		this.QueueSpellAnimations(spellT, spellAction, targets);
		if (this.serverState != Entity.State.Dead)
		{
			this.visualState = this.serverState;
		}
		float chargeTime = spellT.GetChargeTime(this);
		if (chargeTime <= 0f)
		{
			this.chargeProjectile = SpellFXContainer.mInstance.CreateCastSpotFX(this, spellT, chargeTime);
			SFXType sfxType = (this.isMe || (this.Target != null && this.Target.isMe)) ? SFXType.MyCombat : SFXType.Combat;
			if (this.isBoss)
			{
				sfxType = SFXType.Boss;
			}
			AudioManager.PlaySfx(new AudioClipSettings(spellT.chargeSFX, sfxType, 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
		}
		if (spellT.impactOnCast && !this.IsChanneling && this.keyframeSpellData != null && this.keyframeSpellData.spellT.ID == spellT.ID)
		{
			this.OnSpellCastFXFrame();
			if (this.keyframeSpellData.spellAction.isProjectile)
			{
				this.HandleSpellProjectile(this.keyframeSpellData, this.keyframeSpellData.currentImpact + 1, 1f);
			}
			else
			{
				this.HandleSpellImpact(this.keyframeSpellData, Entity.ImpactSource.Animation, this.keyframeSpellData.currentImpact + 1, 1f);
			}
		}
		this.UpdateLastSpellCast(spellT);
	}

	// Token: 0x060017B9 RID: 6073 RVA: 0x00091D58 File Offset: 0x0008FF58
	public void EndCharge()
	{
		if (this.spellCastData == null || this.IsChanneling)
		{
			return;
		}
		bool isCharging = this.IsCharging;
		this.spellCastData = null;
		if (!isCharging)
		{
			return;
		}
		try
		{
			this.OnChargeEnd();
		}
		finally
		{
			EntityController entityController = this.entitycontroller;
			if (entityController != null)
			{
				entityController.CancelAction();
			}
			if (this.chargeProjectile != null)
			{
				Util.SafeDestroy(this.chargeProjectile);
			}
		}
	}

	// Token: 0x060017BA RID: 6074 RVA: 0x00091DCC File Offset: 0x0008FFCC
	public void EndChannel()
	{
		this.spellCastData = null;
		EntityController entityController = this.entitycontroller;
		if (entityController != null)
		{
			entityController.CancelAction();
		}
		this.OnChannelEnd();
	}

	// Token: 0x060017BB RID: 6075 RVA: 0x00091DEC File Offset: 0x0008FFEC
	public void HandleChannelTick(KeyframeSpellData tickData, SpellAction tickAction)
	{
		if (tickAction.animsOverride.Length == 0 || tickAction.delay > 0f || this.wrapper == null || this.entitycontroller == null || this.assetController.IsOrb)
		{
			this.StartNewActionImpact(tickData, tickAction, Entity.ImpactSource.Animation);
			return;
		}
		KeyframeSpellData keyframeSpellData = new KeyframeSpellData(tickData.entityUpdates, this, tickData.spellT, tickData.GetActionTargets(tickAction), tickData.aoeLocations, false)
		{
			spellAction = tickAction,
			isChannelTick = true,
			hasCastFxPlayed = true
		};
		this.StoreKeyframeSpellData(keyframeSpellData);
		this.PlaySpellAnimations(tickData.spellT, new List<string>(tickAction.animsOverride), keyframeSpellData.targets);
	}

	// Token: 0x060017BC RID: 6076 RVA: 0x00091E9C File Offset: 0x0009009C
	public void QueueSpellAnimations(SpellTemplate spellT, SpellAction spellAction, List<Entity> targets)
	{
		this.PlaySpellAnimations(spellT, this.GetSpellAnimations(spellT, spellAction), targets);
	}

	// Token: 0x060017BD RID: 6077 RVA: 0x00091EB0 File Offset: 0x000900B0
	private void PlaySpellAnimations(SpellTemplate spellT, List<string> sourceAnims, List<Entity> targets)
	{
		if (sourceAnims.Count == 0)
		{
			return;
		}
		sourceAnims = new List<string>
		{
			ArtixRandom.GetElementOfList<string>(sourceAnims)
		};
		float num = 0f;
		for (int i = 0; i < sourceAnims.Count; i++)
		{
			string[] array = sourceAnims[i].Split(',', StringSplitOptions.None);
			CasterSequencedEvent casterSequencedEvent = new CasterSequencedEvent
			{
				targets = targets,
				spellT = spellT,
				animLabel = array[0],
				time = Time.time + num,
				castSpeed = (spellT.isAA ? this.AASpeed : this.SkillSpeed)
			};
			if (array.Length > 1)
			{
				casterSequencedEvent.length = float.Parse(array[1]);
			}
			num += casterSequencedEvent.length;
			if (i == 0)
			{
				this.ClearCombatEvents();
				this.HandleCasterSequencedEvent(casterSequencedEvent);
			}
			else
			{
				this.AddEvent(casterSequencedEvent);
			}
		}
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x00091F84 File Offset: 0x00090184
	private bool ShouldSpellPlayImpactFx(KeyframeSpellData spellData, int totalImpacts)
	{
		int num = spellData.spellAction.onlyShowLastImpactFX ? totalImpacts : 1;
		return (spellData.spellAction.usesFXImpacts && spellData.fxImpacts == 0 && spellData.currentImpact == num) || (!spellData.spellAction.usesFXImpacts && ((spellData.currentImpact == totalImpacts && spellData.spellAction.onlyShowLastImpactFX) || !spellData.spellAction.onlyShowLastImpactFX));
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x00091FF8 File Offset: 0x000901F8
	protected bool ShouldSpellUseAltAnim(SpellTemplate spellT)
	{
		return spellT.animsAlt.Length != 0 && this.lastSpell == spellT && this.lastSpellRecasts % 2U == 0U;
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x0009201C File Offset: 0x0009021C
	protected bool ShouldSpellUseRepeatAnim(SpellTemplate spellT)
	{
		return spellT.animsRepeat.Length != 0 && this.lastSpell == spellT && this.entitycontroller != null && (this.entitycontroller.IsCurrentAction(spellT.anims) || this.entitycontroller.IsCurrentAction(spellT.animsRepeat));
	}

	// Token: 0x060017C1 RID: 6081 RVA: 0x00092071 File Offset: 0x00090271
	private void UpdateLastSpellCast(SpellTemplate spellT)
	{
		if (this.lastSpell == spellT)
		{
			this.lastSpellRecasts += 1U;
		}
		else
		{
			this.lastSpellRecasts = 0U;
		}
		this.lastSpell = spellT;
	}

	// Token: 0x060017C2 RID: 6082 RVA: 0x0009209C File Offset: 0x0009029C
	public void StoreKeyframeSpellData(KeyframeSpellData newSpellData)
	{
		if (this.entitycontroller == null || this.entitycontroller.IsDoingPriorityAnimation(newSpellData.spellT))
		{
			newSpellData.wasInterrupted = true;
			this.HandleSpellImpact(newSpellData, Entity.ImpactSource.Animation, newSpellData.currentImpact + 1, 1f);
			return;
		}
		if (this.IsChanneling && !newSpellData.isChannelTick && this.GetSpellAnimations(newSpellData.spellT, newSpellData.spellAction).Count == 0)
		{
			this.HandleSpellImpact(newSpellData, Entity.ImpactSource.Animation, newSpellData.currentImpact + 1, 1f);
			return;
		}
		this.InterruptKeyframeSpell();
		this.keyframeSpellData = newSpellData;
		if (!this.IsChanneling || newSpellData.isChannelTick)
		{
			KeyframeDataTimeoutEvent evt = new KeyframeDataTimeoutEvent
			{
				time = Time.time + 5f,
				frameData = this.keyframeSpellData
			};
			this.AddEvent(evt);
		}
	}

	// Token: 0x060017C3 RID: 6083 RVA: 0x0009216D File Offset: 0x0009036D
	public void ClearKeyframeSpellData()
	{
		this.FlushUnappliedKeyframeStats(this.keyframeSpellData);
		this.keyframeSpellData = null;
	}

	// Token: 0x060017C4 RID: 6084 RVA: 0x00092184 File Offset: 0x00090384
	private void FlushUnappliedKeyframeStats(KeyframeSpellData spellData)
	{
		if (spellData == null || spellData.currentImpact > 0 || spellData.fxImpacts > 0 || spellData.hasProjectileLaunched)
		{
			return;
		}
		foreach (ComEntityUpdate comEntityUpdate in spellData.entityUpdates)
		{
			Entity entity = this.entities.GetEntity(comEntityUpdate.entityType, comEntityUpdate.entityID);
			if (entity != null)
			{
				entity.ApplyStatValues(comEntityUpdate, null);
			}
		}
	}

	// Token: 0x060017C5 RID: 6085 RVA: 0x00092214 File Offset: 0x00090414
	public void InterruptKeyframeSpell()
	{
		if (this.keyframeSpellData == null)
		{
			return;
		}
		if (!this.keyframeSpellData.AreImpactsDone())
		{
			if (this.keyframeSpellData.spellAction.isProjectile && this.keyframeSpellData.hasProjectileLaunched)
			{
				this.keyframeSpellData.totalImpacts = this.keyframeSpellData.currentImpact + 1;
			}
			else
			{
				this.keyframeSpellData.wasInterrupted = true;
				this.entitycontroller.InterruptAnimation();
				if (this.keyframeSpellData.spellAction.isProjectile)
				{
					this.HandleSpellProjectile(this.keyframeSpellData, this.keyframeSpellData.currentImpact + 1, 1f);
				}
				else
				{
					this.HandleSpellImpact(this.keyframeSpellData, Entity.ImpactSource.Animation, this.keyframeSpellData.currentImpact + 1, 1f);
				}
			}
		}
		this.ClearKeyframeSpellData();
	}

	// Token: 0x060017C6 RID: 6086 RVA: 0x000922E1 File Offset: 0x000904E1
	public void HandleProjectileImpact(KeyframeSpellData spellData, float statDeltaPercent)
	{
		this.HandleSpellImpact(spellData, Entity.ImpactSource.Projectile, spellData.totalImpacts, statDeltaPercent);
	}

	// Token: 0x060017C7 RID: 6087 RVA: 0x000922F4 File Offset: 0x000904F4
	private bool IsKeyframeFromCurrentAnimation(int animatorStateHash)
	{
		if (animatorStateHash == Animator.StringToHash(this.entitycontroller.currentAnimName))
		{
			return true;
		}
		KeyframeSpellData keyframeSpellData = this.keyframeSpellData;
		SpellTemplate spellTemplate = (keyframeSpellData != null) ? keyframeSpellData.spellT : null;
		if (spellTemplate == null || spellTemplate.animsRepeat.Length == 0 || !this.entitycontroller.IsCurrentAction(spellTemplate.anims))
		{
			return false;
		}
		foreach (string text in spellTemplate.animsRepeat)
		{
			if (animatorStateHash == Animator.StringToHash(text.Split(',', StringSplitOptions.None)[0]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060017C8 RID: 6088 RVA: 0x00092379 File Offset: 0x00090579
	private void HandleSpellImpactFrame(int animatorStateHash, int totalImpacts, float statDeltaPercent)
	{
		if (!this.IsKeyframeFromCurrentAnimation(animatorStateHash))
		{
			return;
		}
		if (this.keyframeSpellData != null && !this.keyframeSpellData.spellAction.isProjectile)
		{
			this.HandleSpellImpact(this.keyframeSpellData, Entity.ImpactSource.Animation, totalImpacts, statDeltaPercent);
		}
	}

	// Token: 0x060017C9 RID: 6089 RVA: 0x000923B0 File Offset: 0x000905B0
	public void HandleSpellImpact(KeyframeSpellData spellData, Entity.ImpactSource source = Entity.ImpactSource.Animation, int totalImpacts = 1, float statDeltaPercent = 1f)
	{
		if (spellData == null)
		{
			return;
		}
		if (source == Entity.ImpactSource.FX)
		{
			spellData.fxImpacts++;
			spellData.totalFxImpacts = totalImpacts;
		}
		else
		{
			spellData.currentImpact++;
			spellData.totalImpacts = totalImpacts;
		}
		if ((spellData.currentImpact > spellData.totalImpacts && source != Entity.ImpactSource.FX) || (spellData.fxImpacts > spellData.totalFxImpacts && source == Entity.ImpactSource.FX))
		{
			return;
		}
		bool shouldPlayDamage = (source == Entity.ImpactSource.FX && spellData.spellAction.usesFXImpacts) || (source != Entity.ImpactSource.FX && !spellData.spellAction.usesFXImpacts);
		bool flag = this.ShouldSpellPlayImpactFx(spellData, totalImpacts);
		bool shouldPlaySfx = spellData.fxImpacts > 0 || !spellData.spellAction.usesFXImpacts;
		bool flag2 = spellData.currentImpact == 1 && spellData.fxImpacts == 0;
		bool isFirstImpact = spellData.IsFirstImpact();
		if (source != Entity.ImpactSource.FX && spellData.spellAction.isAoe)
		{
			Entity.PlayAoeFX(spellData);
		}
		List<ComEntityUpdate> actionUpdates = spellData.GetActionUpdates();
		if (!spellData.isProc && Entity.HasProcUpdates(actionUpdates))
		{
			List<ComEntityUpdate> list = Entity.TakeProjectileProcUpdates(spellData, actionUpdates);
			if (flag2)
			{
				if (list.Count > 0)
				{
					spellData.caster.LaunchProcProjectiles(list);
				}
				Entity.PlayProcAoeFX(spellData, actionUpdates);
			}
		}
		bool flag3;
		if (actionUpdates.Count != 0)
		{
			flag3 = actionUpdates.All((ComEntityUpdate u) => u.isCasterUpdate);
		}
		else
		{
			flag3 = true;
		}
		if (flag3 && flag && !spellData.spellT.isAA && !spellData.spellAction.isProjectile && !spellData.spellAction.isAoe && !spellData.spellAction.makesAura)
		{
			SpellFXContainer.mInstance.CreateEntityFX(spellData.caster, true, spellData.spellAction.impactFX, spellData, spellData.spellT, spellData.spellAction, false);
		}
		foreach (ComEntityUpdate entityUpdate in actionUpdates)
		{
			this.ApplyEntityUpdate(entityUpdate, flag2, isFirstImpact, spellData, flag, shouldPlaySfx, shouldPlayDamage, statDeltaPercent);
		}
		this.ChainSpellActions(spellData, Entity.ImpactSource.Animation);
	}

	// Token: 0x060017CA RID: 6090 RVA: 0x000925CC File Offset: 0x000907CC
	private void ApplyEntityUpdate(ComEntityUpdate entityUpdate, bool shouldApplyStats, bool isFirstImpact, KeyframeSpellData spellData, bool shouldPlayFx, bool shouldPlaySfx, bool shouldPlayDamage, float statDeltaPercent)
	{
		Entity entity = this.entities.GetEntity(entityUpdate.entityType, entityUpdate.entityID);
		if (entity == null)
		{
			return;
		}
		if (shouldApplyStats)
		{
			Game.Instance.combat.HandleEntityUpdate(entityUpdate, false, false, Entity.EffectsToApply.Delayed);
		}
		if (isFirstImpact)
		{
			entity.ApplyDash(entityUpdate.dash);
		}
		if (!entityUpdate.isCasterUpdate)
		{
			if (shouldPlayFx && spellData.caster.CanTargetWithAction(entityUpdate.SpellAction, entity))
			{
				SpellFXContainer.mInstance.HandleImpactFX(entity, entityUpdate.SpellAction.impactFX, spellData.caster.isMe, spellData);
			}
			if (shouldPlaySfx)
			{
				float num;
				entityUpdate.statDeltas.TryGetValue(0, out num);
				entity.PlayImpactSounds(spellData.caster, entityUpdate.SpellAction, entityUpdate.spellResult, num < 0f);
			}
			if (shouldPlayDamage)
			{
				float multihitHpDelta = spellData.SolveMultihitDelta(entityUpdate, statDeltaPercent);
				entity.PlayImpactDamage(entityUpdate, spellData, multihitHpDelta, spellData.hpDeltaSoFar[entityUpdate], isFirstImpact);
			}
		}
	}

	// Token: 0x060017CB RID: 6091 RVA: 0x000926C0 File Offset: 0x000908C0
	private static void PlayAoeFX(KeyframeSpellData spellData)
	{
		if (((spellData != null) ? spellData.caster : null) == null)
		{
			return;
		}
		foreach (AoeLocation aoeLocation in spellData.aoeLocations)
		{
			int actionId = aoeLocation.actionId;
			SpellAction spellAction = spellData.spellAction;
			int? num = (spellAction != null) ? new int?(spellAction.ID) : null;
			if ((actionId == num.GetValueOrDefault() & num != null) && !aoeLocation.isAura)
			{
				AoeShape aoeById = spellData.spellAction.GetAoeById(aoeLocation.aoeId, aoeLocation.isAura);
				Entity entity = Entities.Instance.GetEntity(aoeLocation.aoeSourceType, aoeLocation.aoeSourceId);
				if (entity != null && aoeById != null && !string.IsNullOrEmpty(aoeById.aoeFX))
				{
					GameObject fx;
					if (aoeById.isFixed)
					{
						fx = SpellFXContainer.mInstance.CreateFXAtPosition(aoeById.aoeFX, aoeLocation.position + aoeLocation.randomOffset, aoeLocation.rotation, spellData.spellAction);
					}
					else
					{
						Vector3 worldPosition = aoeById.GetPositionBySource(spellData.caster, entity) + aoeLocation.randomOffset;
						Quaternion rotationBySource = aoeById.GetRotationBySource(spellData.caster, entity);
						fx = SpellFXContainer.mInstance.CreateFXAtPosition(aoeById.aoeFX, worldPosition, rotationBySource, spellData.spellAction);
					}
					Entity.PlayAoeSfx(spellData.caster, entity, aoeById, fx);
				}
			}
		}
	}

	// Token: 0x060017CC RID: 6092 RVA: 0x00092858 File Offset: 0x00090A58
	private static void PlayAoeSfx(Entity caster, Entity aoeSource, AoeShape aoeShape, GameObject fx)
	{
		if (fx == null || string.IsNullOrEmpty(aoeShape.aoeSFX))
		{
			return;
		}
		SFXType sfxType = (caster.isMe || aoeSource.isMe) ? SFXType.MyCombat : SFXType.Combat;
		if (caster.isBoss || aoeSource.isBoss)
		{
			sfxType = SFXType.Boss;
		}
		AudioManager.PlaySfx(new AudioClipSettings(aoeShape.aoeSFX, sfxType, 0f, null, fx.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x000928E0 File Offset: 0x00090AE0
	private static void PlayProcAoeFX(KeyframeSpellData spellData, List<ComEntityUpdate> actionUpdates)
	{
		if (spellData.isProc || spellData.caster == null || SpellFXContainer.mInstance == null)
		{
			return;
		}
		foreach (IGrouping<int, ComEntityUpdate> source in from update in actionUpdates
		where update.IsProc && !update.isCasterUpdate && update.SpellT != null
		group update by update.SpellID)
		{
			List<ComEntityUpdate> list = source.ToList<ComEntityUpdate>();
			SpellTemplate spellT = list[0].SpellT;
			using (List<SpellAction>.Enumerator enumerator2 = spellT.GetStartingActions().GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					SpellAction startingAction = enumerator2.Current;
					if (startingAction != null)
					{
						List<Entity> struckEntities = list.Where((ComEntityUpdate update) => update.spellActionId == startingAction.ID).Select((ComEntityUpdate update) => Entities.Instance.GetEntity(update.entityType, update.entityID)).Where((Entity entity) => entity != null).Distinct<Entity>().ToList<Entity>();
						int[] chainedActionIDs = startingAction.chainedActionIDs;
						for (int i = 0; i < chainedActionIDs.Length; i++)
						{
							int chainedActionID = chainedActionIDs[i];
							SpellAction actionById = spellT.GetActionById(chainedActionID);
							if (actionById != null && list.Any((ComEntityUpdate update) => update.spellActionId == chainedActionID))
							{
								if (actionById.isAoe)
								{
									Entity.PlayProcActionAoeFX(spellData.caster, spellT, actionById, struckEntities);
								}
								if (actionById.stopIfReqsMet)
								{
									break;
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x060017CE RID: 6094 RVA: 0x00092AF8 File Offset: 0x00090CF8
	private static void PlayProcActionAoeFX(Entity caster, SpellTemplate procSpellT, SpellAction aoeAction, List<Entity> struckEntities)
	{
		long num = Math.Min((long)struckEntities.Count, (long)aoeAction.maxTimesChained + 1L);
		int num2 = 0;
		while ((long)num2 < num)
		{
			Entity entity = struckEntities[num2];
			Entity aoeSource = procSpellT.GetAoeSource(aoeAction, caster, entity);
			foreach (AoeShape aoeShape in aoeAction.aoes)
			{
				if (!string.IsNullOrEmpty(aoeShape.aoeFX))
				{
					Vector3 positionBySource = aoeShape.GetPositionBySource(caster, aoeSource, entity);
					Quaternion rotationBySource = aoeShape.GetRotationBySource(caster, aoeSource, entity);
					GameObject fx = SpellFXContainer.mInstance.CreateFXAtPosition(aoeShape.aoeFX, positionBySource, rotationBySource, aoeAction);
					Entity.PlayAoeSfx(caster, aoeSource, aoeShape, fx);
				}
			}
			num2++;
		}
	}

	// Token: 0x060017CF RID: 6095 RVA: 0x00092BCC File Offset: 0x00090DCC
	private void ChainSpellActions(KeyframeSpellData spellData, Entity.ImpactSource source)
	{
		if (spellData.currentImpact == 1 && spellData.fxImpacts == 0 && spellData.IsFirstSpellAction() && spellData.spellT.GetStartingActions().Contains(spellData.spellAction))
		{
			using (List<SpellAction>.Enumerator enumerator = spellData.spellT.GetStartingActions().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SpellAction startingAction = enumerator.Current;
					if (startingAction.ID != spellData.spellAction.ID && spellData.entityUpdates.Any((ComEntityUpdate update) => spellData.BelongsToAction(update, startingAction)))
					{
						this.StartNewActionImpact(spellData, startingAction, source);
					}
				}
			}
		}
		if (spellData.IsFirstImpact())
		{
			foreach (SpellAction newSpellAction in spellData.spellAction.chainedActionIDs.Select(new Func<int, SpellAction>(spellData.spellT.GetActionById)).ToList<SpellAction>())
			{
				this.StartNewActionImpact(spellData, newSpellAction, source);
			}
		}
	}

	// Token: 0x060017D0 RID: 6096 RVA: 0x00092D74 File Offset: 0x00090F74
	public void StartNewActionImpact(KeyframeSpellData spellData, SpellAction newSpellAction, Entity.ImpactSource source)
	{
		if (newSpellAction.delay > 0f)
		{
			KeyframeSpellData frameData = new KeyframeSpellData(spellData);
			SpellActionDelayEvent evt = new SpellActionDelayEvent
			{
				time = Time.time + newSpellAction.delay,
				frameData = frameData,
				spellAction = newSpellAction,
				impactSource = source
			};
			this.AddEvent(evt);
			return;
		}
		this.CreateNewActionImpact(spellData, newSpellAction, source);
	}

	// Token: 0x060017D1 RID: 6097 RVA: 0x00092DD4 File Offset: 0x00090FD4
	private void CreateNewActionImpact(KeyframeSpellData spellData, SpellAction newSpellAction, Entity.ImpactSource source)
	{
		KeyframeSpellData keyframeSpellData = new KeyframeSpellData(spellData.entityUpdates, spellData.caster, spellData.spellT, spellData.targets, spellData.aoeLocations, spellData.isProc);
		keyframeSpellData.spellAction = newSpellAction;
		keyframeSpellData.totalImpacts = 1;
		if (keyframeSpellData.spellAction.isProjectile)
		{
			this.HandleSpellProjectile(keyframeSpellData, keyframeSpellData.currentImpact + 1, 1f);
			return;
		}
		int num = (source == Entity.ImpactSource.FX) ? keyframeSpellData.fxImpacts : keyframeSpellData.currentImpact;
		this.HandleSpellImpact(keyframeSpellData, source, num + 1, 1f);
	}

	// Token: 0x060017D2 RID: 6098 RVA: 0x00092E60 File Offset: 0x00091060
	private void OnSpellCastFXFrame()
	{
		if (this.keyframeSpellData == null || this.keyframeSpellData.hasCastFxPlayed)
		{
			return;
		}
		string text = this.keyframeSpellData.spellT.castSFX;
		if (string.IsNullOrEmpty(text) && this.keyframeSpellData.targets.Count == 0)
		{
			text = "sfx_engine_whoosh1";
		}
		bool flag;
		if (!this.isMe)
		{
			flag = this.keyframeSpellData.targets.Any((Entity x) => x != null && x.isMe);
		}
		else
		{
			flag = true;
		}
		SFXType sfxtype = flag ? SFXType.MyCombat : SFXType.Combat;
		if (this.isBoss)
		{
			sfxtype = SFXType.Boss;
		}
		string sfxName = text;
		SFXType sfxType = sfxtype;
		float volume = 0f;
		Entity sourceEntity = null;
		GameObject wrapper = this.wrapper;
		AudioManager.PlaySfx(new AudioClipSettings(sfxName, sfxType, volume, sourceEntity, (wrapper != null) ? wrapper.transform : null, 0f, 1f, 0f, true, false, false, false, -1f, false));
		SpellFXContainer.mInstance.CreateEntityFX(this, this.isMe, this.keyframeSpellData.spellT.casterFX, this.keyframeSpellData, this.keyframeSpellData.spellT, this.keyframeSpellData.spellAction, true);
		foreach (Entity entity in this.keyframeSpellData.targets)
		{
			SpellFXContainer.mInstance.CreateEntityFX(entity, this.isMe, this.keyframeSpellData.spellT.targetFX, this.keyframeSpellData, this.keyframeSpellData.spellT, this.keyframeSpellData.spellAction, true);
		}
		this.keyframeSpellData.hasCastFxPlayed = true;
	}

	// Token: 0x060017D3 RID: 6099 RVA: 0x0009300C File Offset: 0x0009120C
	private void HandleSpellProjectileFrame(int animatorStateHash, int totalImpacts, float statDeltaPercent)
	{
		if (!this.IsKeyframeFromCurrentAnimation(animatorStateHash))
		{
			return;
		}
		if (this.keyframeSpellData != null && this.keyframeSpellData.spellAction.isProjectile)
		{
			this.HandleSpellProjectile(this.keyframeSpellData, totalImpacts, statDeltaPercent);
		}
	}

	// Token: 0x060017D4 RID: 6100 RVA: 0x00093040 File Offset: 0x00091240
	private void HandleSpellProjectile(KeyframeSpellData spellData, int totalImpacts, float statDeltaPercent = 1f)
	{
		if (spellData == null)
		{
			return;
		}
		if (!spellData.spellAction.isProjectile || spellData.AreImpactsDone())
		{
			return;
		}
		spellData.totalImpacts = totalImpacts;
		if (spellData.currentImpact > totalImpacts)
		{
			return;
		}
		List<Entity> currentActionTargets = spellData.GetCurrentActionTargets();
		if (!spellData.hasProjectileLaunched || !spellData.spellAction.usesFXImpacts)
		{
			SpellFXContainer.mInstance.CreateProjectiles(this, currentActionTargets, spellData, this.chargeProjectile, statDeltaPercent);
		}
		if (!spellData.spellAction.ShouldReuseChargeProjectile)
		{
			Util.SafeDestroy(this.chargeProjectile);
		}
		this.chargeProjectile = null;
		spellData.hasProjectileLaunched = true;
	}

	// Token: 0x060017D5 RID: 6101 RVA: 0x000930D0 File Offset: 0x000912D0
	private static bool HasProcUpdates(List<ComEntityUpdate> updates)
	{
		for (int i = 0; i < updates.Count; i++)
		{
			if (updates[i].IsProc)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x00093100 File Offset: 0x00091300
	private static List<ComEntityUpdate> TakeProjectileProcUpdates(KeyframeSpellData spellData, List<ComEntityUpdate> actionUpdates)
	{
		List<ComEntityUpdate> list = new List<ComEntityUpdate>();
		if (spellData.isProc || actionUpdates.Count == 0)
		{
			return list;
		}
		HashSet<int> projectileProcSpellIDs = new HashSet<int>();
		foreach (ComEntityUpdate comEntityUpdate in actionUpdates)
		{
			if (comEntityUpdate.IsProc && comEntityUpdate.SpellT != null && !projectileProcSpellIDs.Contains(comEntityUpdate.SpellID))
			{
				SpellAction firstAction = comEntityUpdate.SpellT.GetFirstAction(spellData.caster, actionUpdates);
				if (firstAction != null && firstAction.isProjectile)
				{
					projectileProcSpellIDs.Add(comEntityUpdate.SpellID);
				}
			}
		}
		if (projectileProcSpellIDs.Count == 0)
		{
			return list;
		}
		list = (from update in actionUpdates
		where update.IsProc && !update.isCasterUpdate && projectileProcSpellIDs.Contains(update.SpellID)
		select update).ToList<ComEntityUpdate>();
		actionUpdates.RemoveAll(new Predicate<ComEntityUpdate>(list.Contains));
		return list;
	}

	// Token: 0x060017D7 RID: 6103 RVA: 0x00093204 File Offset: 0x00091404
	private void LaunchProcProjectiles(List<ComEntityUpdate> procUpdates)
	{
		foreach (var grouping in from update in procUpdates
		group update by new
		{
			update.SpellID,
			update.entityType,
			update.entityID
		})
		{
			List<ComEntityUpdate> list = grouping.ToList<ComEntityUpdate>();
			SpellTemplate spellT = list[0].SpellT;
			Entity entity = this.entities.GetEntity(grouping.Key.entityType, grouping.Key.entityID);
			List<Entity> list2 = new List<Entity>();
			if (entity != null)
			{
				list2.Add(entity);
			}
			KeyframeSpellData keyframeSpellData = new KeyframeSpellData(list, this, spellT, list2, null, true);
			keyframeSpellData.totalImpacts = 1;
			if (entity == null || !(entity.wrapper != null) || keyframeSpellData.spellAction == null || !keyframeSpellData.spellAction.isProjectile || !(SpellFXContainer.mInstance != null) || !SpellFXContainer.mInstance.IsReady || !(SpellFXContainer.mInstance.LoadAsset(keyframeSpellData.spellAction.projFX) != null))
			{
				(entity ?? this).HandleProjectileImpact(keyframeSpellData, 1f);
			}
			else
			{
				SpellFXContainer.mInstance.CreateProjectiles(this, list2, keyframeSpellData, null, 1f);
				keyframeSpellData.hasProjectileLaunched = true;
			}
		}
	}

	// Token: 0x060017D8 RID: 6104 RVA: 0x0009336C File Offset: 0x0009156C
	private void OnStartTrail()
	{
		if (this.keyframeSpellData != null)
		{
			SmoothTrail smoothTrail = this.keyframeSpellData.spellT.isAA ? this.aaSmoothTrail : this.spellSmoothTrail;
			if (smoothTrail != null && !smoothTrail.Emit)
			{
				smoothTrail.Emit = true;
			}
		}
	}

	// Token: 0x060017D9 RID: 6105 RVA: 0x000933BC File Offset: 0x000915BC
	private void OnEndTrail()
	{
		if (this.aaSmoothTrail != null && this.aaSmoothTrail.Emit)
		{
			this.aaSmoothTrail.Emit = false;
		}
		if (this.spellSmoothTrail != null && this.spellSmoothTrail.Emit)
		{
			this.spellSmoothTrail.Emit = false;
		}
	}

	// Token: 0x060017DA RID: 6106 RVA: 0x00093417 File Offset: 0x00091617
	private void AddEvent(SequencedEvent evt)
	{
		this.queuedCombatEvents.Add(evt);
	}

	// Token: 0x060017DB RID: 6107 RVA: 0x00093428 File Offset: 0x00091628
	public void ClearCombatEvents()
	{
		for (int i = this.queuedCombatEvents.Count - 1; i >= 0; i--)
		{
			if (this.queuedCombatEvents[i] is CasterSequencedEvent)
			{
				this.queuedCombatEvents.RemoveAt(i);
			}
		}
	}

	// Token: 0x060017DC RID: 6108 RVA: 0x0009346C File Offset: 0x0009166C
	public void Update()
	{
		if (this.wrapper != null)
		{
			this.moveController.IsEnabled = (!this.IsMovementDisabled && !this.HasStatus(Entity.StatusType.NoMovement) && this.visualState != Entity.State.Dead);
		}
		this.frameEvents.Clear();
		foreach (SequencedEvent sequencedEvent in this.queuedCombatEvents)
		{
			if (sequencedEvent.time <= Time.time)
			{
				this.frameEvents.Add(sequencedEvent);
			}
		}
		foreach (SequencedEvent sequencedEvent2 in this.frameEvents)
		{
			this.queuedCombatEvents.Remove(sequencedEvent2);
			CasterSequencedEvent casterSequencedEvent = sequencedEvent2 as CasterSequencedEvent;
			if (casterSequencedEvent == null)
			{
				KeyframeDataTimeoutEvent keyframeDataTimeoutEvent = sequencedEvent2 as KeyframeDataTimeoutEvent;
				if (keyframeDataTimeoutEvent == null)
				{
					SpellActionDelayEvent spellActionDelayEvent = sequencedEvent2 as SpellActionDelayEvent;
					if (spellActionDelayEvent != null)
					{
						this.HandleSpellActionDelayEvent(spellActionDelayEvent);
					}
				}
				else
				{
					this.HandleKeyframeDataTimeout(keyframeDataTimeoutEvent);
				}
			}
			else
			{
				this.HandleCasterSequencedEvent(casterSequencedEvent);
			}
		}
		this.IdleAI();
	}

	// Token: 0x060017DD RID: 6109 RVA: 0x000935A8 File Offset: 0x000917A8
	protected virtual void IdleAI()
	{
	}

	// Token: 0x060017DE RID: 6110 RVA: 0x000935AA File Offset: 0x000917AA
	private void HandleCasterSequencedEvent(CasterSequencedEvent e)
	{
		this.HandleCasterAnimation(e.spellT, e.animLabel, e.length, e.targets, e.castSpeed);
	}

	// Token: 0x060017DF RID: 6111 RVA: 0x000935D0 File Offset: 0x000917D0
	private void HandleKeyframeDataTimeout(KeyframeDataTimeoutEvent e)
	{
		if (this.keyframeSpellData == null || this.keyframeSpellData.ID != e.frameData.ID || e.frameData.currentImpact >= e.frameData.totalImpacts || e.frameData.fxImpacts >= e.frameData.totalFxImpacts)
		{
			return;
		}
		if (Entities.Instance.me.AccessLevel >= 30)
		{
			Chat.Notify("Animation keyframe timed out: " + e.frameData.spellT.name + " from " + e.frameData.caster.name, "[FFB71C]", Chat.FilterType.Notification);
		}
		this.HandleSpellImpact(e.frameData, Entity.ImpactSource.Animation, 1, 1f);
	}

	// Token: 0x060017E0 RID: 6112 RVA: 0x0009368E File Offset: 0x0009188E
	private void HandleSpellActionDelayEvent(SpellActionDelayEvent e)
	{
		this.CreateNewActionImpact(e.frameData, e.spellAction, e.impactSource);
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x000936A8 File Offset: 0x000918A8
	public void CheckAndUpdateVisualState()
	{
		if (this.serverState == Entity.State.Dead && this.visualState != Entity.State.Dead)
		{
			this.Die();
			if ((this.isMe && Entities.Instance.me.DuelOpponentID > 0) || (this.type == Entity.Type.Player && Entities.Instance.me.DuelOpponentID == this.ID))
			{
				DuelResult duelResult = Session.MyPlayerData.duelResult;
				if (duelResult != null)
				{
					duelResult.Show();
				}
			}
		}
		this.visualState = this.serverState;
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x00093728 File Offset: 0x00091928
	protected virtual void Die()
	{
		NPC npc = this as NPC;
		if (npc != null)
		{
			Entity summoner = npc.summoner;
			if (summoner != null)
			{
				summoner.Summons.Remove(npc);
			}
		}
		if (this.wrapper != null)
		{
			this.entitycontroller.Die();
			SFXType sfxType = this.isMe ? SFXType.MyCombat : SFXType.Combat;
			if (this is Player)
			{
				AudioManager.PlaySfx(new AudioClipSettings((this.baseAsset.gender == "M") ? "sfx_engine_maledeath" : "sfx_engine_femaledeath", sfxType, 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
			}
			else if (this is NPC)
			{
				this.PlaySound(MixerTrack.TagType.DEATH, this.wrapper.transform, sfxType);
			}
		}
		PlayerAssetController playerAssetController = this.assetController as PlayerAssetController;
		if (playerAssetController != null)
		{
			playerAssetController.IsBlinking = false;
		}
		this.comboState.ResetCombos();
		this.OnDeathEvent();
		this.Target = null;
		this.TargetNode = null;
		this.InterruptKeyframeSpell();
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x0009383C File Offset: 0x00091A3C
	private void PlayImpactDamage(ComEntityUpdate entityUpdate, KeyframeSpellData spellData, float multihitHpDelta, float hpDeltaSoFar, bool isFirstImpact)
	{
		SpellTemplate spellT = entityUpdate.SpellT;
		this.CheckAndUpdateVisualState();
		if (this.visualState != Entity.State.Dead && spellData.spellAction.isHarmful && spellData.spellAction.damageMult != 0f && (entityUpdate.spellResult == CombatSolver.SpellResult.Hit || entityUpdate.spellResult == CombatSolver.SpellResult.Crit) && (this.assetController is PlayerAssetController || (this.moveController != null && !this.moveController.IsMoving())))
		{
			this.PlayAnimation(EntityAnimations.Get("Hit"), 0f, false, 1f, -1f);
		}
		this.PlayImpactCamShakes(spellData, entityUpdate.spellResult);
		bool flag = spellData.caster.effects.Any((Effect effect) => effect.template.showDamageToCaster && effect.caster != null && effect.caster.isMe);
		bool flag2 = entityUpdate.rawHpDelta < 0f;
		if (this == this.entities.me || spellData.caster == this.entities.me || (flag && flag2))
		{
			if (multihitHpDelta != 0f)
			{
				this.ShowCombatPopupsMultihit(entityUpdate, spellData, multihitHpDelta, hpDeltaSoFar, spellT.isAA, isFirstImpact);
				return;
			}
			this.ShowCombatPopups(entityUpdate, spellT.isAA, isFirstImpact);
		}
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x00093978 File Offset: 0x00091B78
	private void PlayImpactCamShakes(KeyframeSpellData spellData, CombatSolver.SpellResult spellResult)
	{
		if (spellData.wasInterrupted)
		{
			return;
		}
		SpellCamShake spellCamShake;
		if (spellData.caster == this.entities.me)
		{
			spellCamShake = spellData.spellAction.camShakes.FirstOrDefault((SpellCamShake shake) => shake.trigger == SpellCamShake.Trigger.Impact && shake.target == SpellCamShake.Target.Caster);
		}
		else if (spellData.targets.Contains(this.entities.me))
		{
			spellCamShake = spellData.spellAction.camShakes.FirstOrDefault((SpellCamShake shake) => shake.trigger == SpellCamShake.Trigger.Impact && shake.target == SpellCamShake.Target.Target);
		}
		else
		{
			spellCamShake = spellData.spellAction.camShakes.FirstOrDefault((SpellCamShake shake) => shake.trigger == SpellCamShake.Trigger.Impact && shake.target == SpellCamShake.Target.All);
		}
		if (spellCamShake == null)
		{
			return;
		}
		float num = spellCamShake.GetImpactMultiplier(spellResult, spellData.spellT.isAA);
		float num2 = 0.1f;
		if ((spellData.totalImpacts > 1 || spellData.totalFxImpacts > 1) && spellData.IsLastImpact())
		{
			num2 *= 2.5f;
			num *= 2f;
		}
		Game.Instance.camController.PlayCameraShake(spellCamShake.style, num, num2);
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x00093AB0 File Offset: 0x00091CB0
	protected void PlayImpactSounds(Entity caster, SpellAction spellAction, CombatSolver.SpellResult spellResult, bool isTakingDamage)
	{
		if (spellResult == CombatSolver.SpellResult.Miss || spellResult == CombatSolver.SpellResult.Dodge)
		{
			if (this.wrapper != null)
			{
				SFXType sfxType = this.isMe ? SFXType.MyCombat : SFXType.Combat;
				AudioManager.PlaySfx(new AudioClipSettings("sfx_engine_whoosh1", sfxType, 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
			}
			return;
		}
		string sfxName = spellAction.impactSFX;
		if (spellResult == CombatSolver.SpellResult.Crit && !string.IsNullOrEmpty(spellAction.critSFX))
		{
			sfxName = spellAction.critSFX;
		}
		if (this.wrapper != null)
		{
			AudioManager.PlaySfx(new AudioClipSettings(sfxName, AudioClipSettings.CombatSfxType(this.isMe || caster.isMe), 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
		}
		if (this.isMe && this.wrapper != null && isTakingDamage)
		{
			if (ArtixRandom.Range(1, 100) > 50)
			{
				AudioManager.PlaySfx(new AudioClipSettings((this.baseAsset.gender == "M") ? "SFX_Engine_MaleHurt" : "SFX_Engine_FemaleHurt", SFXType.Me, 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
			}
			AudioManager.PlaySfx(new AudioClipSettings("SFX_Engine_Punch_Boxing_FaceHit9", SFXType.Me, 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
		}
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x00093C54 File Offset: 0x00091E54
	public void Highlight(Color color)
	{
		if (this.entitycontroller == null)
		{
			return;
		}
		Renderer[] componentsInChildren = this.entitycontroller.GetComponentsInChildren<Renderer>();
		Shader shader = Shader.Find("AE/AQ3D/Selection Outline");
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.enabled && !(renderer is ParticleSystemRenderer) && renderer.sharedMaterials != null && renderer.sharedMaterial != null && renderer.sharedMaterial.renderQueue < 2400)
			{
				List<Material> list = new List<Material>();
				renderer.GetSharedMaterials(list);
				Material material = new Material(shader);
				material.SetColor("_OutlineColor", color);
				list.Add(material);
				renderer.SetMaterials(list);
				list.Clear();
			}
		}
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x00093D10 File Offset: 0x00091F10
	public void Unhighlight()
	{
		if (this.entitycontroller == null)
		{
			return;
		}
		foreach (Renderer renderer in this.entitycontroller.GetComponentsInChildren<Renderer>())
		{
			if (renderer.enabled && !(renderer is ParticleSystemRenderer) && renderer.sharedMaterials != null)
			{
				if (renderer.sharedMaterials.Any((Material p) => p != null && p.shader.name == "AE/AQ3D/Selection Outline"))
				{
					renderer.sharedMaterials = (from p in renderer.sharedMaterials
					where p.shader.name != "AE/AQ3D/Selection Outline"
					select p).ToArray<Material>();
				}
			}
		}
	}

	// Token: 0x060017E8 RID: 6120 RVA: 0x00093DCC File Offset: 0x00091FCC
	public bool InCameraViewAngle(float viewAngle)
	{
		return Mathf.Abs(Vector3.Angle(this.mainCamera.transform.forward, this.wrapper.transform.position - this.mainCamera.transform.position)) < viewAngle;
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x00093E1B File Offset: 0x0009201B
	public bool InCameraView()
	{
		return !(this.wrapper == null) && (this.IsPointInCameraView(this.HitSpot.position) || this.IsPointInCameraView(this.position));
	}

	// Token: 0x060017EA RID: 6122 RVA: 0x00093E50 File Offset: 0x00092050
	private bool IsPointInCameraView(Vector3 worldPoint)
	{
		Vector3 vector = this.mainCamera.WorldToViewportPoint(worldPoint);
		return vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f;
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x00093EB0 File Offset: 0x000920B0
	private float GetCloseSpellRange(Entity target)
	{
		int num = Game.Instance.combat.spellIDs[InputAction.Spell_1];
		SpellTemplate spellTemplate = SpellTemplates.Get(num, this.entities.me.effects, this.entities.me.ScaledClassRank, this.entities.me.EquippedClassID, this.entities.me.comboState.Get(num));
		return Mathf.Clamp(this.GetActionRange(spellTemplate, spellTemplate.GetFirstCastableAction(this), target), 5f, 8f);
	}

	// Token: 0x060017EC RID: 6124 RVA: 0x00093F40 File Offset: 0x00092140
	public float GetActionRange(SpellTemplate spellT, SpellAction spellAction, Entity actionTarget)
	{
		if (!spellAction.isAoe && !spellAction.makesAura)
		{
			return spellAction.range + this.combatRadius + actionTarget.combatRadius - 0.5f;
		}
		float num = (spellAction.range > 4f) ? (spellAction.range - 4f) : 0f;
		float num2 = (actionTarget.type == Entity.Type.NPC) ? actionTarget.combatRadius : 0f;
		AoeShape aoeShape = spellAction.GetAllAoes().First<AoeShape>();
		Entity aoeSource = spellT.GetAoeSource(spellAction, this, actionTarget);
		float radius = aoeShape.GetRadius(this, aoeSource);
		return num + num2 + radius - 0.5f;
	}

	// Token: 0x060017ED RID: 6125 RVA: 0x00093FD8 File Offset: 0x000921D8
	public List<Entity> FindTabTargets(float maxDistance, bool prioritizePvpPlayers, bool ignoreCombatStatus, SpellTemplate spellT = null, SpellAction spellAction = null)
	{
		List<Entity> list = new List<Entity>();
		Dictionary<Entity, float> allDistances = new Dictionary<Entity, float>();
		List<Entity> list2 = new List<Entity>();
		List<Entity> list3 = new List<Entity>();
		List<Entity> list4 = new List<Entity>();
		foreach (Entity entity in this.entities.AllEntities)
		{
			float num = maxDistance;
			if (spellT != null && spellAction != null)
			{
				num = this.GetActionRange(spellT, spellAction, entity);
			}
			if (entity.serverState != Entity.State.Dead && this.CanAttack(entity) && entity.InCameraView() && this.HasLineOfSight(entity))
			{
				float num2 = (entity.position - this.position).magnitude - entity.combatRadius;
				if (num2 <= num)
				{
					list.Add(entity);
					allDistances[entity] = num2;
				}
			}
		}
		if (prioritizePvpPlayers && (Game.Instance.AreaData.HasPvp || Game.Instance.AreaData.IsPvpLobby || Entities.Instance.me.DuelOpponentID > 0))
		{
			list2 = (from e in list
			where e.type == Entity.Type.Player
			select e).ToList<Entity>();
			if (spellAction == null)
			{
				list3 = (from e in list2
				where allDistances[e] <= this.GetCloseSpellRange(e)
				select e).ToList<Entity>();
				list2 = list2.Except(list3).ToList<Entity>();
			}
			list2.Sort((Entity p1, Entity p2) => allDistances[p1].CompareTo(allDistances[p2]));
		}
		List<Entity> list5 = list.Except(list3).ToList<Entity>();
		if (this.serverState == Entity.State.InCombat)
		{
			if (ignoreCombatStatus)
			{
				list4 = (from e in list5
				where e.target == this && allDistances[e] <= this.GetCloseSpellRange(e)
				select e).ToList<Entity>();
			}
			else
			{
				list4 = (from e in list5
				where e.target == this
				select e).ToList<Entity>();
				list4.Sort((Entity t1, Entity t2) => allDistances[t1].CompareTo(allDistances[t2]));
				list5 = list5.Except(list4).ToList<Entity>();
				List<Entity> list6 = (from e in list5
				where e.serverState == Entity.State.InCombat
				select e).ToList<Entity>();
				list6 = list6.Concat(list2).Distinct<Entity>().ToList<Entity>();
				if (list6.Count > 0)
				{
					list6.Sort((Entity t1, Entity t2) => allDistances[t1].CompareTo(allDistances[t2]));
					List<Entity> list7 = list3.Concat(list4).Concat(list6).ToList<Entity>();
					if (list7.Count > 1)
					{
						return list7;
					}
				}
			}
		}
		list5.Sort((Entity t1, Entity t2) => allDistances[t1].CompareTo(allDistances[t2]));
		return list3.Concat(list4).Concat(list5).ToList<Entity>();
	}

	// Token: 0x060017EE RID: 6126 RVA: 0x000942A4 File Offset: 0x000924A4
	public bool CanTargetWithAction(SpellAction action, Entity target)
	{
		bool flag = (action.isHarmful && this.CanAttack(target)) || (!action.isHarmful && !this.CanAttack(target));
		bool flag2 = action.targetType != CombatSolver.TargetType.Self || (action.targetType == CombatSolver.TargetType.Self && target == this);
		bool flag3 = action.targetType != CombatSolver.TargetType.Ally || (action.targetType == CombatSolver.TargetType.Ally && target != this);
		bool flag4 = target == null || (target.react != Entity.Reaction.Passive && target.react != Entity.Reaction.PassiveAggressive);
		bool flag5 = true;
		if (this != target)
		{
			Player player = this as Player;
			if (player != null)
			{
				Player player2 = target as Player;
				if (player2 != null && !action.isHarmful && (player.DuelOpponentID > 0 || player2.DuelOpponentID > 0))
				{
					flag5 = false;
				}
			}
		}
		return flag && flag2 && flag3 && flag4 && flag5;
	}

	// Token: 0x060017EF RID: 6127
	public abstract int CalculateDisplayStat(Stat stat);

	// Token: 0x060017F0 RID: 6128
	public abstract int GetExpectedStatAt(int level);

	// Token: 0x060017F1 RID: 6129 RVA: 0x0009437A File Offset: 0x0009257A
	public int CalculateDisplayHpDelta(float rawHpDelta)
	{
		if (this.statsCurrent[Stat.MaxHealth] == 0f)
		{
			return 0;
		}
		return Mathf.CeilToInt(rawHpDelta / this.statsCurrent[Stat.MaxHealth] * (float)this.CalculateDisplayStat(Stat.MaxHealth));
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x000943B0 File Offset: 0x000925B0
	public bool HasLineOfSight(Entity target)
	{
		if (this.wrapper == null || target.wrapper == null)
		{
			return false;
		}
		Vector3 start = this.position + this.LOSOffset;
		if (target.type == Entity.Type.NPC)
		{
			bool flag = Physics.Linecast(start, target.HitSpot.position, Layers.MASK_LOS);
			bool flag2 = Physics.Linecast(start, target.HeadSpot.position, Layers.MASK_LOS);
			return !flag || !flag2;
		}
		return !Physics.Linecast(start, target.position + this.LOSOffset, Layers.MASK_LOS);
	}

	// Token: 0x060017F3 RID: 6131 RVA: 0x0009444C File Offset: 0x0009264C
	public bool IsFacingTarget(Entity target)
	{
		Vector3 forward = this.wrapper.transform.forward;
		Vector3 to = target.wrapper.transform.position - this.wrapper.transform.position;
		return Mathf.Abs(Vector3.Angle(forward, to)) < 90f;
	}

	// Token: 0x060017F4 RID: 6132 RVA: 0x000944A1 File Offset: 0x000926A1
	public Entity GetClosestTarget(float maxDistance, SpellTemplate spellT = null, SpellAction spellAction = null)
	{
		return this.FindTabTargets(maxDistance, SettingsManager.PrioritizePvpTargets, true, spellT, spellAction).FirstOrDefault<Entity>();
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x000944BC File Offset: 0x000926BC
	public void HandleCasterAnimation(SpellTemplate spellT, string anim, float length, List<Entity> targets, float castSpeed)
	{
		if (spellT == null)
		{
			return;
		}
		EntityAnimation entityAnimation = EntityAnimations.Get(anim);
		if (entityAnimation == null)
		{
			return;
		}
		entityAnimation.length = length;
		entityAnimation.priority = spellT.GetAnimationPriority();
		entityAnimation.blockMovement = spellT.blockMove;
		if (this.type != Entity.Type.NPC && !this.moveController.IsMoving() && targets != null && targets.Count > 0)
		{
			SpellAction firstCastableAction = spellT.GetFirstCastableAction(this);
			if (this.CanRotate && targets[0] != null && targets[0] != this && firstCastableAction != null && !firstCastableAction.isAoe)
			{
				this.moveController.LookAt2D(targets[0].wrapperTransform);
			}
		}
		if (this.PlayAnimation(entityAnimation, length, false, castSpeed, -1f))
		{
			if (this.isMe && spellT.isAA && ArtixRandom.Range(1, 100) < 10)
			{
				AudioManager.PlaySfx(new AudioClipSettings((this.baseAsset.gender == "M") ? "sfx_engine_malegrunt" : "sfx_engine_femalegrunt", SFXType.Me, 0f, null, this.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
			}
			if (this is NPC && ArtixRandom.Range(1, 100) < 35)
			{
				this.PlaySound(MixerTrack.TagType.ATTACK, this.wrapper.transform, (targets != null && targets.Contains(this.entities.me)) ? SFXType.Me : SFXType.NotMe);
			}
		}
	}

	// Token: 0x060017F6 RID: 6134 RVA: 0x00094631 File Offset: 0x00092831
	public bool PlayAnimation(EntityAnimation animation, float length = 0f, bool isCancellableByMovement = false, float castSpeed = 1f, float tempo = -1f)
	{
		return !(this.wrapper == null) && this.moveController.IsEnabled && this.entitycontroller.PlayAnimation(animation, length, isCancellableByMovement, castSpeed, tempo);
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x00094664 File Offset: 0x00092864
	public void PlayEmote(int emoteState)
	{
		AudioManager.StopLoop(this);
		PlayerAssetController playerAssetController = this.assetController as PlayerAssetController;
		if (playerAssetController != null)
		{
			playerAssetController.DestroyEmoteFx();
		}
		if (emoteState == 0)
		{
			if (this.stateEmote != 0)
			{
				EntityController entityController = this.entitycontroller;
				if (entityController != null)
				{
					entityController.CancelAction();
				}
				EntityController entityController2 = this.entitycontroller;
				if (entityController2 != null)
				{
					entityController2.ResetAnimation();
				}
				this.stateEmote = 0;
			}
			return;
		}
		Emote byState = Emotes.GetByState(emoteState);
		if (byState != null)
		{
			string[] array = byState.Animation.Split(',', StringSplitOptions.None);
			if (!string.IsNullOrEmpty(byState.EmoteFx) && playerAssetController != null && !this.IsInTransform)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(SpellFXContainer.mInstance.LoadAsset(byState.EmoteFx), playerAssetController.GetEmoteFxParent(byState.PropType), false);
				if (!gameObject.TryGetComponent<EmoteEffectTrigger>(out this.emoteFx))
				{
					this.emoteFx = gameObject.AddComponent<EmoteEffectTrigger>();
				}
			}
			if (byState.HasCamera && this.ID == Entities.Instance.me.ID && SettingsManager.EmoteCameras && !this.IsInTransform)
			{
				this.entitycontroller.EnableDynamicCamera();
			}
			this.PlayAnimation(array[UnityEngine.Random.Range(0, array.Length)], 0.25f, -1, 0f, -1f);
			this.stateEmote = byState.ID;
			if (!string.IsNullOrEmpty(byState.SFXName) && this.wrapper != null)
			{
				string[] array2 = byState.SFXName.Split(',', StringSplitOptions.None);
				string a = Emotes.GetSFXLocation(byState.SFXLocation).Type;
				Transform transform;
				if (!(a == "Feet"))
				{
					if (!(a == "CastSpot"))
					{
						transform = this.wrapper.transform;
					}
					else
					{
						transform = this.CastSpot;
					}
				}
				else
				{
					transform = this.wrapper.transform;
				}
				bool bypassSurfaceWaterEffects = false;
				if (emoteState == Emotes.GetByCommand("fishcast").ID || emoteState == Emotes.GetByCommand("fishing").ID || emoteState == Emotes.GetByCommand("fishingcatch").ID)
				{
					bypassSurfaceWaterEffects = true;
				}
				string sfxName = array2[UnityEngine.Random.Range(0, array.Length)];
				SFXType sfxType = AudioClipSettings.CombatSfxType(this.isMe);
				float volume = 0f;
				Transform transform2 = transform;
				bool isLooping = byState.IsLooping;
				AudioManager.PlaySfx(new AudioClipSettings(sfxName, sfxType, volume, this, transform2, 0f, 1f, 0f, true, isLooping, false, bypassSurfaceWaterEffects, -1f, false));
				return;
			}
		}
		else if (this.entitycontroller != null && !this.entitycontroller.IsJumping() && !this.entitycontroller.IsSpinning())
		{
			this.entitycontroller.CancelAction();
			this.entitycontroller.ResetAnimation();
		}
	}

	// Token: 0x060017F8 RID: 6136 RVA: 0x000948FC File Offset: 0x00092AFC
	public void ClearEmoteFx()
	{
		if (this.emoteFx != null)
		{
			(this.assetController as PlayerAssetController).DestroyEmoteFx();
		}
	}

	// Token: 0x060017F9 RID: 6137 RVA: 0x0009491C File Offset: 0x00092B1C
	public bool PlayAnimation(string animation, float crossfadeDuration, int layer = -1, float normalizedTime = 0f, float tempo = -1f)
	{
		if (string.IsNullOrEmpty(animation))
		{
			return false;
		}
		EntityAnimation entityAnimation = EntityAnimations.Get(animation);
		entityAnimation.crossfadeSpeed = crossfadeDuration;
		entityAnimation.layer = layer;
		entityAnimation.normalizedTime = normalizedTime;
		return this.PlayAnimation(entityAnimation, 0f, true, 1f, tempo);
	}

	// Token: 0x060017FA RID: 6138 RVA: 0x00094964 File Offset: 0x00092B64
	public void ShowCombatPopups(ComEntityUpdate entityUpdate, bool isAA, bool isFirstImpact)
	{
		if (this.wrapper == null)
		{
			return;
		}
		foreach (KeyValuePair<int, float> keyValuePair in entityUpdate.statDeltas)
		{
			Stat key = (Stat)keyValuePair.Key;
			float f = (key == Stat.Health) ? entityUpdate.rawHpDelta : entityUpdate.statDeltas[keyValuePair.Key];
			if (key == Stat.Health || isFirstImpact)
			{
				this.ShowCombatPopup(entityUpdate.spellResult, key, (float)Mathf.CeilToInt(f), isAA, entityUpdate.IsProc);
			}
		}
		if (entityUpdate.spellResult == CombatSolver.SpellResult.Dodge || entityUpdate.spellResult == CombatSolver.SpellResult.Miss)
		{
			CombatPopup.PlayBattleMessagePopup(this.wrapper.transform.position, entityUpdate.spellResult.ToString(), this.isMe);
		}
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x00094A48 File Offset: 0x00092C48
	public void ShowCombatPopupsMultihit(ComEntityUpdate entityUpdate, KeyframeSpellData spellData, float multihitHpDelta, float multihitDeltaSoFar, bool isAA, bool isFirstImpact)
	{
		if (this.wrapper == null)
		{
			return;
		}
		foreach (KeyValuePair<int, float> keyValuePair in entityUpdate.statDeltas)
		{
			Stat key = (Stat)keyValuePair.Key;
			float rawStatDelta = (key == Stat.Health) ? multihitHpDelta : entityUpdate.statDeltas[keyValuePair.Key];
			if (key == Stat.Health || isFirstImpact)
			{
				this.ShowCombatPopup(entityUpdate.spellResult, key, rawStatDelta, isAA, entityUpdate.IsProc);
			}
		}
		if (entityUpdate.spellResult == CombatSolver.SpellResult.Dodge || entityUpdate.spellResult == CombatSolver.SpellResult.Miss)
		{
			CombatPopup.PlayBattleMessagePopup(this.wrapper.transform.position, entityUpdate.spellResult.ToString(), this.isMe);
		}
		if (spellData.totalImpacts > 1 && multihitHpDelta != 0f && this != this.entities.me)
		{
			CombatPopup combatPopup;
			if (spellData.multihitPopups.TryGetValue(this, out combatPopup))
			{
				combatPopup.DestroyPopup();
			}
			int statDelta = this.CalculateDisplayHpDelta(multihitDeltaSoFar);
			spellData.multihitPopups[this] = CombatPopup.CreateMultihitPopup(this.wrapper.transform.position, statDelta);
		}
	}

	// Token: 0x060017FC RID: 6140 RVA: 0x00094B84 File Offset: 0x00092D84
	protected void ShowCombatPopup(CombatSolver.SpellResult spellResult, Stat stat, float rawStatDelta, bool isAA, bool isProc)
	{
		if (this.wrapper == null)
		{
			return;
		}
		if (!EntityStats.DoesCreatePopup(stat))
		{
			return;
		}
		if (this.isMe && spellResult == CombatSolver.SpellResult.Miss)
		{
			return;
		}
		int statDelta = this.CalculateDisplayHpDelta(rawStatDelta);
		switch (spellResult)
		{
		case CombatSolver.SpellResult.None:
			break;
		case CombatSolver.SpellResult.Hit:
			CombatPopup.PlayBattleHitPopup(this.wrapper.transform.position, stat, statDelta, this.isMe, isAA, isProc);
			return;
		case CombatSolver.SpellResult.Crit:
			CombatPopup.PlayBattleCritPopup(this.wrapper.transform.position, stat, statDelta, this.isMe, isAA, isProc);
			return;
		case CombatSolver.SpellResult.Tick:
			CombatPopup.PlayBattleDotPopup(this.wrapper.transform.position, stat, statDelta, this.isMe);
			return;
		default:
			CombatPopup.PlayBattleMessagePopup(this.wrapper.transform.position, spellResult.ToString(), this.isMe);
			break;
		}
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x00094C60 File Offset: 0x00092E60
	public void ShowLevelUp()
	{
		LevelUp.Show();
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x00094C67 File Offset: 0x00092E67
	public void ShowLevelUpParticles()
	{
		SpellFXContainer.mInstance.CreateEntityFX(this, this.isMe, "LevelUpParticles2", null, null, null, true);
	}

	// Token: 0x060017FF RID: 6143 RVA: 0x00094C84 File Offset: 0x00092E84
	public void ShowRankUp()
	{
		RankUp.Show();
	}

	// Token: 0x06001800 RID: 6144 RVA: 0x00094C8B File Offset: 0x00092E8B
	public void ShowRankUpParticles()
	{
		SpellFXContainer.mInstance.CreateEntityFX(this, this.isMe, "RankUp", null, null, null, true);
	}

	// Token: 0x06001801 RID: 6145 RVA: 0x00094CA8 File Offset: 0x00092EA8
	public void ShowTradeSkillUp(TradeSkillType type)
	{
		TradeSkillUp.Show(type);
	}

	// Token: 0x06001802 RID: 6146 RVA: 0x00094CB0 File Offset: 0x00092EB0
	public void ShowTradeSkillUpParticles(TradeSkillType type)
	{
		string entityFX = "";
		if (type != TradeSkillType.Fishing)
		{
			if (type != TradeSkillType.Mining)
			{
			}
		}
		else
		{
			entityFX = "FishingUp";
		}
		SpellFXContainer.mInstance.CreateEntityFX(this, this.isMe, entityFX, null, null, null, true);
	}

	// Token: 0x06001803 RID: 6147 RVA: 0x00094CEC File Offset: 0x00092EEC
	public void CastCancel()
	{
		if (this.spellCastData != null)
		{
			string str = "************************ ";
			string str2 = this.name;
			string str3 = " canceling ";
			SpellTemplate baseSpell = SpellTemplates.GetBaseSpell(this.spellCastData.spellTemplateID);
			Debug.Log(str + str2 + str3 + ((baseSpell != null) ? baseSpell.name : null));
			this.spellCastData = null;
			this.OnCastCancel();
		}
		bool flag = this.keyframeSpellData != null && this.keyframeSpellData.isChannelTick && !this.keyframeSpellData.AreImpactsDone() && !this.keyframeSpellData.hasProjectileLaunched;
		if (this.entitycontroller != null && !flag)
		{
			this.entitycontroller.CancelAction();
		}
		if (this.chargeProjectile != null)
		{
			Util.SafeDestroy(this.chargeProjectile);
		}
	}

	// Token: 0x06001804 RID: 6148 RVA: 0x00094DB0 File Offset: 0x00092FB0
	public virtual Color32 GetReactionColor(Entity entity)
	{
		if (this.visualState == Entity.State.Dead)
		{
			return Color.gray;
		}
		switch (this.react)
		{
		case Entity.Reaction.Neutral:
			return InterfaceColors.EntityReaction.Neutral;
		case Entity.Reaction.Passive:
			return InterfaceColors.EntityReaction.Inactive;
		case Entity.Reaction.PassiveAggressive:
			return InterfaceColors.EntityReaction.Inactive;
		default:
			if (Entities.Instance.me.CanAttack(this))
			{
				return InterfaceColors.EntityReaction.Hostile;
			}
			return InterfaceColors.EntityReaction.Friendly;
		}
	}

	// Token: 0x06001805 RID: 6149 RVA: 0x00094E1D File Offset: 0x0009301D
	public virtual Color32 GetNamePlateColor()
	{
		if (this.visualState == Entity.State.Dead)
		{
			return Color.gray;
		}
		return this.GetReactionColor(Entities.Instance.me);
	}

	// Token: 0x06001806 RID: 6150 RVA: 0x00094E44 File Offset: 0x00093044
	public void ApplyStatusEffects(ComEntityUpdate entityUpdate, Entity.EffectsToApply effectsToApply = Entity.EffectsToApply.All)
	{
		this.UpdateReaction(entityUpdate.react, false, entityUpdate.time);
		if (this.type == Entity.Type.NPC && this.serverState != Entity.State.InCombat && this.Target != null)
		{
			this.Target = null;
		}
		this.stateEmote = entityUpdate.stateEmote;
		if (this.serverState == Entity.State.Dead)
		{
			AudioManager.StopLoop(this);
		}
		else if (entityUpdate.stateEmote == 0 && entityUpdate.stateEmote != this.stateEmote)
		{
			AudioManager.StopLoop(this);
		}
		if (entityUpdate.isStatusUpdate && this.lastStatusSyncTime <= entityUpdate.time)
		{
			this.lastStatusSyncTime = entityUpdate.time;
			this.statusMap = entityUpdate.statusMap;
		}
		if (entityUpdate.isEffectsFinal)
		{
			this.SyncEffects(entityUpdate);
		}
		else
		{
			this.ApplyEffectOperations(entityUpdate, effectsToApply);
		}
		if (entityUpdate.IsAssetUpdate && this.lastAssetUpdateTime <= entityUpdate.time)
		{
			this.lastAssetUpdateTime = entityUpdate.time;
			this.UpdateOverrideAsset(entityUpdate.overrideAsset);
		}
	}

	// Token: 0x06001807 RID: 6151 RVA: 0x00094F40 File Offset: 0x00093140
	private void SyncEffects(ComEntityUpdate entityUpdate)
	{
		this.lastEffectSyncTime = entityUpdate.time;
		this.serverEffectIDs.Clear();
		this.RemoveAllEffects();
		foreach (ComEffect comEffect in entityUpdate.effects)
		{
			this.serverEffectIDs.Add(comEffect.ID);
			this.AddEffect(new Effect(comEffect));
		}
	}

	// Token: 0x06001808 RID: 6152 RVA: 0x00094FC8 File Offset: 0x000931C8
	public void ApplyEffectOperations(ComEntityUpdate entityUpdate, Entity.EffectsToApply effectsToApply)
	{
		if (this.lastEffectSyncTime > entityUpdate.time)
		{
			return;
		}
		for (int i = 0; i < entityUpdate.effects.Count; i++)
		{
			ComEffect comEffect = entityUpdate.effects[i];
			if ((!comEffect.applyImmediately || effectsToApply != Entity.EffectsToApply.Delayed) && (comEffect.applyImmediately || effectsToApply != Entity.EffectsToApply.Immediate))
			{
				switch (entityUpdate.effectOperations[i])
				{
				case Effect.Operation.Remove:
					this.RemoveEffect(comEffect);
					break;
				case Effect.Operation.Add:
					this.AddEffect(comEffect);
					break;
				case Effect.Operation.Update:
					this.UpdateEffect(comEffect);
					break;
				case Effect.Operation.Immune:
					this.ShowImmuneEffect(comEffect);
					break;
				}
			}
		}
	}

	// Token: 0x06001809 RID: 6153 RVA: 0x0009506C File Offset: 0x0009326C
	public void UpdateServerEffects(ComEntityUpdate entityUpdate)
	{
		for (int i = 0; i < entityUpdate.effects.Count; i++)
		{
			ComEffect comEffect = entityUpdate.effects[i];
			Effect.Operation operation = entityUpdate.effectOperations[i];
			if (operation != Effect.Operation.Remove)
			{
				if (operation == Effect.Operation.Add)
				{
					this.serverEffectIDs.Add(comEffect.ID);
				}
			}
			else
			{
				this.serverEffectIDs.Remove(comEffect.ID);
			}
		}
	}

	// Token: 0x0600180A RID: 6154 RVA: 0x000950D8 File Offset: 0x000932D8
	protected void SyncServerEffects(ComEntity comEntity)
	{
		this.serverEffectIDs.Clear();
		if (comEntity.effects == null)
		{
			return;
		}
		foreach (ComEffect comEffect in comEntity.effects)
		{
			this.serverEffectIDs.Add(comEffect.ID);
		}
	}

	// Token: 0x0600180B RID: 6155 RVA: 0x0009514C File Offset: 0x0009334C
	private bool CanAddEffect(Effect effect)
	{
		return this.serverEffectIDs.Contains(effect.ID);
	}

	// Token: 0x0600180C RID: 6156 RVA: 0x00095164 File Offset: 0x00093364
	private void AddEffect(ComEffect e)
	{
		Effect effect = new Effect(e);
		effect.clientTimeApplied = GameTime.realtimeSinceServerStartup;
		if (!this.CanAddEffect(effect))
		{
			return;
		}
		this.AddEffect(effect);
		if (!effect.template.hideText && this.wrapper != null && (this.isMe || this.entities.GetEntity(e.casterType, e.casterID) == this.entities.me))
		{
			CombatPopup.PlayMessagePopup(this.wrapper.transform.position, effect.template.name, this.isMe, false);
		}
	}

	// Token: 0x0600180D RID: 6157 RVA: 0x00095204 File Offset: 0x00093404
	protected void AddEffect(Effect effect)
	{
		if (!this.CanAddEffect(effect))
		{
			return;
		}
		this.effects.Add(effect);
		Action<Effect> effectAdded = this.EffectAdded;
		if (effectAdded != null)
		{
			effectAdded(effect);
		}
		if (!string.IsNullOrEmpty(effect.template.stackFX))
		{
			SpellFXContainer.mInstance.CreateEntityFX(this, false, effect.template.stackFX, null, null, null, true);
		}
		if (this.assetController != null)
		{
			if (effect.template.randomizeBones)
			{
				this.assetController.SetRandomizedBones(true);
			}
			this.assetController.ApplyShaderFxAndParticles(this.CurrentShaderFx, this.CurrentEffectParticles);
			this.assetController.SetEntityScaleFactor(this.CurrentScaleFactor);
		}
	}

	// Token: 0x0600180E RID: 6158 RVA: 0x000952B8 File Offset: 0x000934B8
	private void UpdateEffect(ComEffect e)
	{
		IEnumerable<Effect> source = this.effects;
		Func<Effect, bool> <>9__0;
		Func<Effect, bool> predicate;
		if ((predicate = <>9__0) == null)
		{
			predicate = (<>9__0 = ((Effect effect) => effect.ID == e.ID));
		}
		using (IEnumerator<Effect> enumerator = source.Where(predicate).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Effect effect2 = enumerator.Current;
				if ((effect2.template.type == EffectTemplate.EffectType.Guild || effect2.template.type == EffectTemplate.EffectType.Perma || effect2.template.type == EffectTemplate.EffectType.PermaOnline) && !effect2.template.hideText && this.wrapper != null && !e.hideText && (this.isMe || this.entities.GetEntity(e.casterType, e.casterID) == this.entities.me))
				{
					CombatPopup.PlayMessagePopup(this.wrapper.transform.position, effect2.template.name, this.isMe, true);
				}
				if (e.stacks > effect2.stacks && !string.IsNullOrEmpty(effect2.template.stackFX))
				{
					SpellFXContainer.mInstance.CreateEntityFX(this, false, effect2.template.stackFX, null, null, null, true);
				}
				effect2.Update(e);
				if (this.assetController != null)
				{
					if (effect2.template.randomizeBones)
					{
						this.assetController.SetRandomizedBones(true);
					}
					this.assetController.SetEntityScaleFactor(this.CurrentScaleFactor);
				}
			}
		}
	}

	// Token: 0x0600180F RID: 6159 RVA: 0x0009547C File Offset: 0x0009367C
	private void RemoveAllEffects()
	{
		if (this.effects == null)
		{
			return;
		}
		for (int i = this.effects.Count - 1; i >= 0; i--)
		{
			this.RemoveEffect(this.effects[i]);
		}
		this.effects.Clear();
	}

	// Token: 0x06001810 RID: 6160 RVA: 0x000954C8 File Offset: 0x000936C8
	private void RemoveEffect(ComEffect e)
	{
		foreach (Effect effect in this.effects)
		{
			if (effect.ID == e.ID)
			{
				if (!effect.template.hideText && this.wrapper != null && !e.hideText && (this.isMe || this.entities.GetEntity(e.casterType, e.casterID) == this.entities.me))
				{
					CombatPopup.PlayMessagePopup(this.wrapper.transform.position, effect.template.name + " Fades", this.isMe, true);
				}
				this.RemoveEffect(effect);
				break;
			}
		}
	}

	// Token: 0x06001811 RID: 6161 RVA: 0x000955B4 File Offset: 0x000937B4
	protected void RemoveEffect(Effect effect)
	{
		effect.Destroy();
		this.effects.Remove(effect);
		Action<Effect> effectRemoved = this.EffectRemoved;
		if (effectRemoved != null)
		{
			effectRemoved(effect);
		}
		if (this.assetController != null)
		{
			if (effect.template.randomizeBones)
			{
				if (!this.effects.Any((Effect e) => e.template.randomizeBones))
				{
					this.assetController.SetRandomizedBones(false);
				}
			}
			this.assetController.ApplyShaderFxAndParticles(this.CurrentShaderFx, this.CurrentEffectParticles);
			this.assetController.SetEntityScaleFactor(this.CurrentScaleFactor);
		}
	}

	// Token: 0x06001812 RID: 6162 RVA: 0x00095664 File Offset: 0x00093864
	protected void ShowImmuneEffect(ComEffect comEffect)
	{
		Effect effect = new Effect(comEffect);
		if (!effect.template.hideText && !comEffect.hideText && (this.isMe || this.entities.GetEntity(comEffect.casterType, comEffect.casterID) == this.entities.me))
		{
			CombatPopup.PlayMessagePopup(this.wrapper.transform.position, effect.template.name + " <Immune>", this.isMe, false);
		}
	}

	// Token: 0x06001813 RID: 6163 RVA: 0x000956EC File Offset: 0x000938EC
	public void UpdateAuras(ComEntityUpdate entityUpdate)
	{
		foreach (AuraOperation auraOperation in entityUpdate.auraOperations)
		{
			Aura.Operation operation = auraOperation.operation;
			if (operation != Aura.Operation.Remove)
			{
				if (operation == Aura.Operation.Add)
				{
					this.AddAura(auraOperation.comAura);
				}
			}
			else
			{
				this.RemoveAura(auraOperation.comAura);
			}
		}
	}

	// Token: 0x06001814 RID: 6164 RVA: 0x00095760 File Offset: 0x00093960
	private void RemoveAllAuras()
	{
		if (this.auras == null)
		{
			return;
		}
		for (int i = this.auras.Count - 1; i >= 0; i--)
		{
			this.RemoveAura(this.auras[i]);
		}
	}

	// Token: 0x06001815 RID: 6165 RVA: 0x000957A0 File Offset: 0x000939A0
	private void AddAura(ComAura comAura)
	{
		if (comAura == null)
		{
			return;
		}
		this.AddAura(new Aura(comAura));
	}

	// Token: 0x06001816 RID: 6166 RVA: 0x000957B2 File Offset: 0x000939B2
	protected void AddAura(Aura aura)
	{
		aura.Init();
		this.auras.Add(aura);
	}

	// Token: 0x06001817 RID: 6167 RVA: 0x000957C8 File Offset: 0x000939C8
	private void RemoveAura(ComAura comAura)
	{
		Aura aura = this.auras.FirstOrDefault((Aura a) => a.ID == comAura.auraId);
		this.RemoveAura(aura);
	}

	// Token: 0x06001818 RID: 6168 RVA: 0x00095804 File Offset: 0x00093A04
	protected void RemoveAura(Aura aura)
	{
		if (aura == null)
		{
			return;
		}
		if (this.AoeDestroyed != null)
		{
			foreach (AoeLocation aoeLocation in aura.aoeLocations)
			{
				this.AoeDestroyed(aoeLocation.ID);
			}
		}
		aura.Destroy();
		this.auras.Remove(aura);
	}

	// Token: 0x06001819 RID: 6169 RVA: 0x00095880 File Offset: 0x00093A80
	public void ApplyStatChanges(ComEntityUpdate entityUpdate, bool shouldUpdateVisualState)
	{
		this.ApplyStatValues(entityUpdate, null);
		if (this.lastStateSyncTime <= entityUpdate.time)
		{
			this.lastStateSyncTime = entityUpdate.time;
			if (shouldUpdateVisualState)
			{
				this.CheckAndUpdateVisualState();
			}
		}
	}

	// Token: 0x0600181A RID: 6170 RVA: 0x000958B4 File Offset: 0x00093AB4
	public void ApplyStatValues(ComEntityUpdate entityUpdate, Func<Stat, bool> filter = null)
	{
		bool flag = false;
		if (entityUpdate.statsCurrent != null)
		{
			int num = Math.Min(entityUpdate.statsCurrent.Length, Entity.Stat_Count);
			for (int i = 0; i < num; i++)
			{
				if (filter == null || filter((Stat)i))
				{
					flag |= this.TryWriteStat(i, entityUpdate.statsCurrent[i], entityUpdate.seq);
				}
			}
			if (entityUpdate.seq >= this.baselineSyncSeq)
			{
				this.baselineSyncSeq = entityUpdate.seq;
				if (entityUpdate.statsBaseline != null)
				{
					this.statsBaseline.SetValues(entityUpdate.statsBaseline);
				}
				if (entityUpdate.XP != -1)
				{
					this.XP = entityUpdate.XP;
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, float> keyValuePair in entityUpdate.statDeltas)
			{
				if (filter == null || filter((Stat)keyValuePair.Key))
				{
					float value;
					if (entityUpdate.statValues != null && entityUpdate.statValues.TryGetValue(keyValuePair.Key, out value))
					{
						flag |= this.TryWriteStat(keyValuePair.Key, value, entityUpdate.seq);
					}
					else
					{
						flag |= this.TryWriteStat(keyValuePair.Key, (float)Math.Round((double)(this.statsCurrent[keyValuePair.Key] + keyValuePair.Value), 2), entityUpdate.seq);
					}
				}
			}
		}
		if (flag)
		{
			this.OnStatUpdate();
		}
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x00095A38 File Offset: 0x00093C38
	private bool TryWriteStat(int statIndex, float value, long seq)
	{
		if (statIndex < 0 || statIndex >= Entity.Stat_Count)
		{
			return false;
		}
		if (this.statSyncSeq == null)
		{
			this.statSyncSeq = new long[Entity.Stat_Count];
		}
		if (seq < this.statSyncSeq[statIndex])
		{
			return false;
		}
		this.statSyncSeq[statIndex] = seq;
		this.statsCurrent[statIndex] = value;
		return true;
	}

	// Token: 0x0600181C RID: 6172 RVA: 0x00095A90 File Offset: 0x00093C90
	protected void MarkAllStatsSynced(long seq)
	{
		if (this.statSyncSeq == null)
		{
			this.statSyncSeq = new long[Entity.Stat_Count];
		}
		for (int i = 0; i < this.statSyncSeq.Length; i++)
		{
			this.statSyncSeq[i] = Math.Max(this.statSyncSeq[i], seq);
		}
		this.baselineSyncSeq = Math.Max(this.baselineSyncSeq, seq);
	}

	// Token: 0x0600181D RID: 6173 RVA: 0x00095AF0 File Offset: 0x00093CF0
	public void ApplyDash(ComDash dash)
	{
		if (dash == null)
		{
			return;
		}
		EntityController entityController = this.entitycontroller;
		if (entityController == null)
		{
			return;
		}
		entityController.DashToPosition(dash.dashEndPosition, dash.speed);
	}

	// Token: 0x0600181E RID: 6174 RVA: 0x00095B17 File Offset: 0x00093D17
	public void RefreshReaction()
	{
		this.UpdateReaction(this.react, true, DateTime.MaxValue);
	}

	// Token: 0x0600181F RID: 6175 RVA: 0x00095B2C File Offset: 0x00093D2C
	protected void UpdateReaction(Entity.Reaction newReaction, bool force, DateTime time)
	{
		if (!force && this.react == newReaction)
		{
			return;
		}
		if (this.lastReactSyncTime <= time)
		{
			this.lastReactSyncTime = time;
			this.react = newReaction;
			if (Entities.Instance.me.target == this)
			{
				this.Unhighlight();
				this.Highlight(this.GetReactionColor(Entities.Instance.me));
			}
			Action<Entity> reactUpdated = this.ReactUpdated;
			if (reactUpdated == null)
			{
				return;
			}
			reactUpdated(this);
		}
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x00095BA8 File Offset: 0x00093DA8
	public void EquipPet(EquipItem pet)
	{
		if (this.wrapper == null)
		{
			return;
		}
		if (!this.isMe && !SettingsManager.OtherPetsVisible)
		{
			return;
		}
		if (this.petGO != null)
		{
			Util.SafeDestroy(this.petGO);
		}
		this.petGO = new GameObject("controller_pet_of_" + this.ID.ToString())
		{
			layer = Layers.NPCS
		};
		this.SetUpPetInteractions(pet);
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x00095C24 File Offset: 0x00093E24
	public void UnequipPet()
	{
		Util.SafeDestroy(this.petGO);
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x00095C34 File Offset: 0x00093E34
	private void OnOtherPetsVisibleUpdated(bool visible)
	{
		if (this.isMe || !this.baseAsset.equips.ContainsKey(EquipItemSlot.Pet))
		{
			return;
		}
		if (visible)
		{
			if (this.petGO == null)
			{
				this.EquipPet(this.baseAsset.equips[EquipItemSlot.Pet]);
				return;
			}
		}
		else
		{
			this.UnequipPet();
		}
	}

	// Token: 0x06001823 RID: 6179 RVA: 0x00095C8E File Offset: 0x00093E8E
	public void SetNamePlateAFK(bool newAFKStatus)
	{
		this.isAFK = newAFKStatus;
		Action<bool> changeAFKStatus = this.ChangeAFKStatus;
		if (changeAFKStatus == null)
		{
			return;
		}
		changeAFKStatus(newAFKStatus);
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x00095CA8 File Offset: 0x00093EA8
	private void PlaySound(MixerTrack.TagType tag, Transform t, SFXType type)
	{
		if (this.entitycontroller.customSFXPlayer != null)
		{
			this.entitycontroller.customSFXPlayer.Play(tag, t, type, -1f, -1f, -1f, -1f, 0f);
		}
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x00095CF4 File Offset: 0x00093EF4
	private void SetUpPetInteractions(EquipItem pet)
	{
		this.petGO.AddComponent<PetMovementController>().Init(this, pet);
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x00095D08 File Offset: 0x00093F08
	public float TurnTo(Vector3 targetDirection, float threshold = 1f)
	{
		Vector3 lhs = this.wrapperTransform.TransformDirection(Vector3.forward);
		float num = Mathf.Acos(Mathf.Clamp(Vector3.Dot(lhs, targetDirection), -1f, 1f)) * 57.29578f;
		if (num > threshold)
		{
			float num2 = num / 180f * 0.65f;
			if (Vector3.Dot(Vector3.Cross(lhs, targetDirection), Vector3.up) < 0f)
			{
				num = -num;
			}
			Quaternion quaternion = this.wrapperTransform.rotation * Quaternion.Euler(0f, num, 0f);
			iTween.RotateTo(this.wrapper, iTween.Hash(new object[]
			{
				"y",
				quaternion.eulerAngles.y,
				"time",
				num2,
				"easetype",
				iTween.EaseType.linear
			}));
		}
		return num;
	}

	// Token: 0x06001827 RID: 6183 RVA: 0x00095DEF File Offset: 0x00093FEF
	public void PlayDelayedAnimation()
	{
		if (this.delayedAnimation != null)
		{
			this.PlayAnimation(this.delayedAnimation, 0f, true, 1f, -1f);
			this.delayedAnimation = null;
		}
	}

	// Token: 0x06001828 RID: 6184 RVA: 0x00095E20 File Offset: 0x00094020
	public void SetTravelFormEmoteOverrides(EntityAsset asset)
	{
		this.travelFormEmoteAnimationOverrides.Clear();
		if (asset == null)
		{
			return;
		}
		if (asset.travelformAnimations == null || asset.travelformAnimations.Length == 0)
		{
			return;
		}
		for (int i = 0; i < asset.travelformAnimations.Length; i++)
		{
			if (!string.IsNullOrEmpty(asset.travelformAnimations[i]))
			{
				string[] array = asset.travelformAnimations[i].Split('>', StringSplitOptions.None);
				if (array.Length == 2)
				{
					this.travelFormEmoteAnimationOverrides.Add(array[0], array[1]);
				}
				else
				{
					Debug.LogWarning("Travel form is trying to parse emote override data but something looks wrong: " + asset.travelformAnimations[i]);
				}
			}
		}
	}

	// Token: 0x06001829 RID: 6185 RVA: 0x00095EB1 File Offset: 0x000940B1
	public bool HasTravelFormEmoteOverrides()
	{
		return this.travelFormEmoteAnimationOverrides.Count > 0;
	}

	// Token: 0x0600182A RID: 6186 RVA: 0x00095EC1 File Offset: 0x000940C1
	public bool HasTravelFormEmoteOverrideState(string overriddenState)
	{
		return !string.IsNullOrEmpty(overriddenState) && this.HasTravelFormEmoteOverrides() && this.travelFormEmoteAnimationOverrides.Keys.Contains(overriddenState);
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x00095EE8 File Offset: 0x000940E8
	public string GetTravelFormEmoteOverrideState(string originalState)
	{
		string result;
		if (this.travelFormEmoteAnimationOverrides.TryGetValue(originalState, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x0600182C RID: 6188 RVA: 0x00095F08 File Offset: 0x00094108
	public string[] ListTravelFormEmoteOverrideKeys()
	{
		return this.travelFormEmoteAnimationOverrides.Keys.ToArray<string>();
	}

	// Token: 0x0600182D RID: 6189 RVA: 0x00095F1A File Offset: 0x0009411A
	public void NamePlateBubble(string msg)
	{
		NamePlate namePlate = this.namePlate;
		if (namePlate == null)
		{
			return;
		}
		namePlate.ChatBubble(msg);
	}

	// Token: 0x0600182E RID: 6190 RVA: 0x00095F2D File Offset: 0x0009412D
	public void NamePlateCutsceneStart()
	{
		NamePlate namePlate = this.namePlate;
		if (namePlate == null)
		{
			return;
		}
		namePlate.CutsceneStart();
	}

	// Token: 0x0600182F RID: 6191 RVA: 0x00095F3F File Offset: 0x0009413F
	public void NamePlateCutsceneStop()
	{
		NamePlate namePlate = this.namePlate;
		if (namePlate == null)
		{
			return;
		}
		namePlate.CutsceneStop();
	}

	// Token: 0x06001830 RID: 6192 RVA: 0x00095F51 File Offset: 0x00094151
	public void NamePlateEmojiShow(string msg)
	{
		NamePlate namePlate = this.namePlate;
		if (namePlate == null)
		{
			return;
		}
		namePlate.EmojiShow(msg);
	}

	// Token: 0x06001831 RID: 6193 RVA: 0x00095F64 File Offset: 0x00094164
	public void HandlePlayEffect(AnimationEvent ae)
	{
	}

	// Token: 0x06001832 RID: 6194 RVA: 0x00095F66 File Offset: 0x00094166
	public void HandlePlayEmoteEffect(AnimationEvent ae)
	{
		if (this.emoteFx != null)
		{
			this.emoteFx.PlayEffectByName(ae.stringParameter);
		}
	}

	// Token: 0x06001833 RID: 6195 RVA: 0x00095F87 File Offset: 0x00094187
	public void HandlePauseEffect(AnimationEvent ae)
	{
	}

	// Token: 0x06001834 RID: 6196 RVA: 0x00095F89 File Offset: 0x00094189
	public void HandlePauseEmoteEffect(AnimationEvent ae)
	{
		if (this.emoteFx != null)
		{
			this.emoteFx.PauseEffectByName(ae.stringParameter);
		}
	}

	// Token: 0x06001835 RID: 6197 RVA: 0x00095FAA File Offset: 0x000941AA
	public void HandleUnpauseEffect(AnimationEvent ae)
	{
	}

	// Token: 0x06001836 RID: 6198 RVA: 0x00095FAC File Offset: 0x000941AC
	public void HandleUnpauseEmoteEffect(AnimationEvent ae)
	{
		if (this.emoteFx != null)
		{
			this.emoteFx.PauseEffectByName(ae.stringParameter);
		}
	}

	// Token: 0x06001837 RID: 6199 RVA: 0x00095FCD File Offset: 0x000941CD
	public void HandleStopEffect(AnimationEvent ae)
	{
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x00095FCF File Offset: 0x000941CF
	public void HandleStopEmoteEffect(AnimationEvent ae)
	{
		if (this.emoteFx != null)
		{
			this.emoteFx.StopEffectByName(ae.stringParameter);
		}
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x00095FF0 File Offset: 0x000941F0
	public void HandleEnableObject(AnimationEvent ae)
	{
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x00095FF2 File Offset: 0x000941F2
	public void HandleEnableEmoteObject(AnimationEvent ae)
	{
		if (this.emoteFx != null)
		{
			this.emoteFx.EnableObjectByName(ae.stringParameter);
		}
	}

	// Token: 0x0600183B RID: 6203 RVA: 0x00096013 File Offset: 0x00094213
	public void HandleDisableObject(AnimationEvent ae)
	{
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x00096015 File Offset: 0x00094215
	public void HandleDisableEmoteObject(AnimationEvent ae)
	{
		if (this.emoteFx != null)
		{
			this.emoteFx.DisableObjectByName(ae.stringParameter);
		}
	}

	// Token: 0x0600183D RID: 6205 RVA: 0x00096036 File Offset: 0x00094236
	public void HandleAnimation3DSoundEvent()
	{
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x00096038 File Offset: 0x00094238
	public void HandleAnimation2DSoundEvent()
	{
	}

	// Token: 0x0400118E RID: 4494
	public const float Backpedal_Speed_Percent = 0.6f;

	// Token: 0x0400118F RID: 4495
	public const float Walk_Speed_Percent = 0.25f;

	// Token: 0x04001190 RID: 4496
	public const float Side_Speed_Percent = 0.9f;

	// Token: 0x04001191 RID: 4497
	public const float Run_Speed = 6.5f;

	// Token: 0x04001192 RID: 4498
	public const float Walk_Speed = 1.625f;

	// Token: 0x04001193 RID: 4499
	public const float Max_Ult_Charge = 1000f;

	// Token: 0x04001194 RID: 4500
	public const float Melee_Distance = 4f;

	// Token: 0x04001195 RID: 4501
	public readonly Vector3 LOSOffset = new Vector3(0f, 1.75f, 0f);

	// Token: 0x04001196 RID: 4502
	private Dictionary<string, string> travelFormEmoteAnimationOverrides = new Dictionary<string, string>();

	// Token: 0x04001197 RID: 4503
	public bool IsSheathed;

	// Token: 0x04001198 RID: 4504
	public int ID;

	// Token: 0x04001199 RID: 4505
	public Entity.Type type;

	// Token: 0x0400119A RID: 4506
	public string name;

	// Token: 0x0400119B RID: 4507
	public int EquippedClassID;

	// Token: 0x0400119C RID: 4508
	public int EquippedClassXP;

	// Token: 0x0400119D RID: 4509
	public int TotalClassRank;

	// Token: 0x0400119E RID: 4510
	public string Description;

	// Token: 0x0400119F RID: 4511
	public int XP;

	// Token: 0x040011A0 RID: 4512
	public OwnerMachine OwnedMachine;

	// Token: 0x040011A1 RID: 4513
	public bool isBoss;

	// Token: 0x040011A2 RID: 4514
	public EntityAnimation delayedAnimation;

	// Token: 0x040011A3 RID: 4515
	public EntityAsset baseAsset;

	// Token: 0x040011A4 RID: 4516
	public EntityAsset overrideAsset;

	// Token: 0x040011A5 RID: 4517
	public float combatRadius = 0.55f;

	// Token: 0x040011A6 RID: 4518
	public bool IsTargetReticleHidden;

	// Token: 0x040011A7 RID: 4519
	public int areaID;

	// Token: 0x040011A8 RID: 4520
	public int cellID;

	// Token: 0x040011A9 RID: 4521
	public string ClassName;

	// Token: 0x040011AA RID: 4522
	public Transform wrapperTransform;

	// Token: 0x040011AB RID: 4523
	public GameObject _wrapper;

	// Token: 0x040011AF RID: 4527
	public EntityController entitycontroller;

	// Token: 0x040011B0 RID: 4528
	public MovementController moveController;

	// Token: 0x040011B1 RID: 4529
	public bool IsMovementDisabled;

	// Token: 0x040011B2 RID: 4530
	public bool isAssetTransforming;

	// Token: 0x040011B4 RID: 4532
	protected ResourceNode targetNode;

	// Token: 0x040011B5 RID: 4533
	protected Transform targetTransform;

	// Token: 0x040011B7 RID: 4535
	private uint lastSpellRecasts;

	// Token: 0x040011B8 RID: 4536
	private GameObject levelUpPopup;

	// Token: 0x040011B9 RID: 4537
	public Vector3 position;

	// Token: 0x040011BA RID: 4538
	public Quaternion rotation = Quaternion.Euler(Vector3.zero);

	// Token: 0x040011BB RID: 4539
	public bool isPvPFlagged;

	// Token: 0x040011BC RID: 4540
	public int teamID;

	// Token: 0x040011BD RID: 4541
	protected Entities entities = Entities.Instance;

	// Token: 0x040011BE RID: 4542
	protected Camera mainCamera;

	// Token: 0x040011BF RID: 4543
	private List<SequencedEvent> frameEvents = new List<SequencedEvent>();

	// Token: 0x040011C0 RID: 4544
	public int ExpectedTotalStat;

	// Token: 0x040011C1 RID: 4545
	public EntityStats statsBaseline;

	// Token: 0x040011C2 RID: 4546
	public EntityStats statsCurrent;

	// Token: 0x040011C3 RID: 4547
	public EntityResists resists;

	// Token: 0x040011C4 RID: 4548
	public List<CombatSolver.Element> elements = new List<CombatSolver.Element>();

	// Token: 0x040011C5 RID: 4549
	public Entity.StatusType statusMap;

	// Token: 0x040011C6 RID: 4550
	public List<Effect> effects = new List<Effect>();

	// Token: 0x040011C7 RID: 4551
	public List<int> serverEffectIDs = new List<int>();

	// Token: 0x040011C8 RID: 4552
	public SpellComboState comboState = new SpellComboState();

	// Token: 0x040011C9 RID: 4553
	public List<Aura> auras = new List<Aura>();

	// Token: 0x040011CA RID: 4554
	private DateTime lastEffectSyncTime;

	// Token: 0x040011CB RID: 4555
	private DateTime lastStateSyncTime;

	// Token: 0x040011CC RID: 4556
	private DateTime lastStatusSyncTime;

	// Token: 0x040011CD RID: 4557
	private long[] statSyncSeq;

	// Token: 0x040011CE RID: 4558
	private long baselineSyncSeq;

	// Token: 0x040011CF RID: 4559
	private static readonly int Stat_Count = Enum.GetValues(typeof(Stat)).Length;

	// Token: 0x040011D0 RID: 4560
	private DateTime lastReactSyncTime;

	// Token: 0x040011D1 RID: 4561
	private DateTime lastAssetUpdateTime;

	// Token: 0x040011D2 RID: 4562
	private Entity.State _serverState;

	// Token: 0x040011D3 RID: 4563
	private Entity.State _visualState;

	// Token: 0x040011D4 RID: 4564
	public Entity.Reaction react;

	// Token: 0x040011D5 RID: 4565
	public int stateEmote;

	// Token: 0x040011D6 RID: 4566
	public EmoteEffectTrigger emoteFx;

	// Token: 0x040011D7 RID: 4567
	public Entity.PhaseState phaseState;

	// Token: 0x040011D8 RID: 4568
	public SpellCastData spellCastData;

	// Token: 0x040011D9 RID: 4569
	public int Portrait;

	// Token: 0x040011DA RID: 4570
	public int Title;

	// Token: 0x040011DB RID: 4571
	public string TitleName;

	// Token: 0x040011DC RID: 4572
	private KeyframeSpellData keyframeSpellData;

	// Token: 0x040011DD RID: 4573
	private GameObject chargeProjectile;

	// Token: 0x040011DE RID: 4574
	public EntityAssetData entitySpots;

	// Token: 0x040011DF RID: 4575
	public NamePlate namePlate;

	// Token: 0x040011E0 RID: 4576
	private SmoothTrail aaSmoothTrail;

	// Token: 0x040011E1 RID: 4577
	private SmoothTrail spellSmoothTrail;

	// Token: 0x040011E2 RID: 4578
	public GameObject petGO;

	// Token: 0x040011E3 RID: 4579
	public bool isAFK;

	// Token: 0x040011E4 RID: 4580
	public bool isUnderwater;

	// Token: 0x040011E5 RID: 4581
	public int LiveEventID;

	// Token: 0x040011E6 RID: 4582
	public string AnimatorController = "";

	// Token: 0x040011E7 RID: 4583
	public string SpawnAnimation = "";

	// Token: 0x040011E8 RID: 4584
	public bool HasInstrument;

	// Token: 0x040011E9 RID: 4585
	public string LiveEventSpawnTag = "";

	// Token: 0x040011EA RID: 4586
	public List<NPC> Summons = new List<NPC>();

	// Token: 0x040011FC RID: 4604
	public Action<Entity> ReactUpdated;

	// Token: 0x04001206 RID: 4614
	public Action<EntityAsset> OverrideAssetUpdated;

	// Token: 0x04001209 RID: 4617
	private int scaledLevel;

	// Token: 0x0400120A RID: 4618
	private int level;

	// Token: 0x0400120B RID: 4619
	private readonly List<string> stepSounds = new List<string>
	{
		"Footsteps_B2",
		"Footsteps_B3"
	};

	// Token: 0x0400120D RID: 4621
	private List<SequencedEvent> queuedCombatEvents = new List<SequencedEvent>();

	// Token: 0x02000AAA RID: 2730
	public enum Type
	{
		// Token: 0x040042EF RID: 17135
		Undefined,
		// Token: 0x040042F0 RID: 17136
		Player,
		// Token: 0x040042F1 RID: 17137
		NPC
	}

	// Token: 0x02000AAB RID: 2731
	[Flags]
	public enum StatusType : long
	{
		// Token: 0x040042F3 RID: 17139
		None = 0L,
		// Token: 0x040042F4 RID: 17140
		Slow = 1L,
		// Token: 0x040042F5 RID: 17141
		Sleep = 2L,
		// Token: 0x040042F6 RID: 17142
		Blind = 4L,
		// Token: 0x040042F7 RID: 17143
		Fear = 8L,
		// Token: 0x040042F8 RID: 17144
		Root = 16L,
		// Token: 0x040042F9 RID: 17145
		Silence = 32L,
		// Token: 0x040042FA RID: 17146
		Stun = 64L,
		// Token: 0x040042FB RID: 17147
		Taunt = 128L,
		// Token: 0x040042FC RID: 17148
		Freeze = 256L,
		// Token: 0x040042FD RID: 17149
		Suppress = 512L,
		// Token: 0x040042FE RID: 17150
		SlowMovement = 1L,
		// Token: 0x040042FF RID: 17151
		NoMovement = 338L,
		// Token: 0x04004300 RID: 17152
		StopAnimation = 320L,
		// Token: 0x04004301 RID: 17153
		NoSpells = 362L,
		// Token: 0x04004302 RID: 17154
		NoAA = 330L,
		// Token: 0x04004303 RID: 17155
		CC = 379L
	}

	// Token: 0x02000AAC RID: 2732
	public enum State
	{
		// Token: 0x04004305 RID: 17157
		Normal,
		// Token: 0x04004306 RID: 17158
		InCombat,
		// Token: 0x04004307 RID: 17159
		Dead,
		// Token: 0x04004308 RID: 17160
		Interacting,
		// Token: 0x04004309 RID: 17161
		Leashing
	}

	// Token: 0x02000AAD RID: 2733
	public enum Reaction
	{
		// Token: 0x0400430B RID: 17163
		Friendly,
		// Token: 0x0400430C RID: 17164
		Hostile,
		// Token: 0x0400430D RID: 17165
		Neutral,
		// Token: 0x0400430E RID: 17166
		Passive,
		// Token: 0x0400430F RID: 17167
		PassiveAggressive,
		// Token: 0x04004310 RID: 17168
		AgroAll,
		// Token: 0x04004311 RID: 17169
		AgroOtherKind
	}

	// Token: 0x02000AAE RID: 2734
	public enum Resource
	{
		// Token: 0x04004313 RID: 17171
		None,
		// Token: 0x04004314 RID: 17172
		Mana,
		// Token: 0x04004315 RID: 17173
		Spirit,
		// Token: 0x04004316 RID: 17174
		Determination,
		// Token: 0x04004317 RID: 17175
		Bullets,
		// Token: 0x04004318 RID: 17176
		Souls,
		// Token: 0x04004319 RID: 17177
		Chi,
		// Token: 0x0400431A RID: 17178
		Focus,
		// Token: 0x0400431B RID: 17179
		Fury,
		// Token: 0x0400431C RID: 17180
		ManaNoRegen,
		// Token: 0x0400431D RID: 17181
		BreathOfTheWind,
		// Token: 0x0400431E RID: 17182
		Bullet
	}

	// Token: 0x02000AAF RID: 2735
	public enum ImpactSource
	{
		// Token: 0x04004320 RID: 17184
		Animation,
		// Token: 0x04004321 RID: 17185
		FX,
		// Token: 0x04004322 RID: 17186
		Projectile,
		// Token: 0x04004323 RID: 17187
		Aura
	}

	// Token: 0x02000AB0 RID: 2736
	public enum EffectsToApply
	{
		// Token: 0x04004325 RID: 17189
		All,
		// Token: 0x04004326 RID: 17190
		Immediate,
		// Token: 0x04004327 RID: 17191
		Delayed
	}

	// Token: 0x02000AB1 RID: 2737
	public enum PhaseState
	{
		// Token: 0x04004329 RID: 17193
		None,
		// Token: 0x0400432A RID: 17194
		Phase1,
		// Token: 0x0400432B RID: 17195
		Phase2
	}
}

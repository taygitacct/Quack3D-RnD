using System;
using System.Collections.Generic;
using System.ComponentModel;
using StatCurves;

// Token: 0x02000300 RID: 768
public class EquipItem
{
	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06001864 RID: 6244 RVA: 0x00096818 File Offset: 0x00094A18
	// (set) Token: 0x06001865 RID: 6245 RVA: 0x00096820 File Offset: 0x00094A20
	public int ID { get; set; }

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06001866 RID: 6246 RVA: 0x00096829 File Offset: 0x00094A29
	// (set) Token: 0x06001867 RID: 6247 RVA: 0x00096831 File Offset: 0x00094A31
	public EquipItemSlot EquipSlot { get; set; }

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06001868 RID: 6248 RVA: 0x0009683A File Offset: 0x00094A3A
	// (set) Token: 0x06001869 RID: 6249 RVA: 0x00096842 File Offset: 0x00094A42
	[DefaultValue("")]
	public string AssetName { get; set; }

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x0600186A RID: 6250 RVA: 0x0009684B File Offset: 0x00094A4B
	// (set) Token: 0x0600186B RID: 6251 RVA: 0x00096853 File Offset: 0x00094A53
	[DefaultValue("")]
	public string FileCM { get; set; }

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x0600186C RID: 6252 RVA: 0x0009685C File Offset: 0x00094A5C
	// (set) Token: 0x0600186D RID: 6253 RVA: 0x00096864 File Offset: 0x00094A64
	[DefaultValue("")]
	public string FileD { get; set; }

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x0600186E RID: 6254 RVA: 0x0009686D File Offset: 0x00094A6D
	// (set) Token: 0x0600186F RID: 6255 RVA: 0x00096875 File Offset: 0x00094A75
	[DefaultValue("")]
	public string FileC { get; set; }

	// Token: 0x06001870 RID: 6256 RVA: 0x0009687E File Offset: 0x00094A7E
	public EquipItem()
	{
	}

	// Token: 0x06001871 RID: 6257 RVA: 0x00096888 File Offset: 0x00094A88
	public EquipItem(EquipItem eItem)
	{
		this.ID = eItem.ID;
		this.GenderBased = eItem.GenderBased;
		this.EquipSlot = eItem.EquipSlot;
		this.RegionType = eItem.RegionType;
		this.Mesh0 = eItem.Mesh0;
		this.Mesh1 = eItem.Mesh1;
		this.MeshF0 = eItem.MeshF0;
		this.MeshF1 = eItem.MeshF1;
		this.ColorType = eItem.ColorType;
		this.AssetName = eItem.AssetName;
		this.FileCM = eItem.FileCM;
		this.FileD = eItem.FileD;
		this.FileC = eItem.FileC;
		this.ColorR = eItem.ColorR;
		this.ColorG = eItem.ColorG;
		this.ColorB = eItem.ColorB;
		this.BlendModeR = eItem.BlendModeR;
		this.BlendModeG = eItem.BlendModeG;
		this.BlendModeB = eItem.BlendModeB;
		this.bundle = eItem.bundle;
		this.animations = eItem.animations;
		this.DisableSheathing = eItem.DisableSheathing;
		this.IsRaw = eItem.IsRaw;
	}

	// Token: 0x06001872 RID: 6258 RVA: 0x000969AF File Offset: 0x00094BAF
	public EquipItem(EquipItemSlot equipSlot, string assetName, BundleInfo bundle)
	{
		this.EquipSlot = equipSlot;
		this.AssetName = assetName;
		this.bundle = bundle;
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x000969CC File Offset: 0x00094BCC
	public byte GetMeshType0(string gender)
	{
		if (!(gender == "F"))
		{
			return this.Mesh0;
		}
		return this.MeshF0;
	}

	// Token: 0x06001874 RID: 6260 RVA: 0x000969E8 File Offset: 0x00094BE8
	public byte GetMeshType1(string gender)
	{
		if (!(gender == "F"))
		{
			return this.Mesh1;
		}
		return this.MeshF1;
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x06001875 RID: 6261 RVA: 0x00096A04 File Offset: 0x00094C04
	public Rectangle Rect
	{
		get
		{
			EquipItemSlot equipSlot = this.EquipSlot;
			switch (equipSlot)
			{
			case EquipItemSlot.Class:
			case EquipItemSlot.Armor:
				break;
			case EquipItemSlot.Belt:
				return new Rectangle(640, 658, 384, 366);
			case EquipItemSlot.Bracers:
			case EquipItemSlot.Gloves:
				return new Rectangle(342, 0, 300, 512);
			case EquipItemSlot.Boots:
				return new Rectangle(0, 0, 340, 512);
			default:
				if (equipSlot != EquipItemSlot.SkinDecal)
				{
					return null;
				}
				break;
			}
			if (this.RegionType == 0)
			{
				return new Rectangle(0, 0, 640, 1024);
			}
			return new Rectangle(0, 0, 1024, 1024);
		}
	}

	// Token: 0x1700031B RID: 795
	// (get) Token: 0x06001876 RID: 6262 RVA: 0x00096AB0 File Offset: 0x00094CB0
	public EntityArmorColor ArmorColor
	{
		get
		{
			return new EntityArmorColor
			{
				R = this.ColorR.ToColor32(),
				G = this.ColorG.ToColor32(),
				B = ((this.ColorB == null) ? "000000".ToColor32() : this.ColorB.ToColor32())
			};
		}
	}

	// Token: 0x1700031C RID: 796
	// (get) Token: 0x06001877 RID: 6263 RVA: 0x00096B10 File Offset: 0x00094D10
	public bool IsWeapon
	{
		get
		{
			return ItemSlots.IsWeaponSlot(this.EquipSlot);
		}
	}

	// Token: 0x1700031D RID: 797
	// (get) Token: 0x06001878 RID: 6264 RVA: 0x00096B1D File Offset: 0x00094D1D
	public bool IsTool
	{
		get
		{
			return ItemSlots.IsToolSlot(this.EquipSlot);
		}
	}

	// Token: 0x06001879 RID: 6265 RVA: 0x00096B2A File Offset: 0x00094D2A
	public bool HasAnimations()
	{
		return this.animations.Count > 0;
	}

	// Token: 0x04001259 RID: 4697
	public ItemGenderBasedType GenderBased;

	// Token: 0x0400125B RID: 4699
	public byte RegionType;

	// Token: 0x0400125C RID: 4700
	public byte Mesh0;

	// Token: 0x0400125D RID: 4701
	public byte Mesh1;

	// Token: 0x0400125E RID: 4702
	public byte MeshF0;

	// Token: 0x0400125F RID: 4703
	public byte MeshF1;

	// Token: 0x04001260 RID: 4704
	public byte ColorType;

	// Token: 0x04001265 RID: 4709
	public string ColorR;

	// Token: 0x04001266 RID: 4710
	public string ColorG;

	// Token: 0x04001267 RID: 4711
	public string ColorB;

	// Token: 0x04001268 RID: 4712
	public byte BlendModeR;

	// Token: 0x04001269 RID: 4713
	public byte BlendModeG;

	// Token: 0x0400126A RID: 4714
	public byte BlendModeB;

	// Token: 0x0400126B RID: 4715
	public List<string> animations;

	// Token: 0x0400126C RID: 4716
	public BundleInfo bundle;

	// Token: 0x0400126D RID: 4717
	public bool DisableSheathing;

	// Token: 0x0400126E RID: 4718
	public bool IsRaw;
}

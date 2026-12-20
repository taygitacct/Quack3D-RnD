using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using StatCurves;

// Token: 0x020002FC RID: 764
public class EntityAsset
{
	// Token: 0x17000309 RID: 777
	// (get) Token: 0x06001844 RID: 6212 RVA: 0x000963DB File Offset: 0x000945DB
	// (set) Token: 0x06001845 RID: 6213 RVA: 0x000963E3 File Offset: 0x000945E3
	public string ColorHair { get; set; }

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x06001846 RID: 6214 RVA: 0x000963EC File Offset: 0x000945EC
	// (set) Token: 0x06001847 RID: 6215 RVA: 0x000963F4 File Offset: 0x000945F4
	public string ColorEye { get; set; }

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06001848 RID: 6216 RVA: 0x000963FD File Offset: 0x000945FD
	// (set) Token: 0x06001849 RID: 6217 RVA: 0x00096405 File Offset: 0x00094605
	public string ColorLip { get; set; }

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x0600184A RID: 6218 RVA: 0x0009640E File Offset: 0x0009460E
	// (set) Token: 0x0600184B RID: 6219 RVA: 0x00096416 File Offset: 0x00094616
	public string ColorSkinA { get; set; }

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x0600184C RID: 6220 RVA: 0x0009641F File Offset: 0x0009461F
	// (set) Token: 0x0600184D RID: 6221 RVA: 0x00096427 File Offset: 0x00094627
	public string ColorSkinB { get; set; }

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x0600184E RID: 6222 RVA: 0x00096430 File Offset: 0x00094630
	// (set) Token: 0x0600184F RID: 6223 RVA: 0x00096438 File Offset: 0x00094638
	public string ColorBrow { get; set; }

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06001850 RID: 6224 RVA: 0x00096441 File Offset: 0x00094641
	public string[] travelformAnimations
	{
		get
		{
			Item castItem = this.CastItem;
			if (castItem == null)
			{
				return null;
			}
			List<string> animations = castItem.animations;
			if (animations == null)
			{
				return null;
			}
			return animations.ToArray();
		}
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x0009645F File Offset: 0x0009465F
	public EntityAsset()
	{
	}

	// Token: 0x06001852 RID: 6226 RVA: 0x00096498 File Offset: 0x00094698
	public EntityAsset(EntityAsset target)
	{
		this.gender = target.gender;
		this.prefab = target.prefab;
		this.bundle = target.bundle;
		this.ColorHair = target.ColorHair;
		this.ColorEye = target.ColorEye;
		this.ColorLip = target.ColorLip;
		this.Hair = target.Hair;
		this.Stache = target.Stache;
		this.Beard = target.Beard;
		this.Braid = target.Braid;
		this.Face = target.Face;
		this.ColorR = target.ColorR;
		this.ColorG = target.ColorG;
		this.ColorB = target.ColorB;
		this.ColorSkinA = target.ColorSkinA;
		this.ColorSkinB = target.ColorSkinB;
		this.ColorBrow = target.ColorBrow;
		this.equips = target.equips.ToDictionary((KeyValuePair<EquipItemSlot, EquipItem> entry) => entry.Key, (KeyValuePair<EquipItemSlot, EquipItem> entry) => entry.Value);
		this.npcEquips = ((target.npcEquips != null) ? target.npcEquips.ToList<EquipItem>() : new List<EquipItem>());
		this.ScaleFactor = target.ScaleFactor;
		this.NPCID = target.NPCID;
		this.WeaponRequired = target.WeaponRequired;
		this.DualWield = target.DualWield;
		this.Current = target.Current;
		this.CastItem = target.CastItem;
	}

	// Token: 0x04001235 RID: 4661
	public string Name;

	// Token: 0x04001236 RID: 4662
	public string gender;

	// Token: 0x04001237 RID: 4663
	public string prefab;

	// Token: 0x04001238 RID: 4664
	public BundleInfo bundle;

	// Token: 0x0400123A RID: 4666
	public int Hair;

	// Token: 0x0400123D RID: 4669
	public int Stache;

	// Token: 0x0400123E RID: 4670
	public int Beard;

	// Token: 0x0400123F RID: 4671
	public int Braid;

	// Token: 0x04001240 RID: 4672
	public int Face;

	// Token: 0x04001241 RID: 4673
	public string ColorR;

	// Token: 0x04001242 RID: 4674
	public string ColorG;

	// Token: 0x04001243 RID: 4675
	public string ColorB;

	// Token: 0x04001246 RID: 4678
	public Dictionary<EquipItemSlot, EquipItem> equips = new Dictionary<EquipItemSlot, EquipItem>();

	// Token: 0x04001247 RID: 4679
	public List<EquipItem> npcEquips = new List<EquipItem>();

	// Token: 0x04001248 RID: 4680
	public float ScaleFactor = 1f;

	// Token: 0x04001249 RID: 4681
	public int NPCID;

	// Token: 0x0400124A RID: 4682
	[DefaultValue(EquipItemSlot.Weapon)]
	public EquipItemSlot WeaponRequired = EquipItemSlot.Weapon;

	// Token: 0x0400124B RID: 4683
	public bool DualWield;

	// Token: 0x0400124C RID: 4684
	public EquipItemSlot Current = EquipItemSlot.Weapon;

	// Token: 0x0400124D RID: 4685
	public Item CastItem;
}

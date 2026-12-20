using System;
using System.Collections.Generic;

namespace Assets.Scripts.Game
{
	// Token: 0x02000800 RID: 2048
	public static class EffectTemplates
	{
		// Token: 0x060038B0 RID: 14512 RVA: 0x00185CD9 File Offset: 0x00183ED9
		public static void Init(Dictionary<int, List<EffectVersion>> effectVersions)
		{
			EffectTemplates.table = effectVersions;
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x00185CE1 File Offset: 0x00183EE1
		public static EffectTemplate GetBaseEffect(int effectId)
		{
			return EffectTemplates.Get(effectId, 0, 0);
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x00185CEC File Offset: 0x00183EEC
		public static bool InsertBaseIfMissing(EffectVersion version)
		{
			if (version == null || version.effectTemplate == null || EffectTemplates.table.ContainsKey(version.effectTemplate.ID))
			{
				return false;
			}
			EffectTemplates.table[version.effectTemplate.ID] = new List<EffectVersion>
			{
				version
			};
			return true;
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x00185D40 File Offset: 0x00183F40
		public static string GetEffectName(int effectId)
		{
			EffectTemplate baseEffect = EffectTemplates.GetBaseEffect(effectId);
			if (baseEffect == null)
			{
				return null;
			}
			return baseEffect.name;
		}

		// Token: 0x060038B4 RID: 14516 RVA: 0x00185D60 File Offset: 0x00183F60
		public static List<KeyValuePair<int, string>> GetAllEffects()
		{
			List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
			foreach (int num in EffectTemplates.table.Keys)
			{
				EffectTemplate baseEffect = EffectTemplates.GetBaseEffect(num);
				if (baseEffect != null)
				{
					list.Add(new KeyValuePair<int, string>(num, baseEffect.name));
				}
			}
			return list;
		}

		// Token: 0x060038B5 RID: 14517 RVA: 0x00185DD4 File Offset: 0x00183FD4
		public static List<string> GetUpgradeNames(int effectId)
		{
			List<string> list = new List<string>();
			List<EffectVersion> list2;
			if (!EffectTemplates.table.TryGetValue(effectId, out list2) || list2 == null)
			{
				return list;
			}
			EffectTemplate baseEffect = EffectTemplates.GetBaseEffect(effectId);
			string b = (baseEffect != null) ? baseEffect.name : null;
			foreach (EffectVersion effectVersion in list2)
			{
				string text;
				if (effectVersion == null)
				{
					text = null;
				}
				else
				{
					EffectTemplate effectTemplate = effectVersion.effectTemplate;
					text = ((effectTemplate != null) ? effectTemplate.name : null);
				}
				string text2 = text;
				if (!string.IsNullOrEmpty(text2) && !(text2 == b) && !list.Contains(text2))
				{
					list.Add(text2);
				}
			}
			return list;
		}

		// Token: 0x060038B6 RID: 14518 RVA: 0x00185E8C File Offset: 0x0018408C
		public static EffectTemplate Get(int effectId, int upgradeID, int classRank = 0)
		{
			List<EffectVersion> list;
			if (!EffectTemplates.table.TryGetValue(effectId, out list))
			{
				return null;
			}
			foreach (EffectVersion effectVersion in list)
			{
				if (effectVersion.effectTemplate.type == EffectTemplate.EffectType.Passive && classRank > 0 && classRank >= effectVersion.reqPassiveClassRank)
				{
					return effectVersion.effectTemplate;
				}
				if (effectVersion.upgradeID == upgradeID)
				{
					return effectVersion.effectTemplate;
				}
			}
			return null;
		}

		// Token: 0x060038B7 RID: 14519 RVA: 0x00185F20 File Offset: 0x00184120
		public static EffectTemplate MachineGet(int effectId, int upgradeID)
		{
			List<EffectVersion> list;
			if (!EffectTemplates.table.TryGetValue(effectId, out list))
			{
				return null;
			}
			foreach (EffectVersion effectVersion in list)
			{
				if (effectVersion.upgradeID == upgradeID)
				{
					return effectVersion.effectTemplate;
				}
			}
			return null;
		}

		// Token: 0x0400373F RID: 14143
		private static Dictionary<int, List<EffectVersion>> table = new Dictionary<int, List<EffectVersion>>();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020005AD RID: 1453
public static class HighlightTargets
{
	// Token: 0x140000C8 RID: 200
	// (add) Token: 0x06002459 RID: 9305 RVA: 0x000D62C0 File Offset: 0x000D44C0
	// (remove) Token: 0x0600245A RID: 9306 RVA: 0x000D62F4 File Offset: 0x000D44F4
	public static event Action<HighlightTarget> TargetRemoved;

	// Token: 0x0600245B RID: 9307 RVA: 0x000D6328 File Offset: 0x000D4528
	public static void Add(HighlightTarget target)
	{
		if (!HighlightTargets.targets.ContainsKey(target.Target))
		{
			HighlightTargets.targets.Add(target.Target, new List<GameObject>());
		}
		HighlightTargets.targets[target.Target].Add(target.gameObject);
	}

	// Token: 0x0600245C RID: 9308 RVA: 0x000D6378 File Offset: 0x000D4578
	public static void Remove(HighlightTarget target)
	{
		if (HighlightTargets.targets.ContainsKey(target.Target))
		{
			HighlightTargets.targets[target.Target].Remove(target.gameObject);
			if (HighlightTargets.DetectRemoval)
			{
				Action<HighlightTarget> targetRemoved = HighlightTargets.TargetRemoved;
				if (targetRemoved == null)
				{
					return;
				}
				targetRemoved(target);
			}
		}
	}

	// Token: 0x0600245D RID: 9309 RVA: 0x000D63CA File Offset: 0x000D45CA
	public static GameObject Get(HighlightTargetName targetName)
	{
		if (HighlightTargets.targets.ContainsKey(targetName))
		{
			return HighlightTargets.targets[targetName].FirstOrDefault<GameObject>();
		}
		return null;
	}

	// Token: 0x0600245E RID: 9310 RVA: 0x000D63EB File Offset: 0x000D45EB
	public static GameObject Get(HighlightTargetName targetName, Func<GameObject, bool> search)
	{
		if (HighlightTargets.targets.ContainsKey(targetName))
		{
			return HighlightTargets.targets[targetName].Where(search).FirstOrDefault<GameObject>();
		}
		return null;
	}

	// Token: 0x0600245F RID: 9311 RVA: 0x000D6412 File Offset: 0x000D4612
	public static List<GameObject> GetAll(HighlightTargetName targetName)
	{
		if (HighlightTargets.targets.ContainsKey(targetName))
		{
			return HighlightTargets.targets[targetName];
		}
		return null;
	}

	// Token: 0x04002295 RID: 8853
	public static bool DetectRemoval = true;

	// Token: 0x04002297 RID: 8855
	private static Dictionary<HighlightTargetName, List<GameObject>> targets = new Dictionary<HighlightTargetName, List<GameObject>>();
}

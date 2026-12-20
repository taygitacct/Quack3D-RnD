using System;
using UnityEngine;

// Token: 0x02000723 RID: 1827
public static class TransformExtensions
{
	// Token: 0x060034BD RID: 13501 RVA: 0x00171DA8 File Offset: 0x0016FFA8
	public static Transform FindChildLike(this Transform trans, string search)
	{
		foreach (object obj in trans)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.name.ToLowerInvariant().Contains(search.ToLowerInvariant()))
			{
				return transform;
			}
		}
		return null;
	}

	// Token: 0x060034BE RID: 13502 RVA: 0x00171E1C File Offset: 0x0017001C
	public static Transform FindChildRecursiveLike(this Transform trans, string search)
	{
		return trans.FindChildRecursiveHelper(search.ToLowerInvariant(), true);
	}

	// Token: 0x060034BF RID: 13503 RVA: 0x00171E2B File Offset: 0x0017002B
	public static Transform FindChildRecursive(this Transform trans, string name)
	{
		return trans.FindChildRecursiveHelper(name, false);
	}

	// Token: 0x060034C0 RID: 13504 RVA: 0x00171E38 File Offset: 0x00170038
	private static Transform FindChildRecursiveHelper(this Transform trans, string name, bool includeSimilar)
	{
		foreach (object obj in trans)
		{
			Transform transform = (Transform)obj;
			if (includeSimilar)
			{
				if (transform.gameObject.name.ToLowerInvariant().Contains(name))
				{
					return transform;
				}
			}
			else if (string.Compare(transform.gameObject.name, name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return transform;
			}
			Transform transform2 = transform.FindChildRecursive(name);
			if (transform2 != null)
			{
				return transform2;
			}
		}
		return null;
	}
}

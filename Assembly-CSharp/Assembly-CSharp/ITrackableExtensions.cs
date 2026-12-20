using System;
using UnityEngine;

// Token: 0x020005DE RID: 1502
public static class ITrackableExtensions
{
	// Token: 0x06002596 RID: 9622 RVA: 0x000DC724 File Offset: 0x000DA924
	public static bool IsNull(this ITrackable trackable)
	{
		return trackable == null || (trackable is Component && trackable as Component == null);
	}
}

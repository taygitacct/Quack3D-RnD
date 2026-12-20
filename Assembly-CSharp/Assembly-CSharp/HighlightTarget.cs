using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020005AB RID: 1451
public class HighlightTarget : MonoBehaviour
{
	// Token: 0x06002456 RID: 9302 RVA: 0x000D62A6 File Offset: 0x000D44A6
	private void OnEnable()
	{
		HighlightTargets.Add(this);
	}

	// Token: 0x06002457 RID: 9303 RVA: 0x000D62AE File Offset: 0x000D44AE
	private void OnDisable()
	{
		HighlightTargets.Remove(this);
	}

	// Token: 0x0400227D RID: 8829
	[FormerlySerializedAs("ButtonName")]
	public HighlightTargetName Target;
}

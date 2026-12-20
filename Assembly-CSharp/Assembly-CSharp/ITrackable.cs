using System;
using UnityEngine;

// Token: 0x020005DD RID: 1501
public interface ITrackable
{
	// Token: 0x1700045E RID: 1118
	// (get) Token: 0x06002593 RID: 9619
	Transform TrackedTransform { get; }

	// Token: 0x06002594 RID: 9620
	void Track(IndicatorFX indicatorFX);

	// Token: 0x06002595 RID: 9621
	void Untrack();
}

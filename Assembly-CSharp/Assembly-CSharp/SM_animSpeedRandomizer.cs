using System;
using UnityEngine;

// Token: 0x020002BC RID: 700
public class SM_animSpeedRandomizer : MonoBehaviour
{
	// Token: 0x06001544 RID: 5444 RVA: 0x00080EE0 File Offset: 0x0007F0E0
	public void Start()
	{
		Animation component = base.GetComponent<Animation>();
		if (component != null)
		{
			foreach (object obj in component)
			{
				((AnimationState)obj).speed = UnityEngine.Random.Range(this.minSpeed, this.maxSpeed);
			}
		}
	}

	// Token: 0x04000FA4 RID: 4004
	public float minSpeed = 0.7f;

	// Token: 0x04000FA5 RID: 4005
	public float maxSpeed = 1.5f;
}

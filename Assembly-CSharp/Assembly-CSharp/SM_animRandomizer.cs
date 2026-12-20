using System;
using UnityEngine;

// Token: 0x020002BB RID: 699
public class SM_animRandomizer : MonoBehaviour
{
	// Token: 0x06001542 RID: 5442 RVA: 0x00080DF8 File Offset: 0x0007EFF8
	public void Start()
	{
		int num = (int)Mathf.Floor((float)UnityEngine.Random.Range(0, this.animList.Length));
		this.actualAnim = this.animList[num];
		Animation component = base.GetComponent<Animation>();
		if (component != null)
		{
			component.Play(this.actualAnim.name);
			foreach (object obj in component)
			{
				AnimationState animationState = (AnimationState)obj;
				if (animationState.name == this.actualAnim.name)
				{
					animationState.speed = UnityEngine.Random.Range(this.minSpeed, this.maxSpeed);
				}
			}
		}
	}

	// Token: 0x04000FA0 RID: 4000
	public AnimationClip[] animList;

	// Token: 0x04000FA1 RID: 4001
	public AnimationClip actualAnim;

	// Token: 0x04000FA2 RID: 4002
	public float minSpeed = 0.7f;

	// Token: 0x04000FA3 RID: 4003
	public float maxSpeed = 1.5f;
}

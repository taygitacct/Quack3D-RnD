using System;
using UnityEngine;

// Token: 0x0200024B RID: 587
public class TankWeaponController : MonoBehaviour
{
	// Token: 0x06000FE8 RID: 4072 RVA: 0x0005D6DD File Offset: 0x0005B8DD
	private void Awake()
	{
		this._animation = base.GetComponent<Animation>();
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x0005D6EC File Offset: 0x0005B8EC
	private void Update()
	{
		if (!this._animation.isPlaying && Input.GetKeyDown(KeyCode.Space))
		{
			this._animation.Play();
			UnityEngine.Object.Instantiate<TankProjectile>(this.ProjectilePrefab, this.Nozzle.position, this.Nozzle.rotation);
		}
	}

	// Token: 0x04000BBB RID: 3003
	public TankProjectile ProjectilePrefab;

	// Token: 0x04000BBC RID: 3004
	public Transform Nozzle;

	// Token: 0x04000BBD RID: 3005
	private Animation _animation;
}

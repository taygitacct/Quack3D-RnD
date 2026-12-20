using System;
using PigeonCoopToolkit.Effects.Trails;
using UnityEngine;

// Token: 0x02000243 RID: 579
public class FPSWeaponTrigger : MonoBehaviour
{
	// Token: 0x06000FD2 RID: 4050 RVA: 0x0005CE94 File Offset: 0x0005B094
	private void Update()
	{
		this.MuzzlePlume.Emit = (this._smoke > this.SmokeAfter);
		this._smoke -= Time.deltaTime;
		if (this._smoke > this.SmokeMax)
		{
			this._smoke = this.SmokeMax;
		}
		if (this._smoke < 0f)
		{
			this._smoke = 0f;
		}
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x0005CF00 File Offset: 0x0005B100
	public void Fire()
	{
		this.MuzzleFlashObject.SetActive(true);
		base.Invoke("LightsOff", 0.05f);
		this._smoke += this.SmokeIncrement;
		Rigidbody component = UnityEngine.Object.Instantiate<GameObject>(this.Shell.gameObject, this.ShellEjectionTransform.position, this.ShellEjectionTransform.rotation).GetComponent<Rigidbody>();
		component.linearVelocity = this.ShellEjectionTransform.right * this.EjectionForce + UnityEngine.Random.onUnitSphere * 0.25f;
		component.angularVelocity = UnityEngine.Random.onUnitSphere * this.EjectionForce;
		UnityEngine.Object.Instantiate<GameObject>(this.Bullet, this.Muzzle.transform.position, this.Muzzle.rotation);
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x0005CFD3 File Offset: 0x0005B1D3
	private void LightsOff()
	{
		this.MuzzleFlashObject.SetActive(false);
	}

	// Token: 0x04000B93 RID: 2963
	public Transform ShellEjectionTransform;

	// Token: 0x04000B94 RID: 2964
	public float EjectionForce;

	// Token: 0x04000B95 RID: 2965
	public Rigidbody Shell;

	// Token: 0x04000B96 RID: 2966
	public Transform Muzzle;

	// Token: 0x04000B97 RID: 2967
	public GameObject Bullet;

	// Token: 0x04000B98 RID: 2968
	public float SmokeAfter;

	// Token: 0x04000B99 RID: 2969
	public float SmokeMax;

	// Token: 0x04000B9A RID: 2970
	public float SmokeIncrement;

	// Token: 0x04000B9B RID: 2971
	public SmokePlume MuzzlePlume;

	// Token: 0x04000B9C RID: 2972
	public GameObject MuzzleFlashObject;

	// Token: 0x04000B9D RID: 2973
	private float _smoke;
}

using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200017D RID: 381
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Instantiate")]
public class MachineStateInstantiate : MachineState
{
	// Token: 0x060005E2 RID: 1506 RVA: 0x0001B258 File Offset: 0x00019458
	private void Start()
	{
		this.uniformScaleMin = Mathf.Min(new float[]
		{
			this.scaleMin.x,
			this.scaleMin.y,
			this.scaleMin.z
		});
		this.uniformScaleMax = Mathf.Max(new float[]
		{
			this.scaleMax.x,
			this.scaleMax.y,
			this.scaleMax.z
		});
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		this.OnMachineStateInit(this.InteractiveObject.State);
	}

	// Token: 0x060005E3 RID: 1507 RVA: 0x0001B303 File Offset: 0x00019503
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x0001B31C File Offset: 0x0001951C
	private void OnMachineStateInit(byte state)
	{
		if (state == this.State && this.PrefabInit != null)
		{
			this.InstantiatePrefab();
		}
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x0001B33B File Offset: 0x0001953B
	private void OnMachineStateUpdate(byte state)
	{
		if (state == this.State)
		{
			this.InstantiatePrefab();
		}
	}

	// Token: 0x060005E6 RID: 1510 RVA: 0x0001B34C File Offset: 0x0001954C
	private void InstantiatePrefab()
	{
		Vector3 b = new Vector3(UnityEngine.Random.Range(-this.offset.x, this.offset.x), UnityEngine.Random.Range(-this.offset.y, this.offset.y), UnityEngine.Random.Range(-this.offset.z, this.offset.z));
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.Prefab, base.TargetTransform.position + b, base.TargetTransform.rotation * this.Prefab.transform.rotation);
		gameObject.transform.SetParent(base.TargetTransform);
		if (this.useUniformScale)
		{
			float num = UnityEngine.Random.Range(this.uniformScaleMin, this.uniformScaleMax);
			gameObject.transform.localScale = new Vector3(num, num, num);
		}
		else
		{
			gameObject.transform.localScale = new Vector3(UnityEngine.Random.Range(this.scaleMin.x, this.scaleMax.x), UnityEngine.Random.Range(this.scaleMin.y, this.scaleMax.y), UnityEngine.Random.Range(this.scaleMin.z, this.scaleMax.z));
		}
		if (this.LifePhysics > 0f)
		{
			base.StartCoroutine(this.DisablePhysics(gameObject, this.LifePhysics));
		}
		if (this.LifeTime > 0f)
		{
			base.StartCoroutine(this.DestroyInstance(gameObject, this.LifeTime));
		}
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x0001B4D4 File Offset: 0x000196D4
	private IEnumerator DisablePhysics(GameObject go, float t)
	{
		if (go != null)
		{
			yield return new WaitForSeconds(t);
			Rigidbody[] componentsInChildren = go.GetComponentsInChildren<Rigidbody>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].isKinematic = true;
			}
		}
		yield break;
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x0001B4EA File Offset: 0x000196EA
	private IEnumerator DestroyInstance(GameObject go, float t)
	{
		if (go != null)
		{
			yield return new WaitForSeconds(t);
			UnityEngine.Object.Destroy(go);
		}
		yield break;
	}

	// Token: 0x040004DF RID: 1247
	public GameObject Prefab;

	// Token: 0x040004E0 RID: 1248
	public GameObject PrefabInit;

	// Token: 0x040004E1 RID: 1249
	public float LifePhysics = 1f;

	// Token: 0x040004E2 RID: 1250
	public float LifeTime = 8f;

	// Token: 0x040004E3 RID: 1251
	public Vector3 scaleMin = Vector3.one;

	// Token: 0x040004E4 RID: 1252
	public Vector3 scaleMax = Vector3.one;

	// Token: 0x040004E5 RID: 1253
	public Vector3 offset = Vector3.zero;

	// Token: 0x040004E6 RID: 1254
	public bool useUniformScale;

	// Token: 0x040004E7 RID: 1255
	private float uniformScaleMin;

	// Token: 0x040004E8 RID: 1256
	private float uniformScaleMax;
}

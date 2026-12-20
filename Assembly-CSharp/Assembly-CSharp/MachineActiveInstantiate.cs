using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000165 RID: 357
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Instantiate")]
public class MachineActiveInstantiate : MachineActive
{
	// Token: 0x0600053E RID: 1342 RVA: 0x00017974 File Offset: 0x00015B74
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
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdated;
		this.OnMachineActiveInit(this.InteractiveObject.IsActive);
	}

	// Token: 0x0600053F RID: 1343 RVA: 0x00017A1F File Offset: 0x00015C1F
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdated;
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x00017A38 File Offset: 0x00015C38
	private void OnMachineActiveInit(bool active)
	{
		if (active && this.PrefabInit != null)
		{
			this.InstantiatePrefab();
		}
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x00017A51 File Offset: 0x00015C51
	private void OnMachineActiveUpdated(bool active)
	{
		if (active)
		{
			this.InstantiatePrefab();
		}
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x00017A5C File Offset: 0x00015C5C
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

	// Token: 0x06000543 RID: 1347 RVA: 0x00017BE4 File Offset: 0x00015DE4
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

	// Token: 0x06000544 RID: 1348 RVA: 0x00017BFA File Offset: 0x00015DFA
	private IEnumerator DestroyInstance(GameObject go, float t)
	{
		if (go != null)
		{
			yield return new WaitForSeconds(t);
			UnityEngine.Object.Destroy(go);
		}
		yield break;
	}

	// Token: 0x0400046E RID: 1134
	public GameObject Prefab;

	// Token: 0x0400046F RID: 1135
	public GameObject PrefabInit;

	// Token: 0x04000470 RID: 1136
	public float LifePhysics = 1f;

	// Token: 0x04000471 RID: 1137
	public float LifeTime = 8f;

	// Token: 0x04000472 RID: 1138
	public Vector3 scaleMin = Vector3.one;

	// Token: 0x04000473 RID: 1139
	public Vector3 scaleMax = Vector3.one;

	// Token: 0x04000474 RID: 1140
	public Vector3 offset = Vector3.zero;

	// Token: 0x04000475 RID: 1141
	public bool useUniformScale;

	// Token: 0x04000476 RID: 1142
	private float uniformScaleMin;

	// Token: 0x04000477 RID: 1143
	private float uniformScaleMax;
}

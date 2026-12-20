using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000278 RID: 632
public class EffectTrigger : MonoBehaviour
{
	// Token: 0x0600111A RID: 4378 RVA: 0x00063EF8 File Offset: 0x000620F8
	private void TryDisableEffectLater(int index)
	{
		if (Time.time > this.disableTimes[index])
		{
			base.StartCoroutine(this.DisableEffectLater(index));
		}
		this.disableTimes[index] = Time.time + this.effectInfo[index].disableDelay;
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x00063F49 File Offset: 0x00062149
	public bool IsScheduledToDisable(int index)
	{
		return this.disableTimes[index] > Time.time;
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x00063F61 File Offset: 0x00062161
	private IEnumerator DisableEffectLater(int index)
	{
		float lastTime = Time.time;
		yield return new WaitForEndOfFrame();
		while (Time.time < this.disableTimes[index])
		{
			if (this.pauseStatus[index])
			{
				List<float> list = this.disableTimes;
				list[index] += Time.time - lastTime;
			}
			lastTime = Time.time;
			yield return new WaitForFixedUpdate();
		}
		if (this.disableTimes[index] <= -1f)
		{
			yield break;
		}
		this.effectInfo[index].effect.SetActive(false);
		yield break;
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x00063F78 File Offset: 0x00062178
	private void DisableEffect(int index)
	{
		if (this.effectInfo.Count > index && this.effectInfo[index].effect.gameObject.activeSelf)
		{
			ParticleSystem component = this.effectInfo[index].effect.GetComponent<ParticleSystem>();
			if (component.particleCount <= 0)
			{
				component.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x00063FDC File Offset: 0x000621DC
	public void DisableObjectAfterTimeInit(GameObject go, float delay)
	{
		base.StartCoroutine(this.DisableObjectAfterTime(go, delay));
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x00063FED File Offset: 0x000621ED
	private IEnumerator DisableObjectAfterTime(GameObject go, float delay)
	{
		yield return new WaitForSeconds(delay);
		go.SetActive(false);
		yield break;
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x00064003 File Offset: 0x00062203
	public void PlayEffect(AnimationEvent ae)
	{
		if (!string.IsNullOrEmpty(ae.stringParameter))
		{
			this.PlayEffectByName(ae.stringParameter);
			return;
		}
		this.PlayEffectByInt(ae.intParameter);
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x0006402B File Offset: 0x0006222B
	public void PlayEffectByName(string name)
	{
		this.PlayEffectByInt(this.GetIndexByName(name));
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x0006403C File Offset: 0x0006223C
	public void PlayEffectByInt(int index)
	{
		if (index < 0)
		{
			return;
		}
		if (this.effectInfo.Count <= index)
		{
			return;
		}
		if (this.effectInfo[index].effect == null)
		{
			return;
		}
		if (this.effectInfo[index].effectType <= 0)
		{
			return;
		}
		if (!this.effectInfo[index].effect.activeSelf)
		{
			this.effectInfo[index].effect.SetActive(true);
		}
		if (this.effectInfo[index].effectType == 1)
		{
			ParticleSystem component = this.effectInfo[index].effect.GetComponent<ParticleSystem>();
			if (component != null)
			{
				this.disableTimes[index] = (float)(this.IsScheduledToDisable(index) ? -1 : 0);
				component.Play(true);
				if (!this.effectInfo[index].containsLoops)
				{
					this.TryDisableEffectLater(index);
					return;
				}
			}
		}
		else if (this.effectInfo[index].effectType == 2)
		{
			this.disableTimes[index] = (float)(this.IsScheduledToDisable(index) ? -1 : 0);
			LineRenderer component2 = this.effectInfo[index].effect.GetComponent<LineRenderer>();
			if (component2 != null)
			{
				component2.enabled = true;
				return;
			}
		}
		else if (this.effectInfo[index].effectType == 3)
		{
			this.disableTimes[index] = (float)(this.IsScheduledToDisable(index) ? -1 : 0);
			TrailRenderer component3 = this.effectInfo[index].effect.GetComponent<TrailRenderer>();
			if (component3 != null)
			{
				component3.emitting = true;
			}
		}
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x000641DC File Offset: 0x000623DC
	public void PauseEffect(AnimationEvent ae)
	{
		if (!string.IsNullOrEmpty(ae.stringParameter))
		{
			this.PauseEffectByName(ae.stringParameter);
			return;
		}
		this.PauseEffectByInt(ae.intParameter);
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x00064204 File Offset: 0x00062404
	public void PauseEffectByName(string name)
	{
		this.PauseEffectByInt(this.GetIndexByName(name));
	}

	// Token: 0x06001125 RID: 4389 RVA: 0x00064213 File Offset: 0x00062413
	public void PauseEffectByInt(int index)
	{
		this.TogglePause(index, true);
		this.pauseStatus[index] = true;
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x0006422A File Offset: 0x0006242A
	public void UnpauseEffect(AnimationEvent ae)
	{
		if (!string.IsNullOrEmpty(ae.stringParameter))
		{
			this.UnpauseEffectByName(ae.stringParameter);
			return;
		}
		this.UnpauseEffectByInt(ae.intParameter);
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x00064252 File Offset: 0x00062452
	public void UnpauseEffectByName(string name)
	{
		this.UnpauseEffectByInt(this.GetIndexByName(name));
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x00064261 File Offset: 0x00062461
	public void UnpauseEffectByInt(int index)
	{
		this.TogglePause(index, false);
		this.pauseStatus[index] = false;
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x00064278 File Offset: 0x00062478
	private void TogglePause(int index, bool toggler)
	{
		if (index < 0)
		{
			return;
		}
		if (this.effectInfo.Count > index)
		{
			if (!this.effectInfo[index].effect.activeSelf)
			{
				return;
			}
			ParticleSystem component = this.effectInfo[index].effect.GetComponent<ParticleSystem>();
			if (component != null)
			{
				if (toggler)
				{
					component.Pause(true);
					return;
				}
				component.Play(true);
			}
		}
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x000642E3 File Offset: 0x000624E3
	public void StopEffect(AnimationEvent ae)
	{
		if (!string.IsNullOrEmpty(ae.stringParameter))
		{
			this.StopEffectByName(ae.stringParameter);
			return;
		}
		this.StopEffectByInt(ae.intParameter);
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x0006430B File Offset: 0x0006250B
	public void StopEffectByName(string name)
	{
		this.StopEffectByInt(this.GetIndexByName(name));
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x0006431C File Offset: 0x0006251C
	public void StopEffectByInt(int index)
	{
		if (index < 0)
		{
			return;
		}
		this.UnpauseEffectByInt(index);
		if (this.effectInfo.Count > index)
		{
			if (this.effectInfo[index].effectType == 1)
			{
				ParticleSystem component = this.effectInfo[index].effect.GetComponent<ParticleSystem>();
				if (component != null)
				{
					component.Stop(true);
					this.TryDisableEffectLater(index);
					return;
				}
			}
			else if (this.effectInfo[index].effectType == 2)
			{
				LineRenderer component2 = this.effectInfo[index].effect.GetComponent<LineRenderer>();
				if (component2 != null)
				{
					component2.enabled = false;
					return;
				}
			}
			else if (this.effectInfo[index].effectType == 3)
			{
				TrailRenderer component3 = this.effectInfo[index].effect.GetComponent<TrailRenderer>();
				if (component3 != null)
				{
					component3.emitting = false;
					this.TryDisableEffectLater(index);
				}
			}
		}
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x0006440A File Offset: 0x0006260A
	public void EnableObject(AnimationEvent ae)
	{
		if (!string.IsNullOrEmpty(ae.stringParameter))
		{
			this.EnableObjectByName(ae.stringParameter);
			return;
		}
		this.EnableObjectByInt(ae.intParameter);
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x00064432 File Offset: 0x00062632
	public void EnableObjectByName(string name)
	{
		this.EnableObjectByInt(this.GetIndexByName(name));
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x00064444 File Offset: 0x00062644
	public void EnableObjectByInt(int index)
	{
		if (index < 0)
		{
			return;
		}
		if (this.effectInfo.Count > 0 && this.effectInfo[index].effect != null)
		{
			this.effectInfo[index].effect.SetActive(true);
		}
	}

	// Token: 0x06001130 RID: 4400 RVA: 0x00064494 File Offset: 0x00062694
	public void DisableObject(AnimationEvent ae)
	{
		if (!string.IsNullOrEmpty(ae.stringParameter))
		{
			this.DisableObjectByName(ae.stringParameter);
			return;
		}
		this.DisableObjectByInt(ae.intParameter);
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x000644BC File Offset: 0x000626BC
	public void DisableObjectByName(string name)
	{
		this.DisableObjectByInt(this.GetIndexByName(name));
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x000644CC File Offset: 0x000626CC
	public void DisableObjectByInt(int index)
	{
		if (index < 0)
		{
			return;
		}
		if (this.effectInfo.Count > 0 && this.effectInfo[index].effect != null)
		{
			this.effectInfo[index].effect.SetActive(false);
		}
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x0006451C File Offset: 0x0006271C
	public int GetIndexByName(string objName)
	{
		return this.effectInfo.IndexOf(this.effectInfo.FirstOrDefault((EffectTrigger.EffectInfo e) => e.effect.name == objName));
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x00064558 File Offset: 0x00062758
	public void SwapParentsInMob(string stringValueOfObjectIndexesBeingSwapped)
	{
		if (stringValueOfObjectIndexesBeingSwapped.Length < 3)
		{
			Debug.LogWarning("String of " + stringValueOfObjectIndexesBeingSwapped + " doesn't look right for parsing in SwapParentsInMob()");
			return;
		}
		string[] array = stringValueOfObjectIndexesBeingSwapped.Replace(" ", "").Split(',', StringSplitOptions.None);
		if (array.Length != 2)
		{
			Debug.LogWarning("Effect Trigger is trying to Swap Parents In Mob and received " + array.Length.ToString() + " indexes when it requires 2. Separate your two ints with a single comma.");
			return;
		}
		int index;
		if (!int.TryParse(array[0], out index))
		{
			Debug.LogWarning("First value of " + stringValueOfObjectIndexesBeingSwapped + " failed to parse to int. Confirm int was entered for SwapParentsInMob. Example: 4,1");
			return;
		}
		int index2;
		if (int.TryParse(array[1], out index2))
		{
			this.effectInfo[index].effect.transform.SetParent(this.effectInfo[index2].effect.transform, false);
			return;
		}
		Debug.LogWarning("Second value of " + stringValueOfObjectIndexesBeingSwapped + " failed to parse to int. Confirm int was entered for SwapParentsInMob. Example: 4,1");
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x0006463C File Offset: 0x0006283C
	public void AttachEffect(int index)
	{
		if (this.effectInfo.Count <= index)
		{
			return;
		}
		Spellfx component = this.effectInfo[index].effect.GetComponent<Spellfx>();
		EntityAssetData component2 = base.GetComponent<EntityAssetData>();
		Transform transform = base.transform;
		if (component.spot == Spellfx.AttachSpot.Cast)
		{
			transform = component2.CastSpot;
		}
		else if (component.spot == Spellfx.AttachSpot.Head)
		{
			transform = component2.HeadSpot;
		}
		else if (component.spot == Spellfx.AttachSpot.Hit)
		{
			transform = component2.HitSpot;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.effectInfo[index].effect, transform.position, transform.rotation);
		if (component.isSticky)
		{
			gameObject.transform.parent = transform;
		}
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x000646E8 File Offset: 0x000628E8
	public GameObject GetEffect(int index)
	{
		if (this.effects.Count >= 1 && index < this.effects.Count)
		{
			return this.effects[index];
		}
		if (this.effectInfo.Count > 1 && index < this.effectInfo.Count)
		{
			return this.effectInfo[index].effect;
		}
		return null;
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x00064750 File Offset: 0x00062950
	private void ProcessLifetimes()
	{
		List<float> list = new List<float>(this.effectInfo.Count);
		List<float> list2 = new List<float>(this.effectInfo.Count);
		if (this.effectInfo.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < this.effectInfo.Count; i++)
		{
			EffectTrigger.EffectInfo value = default(EffectTrigger.EffectInfo);
			value.containsLoops = false;
			float num = 0f;
			if (this.effectInfo[i].effect.GetComponent<ParticleSystem>() != null)
			{
				if (this.effectInfo[i].effect.transform.childCount > 0)
				{
					if (this.effectInfo[i].effect.GetComponent<ParticleSystem>() != null)
					{
						foreach (ParticleSystem particleSystem in this.effectInfo[i].effect.GetComponentsInChildren<ParticleSystem>())
						{
							if (particleSystem.main.loop)
							{
								value.containsLoops = true;
							}
							list.Add(particleSystem.main.duration + particleSystem.main.startDelay.constantMax);
							list2.Add(particleSystem.main.startLifetime.constantMax);
						}
						num += list.Max();
						num += list2.Max();
					}
				}
				else
				{
					ParticleSystem component = this.effectInfo[i].effect.GetComponent<ParticleSystem>();
					num = component.main.duration + component.main.startLifetime.constantMax;
				}
				value.effectType = 1;
				value.disableDelay = num;
			}
			else if (this.effectInfo[i].effect.GetComponent<TrailRenderer>() != null)
			{
				value.disableDelay = this.effectInfo[i].effect.GetComponent<TrailRenderer>().time;
				value.effectType = 3;
			}
			else if (this.effectInfo[i].effect.GetComponent<LineRenderer>() != null)
			{
				value.disableDelay = 0f;
				value.effectType = 2;
			}
			else
			{
				value.effectType = 0;
			}
			value.effect = this.effectInfo[i].effect;
			this.effectInfo[i] = value;
			if ((this.effectInfo[i].effectType == 1 && !this.effectInfo[i].effect.GetComponent<ParticleSystem>().isPlaying) || (this.effectInfo[i].effectType == 2 && !this.effectInfo[i].effect.GetComponent<LineRenderer>().enabled) || (this.effectInfo[i].effectType == 3 && !this.effectInfo[i].effect.GetComponent<TrailRenderer>().emitting))
			{
				this.DisableEffect(i);
			}
		}
		for (int k = 0; k < this.effectInfo.Count; k++)
		{
			this.disableTimes.Add(0f);
			this.pauseStatus.Add(false);
		}
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x00064AB4 File Offset: 0x00062CB4
	private void ConvertLegacyEffects()
	{
		if (this.effects.Count > 0)
		{
			for (int i = 0; i < this.effects.Count; i++)
			{
				if (this.effects[i].gameObject == null)
				{
					EffectTrigger.EffectInfo item = default(EffectTrigger.EffectInfo);
					item.effect = new GameObject("MissingEffect" + i.ToString());
					this.effectInfo.Add(item);
				}
				else
				{
					EffectTrigger.EffectInfo item2 = default(EffectTrigger.EffectInfo);
					item2.effect = this.effects[i];
					this.effectInfo.Add(item2);
				}
			}
			this.effects.Clear();
		}
		this.ProcessLifetimes();
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x00064B6F File Offset: 0x00062D6F
	private void Start()
	{
		this.ConvertLegacyEffects();
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x00064B77 File Offset: 0x00062D77
	private IEnumerator TestSequence()
	{
		yield return new WaitForSeconds(1f);
		Debug.Log("3");
		yield return new WaitForSeconds(1f);
		Debug.Log("2");
		yield return new WaitForSeconds(1f);
		Debug.Log("1");
		yield return new WaitForSeconds(1f);
		Debug.Log("PlayEffect");
		this.PlayEffectByInt(0);
		yield return new WaitForSeconds(6f);
		Debug.Log("StopEffect");
		this.StopEffectByInt(0);
		yield return new WaitForSeconds(3f);
		Debug.Log("Interrupting the stopeffect with another play call.");
		this.PlayEffectByInt(0);
		yield return new WaitForSeconds(6f);
		Debug.Log("Stopping again");
		this.StopEffectByInt(0);
		yield break;
	}

	// Token: 0x04000CC7 RID: 3271
	public List<GameObject> effects = new List<GameObject>();

	// Token: 0x04000CC8 RID: 3272
	[SerializeField]
	private List<EffectTrigger.EffectInfo> effectInfo = new List<EffectTrigger.EffectInfo>();

	// Token: 0x04000CC9 RID: 3273
	private List<float> disableTimes = new List<float>();

	// Token: 0x04000CCA RID: 3274
	private List<bool> pauseStatus = new List<bool>();

	// Token: 0x020009D3 RID: 2515
	[Serializable]
	public struct EffectInfo
	{
		// Token: 0x04003E9A RID: 16026
		public GameObject effect;

		// Token: 0x04003E9B RID: 16027
		public float disableDelay;

		// Token: 0x04003E9C RID: 16028
		public bool containsLoops;

		// Token: 0x04003E9D RID: 16029
		public int effectType;
	}
}

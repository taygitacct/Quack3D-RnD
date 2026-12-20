using System;
using UnityEngine;

// Token: 0x02000118 RID: 280
[AddComponentMenu("Interactivity/Requirements/IA Quest String Required")]
[Serializable]
public class IAQuestStringRequired : InteractionRequirement
{
	// Token: 0x060004A7 RID: 1191 RVA: 0x00016648 File Offset: 0x00014848
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (this.Comparison == ComparisonType.GreaterThan)
		{
			return myPlayerData.GetQSValue(this.QSIndex) > this.QSValue;
		}
		if (this.Comparison == ComparisonType.GreaterThanOrEqual)
		{
			return myPlayerData.GetQSValue(this.QSIndex) >= this.QSValue;
		}
		if (this.Comparison == ComparisonType.Equal)
		{
			return myPlayerData.GetQSValue(this.QSIndex) == this.QSValue;
		}
		if (this.Comparison == ComparisonType.LessThanOrEqual)
		{
			return myPlayerData.GetQSValue(this.QSIndex) <= this.QSValue;
		}
		return this.Comparison == ComparisonType.LessThan && myPlayerData.GetQSValue(this.QSIndex) < this.QSValue;
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x000166F1 File Offset: 0x000148F1
	public void OnEnable()
	{
		Session.MyPlayerData.QuestStringUpdated += this.OnQuestStringUpdated;
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x00016709 File Offset: 0x00014909
	private void OnQuestStringUpdated(int index, int value)
	{
		if (this.QSIndex == index)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x0001671A File Offset: 0x0001491A
	public void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.QuestStringUpdated -= this.OnQuestStringUpdated;
		}
	}

	// Token: 0x0400038A RID: 906
	public int QSIndex;

	// Token: 0x0400038B RID: 907
	public int QSValue;

	// Token: 0x0400038C RID: 908
	public ComparisonType Comparison;
}

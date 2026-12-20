using System;
using System.Runtime.Serialization;
using UnityEngine;

// Token: 0x0200057A RID: 1402
public class AddCoreToApproriateTypes : SerializationBinder
{
	// Token: 0x0600224E RID: 8782 RVA: 0x000CC1C4 File Offset: 0x000CA3C4
	public override Type BindToType(string assemblyName, string typeName)
	{
		try
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(typeName);
			if (num <= 2099546229U)
			{
				if (num <= 818643365U)
				{
					if (num <= 258928774U)
					{
						if (num <= 117362506U)
						{
							if (num != 85639793U)
							{
								if (num == 117362506U)
								{
									if (typeName == "IAMapRequired")
									{
										return typeof(IAMapRequiredCore);
									}
								}
							}
							else if (typeName == "IAItemRequired")
							{
								return typeof(IAItemRequiredCore);
							}
						}
						else if (num != 232590528U)
						{
							if (num == 258928774U)
							{
								if (typeName == "IAOr")
								{
									return typeof(IAOrCore);
								}
							}
						}
						else if (typeName == "IAItemEquippedRequired")
						{
							return typeof(IAItemEquippedRequiredCore);
						}
					}
					else if (num <= 406184581U)
					{
						if (num != 300867646U)
						{
							if (num == 406184581U)
							{
								if (typeName == "IANPCAggroRequired")
								{
									return typeof(IANPCAggroRequiredCore);
								}
							}
						}
						else if (typeName == "IABagSlotRequired")
						{
							return typeof(IABagSlotRequiredCore);
						}
					}
					else if (num != 693912372U)
					{
						if (num != 818576224U)
						{
							if (num == 818643365U)
							{
								if (typeName == "IAAreaFlagRequired")
								{
									return typeof(IAAreaFlagRequiredCore);
								}
							}
						}
						else if (typeName == "IANPCHealthPercentRequired")
						{
							return typeof(IANPCHealthPercentRequiredCore);
						}
					}
					else if (typeName == "IAStateOnMultipleNPCsRequired")
					{
						return typeof(IAStateOnMultipleNPCsRequiredCore);
					}
				}
				else if (num <= 1132177544U)
				{
					if (num <= 1048016269U)
					{
						if (num != 1023156667U)
						{
							if (num == 1048016269U)
							{
								if (typeName == "IABitFlagRequired")
								{
									return typeof(IABitFlagValueRequiredCore);
								}
							}
						}
						else if (typeName == "IAAllMonstersCleared")
						{
							return typeof(IAAllMonstersClearedCore);
						}
					}
					else if (num != 1054783395U)
					{
						if (num == 1132177544U)
						{
							if (typeName == "IABitFlagValueRequired")
							{
								return typeof(IABitFlagValueRequiredCore);
							}
						}
					}
					else if (typeName == "IAEffectRequired")
					{
						return typeof(IAEffectRequiredCore);
					}
				}
				else if (num <= 1314261928U)
				{
					if (num != 1311830001U)
					{
						if (num == 1314261928U)
						{
							if (typeName == "IAAnd")
							{
								return typeof(IAAndCore);
							}
						}
					}
					else if (typeName == "IADistanceRequired")
					{
						return typeof(IADistanceRequiredCore);
					}
				}
				else if (num != 1457642940U)
				{
					if (num != 1910570213U)
					{
						if (num == 2099546229U)
						{
							if (typeName == "IAClassEquippedRequired")
							{
								return typeof(IAClassEquippedRequiredCore);
							}
						}
					}
					else if (typeName == "IASpawnInteractRequired")
					{
						return typeof(IASpawnInteractRequiredCore);
					}
				}
				else if (typeName == "IANPCReactionRequired")
				{
					return typeof(IANPCReactionRequiredCore);
				}
			}
			else if (num <= 2956114894U)
			{
				if (num <= 2639157379U)
				{
					if (num <= 2442030212U)
					{
						if (num != 2241122860U)
						{
							if (num == 2442030212U)
							{
								if (typeName == "IASessionDataRequired")
								{
									return typeof(IASessionDataRequiredCore);
								}
							}
						}
						else if (typeName == "IAMachineStateRequired")
						{
							return typeof(IAMachineStateRequiredCore);
						}
					}
					else if (num != 2628679208U)
					{
						if (num == 2639157379U)
						{
							if (typeName == "IAQuestObjectiveRequired")
							{
								return typeof(IAQuestObjectiveRequiredCore);
							}
						}
					}
					else if (typeName == "IAPlayerCountRequired")
					{
						return typeof(IAPlayerCountRequiredCore);
					}
				}
				else if (num <= 2781027166U)
				{
					if (num != 2657567309U)
					{
						if (num == 2781027166U)
						{
							if (typeName == "IANPCStateRequired")
							{
								return typeof(IANPCStateRequiredCore);
							}
						}
					}
					else if (typeName == "IARequiredCore")
					{
						return typeof(IARequiredCore);
					}
				}
				else if (num != 2787456816U)
				{
					if (num != 2953798835U)
					{
						if (num == 2956114894U)
						{
							if (typeName == "IANPCEffectRequired")
							{
								return typeof(IANPCEffectRequiredCore);
							}
						}
					}
					else if (typeName == "IAQuestStringRequired")
					{
						return typeof(IAQuestStringRequiredCore);
					}
				}
				else if (typeName == "IANot")
				{
					return typeof(IANotCore);
				}
			}
			else if (num <= 3520960106U)
			{
				if (num <= 3226850505U)
				{
					if (num != 3110607759U)
					{
						if (num == 3226850505U)
						{
							if (typeName == "IANPCInteractRequired")
							{
								return typeof(IANPCInteractRequiredCore);
							}
						}
					}
					else if (typeName == "IAQuestObjectiveCompleted")
					{
						return typeof(IAQuestObjectiveCompletedCore);
					}
				}
				else if (num != 3286275343U)
				{
					if (num == 3520960106U)
					{
						if (typeName == "IAQuestRequired")
						{
							return typeof(IAQuestRequiredCore);
						}
					}
				}
				else if (typeName == "IATradeSkillLevelRequired")
				{
					return typeof(IATradeSkillLevelRequiredCore);
				}
			}
			else if (num <= 3763022488U)
			{
				if (num != 3648439818U)
				{
					if (num == 3763022488U)
					{
						if (typeName == "IAMatchStateRequired")
						{
							return typeof(IAMatchStateRequiredCore);
						}
					}
				}
				else if (typeName == "IALevelRequired")
				{
					return typeof(IALevelRequiredCore);
				}
			}
			else if (num != 4048132504U)
			{
				if (num != 4099548541U)
				{
					if (num == 4110861345U)
					{
						if (typeName == "IATargetScoreRequired")
						{
							return typeof(IATargetScoreRequiredCore);
						}
					}
				}
				else if (typeName == "IAWarProgressRequired")
				{
					return typeof(IAWarProgressRequiredCore);
				}
			}
			else if (typeName == "IAQuestCompleted")
			{
				return typeof(IAQuestCompletedCore);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return null;
	}
}

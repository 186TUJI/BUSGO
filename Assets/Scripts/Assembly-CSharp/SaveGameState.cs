using System;
using System.Collections.Generic;

[Serializable]
public class SaveGameState
{
	public int levelId;

	public bool result;

	public int coin;

	public int enter;

	public float progress;

	public float playTime;

	public int sortId;

	public int levelDiff;

	public CCAMECFEHLB endReason;

	public List<PropRecordInfo> records;

	public string levelHash;
}

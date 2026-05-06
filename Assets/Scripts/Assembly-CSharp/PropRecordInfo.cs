using System;
using System.Text;

[Serializable]
public struct PropRecordInfo
{
	public GameRecordType Type;

	public PropUseChannel Channel;

	public float Progress;

	private static StringBuilder stringBuilder;

	public PropRecordInfo(GameRecordType EIHACMECPOF, PropUseChannel BDHKLPKKBBJ, float CBIHEBJIOBG)
	{
		Type = default(GameRecordType);
		Channel = default(PropUseChannel);
		Progress = 0f;
	}

	public override string ToString()
	{
		return null;
	}
}

using System;

[Serializable]
public class SayKitGameConfig
{
	public int UpdateTime;

	public int Variation;

	public string? DEV_Settings;

	public string? PROD_Settings;

	public string? STAGE_Settings;

	public string? DEV_Mail;

	public string? PROD_Mail;

	public string? STAGE_Mail;

	public string? DEV_Network;

	public string? PROD_Network;

	public string? STAGE_Network;

	public int DEV_ABTest;

	public int PROD_ABTest;

	public int STAGE_ABTest;

	public string? DEV_ABTags;

	public string? PROD_ABTags;

	public string? STAGE_ABTags;

	public int DEV_MiniGame;

	public int PROD_MiniGame;

	public int STAGE_MiniGame;
}

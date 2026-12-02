using System;

public struct RefID
{

	byte Byte0 { get; init; }
    byte Byte1 { get; init; }
    byte Byte2 { get; init; }

	public RefID(byte byte0, byte byte1, byte byte2)
	{
		Byte0 = byte0;
		Byte1 = byte1;
		Byte2 = byte2;
	}
}

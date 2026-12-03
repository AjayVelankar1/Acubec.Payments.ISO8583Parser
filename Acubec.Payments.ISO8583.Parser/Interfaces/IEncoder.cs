namespace Acubec.Payments.ISO8583.Parser.Interfaces;

public interface IEncoder
{
    ReadOnlySpan<char> Encode(ReadOnlySpan<byte> value);
    ReadOnlySpan<byte> Decode(ReadOnlySpan<char> value);

}

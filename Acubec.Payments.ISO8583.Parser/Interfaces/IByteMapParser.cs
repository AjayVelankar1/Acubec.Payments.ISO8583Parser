using Acubec.Payments.ISO8583.Parser.Implementation;
using System.Text;

namespace Acubec.Payments.ISO8583.Parser.Interfaces;

internal interface IByteMapParser
{
    ReadOnlySpan<byte> GetBitMap(ByteMap byteMap);
    ByteMap SetBitMap(ReadOnlySpan<byte> byteMap, StringBuilder logDump, IsoRequest isoRequest);
}

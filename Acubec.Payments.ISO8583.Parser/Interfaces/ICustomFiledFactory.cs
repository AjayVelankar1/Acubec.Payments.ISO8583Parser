using Acubec.Payments.ISO8583.Parser.Fields;
using Acubec.Payments.ISO8583.Parser.Implementation;
using Acubec.Payments.ISO8583.Parser.Types;

namespace Acubec.Payments.ISO8583.Parser.Interfaces;

internal interface ICustomFiledFactory
{
    BaseIsoField GetField(Field field, ByteMaps byteMap);
}

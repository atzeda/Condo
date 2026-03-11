using System.Globalization;
using Grpc.Core;

namespace Condo.BuildingBlocks.Hosting;

public static class GrpcContractSerialization
{
    public static Guid ParseGuid(string value, string fieldName)
    {
        if (Guid.TryParse(value, out var parsed))
        {
            return parsed;
        }

        throw new RpcException(new Status(StatusCode.InvalidArgument, $"Invalid {fieldName}."));
    }

    public static DateTime ParseUtcDateTime(string value, string fieldName)
    {
        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed))
        {
            return parsed;
        }

        throw new RpcException(new Status(StatusCode.InvalidArgument, $"Invalid {fieldName}."));
    }

    public static string FormatUtcDateTime(DateTime value)
        => value.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture);
}

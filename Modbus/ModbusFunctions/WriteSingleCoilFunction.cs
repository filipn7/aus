using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus write coil functions/requests.
    /// </summary>
    public class WriteSingleCoilFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WriteSingleCoilFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
        public WriteSingleCoilFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusWriteCommandParameters));
        }

        /// <inheritdoc />
        public override byte[] PackRequest()
        {
            ModbusWriteCommandParameters p = CommandParameters as ModbusWriteCommandParameters;
            byte[] request = new byte[12];

            request[0] = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)p.TransactionId))[0];
            request[1] = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)p.TransactionId))[1];
            request[2] = 0;
            request[3] = 0;
            request[4] = 0;
            request[5] = 6;
            request[6] = p.UnitId;
            request[7] = p.FunctionCode;
            request[8] = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)p.OutputAddress))[0];
            request[9] = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)p.OutputAddress))[1];
            request[10] = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)p.Value))[0];
            request[11] = BitConverter.GetBytes(IPAddress.HostToNetworkOrder((short)p.Value))[1];

            return request;
        }

        /// <inheritdoc />
        public override Dictionary<Tuple<PointType, ushort>, ushort> ParseResponse(byte[] response)
        {
            ModbusWriteCommandParameters p = CommandParameters as ModbusWriteCommandParameters;
            var result = new Dictionary<Tuple<PointType, ushort>, ushort>();

            ushort value = (ushort)IPAddress.NetworkToHostOrder((short)(
                (response[10] << 8) | response[11]));
            result.Add(new Tuple<PointType, ushort>(PointType.DIGITAL_OUTPUT, p.OutputAddress), value);

            return result;
        }
    }
}
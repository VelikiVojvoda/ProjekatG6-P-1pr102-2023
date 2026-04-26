using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus write single register functions/requests.
    /// </summary>
    public class WriteSingleRegisterFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WriteSingleRegisterFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
        public WriteSingleRegisterFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusWriteCommandParameters));
        }

        /// <inheritdoc />
        public override byte[] PackRequest()
        {
            var parameters = (ModbusWriteCommandParameters)CommandParameters;

            List<byte> request = new List<byte>();

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)parameters.TransactionId)));

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)0))); 

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)parameters.Length)));

            request.Add(parameters.UnitId);

            request.Add(parameters.FunctionCode);

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)parameters.OutputAddress)));

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)parameters.Value)));

            return request.ToArray();
        }

        /// <inheritdoc />
        public override Dictionary<Tuple<PointType, ushort>, ushort> ParseResponse(byte[] response)
        {
            Dictionary<Tuple<PointType, ushort>, ushort>  result = new Dictionary<Tuple<PointType, ushort>, ushort>();

            ModbusWriteCommandParameters parameters = (ModbusWriteCommandParameters)CommandParameters;

            int index = 7; // Skip MBAP

            byte functionCode = response[index++];

            ushort address = (ushort)IPAddress.NetworkToHostOrder(
                BitConverter.ToInt16(response, index));
            index += 2;

            ushort value = (ushort)IPAddress.NetworkToHostOrder(
                BitConverter.ToInt16(response, index));

            PointType type =
                address >= 5400
                    ? PointType.DIGITAL_OUTPUT
                    : PointType.ANALOG_OUTPUT;

            result.Add(
                new Tuple<PointType, ushort>(type, address),
                value);

            return result;
        }
    }
}
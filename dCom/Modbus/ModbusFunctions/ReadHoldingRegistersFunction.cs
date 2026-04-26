using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus read holding registers functions/requests.
    /// </summary>
    public class ReadHoldingRegistersFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadHoldingRegistersFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
        public ReadHoldingRegistersFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusReadCommandParameters));
        }

        public override byte[] PackRequest()
        {
            var parameters = (ModbusReadCommandParameters)CommandParameters;

            List<byte> request = new List<byte>();

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)parameters.TransactionId)));

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)0))); // Protocol ID

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)parameters.Length)));

            request.Add(parameters.UnitId);

            request.Add(parameters.FunctionCode);

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)parameters.StartAddress)));

            request.AddRange(BitConverter.GetBytes(
                (ushort)IPAddress.HostToNetworkOrder((short)parameters.Quantity)));

            return request.ToArray();
        }

        public override Dictionary<Tuple<PointType, ushort>, ushort> ParseResponse(byte[] response)
        {
            Dictionary<Tuple<PointType, ushort>, ushort> result = new Dictionary<Tuple<PointType, ushort>, ushort>();

            ModbusReadCommandParameters parameters = (ModbusReadCommandParameters)CommandParameters;

            int index = 7;

            byte functionCode = response[index++];
            byte byteCount = response[index++];

            int registerCount = byteCount / 2;

            for (int i = 0; i < registerCount; i++)
            {
                ushort value = (ushort)IPAddress.NetworkToHostOrder(
                    BitConverter.ToInt16(response, index));

                ushort address = (ushort)(parameters.StartAddress + i);

                PointType type =
                    parameters.StartAddress >= 5400
                        ? PointType.DIGITAL_OUTPUT
                        : PointType.ANALOG_OUTPUT;

                result.Add(
                    new Tuple<PointType, ushort>(type, address),
                    value
                );

                index += 2;
            }

            return result;
        }
    }
}

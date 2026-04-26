using Common;
using Modbus.FunctionParameters;
using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

namespace Modbus.ModbusFunctions
{
    /// <summary>
    /// Class containing logic for parsing and packing modbus read input registers functions/requests.
    /// </summary>
    public class ReadInputRegistersFunction : ModbusFunction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReadInputRegistersFunction"/> class.
        /// </summary>
        /// <param name="commandParameters">The modbus command parameters.</param>
        public ReadInputRegistersFunction(ModbusCommandParameters commandParameters) : base(commandParameters)
        {
            CheckArguments(MethodBase.GetCurrentMethod(), typeof(ModbusReadCommandParameters));
        }

    
        public override byte[] PackRequest()
        {
            var parameters = (ModbusReadCommandParameters)CommandParameters;

            ushort transactionId = 1; 
            ushort protocolId = 0;
            ushort length = 6; 
            byte unitId = parameters.UnitId;

            byte functionCode = 0x04;

            ushort startAddress = parameters.StartAddress;
            ushort quantity = parameters.Quantity;

            List<byte> request = new List<byte>();

         
            request.AddRange(BitConverter.GetBytes((ushort)IPAddress.HostToNetworkOrder((short)transactionId)));
            request.AddRange(BitConverter.GetBytes((ushort)IPAddress.HostToNetworkOrder((short)protocolId)));
            request.AddRange(BitConverter.GetBytes((ushort)IPAddress.HostToNetworkOrder((short)length)));
            request.Add(unitId);

         
            request.Add(functionCode);
            request.AddRange(BitConverter.GetBytes((ushort)IPAddress.HostToNetworkOrder((short)startAddress)));
            request.AddRange(BitConverter.GetBytes((ushort)IPAddress.HostToNetworkOrder((short)quantity)));

            return request.ToArray();
        }

        /// <inheritdoc />
        public override Dictionary<Tuple<PointType, ushort>, ushort> ParseResponse(byte[] response)
        {
            var result = new Dictionary<Tuple<PointType, ushort>, ushort>();

            var parameters = (ModbusReadCommandParameters)CommandParameters;

            int index = 7; 

            byte functionCode = response[index++];
            byte byteCount = response[index++];

            int registerCount = byteCount / 2;

            for (int i = 0; i < registerCount; i++)
            {
                ushort value = (ushort)IPAddress.NetworkToHostOrder(
                    BitConverter.ToInt16(response, index));

                ushort address = (ushort)(parameters.StartAddress + i);

                result.Add(
                    new Tuple<PointType, ushort>(PointType.ANALOG_INPUT, address),
                    value
                );

                index += 2;
            }

            return result;
        }
    }
}
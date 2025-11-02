using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.STHProject
{
    /// <summary>
    /// 温度和湿度数据采集类
    /// </summary>
    public class THDataService
    {
        //通信类对象
        private ModbusRTU modbusRTU = new ModbusRTU();//这是创建的对象字段

        public byte SlaveId { get; set; }//站地址
        /// <summary>
        /// 打开串口
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="portName">串口号</param>
        /// <param name="baudRate">波特率</param>
        /// <param name="parity">校验位</param>
        /// <param name="dataBits">数据位</param>
        /// <param name="stopBits">停止位</param>
        /// <returns></returns>
        public bool Connect(byte slaveId, string portName, int baudRate = 9600, Parity parity = Parity.None, int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            //保存站地址
            this.SlaveId = slaveId;
            return this.modbusRTU.Connect(portName, baudRate, parity, dataBits, stopBits);
        }
        /// <summary>
        /// 关闭串口
        /// </summary>
        public void DisConnect()
        {
            this.modbusRTU.DisConnect();
        }
        /// <summary>
        /// 设备启停
        /// </summary>
        /// <param name="start"></param>
        /// <param name="value"></param>
        public void StartOrStop(ushort start, bool value)
        {
            //给当前线圈写入值
            this.modbusRTU.PreSetSingleCoil(this.SlaveId, start, value);
        }
        /// <summary>
        /// 返回温湿度数据
        /// </summary>
        /// <param name="address">寄存器地址</param>
        /// <param name="count">寄存器数量param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public THData ReadTHData(ushort address, ushort count)
        {
            //【1】读取数据，得到字节数组
            byte[] bytesData = this.modbusRTU.ReadHoldingRegisters(this.SlaveId, address, count);
            if (bytesData == null)
            {
                throw new Exception("未能读取到数据，请检查串口配置参数是否正确");
            }
            //【2】字节转换 1 0 1 149 ,modbus里是0 1 149 1
            int t = bytesData[1] * 256 + bytesData[0];//温度
            int h = bytesData[3] * 256 + bytesData[2];//湿度
            //【3】存储到实体对象
            THData data = new THData();
            data.Temperature = Math.Round(t * 0.1f,2);
            data.Humidity = Math.Round(h * 0.1f, 2);
            //【4】返回数据
            return data;

        }

    }
}

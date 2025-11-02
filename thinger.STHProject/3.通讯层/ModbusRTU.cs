using Modbus.Device;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.STHProject
{
    /// <summary>
    /// 基于NModbus4的开源库的二次封装
    /// </summary>
    public class ModbusRTU
    {
        #region 打开串口和关闭串口
        public SerialPort serialPort;//声明.NET串口对象
        private ModbusSerialMaster master;//声明协议串口主设备对象

        /// <summary>
        /// 打开串口
        /// </summary>
        /// <param name="portName">串口号</param>
        /// <param name="baudRate">波特率</param>
        /// <param name="parity">校验位</param>
        /// <param name="dataBits">数据位</param>
        /// <param name="stopBits">停止位</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool Connect(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits)
        {
            if (this.serialPort != null && this.serialPort.IsOpen)
            {
                this.serialPort.Close();
            }
            try
            {
                //创建.net串口对象
                this.serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
                //设置串口的读写超时时间（防止长时间卡住）
                this.serialPort.ReadTimeout = 1000;
                this.serialPort.WriteTimeout = 1000;

                //打开.NET串口
                this.serialPort.Open();
                //使用modbus串口工厂方法创建mosbus串口主设备对象
                master = ModbusSerialMaster.CreateRtu(this.serialPort);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("打开串口失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 关闭串口
        /// </summary>
        public void DisConnect()
        {
            if (this.serialPort != null && this.serialPort.IsOpen)
            {
                this.serialPort.Close();
            }
            master = null;//设置串口主设备对象为空
        }
        #endregion

        #region 01功能码：读取输出线圈状态
        /// <summary>
        /// 01功能码：读取输出线圈状态
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">起始线圈地址</param>
        /// <param name="length">线圈长度</param>
        /// <returns>返回bool数组</returns>
        /// <exception cref="Exception"></exception>
        public bool[] ReadOutputCoils(byte slaveId, ushort start, ushort length)
        {
            try
            {
                bool[] data = this.master.ReadCoils(slaveId, start, length);
                return data;
            }
            catch (Exception ex)
            {
                throw new Exception("【读取输出线圈】失败" + ex.Message);
            }

        }
        #endregion

        #region 02功能码：读取输入线圈
        /// <summary>
        /// 02功能码：读取输入线圈
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">起始线圈地址</param>
        /// <param name="length">线圈长度</param>
        /// <returns>返回bool数组</returns>
        /// <exception cref="Exception"></exception>
        public bool[] ReadInputCoils(byte slaveId, ushort start, ushort length)
        {
            try
            {
                bool[] data = this.master.ReadInputs(slaveId, start, length);
                return data;
                //或者是下面这种直接返回的写法
                //return this.master.ReadInputs(slaveId, start, length);
            }
            catch (Exception ex)
            {
                throw new Exception("【读取输入线圈】失败" + ex.Message);
            }

        }
        #endregion

        #region 03功能码：读取输出寄存器
        /// <summary>
        /// 03功能码：读取输出寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">起始寄存器地址</param>
        /// <param name="length">寄存器长度</param>
        /// <returns>返回byte数组</returns>
        /// <exception cref="Exception"></exception>
        public byte[] ReadHoldingRegisters(byte slaveId, ushort start, ushort length)
        {
            try
            {
                //获取数据数组
                ushort[] data = this.master.ReadHoldingRegisters(slaveId, start, length);
                //把ushort类型的数组，转成list字节数组
                List<byte> result = new List<byte>();
                foreach (ushort item in data)
                {
                    result.AddRange(BitConverter.GetBytes(item));
                }
                return result.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception("【读取输出寄存器】失败" + ex.Message);
            }
        }
        #endregion

        #region 04功能码：读取输入寄存器
        /// <summary>
        /// 04功能码：读取输入寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">起始寄存器地址</param>
        /// <param name="length">寄存器长度</param>
        /// <returns>返回byte数组</returns>
        /// <exception cref="Exception"></exception>
        public byte[] ReadInputRegisters(byte slaveId, ushort start, ushort length)
        {
            try
            {
                //获取数据数组
                ushort[] data = this.master.ReadInputRegisters(slaveId, start, length);
                //把ushort类型的数组，变成list字节类型的数组
                List<byte> result = new List<byte>();
                foreach (ushort item in data)
                {
                    result.AddRange(BitConverter.GetBytes(item));
                }
                return result.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception("【读取输入寄存器】失败" + ex.Message);
            }
        }
        #endregion

        #region 05功能码：预置单线圈
        /// <summary>
        /// 05功能码：预置单线圈
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">当前线圈地址</param>
        /// <param name="value">线圈值</param>
        /// <returns>返回线圈状态</returns>
        /// <exception cref="Exception"></exception>
        public bool PreSetSingleCoil(byte slaveId, ushort start, bool value)
        {
            try
            {
                this.master.WriteSingleCoil(slaveId, start, value);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("【预置单线圈】失败" + ex.Message);
            }


        }
        #endregion

        #region 06功能码：预置单寄存器
        /// <summary>
        /// 06功能码：预置单寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">当前寄存器地址</param>
        /// <param name="value">字节数组（2个字节）</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool PreSetSingleRegister(byte slaveId, ushort start, byte[] value)
        {
            try
            {
                this.master.WriteSingleRegister(slaveId, start, BitConverter.ToUInt16(value, 0));
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("【预置单寄存器】失败" + ex.Message);
            }
        }
        /// <summary>
        /// 06功能码：预置单寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">当前寄存器地址</param>
        /// <param name="value">short类型</param>
        /// <returns></returns>
        public bool PreSetSingleRegister(byte slaveId, ushort start, short value)
        {
            return PreSetSingleRegister(slaveId, start, BitConverter.GetBytes(value));
        }
        /// <summary>
        /// 06功能码：预置单寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">当前寄存器地址</param>
        /// <param name="value">ushort类型</param>
        /// <returns></returns>
        public bool PreSetSingleRegister(byte slaveId, ushort start, ushort value)
        {
            return PreSetSingleRegister(slaveId, start, BitConverter.GetBytes(value));
        }
        #endregion

        #region 0F功能码：预置多线圈
        /// <summary>
        /// 0F功能码：预置多线圈
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">线圈开始地址</param>
        /// <param name="value">线圈长度</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool PreSetMultiCoils(byte slaveId, ushort start, bool[] value)
        {
            try
            {
                this.master.WriteMultipleCoils(slaveId, start, value);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("【预置多个线圈】失败" + ex.Message);
            }

        }
        #endregion

        #region 10功能码：预置多寄存器
        /// <summary>
        /// 10功能码：预置多寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">寄存器起始地址</param>
        /// <param name="values">字节数组</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public bool PreSetMultiRegisters(byte slaveId, ushort start, byte[] values)
        {
            //必须是偶数字节
            if (values == null || values.Length == 0 || values.Length % 2 == 1)
            {
                return false;
            }
            //把字节数组转换成ushoet数组
            ushort[] data = new ushort[values.Length / 2];
            for (int i = 0; i < values.Length / 2; i++)
            {
                data[i] = BitConverter.ToUInt16(values, i * 2);
            }
            try
            {
                this.master.WriteMultipleRegisters(slaveId, start, data);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("【预置多寄存器】失败" + ex.Message);
            }
        }
        #endregion



    }
}

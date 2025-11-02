using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.STHProject
{
    /// <summary>
    /// 串口配置类
    /// 
    /// 基于文本文件读写实现
    /// </summary>
    public class SPConfig
    {
        public byte SlaveId { get; set; }//站地址
        public string PortName { get; set; }//串口号
        public int BaudRate { get; set; }//波特率
        public Parity Parity { get; set; }//校验位
        public byte DataBits { get; set; }//数据位
        public StopBits StopBits { get; set; }//停止位

    }
}

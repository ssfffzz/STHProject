using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.IO.Ports;

namespace thinger.STHProject
{
    public class SPConfigService
    {


        public void SaveConfig(SPConfig model)
        {
            //【1】创建文件流对象
            FileStream fs = new FileStream("spconfig.conf", FileMode.Create);
            //【2】创建写入器对象
            StreamWriter sw = new StreamWriter(fs);
            //【3】写入数据到文件
            sw.WriteLine(model.SlaveId);
            sw.WriteLine(model.PortName);
            sw.WriteLine(model.BaudRate);
            sw.WriteLine(model.Parity);
            sw.WriteLine(model.DataBits);
            sw.WriteLine(model.StopBits);
            //【4】关闭写入器
            sw.Close();
            //【5】关闭文件流
            fs.Close();
        }

        public SPConfig ReadConfig()
        {
            if (!File.Exists("spconfig.conf"))
            {
                return null;
            }
            //【1】创建文件流对象
            FileStream fs = new FileStream("spconfig.conf", FileMode.Open);
            //【2】创建读取器对象
            StreamReader sr = new StreamReader(fs);
            //【3】从文件读取数据，并封装到实体对象
            SPConfig model = new SPConfig();
            model.SlaveId = byte.Parse(sr.ReadLine());
            model.PortName = sr.ReadLine();
            model.BaudRate = int.Parse(sr.ReadLine());
            model.Parity = (Parity)Enum.Parse(typeof(Parity), sr.ReadLine());
            model.DataBits = byte.Parse(sr.ReadLine());
            model.StopBits = (StopBits)Enum.Parse(typeof(StopBits), sr.ReadLine());
            //【4】关闭读取器
            sr.Close();
            //【5】关闭文件流
            fs.Close();
            return model;

        }

    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace thinger.STHProject
{
    public class WarningConfigService
    {
        public void SaveConfig(WaringConfig model)
        {
            //【1】创建文件流对象
            FileStream fs = new FileStream("warning.conf", FileMode.Create);
            //【2】创建二进制格式化器
            BinaryFormatter formatter = new BinaryFormatter();
            //【3】执行对象序列化
            formatter.Serialize(fs, model);
            //【4】关闭文件流
            fs.Close();
        }

        public WaringConfig ReadConfig()
        {
            if (!File.Exists("warning.conf"))
            {
                return null;
            }
            //【1】创建文件流对象
            FileStream fs = new FileStream("warning.conf",FileMode.Open);
            //【2】创建二进制格式化器
            BinaryFormatter formatter =new BinaryFormatter();
            //【3】执行对象反序列化
            WaringConfig model = (WaringConfig)formatter.Deserialize(fs);
            //【4】关闭文件流
            fs.Close ();
            //返回实体对象
            return model;
        }


    }
}

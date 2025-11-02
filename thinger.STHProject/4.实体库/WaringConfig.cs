using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.STHProject
{
    [Serializable]
    public class WaringConfig
    {
        public float TemperatureMax { get; set; }//温度上限
        public float TemperatureMin { get; set; }//温度下限
        public float TemperatureWaring { get; set; }//温度报警值
        public float HumidityMax { get; set; }//湿度上限
        public float HumidityMin { get; set; }//湿度下限
        public float HumidityWaring { get; set; }//湿度报警值

    }
}

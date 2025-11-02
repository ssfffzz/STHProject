using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thinger.STHProject
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            #region 初始化串口配置下拉框
            //设置各个下拉框只允许选择，禁止输入状态
            this.cbbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;//波特率
            this.cbbDataBits.DropDownStyle = ComboBoxStyle.DropDownList;//数据位
            this.cbbPortNames.DropDownStyle = ComboBoxStyle.DropDownList;//串口号
            this.cbbParity.DropDownStyle = ComboBoxStyle.DropDownList;//校验位
            this.cbbStopBits.DropDownStyle = ComboBoxStyle.DropDownList;//停止位

            //绑定下拉框数据
            this.cbbParity.Items.AddRange(Enum.GetNames(typeof(Parity)));
            this.cbbParity.SelectedIndex = 0;
            this.cbbStopBits.Items.AddRange(Enum.GetNames(typeof(StopBits)));
            this.cbbStopBits.SelectedIndex = 1;

            //给波特率下拉框和数据位下拉框绑定数据
            string[] baudRateArray = { "4800", "9600", "19200", "38400", "115200" };
            this.cbbBaudRate.Items.AddRange(baudRateArray);
            this.cbbDataBits.Items.AddRange(new string[] { "8", "7" });
            this.cbbBaudRate.SelectedIndex = 1;
            this.cbbDataBits.SelectedIndex = 0;
            this.cbbPortNames.Items.AddRange(SerialPort.GetPortNames());//自动获取电脑自带的串口
            this.cbbPortNames.SelectedIndex = this.cbbPortNames.Items.Count - 1;


            #endregion
            ReadConfig();
        }

        //创建【串口配置数据类】对象
        private SPConfigService sPConfigService = new SPConfigService();
        //创建【报警信息数据类】对象
        private WarningConfigService warningConfigService = new WarningConfigService();

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("是否保存配置", "确认提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Cancel)
            {
                return;
            }
            //数据验证
            if (this.txtSlaveId.Text.Length == 0)
            {
                MessageBox.Show("站地址不能为空，且必须在1-254之间的整数", "提示信息");
                this.txtSlaveId.Focus();
                return;
            }

            if (this.cbbPortNames.SelectedIndex == -1 || this.cbbParity.SelectedIndex == -1 || this.cbbBaudRate.SelectedIndex == -1 || this.cbbDataBits.SelectedIndex == -1 || this.cbbStopBits.SelectedIndex == -1)
            {
                MessageBox.Show("串口配置5个参数必须正确选择", "提示信息");
                return;
            }
            //创建【串口配置】对象，并封装数据
            SPConfig sPConfig = new SPConfig();
            sPConfig.SlaveId = byte.Parse(this.txtSlaveId.Text.Trim());
            sPConfig.PortName = this.cbbPortNames.Text.Trim();
            sPConfig.BaudRate = Convert.ToInt32(this.cbbBaudRate.Text);
            sPConfig.Parity = (Parity)Enum.Parse(typeof(Parity), this.cbbParity.Text.Trim());
            sPConfig.DataBits = byte.Parse(this.cbbDataBits.Text.Trim());
            sPConfig.StopBits = (StopBits)Enum.Parse(typeof(StopBits), this.cbbStopBits.Text.Trim());
            //创建【报警信息】对象，并封装数据
            WaringConfig waringConfig = new WaringConfig()
            {
                TemperatureMin = (float)(this.nuTMin.Value),
                TemperatureMax = (float)(this.nuTMax.Value),
                TemperatureWaring = (float)(this.nuTWarn.Value),
                HumidityMin = (float)(this.nuHMin.Value),
                HumidityMax = (float)(this.nuHMax.Value),
                HumidityWaring = (float)(this.nuHWarn.Value),

            };

            //调用数据类对象方法，保存配置
            try
            {
                sPConfigService.SaveConfig(sPConfig);
                warningConfigService.SaveConfig(waringConfig);
                MessageBox.Show("配置保存成功！", "提示信息");
            }
            catch (Exception ex)
            {

                MessageBox.Show("配置保存出错：" + ex.Message, "错误提示");
            }

            //sPConfigService.SaveConfig(sPConfig);
            //warningConfigService.SaveConfig(waringConfig);
            //MessageBox.Show("配置保存成功！", "提示信息");
        }

        private void ReadConfig()
        {
            SPConfig sPConfig = null;
            WaringConfig waringConfig = null;
            try
            {
                sPConfig = sPConfigService.ReadConfig();//读取串口配置
                waringConfig = warningConfigService.ReadConfig();//读取报警配置
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取配置文件错误：" + ex.Message, "错误提示");
                return;
            }
            if (sPConfig != null)
            {
                //显示串口配置
                this.txtSlaveId.Text = sPConfig.SlaveId.ToString();
                this.cbbPortNames.Text = sPConfig.PortName;
                this.cbbBaudRate.Text = sPConfig.BaudRate.ToString();
                this.cbbParity.Text = sPConfig.Parity.ToString();
            }
            if (waringConfig != null)
            {
                //显示报警配置
                this.nuTMin.Value = (decimal)waringConfig.TemperatureMin;
                this.nuTMax.Value = (decimal)waringConfig.TemperatureMax;
                this.nuTWarn.Value = (decimal)waringConfig.TemperatureWaring;
                this.nuHMin.Value = (decimal)waringConfig.HumidityMin;
                this.nuHMax.Value = (decimal)waringConfig.HumidityMax;
                this.nuHWarn.Value = (decimal)waringConfig.HumidityWaring;
            }

        }

        private THDataService dataService = new THDataService();

        private void btnConnect_CheckedChanged(object sender, EventArgs e)
        {
            if (this.btnConnect.Checked)//如果打开
            {
                if (cbbPortNames.SelectedIndex == -1)
                {
                    MessageBox.Show("请选择端口！");
                    return;
                }
                try
                {
                    this.dataService.Connect(Convert.ToByte(this.txtSlaveId.Text.Trim()), this.cbbPortNames.Text, Convert.ToInt32(this.cbbBaudRate.Text), (Parity)Enum.Parse(typeof(Parity), this.cbbParity.Text), Convert.ToInt32(this.cbbDataBits.Text), (StopBits)Enum.Parse(typeof(StopBits), this.cbbStopBits.Text));
                    MessageBox.Show("打开串口成功", "连接提示");

                }
                catch (Exception ex)
                {
                    MessageBox.Show("打开串口失败" + ex.Message, "提示信息");
                }

                //打开定时器
                timer1.Start();
                this.lblConnectStatus.Text = "通信正常";
                this.lblConnectStatus.BackColor = Color.LimeGreen;
                //允许手动启动设备
                this.btnStart1.Enabled = this.btnStart2.Enabled = true;

            }
            else//关闭串口
            {
                timer1.Stop();
                dataService.StartOrStop(0, false);
                dataService.StartOrStop(1, false);
                btnStart1.Checked = btnStart2.Checked = false;
                this.dataService.DisConnect();
                lblConnectStatus.Text = "未连接";
                lblConnectStatus.BackColor = Color.White;

                //显示归零
                meter_Temperature.CurrentValue = 0;
                meter_Humidity.Value = 0;
                lbl_Temperature.Text = "00.0";
                lbl_Humidity.Text = "00.0";

                btnStart1.Enabled = this.btnStart2.Enabled = false;
                warningLight.IsWarning = false;

            }
        }

        ModbusRTU modbusRTU = new ModbusRTU();
        private void timer1_Tick(object sender, EventArgs e)
        {
            //if (modbusRTU.serialPort.IsOpen)
            //{
            //    txtSuss.BackColor = Color.LimeGreen;
            //}
            //else
            //{
            //    txtSuss.BackColor = Color.Red;
            //}
            THData tHData = null;
            try
            {
                //【1】读取数据
                tHData = this.dataService.ReadTHData(0, 2);
            }
            catch (Exception ex)
            {
                timer1.Stop();
                MessageBox.Show("数据采集失败" + ex.Message, "提示信息", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnConnect.Checked = false;
                return;
            }
            //【2】仪表显示
            meter_Temperature.CurrentValue = (float)tHData.Temperature;
            meter_Humidity.Value = (int)tHData.Humidity;
            lbl_Temperature.Text = tHData.Temperature.ToString("F1");
            lbl_Humidity.Text = tHData.Humidity.ToString("F1");
            //【3】自动启动
            if (ckbAutoControl.Checked)
            {
                
                if (tHData.Temperature > (float)nuTMax.Value)//停止加热设备
                {
                    dataService.StartOrStop(0, false);
                    equip1.Image = Properties.Resources.off;
                    btnStart1.Checked = false;
                }
                else if (tHData.Temperature < (float)nuTMin.Value)//启动加热设备
                {
                    dataService.StartOrStop(0, true);
                    equip1.Image = Properties.Resources.on;
                    btnStart1.Checked = true;
                }

                if (tHData.Humidity > (float)nuHMax.Value)
                {
                    dataService.StartOrStop(1, true);
                    equip2.IsRun = true;
                    btnStart2.Checked = true;
                }
                if (tHData.Humidity < (float)nuHMin.Value)
                {
                    dataService.StartOrStop(1, false);
                    equip2.IsRun = false;
                    btnStart2.Checked = false;
                }
            }
            //【4】报警检测
            if (tHData.Temperature > (float)nuTWarn.Value)
            {
                meter_Temperature.PointerColor = Color.Red;
            }
            else
                meter_Temperature.PointerColor = Color.LimeGreen;
            if (tHData.Humidity > (float)nuHWarn.Value)
            {
                meter_Humidity.ValueColor = Color.Red;
            }
            else
                meter_Humidity.ValueColor = Color.LimeGreen;
            //【5】报警闪烁
            if (tHData.Temperature > (float)nuTWarn.Value || tHData.Humidity > (float)nuHWarn.Value)
            {
                warningLight.IsWarning = true;
                dataService.StartOrStop(3, true);
            }
            else
            {
                warningLight.IsWarning = false;
                dataService.StartOrStop(3, false);
            }
             
        }

    

        private void btnStart1_CheckedChanged(object sender, EventArgs e)
        {
            if (this.btnStart1.Checked)
            {
                dataService.StartOrStop(0, true);
                equip1.Image = Properties.Resources.on;
            }
            else
            {

                dataService.StartOrStop(0, false);
                equip1.Image = Properties.Resources.off;
            }
        }

        private void btnStart2_CheckedChanged(object sender, EventArgs e)
        {
            dataService.StartOrStop(1, this.btnStart2.Checked);
            equip2.IsRun = this.btnStart2.Checked;
        }
    }
}

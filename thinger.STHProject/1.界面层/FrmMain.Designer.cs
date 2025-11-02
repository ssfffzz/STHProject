namespace thinger.STHProject
{
    partial class FrmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnConnect = new thinger.CommonControlLib.thingerToggleAdvance();
            this.lblConnectStatus = new System.Windows.Forms.Label();
            this.btnSaveConfig = new System.Windows.Forms.Button();
            this.thingerHeadPanel1 = new thinger.CommonControlLib.thingerHeadPanel();
            this.equip2 = new thinger.CommonControlLib.thingerPumpBasic();
            this.btnStart2 = new thinger.CommonControlLib.thingerToggleAdvance();
            this.label9 = new System.Windows.Forms.Label();
            this.ckbAutoControl = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.equip1 = new System.Windows.Forms.PictureBox();
            this.btnStart1 = new thinger.CommonControlLib.thingerToggleAdvance();
            this.lbl_Humidity = new System.Windows.Forms.Label();
            this.lbl_Temperature = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.meter_Humidity = new thinger.CommonControlLib.thingerWave();
            this.meter_Temperature = new thinger.CommonControlLib.thingerGauge();
            this.warningLight = new thinger.CommonControlLib.thingerWarningLight();
            this.thingerHeadPanel2 = new thinger.CommonControlLib.thingerHeadPanel();
            this.cbbStopBits = new System.Windows.Forms.ComboBox();
            this.cbbDataBits = new System.Windows.Forms.ComboBox();
            this.cbbParity = new System.Windows.Forms.ComboBox();
            this.cbbBaudRate = new System.Windows.Forms.ComboBox();
            this.cbbPortNames = new System.Windows.Forms.ComboBox();
            this.txtSlaveId = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.thingerHeadPanel3 = new thinger.CommonControlLib.thingerHeadPanel();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.nuHWarn = new System.Windows.Forms.NumericUpDown();
            this.nuHMin = new System.Windows.Forms.NumericUpDown();
            this.label24 = new System.Windows.Forms.Label();
            this.nuHMax = new System.Windows.Forms.NumericUpDown();
            this.nuTWarn = new System.Windows.Forms.NumericUpDown();
            this.nuTMin = new System.Windows.Forms.NumericUpDown();
            this.nuTMax = new System.Windows.Forms.NumericUpDown();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.txtSuss = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.thingerHeadPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.equip1)).BeginInit();
            this.thingerHeadPanel2.SuspendLayout();
            this.thingerHeadPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuHWarn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuHMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuHMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTWarn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTMax)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::thinger.STHProject.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(18, 28);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(60, 53);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::thinger.STHProject.Properties.Resources.title;
            this.pictureBox2.Location = new System.Drawing.Point(94, 34);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(482, 40);
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // btnConnect
            // 
            this.btnConnect.Checked = false;
            this.btnConnect.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnConnect.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConnect.Location = new System.Drawing.Point(590, 34);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(78, 40);
            this.btnConnect.SwitchType = thinger.CommonControlLib.SwitchType.Ellipse;
            this.btnConnect.TabIndex = 1;
            this.btnConnect.Texts = null;
            this.btnConnect.TrueColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnConnect.CheckedChanged += new System.EventHandler(this.btnConnect_CheckedChanged);
            // 
            // lblConnectStatus
            // 
            this.lblConnectStatus.BackColor = System.Drawing.Color.Lavender;
            this.lblConnectStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblConnectStatus.Location = new System.Drawing.Point(679, 39);
            this.lblConnectStatus.Name = "lblConnectStatus";
            this.lblConnectStatus.Size = new System.Drawing.Size(78, 31);
            this.lblConnectStatus.TabIndex = 2;
            this.lblConnectStatus.Text = "未连接";
            this.lblConnectStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSaveConfig
            // 
            this.btnSaveConfig.BackColor = System.Drawing.Color.Lavender;
            this.btnSaveConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveConfig.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSaveConfig.Location = new System.Drawing.Point(830, 34);
            this.btnSaveConfig.Name = "btnSaveConfig";
            this.btnSaveConfig.Size = new System.Drawing.Size(92, 40);
            this.btnSaveConfig.TabIndex = 3;
            this.btnSaveConfig.Text = "保存配置";
            this.btnSaveConfig.UseVisualStyleBackColor = false;
            this.btnSaveConfig.Click += new System.EventHandler(this.btnSaveConfig_Click);
            // 
            // thingerHeadPanel1
            // 
            this.thingerHeadPanel1.BackColor = System.Drawing.Color.Lavender;
            this.thingerHeadPanel1.BorderColor = System.Drawing.Color.Gray;
            this.thingerHeadPanel1.Controls.Add(this.equip2);
            this.thingerHeadPanel1.Controls.Add(this.btnStart2);
            this.thingerHeadPanel1.Controls.Add(this.label9);
            this.thingerHeadPanel1.Controls.Add(this.ckbAutoControl);
            this.thingerHeadPanel1.Controls.Add(this.label3);
            this.thingerHeadPanel1.Controls.Add(this.label5);
            this.thingerHeadPanel1.Controls.Add(this.label4);
            this.thingerHeadPanel1.Controls.Add(this.equip1);
            this.thingerHeadPanel1.Controls.Add(this.btnStart1);
            this.thingerHeadPanel1.Controls.Add(this.lbl_Humidity);
            this.thingerHeadPanel1.Controls.Add(this.lbl_Temperature);
            this.thingerHeadPanel1.Controls.Add(this.label11);
            this.thingerHeadPanel1.Controls.Add(this.label10);
            this.thingerHeadPanel1.Controls.Add(this.label8);
            this.thingerHeadPanel1.Controls.Add(this.label2);
            this.thingerHeadPanel1.Controls.Add(this.meter_Humidity);
            this.thingerHeadPanel1.Controls.Add(this.meter_Temperature);
            this.thingerHeadPanel1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.thingerHeadPanel1.HeadHeight = 30;
            this.thingerHeadPanel1.LinearGradientRate = 0.4F;
            this.thingerHeadPanel1.Location = new System.Drawing.Point(18, 99);
            this.thingerHeadPanel1.Name = "thingerHeadPanel1";
            this.thingerHeadPanel1.Size = new System.Drawing.Size(581, 574);
            this.thingerHeadPanel1.TabIndex = 4;
            this.thingerHeadPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.thingerHeadPanel1.ThemeColor = System.Drawing.Color.LimeGreen;
            this.thingerHeadPanel1.ThemeForeColor = System.Drawing.Color.Black;
            this.thingerHeadPanel1.TitleText = "温湿度采集可视化与设备状态";
            // 
            // equip2
            // 
            this.equip2.BackColor = System.Drawing.Color.Lavender;
            this.equip2.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.equip2.Color2 = System.Drawing.Color.Magenta;
            this.equip2.Color3 = System.Drawing.Color.Magenta;
            this.equip2.Color4 = System.Drawing.Color.Lime;
            this.equip2.Color5 = System.Drawing.Color.Lime;
            this.equip2.Color6 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.equip2.Color7 = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(100)))), ((int)(((byte)(111)))));
            this.equip2.Export = 2;
            this.equip2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.equip2.IsRun = false;
            this.equip2.Location = new System.Drawing.Point(384, 389);
            this.equip2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.equip2.MoveSpeed = 1F;
            this.equip2.Name = "equip2";
            this.equip2.Size = new System.Drawing.Size(125, 125);
            this.equip2.TabIndex = 9;
            // 
            // btnStart2
            // 
            this.btnStart2.Checked = false;
            this.btnStart2.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnStart2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStart2.Location = new System.Drawing.Point(436, 273);
            this.btnStart2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStart2.Name = "btnStart2";
            this.btnStart2.Size = new System.Drawing.Size(72, 38);
            this.btnStart2.SwitchType = thinger.CommonControlLib.SwitchType.Ellipse;
            this.btnStart2.TabIndex = 7;
            this.btnStart2.Texts = null;
            this.btnStart2.TrueColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnStart2.CheckedChanged += new System.EventHandler(this.btnStart2_CheckedChanged);
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.Location = new System.Drawing.Point(370, 280);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(69, 24);
            this.label9.TabIndex = 8;
            this.label9.Text = "通风：";
            // 
            // ckbAutoControl
            // 
            this.ckbAutoControl.AutoSize = true;
            this.ckbAutoControl.Checked = true;
            this.ckbAutoControl.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckbAutoControl.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ckbAutoControl.Location = new System.Drawing.Point(51, 279);
            this.ckbAutoControl.Name = "ckbAutoControl";
            this.ckbAutoControl.Size = new System.Drawing.Size(93, 26);
            this.ckbAutoControl.TabIndex = 6;
            this.ckbAutoControl.Text = "自动控制";
            this.ckbAutoControl.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(228, 233);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(28, 21);
            this.label3.TabIndex = 5;
            this.label3.Text = "°C";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(503, 233);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(24, 21);
            this.label5.TabIndex = 5;
            this.label5.Text = "%";
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(376, 231);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 24);
            this.label4.TabIndex = 5;
            this.label4.Text = "湿度：";
            // 
            // equip1
            // 
            this.equip1.Image = global::thinger.STHProject.Properties.Resources.off;
            this.equip1.Location = new System.Drawing.Point(30, 348);
            this.equip1.Name = "equip1";
            this.equip1.Size = new System.Drawing.Size(355, 163);
            this.equip1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.equip1.TabIndex = 0;
            this.equip1.TabStop = false;
            // 
            // btnStart1
            // 
            this.btnStart1.Checked = false;
            this.btnStart1.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnStart1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStart1.Location = new System.Drawing.Point(217, 273);
            this.btnStart1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnStart1.Name = "btnStart1";
            this.btnStart1.Size = new System.Drawing.Size(72, 38);
            this.btnStart1.SwitchType = thinger.CommonControlLib.SwitchType.Ellipse;
            this.btnStart1.TabIndex = 1;
            this.btnStart1.Texts = null;
            this.btnStart1.TrueColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnStart1.CheckedChanged += new System.EventHandler(this.btnStart1_CheckedChanged);
            // 
            // lbl_Humidity
            // 
            this.lbl_Humidity.AutoSize = true;
            this.lbl_Humidity.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Humidity.Location = new System.Drawing.Point(438, 231);
            this.lbl_Humidity.Name = "lbl_Humidity";
            this.lbl_Humidity.Size = new System.Drawing.Size(50, 25);
            this.lbl_Humidity.TabIndex = 5;
            this.lbl_Humidity.Text = "00.0";
            // 
            // lbl_Temperature
            // 
            this.lbl_Temperature.AutoSize = true;
            this.lbl_Temperature.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Temperature.Location = new System.Drawing.Point(163, 231);
            this.lbl_Temperature.Name = "lbl_Temperature";
            this.lbl_Temperature.Size = new System.Drawing.Size(50, 25);
            this.lbl_Temperature.TabIndex = 5;
            this.lbl_Temperature.Text = "00.0";
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.Location = new System.Drawing.Point(349, 528);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(209, 24);
            this.label11.TabIndex = 5;
            this.label11.Text = "[停止]40%-50%[开启]";
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.Location = new System.Drawing.Point(67, 528);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(222, 24);
            this.label10.TabIndex = 5;
            this.label10.Text = "[加热]35°C-45°C[停止]";
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.Location = new System.Drawing.Point(150, 280);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(72, 24);
            this.label8.TabIndex = 5;
            this.label8.Text = "加热：";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(108, 231);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 24);
            this.label2.TabIndex = 5;
            this.label2.Text = "温度：";
            // 
            // meter_Humidity
            // 
            this.meter_Humidity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.meter_Humidity.ConerRadius = 10;
            this.meter_Humidity.FillColor = System.Drawing.Color.Transparent;
            this.meter_Humidity.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.meter_Humidity.ForeColor = System.Drawing.Color.Black;
            this.meter_Humidity.IsRadius = true;
            this.meter_Humidity.IsRectangle = true;
            this.meter_Humidity.IsShowRect = false;
            this.meter_Humidity.Location = new System.Drawing.Point(427, 47);
            this.meter_Humidity.MaxValue = 100;
            this.meter_Humidity.Name = "meter_Humidity";
            this.meter_Humidity.RectColor = System.Drawing.Color.White;
            this.meter_Humidity.RectWidth = 4;
            this.meter_Humidity.Size = new System.Drawing.Size(82, 169);
            this.meter_Humidity.TabIndex = 4;
            this.meter_Humidity.Value = 0;
            this.meter_Humidity.ValueColor = System.Drawing.Color.ForestGreen;
            // 
            // meter_Temperature
            // 
            this.meter_Temperature.AlarmColor = System.Drawing.Color.Red;
            this.meter_Temperature.BigScaleCount = 4;
            this.meter_Temperature.CurrentValue = 0F;
            this.meter_Temperature.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.meter_Temperature.GaugeColor = System.Drawing.Color.Green;
            this.meter_Temperature.IsAllowFullCircle = false;
            this.meter_Temperature.IsTextVisible = false;
            this.meter_Temperature.LeftGap = 10;
            this.meter_Temperature.Location = new System.Drawing.Point(16, 47);
            this.meter_Temperature.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.meter_Temperature.Name = "meter_Temperature";
            this.meter_Temperature.PointerColor = System.Drawing.Color.Green;
            this.meter_Temperature.PointerRadius = 5;
            this.meter_Temperature.RangeAlarmMax = 80F;
            this.meter_Temperature.RangeAlarmMin = 20F;
            this.meter_Temperature.RangeMax = 100F;
            this.meter_Temperature.RangeMin = 0F;
            this.meter_Temperature.ScaleGap = 30;
            this.meter_Temperature.ScaleHeight = 80;
            this.meter_Temperature.ScaleWidth = 200;
            this.meter_Temperature.Size = new System.Drawing.Size(355, 169);
            this.meter_Temperature.SmallScaleCount = 10;
            this.meter_Temperature.TabIndex = 3;
            this.meter_Temperature.TextColor = System.Drawing.Color.Black;
            this.meter_Temperature.TextGap = 50;
            this.meter_Temperature.TopGap = 10;
            this.meter_Temperature.UnitText = "";
            // 
            // warningLight
            // 
            this.warningLight.IsWarning = false;
            this.warningLight.Location = new System.Drawing.Point(763, 30);
            this.warningLight.Name = "warningLight";
            this.warningLight.Size = new System.Drawing.Size(62, 51);
            this.warningLight.TabIndex = 5;
            // 
            // thingerHeadPanel2
            // 
            this.thingerHeadPanel2.BackColor = System.Drawing.Color.Lavender;
            this.thingerHeadPanel2.BorderColor = System.Drawing.Color.Gray;
            this.thingerHeadPanel2.Controls.Add(this.cbbStopBits);
            this.thingerHeadPanel2.Controls.Add(this.cbbDataBits);
            this.thingerHeadPanel2.Controls.Add(this.cbbParity);
            this.thingerHeadPanel2.Controls.Add(this.cbbBaudRate);
            this.thingerHeadPanel2.Controls.Add(this.cbbPortNames);
            this.thingerHeadPanel2.Controls.Add(this.txtSlaveId);
            this.thingerHeadPanel2.Controls.Add(this.label17);
            this.thingerHeadPanel2.Controls.Add(this.label13);
            this.thingerHeadPanel2.Controls.Add(this.label16);
            this.thingerHeadPanel2.Controls.Add(this.label15);
            this.thingerHeadPanel2.Controls.Add(this.label14);
            this.thingerHeadPanel2.Controls.Add(this.label12);
            this.thingerHeadPanel2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.thingerHeadPanel2.HeadHeight = 30;
            this.thingerHeadPanel2.LinearGradientRate = 0.4F;
            this.thingerHeadPanel2.Location = new System.Drawing.Point(624, 99);
            this.thingerHeadPanel2.Name = "thingerHeadPanel2";
            this.thingerHeadPanel2.Size = new System.Drawing.Size(277, 281);
            this.thingerHeadPanel2.TabIndex = 4;
            this.thingerHeadPanel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.thingerHeadPanel2.ThemeColor = System.Drawing.Color.LimeGreen;
            this.thingerHeadPanel2.ThemeForeColor = System.Drawing.Color.Black;
            this.thingerHeadPanel2.TitleText = "485串口通信配置";
            // 
            // cbbStopBits
            // 
            this.cbbStopBits.FormattingEnabled = true;
            this.cbbStopBits.Location = new System.Drawing.Point(122, 239);
            this.cbbStopBits.Name = "cbbStopBits";
            this.cbbStopBits.Size = new System.Drawing.Size(120, 28);
            this.cbbStopBits.TabIndex = 8;
            this.cbbStopBits.Text = "1";
            // 
            // cbbDataBits
            // 
            this.cbbDataBits.FormattingEnabled = true;
            this.cbbDataBits.Location = new System.Drawing.Point(122, 200);
            this.cbbDataBits.Name = "cbbDataBits";
            this.cbbDataBits.Size = new System.Drawing.Size(120, 28);
            this.cbbDataBits.TabIndex = 8;
            this.cbbDataBits.Text = "8";
            // 
            // cbbParity
            // 
            this.cbbParity.FormattingEnabled = true;
            this.cbbParity.Location = new System.Drawing.Point(122, 161);
            this.cbbParity.Name = "cbbParity";
            this.cbbParity.Size = new System.Drawing.Size(120, 28);
            this.cbbParity.TabIndex = 8;
            this.cbbParity.Text = "None";
            // 
            // cbbBaudRate
            // 
            this.cbbBaudRate.FormattingEnabled = true;
            this.cbbBaudRate.Location = new System.Drawing.Point(122, 122);
            this.cbbBaudRate.Name = "cbbBaudRate";
            this.cbbBaudRate.Size = new System.Drawing.Size(120, 28);
            this.cbbBaudRate.TabIndex = 8;
            this.cbbBaudRate.Text = "9600";
            // 
            // cbbPortNames
            // 
            this.cbbPortNames.FormattingEnabled = true;
            this.cbbPortNames.Location = new System.Drawing.Point(122, 83);
            this.cbbPortNames.Name = "cbbPortNames";
            this.cbbPortNames.Size = new System.Drawing.Size(120, 28);
            this.cbbPortNames.TabIndex = 8;
            this.cbbPortNames.Text = "COM3";
            // 
            // txtSlaveId
            // 
            this.txtSlaveId.Location = new System.Drawing.Point(122, 46);
            this.txtSlaveId.Name = "txtSlaveId";
            this.txtSlaveId.Size = new System.Drawing.Size(120, 26);
            this.txtSlaveId.TabIndex = 7;
            this.txtSlaveId.Text = "10";
            // 
            // label17
            // 
            this.label17.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label17.Location = new System.Drawing.Point(36, 242);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(88, 24);
            this.label17.TabIndex = 5;
            this.label17.Text = "停止位：";
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label13.Location = new System.Drawing.Point(36, 47);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(88, 24);
            this.label13.TabIndex = 6;
            this.label13.Text = "站地址：";
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label16.Location = new System.Drawing.Point(36, 203);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(88, 24);
            this.label16.TabIndex = 5;
            this.label16.Text = "数据位：";
            // 
            // label15
            // 
            this.label15.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label15.Location = new System.Drawing.Point(36, 164);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(88, 24);
            this.label15.TabIndex = 5;
            this.label15.Text = "校验位：";
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label14.Location = new System.Drawing.Point(36, 125);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(88, 24);
            this.label14.TabIndex = 5;
            this.label14.Text = "波特率：";
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label12.Location = new System.Drawing.Point(36, 86);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(88, 24);
            this.label12.TabIndex = 5;
            this.label12.Text = "串口号：";
            // 
            // thingerHeadPanel3
            // 
            this.thingerHeadPanel3.BackColor = System.Drawing.Color.Lavender;
            this.thingerHeadPanel3.BorderColor = System.Drawing.Color.Gray;
            this.thingerHeadPanel3.Controls.Add(this.label21);
            this.thingerHeadPanel3.Controls.Add(this.label22);
            this.thingerHeadPanel3.Controls.Add(this.label23);
            this.thingerHeadPanel3.Controls.Add(this.nuHWarn);
            this.thingerHeadPanel3.Controls.Add(this.nuHMin);
            this.thingerHeadPanel3.Controls.Add(this.label24);
            this.thingerHeadPanel3.Controls.Add(this.nuHMax);
            this.thingerHeadPanel3.Controls.Add(this.nuTWarn);
            this.thingerHeadPanel3.Controls.Add(this.nuTMin);
            this.thingerHeadPanel3.Controls.Add(this.nuTMax);
            this.thingerHeadPanel3.Controls.Add(this.label20);
            this.thingerHeadPanel3.Controls.Add(this.label19);
            this.thingerHeadPanel3.Controls.Add(this.label18);
            this.thingerHeadPanel3.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.thingerHeadPanel3.HeadHeight = 30;
            this.thingerHeadPanel3.LinearGradientRate = 0.4F;
            this.thingerHeadPanel3.Location = new System.Drawing.Point(624, 386);
            this.thingerHeadPanel3.Name = "thingerHeadPanel3";
            this.thingerHeadPanel3.Size = new System.Drawing.Size(277, 287);
            this.thingerHeadPanel3.TabIndex = 4;
            this.thingerHeadPanel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.thingerHeadPanel3.ThemeColor = System.Drawing.Color.LimeGreen;
            this.thingerHeadPanel3.ThemeForeColor = System.Drawing.Color.Black;
            this.thingerHeadPanel3.TitleText = "温湿度上下限和报警设置";
            // 
            // label21
            // 
            this.label21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label21.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label21.Location = new System.Drawing.Point(26, 232);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(107, 24);
            this.label21.TabIndex = 9;
            this.label21.Text = "湿度报警：";
            // 
            // label22
            // 
            this.label22.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label22.Location = new System.Drawing.Point(26, 199);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(107, 24);
            this.label22.TabIndex = 10;
            this.label22.Text = "湿度下限：";
            // 
            // label23
            // 
            this.label23.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label23.Location = new System.Drawing.Point(26, 166);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(107, 24);
            this.label23.TabIndex = 8;
            this.label23.Text = "湿度上限：";
            // 
            // nuHWarn
            // 
            this.nuHWarn.DecimalPlaces = 1;
            this.nuHWarn.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nuHWarn.Location = new System.Drawing.Point(134, 232);
            this.nuHWarn.Name = "nuHWarn";
            this.nuHWarn.Size = new System.Drawing.Size(120, 26);
            this.nuHWarn.TabIndex = 7;
            this.nuHWarn.Value = new decimal(new int[] {
            600,
            0,
            0,
            65536});
            // 
            // nuHMin
            // 
            this.nuHMin.DecimalPlaces = 1;
            this.nuHMin.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nuHMin.Location = new System.Drawing.Point(134, 198);
            this.nuHMin.Name = "nuHMin";
            this.nuHMin.Size = new System.Drawing.Size(120, 26);
            this.nuHMin.TabIndex = 7;
            this.nuHMin.Value = new decimal(new int[] {
            400,
            0,
            0,
            65536});
            // 
            // label24
            // 
            this.label24.BackColor = System.Drawing.Color.Lavender;
            this.label24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label24.Location = new System.Drawing.Point(16, 151);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(247, 1);
            this.label24.TabIndex = 2;
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nuHMax
            // 
            this.nuHMax.DecimalPlaces = 1;
            this.nuHMax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nuHMax.Location = new System.Drawing.Point(134, 164);
            this.nuHMax.Name = "nuHMax";
            this.nuHMax.Size = new System.Drawing.Size(120, 26);
            this.nuHMax.TabIndex = 7;
            this.nuHMax.Value = new decimal(new int[] {
            500,
            0,
            0,
            65536});
            // 
            // nuTWarn
            // 
            this.nuTWarn.DecimalPlaces = 1;
            this.nuTWarn.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nuTWarn.Location = new System.Drawing.Point(134, 116);
            this.nuTWarn.Name = "nuTWarn";
            this.nuTWarn.Size = new System.Drawing.Size(120, 26);
            this.nuTWarn.TabIndex = 7;
            this.nuTWarn.Value = new decimal(new int[] {
            500,
            0,
            0,
            65536});
            // 
            // nuTMin
            // 
            this.nuTMin.DecimalPlaces = 1;
            this.nuTMin.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nuTMin.Location = new System.Drawing.Point(134, 83);
            this.nuTMin.Name = "nuTMin";
            this.nuTMin.Size = new System.Drawing.Size(120, 26);
            this.nuTMin.TabIndex = 7;
            this.nuTMin.Value = new decimal(new int[] {
            350,
            0,
            0,
            65536});
            // 
            // nuTMax
            // 
            this.nuTMax.DecimalPlaces = 1;
            this.nuTMax.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nuTMax.Location = new System.Drawing.Point(134, 50);
            this.nuTMax.Name = "nuTMax";
            this.nuTMax.Size = new System.Drawing.Size(120, 26);
            this.nuTMax.TabIndex = 7;
            this.nuTMax.Value = new decimal(new int[] {
            450,
            0,
            0,
            65536});
            // 
            // label20
            // 
            this.label20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label20.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label20.Location = new System.Drawing.Point(26, 116);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(107, 24);
            this.label20.TabIndex = 6;
            this.label20.Text = "温度报警：";
            // 
            // label19
            // 
            this.label19.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label19.Location = new System.Drawing.Point(26, 83);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(107, 24);
            this.label19.TabIndex = 6;
            this.label19.Text = "温度下限：";
            // 
            // label18
            // 
            this.label18.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label18.Location = new System.Drawing.Point(26, 50);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(107, 24);
            this.label18.TabIndex = 5;
            this.label18.Text = "温度上限：";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // txtSuss
            // 
            this.txtSuss.Location = new System.Drawing.Point(683, 13);
            this.txtSuss.Name = "txtSuss";
            this.txtSuss.Size = new System.Drawing.Size(100, 21);
            this.txtSuss.TabIndex = 6;
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Blue;
            this.ClientSize = new System.Drawing.Size(934, 761);
            this.Controls.Add(this.txtSuss);
            this.Controls.Add(this.warningLight);
            this.Controls.Add(this.thingerHeadPanel3);
            this.Controls.Add(this.thingerHeadPanel2);
            this.Controls.Add(this.thingerHeadPanel1);
            this.Controls.Add(this.btnSaveConfig);
            this.Controls.Add(this.lblConnectStatus);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "[新阁教育]初学上位机实战项目【基于Modbus协议】";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.thingerHeadPanel1.ResumeLayout(false);
            this.thingerHeadPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.equip1)).EndInit();
            this.thingerHeadPanel2.ResumeLayout(false);
            this.thingerHeadPanel2.PerformLayout();
            this.thingerHeadPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nuHWarn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuHMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuHMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTWarn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTMax)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private CommonControlLib.thingerToggleAdvance btnConnect;
        private System.Windows.Forms.Label lblConnectStatus;
        private System.Windows.Forms.Button btnSaveConfig;
        private CommonControlLib.thingerHeadPanel thingerHeadPanel1;
        private System.Windows.Forms.Label label2;
        private CommonControlLib.thingerWave meter_Humidity;
        private CommonControlLib.thingerGauge meter_Temperature;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private CommonControlLib.thingerWarningLight warningLight;
        private System.Windows.Forms.Label lbl_Humidity;
        private System.Windows.Forms.Label lbl_Temperature;
        private CommonControlLib.thingerToggleAdvance btnStart2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox ckbAutoControl;
        private CommonControlLib.thingerToggleAdvance btnStart1;
        private System.Windows.Forms.Label label8;
        private CommonControlLib.thingerPumpBasic equip2;
        private System.Windows.Forms.PictureBox equip1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private CommonControlLib.thingerHeadPanel thingerHeadPanel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cbbStopBits;
        private System.Windows.Forms.ComboBox cbbDataBits;
        private System.Windows.Forms.ComboBox cbbParity;
        private System.Windows.Forms.ComboBox cbbBaudRate;
        private System.Windows.Forms.ComboBox cbbPortNames;
        private System.Windows.Forms.TextBox txtSlaveId;
        private System.Windows.Forms.Label label17;
        private CommonControlLib.thingerHeadPanel thingerHeadPanel3;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.NumericUpDown nuTMax;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.NumericUpDown nuHWarn;
        private System.Windows.Forms.NumericUpDown nuHMin;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.NumericUpDown nuHMax;
        private System.Windows.Forms.NumericUpDown nuTWarn;
        private System.Windows.Forms.NumericUpDown nuTMin;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TextBox txtSuss;
    }
}


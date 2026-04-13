namespace MotorControlWinForm
{
    partial class Form1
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.cbPort = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblDirection = new System.Windows.Forms.Label();
            this.btnToggleDir = new System.Windows.Forms.Button();
            this.txtFrequency = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPulseCount = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnDeletePosition = new System.Windows.Forms.Button();
            this.btnLoadPosition = new System.Windows.Forms.Button();
            this.btnSavePosition = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.lstPositions = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDisconnect);
            this.groupBox1.Controls.Add(this.btnConnect);
            this.groupBox1.Controls.Add(this.cbPort);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(320, 65);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "串口设置";
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Location = new System.Drawing.Point(235, 25);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(75, 25);
            this.btnDisconnect.TabIndex = 3;
            this.btnDisconnect.Text = "断开";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(154, 25);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(75, 25);
            this.btnConnect.TabIndex = 2;
            this.btnConnect.Text = "连接";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // cbPort
            // 
            this.cbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPort.FormattingEnabled = true;
            this.cbPort.Location = new System.Drawing.Point(70, 26);
            this.cbPort.Name = "cbPort";
            this.cbPort.Size = new System.Drawing.Size(78, 23);
            this.cbPort.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "串口号:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblDirection);
            this.groupBox2.Controls.Add(this.btnToggleDir);
            this.groupBox2.Controls.Add(this.txtFrequency);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtPulseCount);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.btnStart);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(12, 83);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(320, 145);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "电机控制";
            // 
            // lblDirection
            // 
            this.lblDirection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDirection.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Bold);
            this.lblDirection.ForeColor = System.Drawing.Color.Green;
            this.lblDirection.Location = new System.Drawing.Point(154, 88);
            this.lblDirection.Name = "lblDirection";
            this.lblDirection.Size = new System.Drawing.Size(75, 25);
            this.lblDirection.TabIndex = 7;
            this.lblDirection.Text = "正转 →";
            this.lblDirection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnToggleDir
            // 
            this.btnToggleDir.Enabled = false;
            this.btnToggleDir.Location = new System.Drawing.Point(235, 88);
            this.btnToggleDir.Name = "btnToggleDir";
            this.btnToggleDir.Size = new System.Drawing.Size(75, 25);
            this.btnToggleDir.TabIndex = 6;
            this.btnToggleDir.Text = "切换方向";
            this.btnToggleDir.UseVisualStyleBackColor = true;
            this.btnToggleDir.Click += new System.EventHandler(this.btnToggleDir_Click);
            // 
            // txtFrequency
            // 
            this.txtFrequency.Location = new System.Drawing.Point(70, 58);
            this.txtFrequency.Name = "txtFrequency";
            this.txtFrequency.Size = new System.Drawing.Size(78, 25);
            this.txtFrequency.TabIndex = 5;
            this.txtFrequency.Text = "500";
            this.txtFrequency.Leave += new System.EventHandler(this.txtFrequency_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 15);
            this.label4.TabIndex = 4;
            this.label4.Text = "频率Hz:";
            // 
            // txtPulseCount
            // 
            this.txtPulseCount.Location = new System.Drawing.Point(70, 27);
            this.txtPulseCount.Name = "txtPulseCount";
            this.txtPulseCount.Size = new System.Drawing.Size(78, 25);
            this.txtPulseCount.TabIndex = 3;
            this.txtPulseCount.Text = "5000";
            this.txtPulseCount.Leave += new System.EventHandler(this.txtPulseCount_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "脉冲数(个):";
            // 
            // btnStart
            // 
            this.btnStart.Enabled = false;
            this.btnStart.Location = new System.Drawing.Point(235, 25);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 58);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "启动运行";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(154, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "方向:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnDeletePosition);
            this.groupBox3.Controls.Add(this.btnLoadPosition);
            this.groupBox3.Controls.Add(this.btnSavePosition);
            this.groupBox3.Controls.Add(this.btnHome);
            this.groupBox3.Controls.Add(this.lstPositions);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(338, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(280, 216);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "点位管理";
            // 
            // btnDeletePosition
            // 
            this.btnDeletePosition.Enabled = false;
            this.btnDeletePosition.Location = new System.Drawing.Point(195, 180);
            this.btnDeletePosition.Name = "btnDeletePosition";
            this.btnDeletePosition.Size = new System.Drawing.Size(75, 25);
            this.btnDeletePosition.TabIndex = 5;
            this.btnDeletePosition.Text = "删除选中";
            this.btnDeletePosition.UseVisualStyleBackColor = true;
            this.btnDeletePosition.Click += new System.EventHandler(this.btnDeletePosition_Click);
            // 
            // btnLoadPosition
            // 
            this.btnLoadPosition.Enabled = false;
            this.btnLoadPosition.Location = new System.Drawing.Point(104, 180);
            this.btnLoadPosition.Name = "btnLoadPosition";
            this.btnLoadPosition.Size = new System.Drawing.Size(75, 25);
            this.btnLoadPosition.TabIndex = 4;
            this.btnLoadPosition.Text = "移动到";
            this.btnLoadPosition.UseVisualStyleBackColor = true;
            this.btnLoadPosition.Click += new System.EventHandler(this.btnLoadPosition_Click);
            // 
            // btnSavePosition
            // 
            this.btnSavePosition.Enabled = false;
            this.btnSavePosition.Location = new System.Drawing.Point(195, 149);
            this.btnSavePosition.Name = "btnSavePosition";
            this.btnSavePosition.Size = new System.Drawing.Size(75, 25);
            this.btnSavePosition.TabIndex = 3;
            this.btnSavePosition.Text = "保存当前";
            this.btnSavePosition.UseVisualStyleBackColor = true;
            this.btnSavePosition.Click += new System.EventHandler(this.btnSavePosition_Click);
            // 
            // btnHome
            // 
            this.btnHome.Enabled = false;
            this.btnHome.Location = new System.Drawing.Point(104, 149);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(75, 25);
            this.btnHome.TabIndex = 2;
            this.btnHome.Text = "软件回零";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // lstPositions
            // 
            this.lstPositions.FormattingEnabled = true;
            this.lstPositions.ItemHeight = 15;
            this.lstPositions.Location = new System.Drawing.Point(10, 45);
            this.lstPositions.Name = "lstPositions";
            this.lstPositions.Size = new System.Drawing.Size(260, 94);
            this.lstPositions.TabIndex = 1;
            this.lstPositions.SelectedIndexChanged += new System.EventHandler(this.lstPositions_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "已保存点位:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(630, 240);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "电机控制演示 - WinForm版";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        // 控件声明区域（Designer自动生成的字段）
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.ComboBox cbPort;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblDirection;
        private System.Windows.Forms.Button btnToggleDir;
        private System.Windows.Forms.TextBox txtFrequency;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPulseCount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnDeletePosition;
        private System.Windows.Forms.Button btnLoadPosition;
        private System.Windows.Forms.Button btnSavePosition;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.ListBox lstPositions;
        private System.Windows.Forms.Label label5;
    }
}


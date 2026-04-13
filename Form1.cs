using HslCommunication;
using HslCommunication.ModBus;
using MotorControlWinForm.Models;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace MotorControlWinForm
{
    public partial class Form1 : Form
    {
        // ========== ① 核心字段声明 ==========

        /// <summary>
        /// Modbus RTU 通讯实例
        /// 为什么放在类级别？因为需要在多个按钮事件中复用同一个连接
        /// </summary>
        private ModbusRtu _modbus = new ModbusRtu();

        /// <summary>
        /// 本地保存文件路径 - 使用AppDomain.CurrentDomain.BaseDirectory确保路径正确
        /// 注意：WinForm中Application.StartupPath也可以，但BaseDirectory更通用
        /// </summary>
        private readonly string _saveFilePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "SavedPositions.xml");

        /// <summary>
        /// 电机参数对象 - 集中管理所有运行时参数
        /// </summary>
        private MotorParameter _motorParams = new MotorParameter();

        /// <summary>
        /// 保存的点位列表 - 使用BindingList而不是List，因为它支持数据绑定通知
        /// 虽然WinForm的ListBox不强制要求，但用BindingList为后续扩展留余地
        /// </summary>
        private BindingList<PositionRecord> _savedPositions = new BindingList<PositionRecord>();

        // ========== ② 构造函数：初始化 + 事件绑定 ==========

        public Form1()
        {
            InitializeComponent();  //  Designer生成的UI初始化（稍后讲UI设计）

            // 设置默认参数值
            _motorParams.PulseCount = 5000;
            _motorParams.PulseFrequency = 500;

            // 初始化UI控件状态
            InitializeUI();

            // 加载本地保存的点位数据
            LoadDataFromFile();
        }

        /// <summary>
        /// 初始化UI控件的初始状态
        /// 为什么单独抽出来？因为构造函数里代码太多会难以维护
        /// </summary>
        private void InitializeUI()
        {
            // 填充串口下拉框
            cbPort.Items.Clear();
            cbPort.Items.AddRange(SerialPort.GetPortNames());
            if (cbPort.Items.Count > 0)
                cbPort.SelectedIndex = 0;  // 默认选第一个

            // 设置脉冲数输入框
            txtPulseCount.Text = _motorParams.PulseCount.ToString();
            txtFrequency.Text = _motorParams.PulseFrequency.ToString();

            // 设置方向Label初始显示
            UpdateDirectionLabel();

            // 绑定点位列表到ListBox
            lstPositions.DataSource = null;  // 先清空旧绑定，避免重复
            lstPositions.DataSource = _savedPositions;

            // 更新按钮可用状态（根据连接状态）
            UpdateButtonStates();
        }

        // ========== ③ 串口连接相关 ==========

        /// <summary>
        /// 【连接按钮】点击事件
        /// 关键逻辑：异步 + Task.Run 避免UI卡死
        /// </summary>
        private async void btnConnect_Click(object sender, EventArgs e)
        {
            // ① 基础校验
            if (string.IsNullOrEmpty(cbPort.SelectedItem?.ToString()))
            {
                MessageBox.Show("请先选择串口！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ② 设置"忙碌"状态，防止重复点击
            // 为什么需要这个？因为串口打开是耗时操作，用户快速连点会出问题
            SetBusyState(true);

            try
            {
                // ③ 配置Modbus参数（这些参数必须和你的硬件手册一致！）
                _modbus.Station = 1;  // 从站地址，常见为1
                _modbus.IsStringReverse = false;  // 字节序，根据设备文档调整
                _modbus.DataFormat = HslCommunication.Core.DataFormat.ABCD;  // 数据格式
                _modbus.IsClearCacheBeforeRead = false;  // 是否清缓存，一般设为false

                // ④ 初始化串口参数（波特率！最容易出错的地方）
                // ⚠️ 注意：38400是你之前提到的，但务必确认设备手册！
                string selectedPort = cbPort.SelectedItem.ToString();
                _modbus.SerialPortInni(selectedPort, 38400, 8, StopBits.One, Parity.None);

                // ⑤ 异步打开串口（关键：用Task.Run把耗时操作放到线程池）
                OperateResult openResult = await Task.Run(() =>
                {
                    _modbus.Open();  // 同步打开
                    return _modbus.IsOpen()
                        ? OperateResult.CreateSuccessResult()
                        : new OperateResult("串口打开失败，请检查端口是否被占用。");
                });

                // ⑥ 处理结果
                if (openResult.IsSuccess)
                {
                    _motorParams.IsConnected = true;
                    MessageBox.Show("连接成功！", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"连接失败：{openResult.Message}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // ⑦ 全局异常捕获，避免程序崩溃
                MessageBox.Show($"发生异常：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // ⑧ 无论成功失败，都要恢复界面状态
                SetBusyState(false);
                UpdateButtonStates();  // 刷新按钮可用状态
            }
        }

        /// <summary>
        /// 【断开按钮】点击事件
        /// 注意：Close()是同步方法，但耗时很短，可以直接调用
        /// </summary>
        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                _modbus.Close();  // 关闭串口
                _motorParams.IsConnected = false;
                MessageBox.Show("已断开连接", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"断开异常：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateButtonStates();
            }
        }

        // ========== ④ 电机控制相关 ==========

        /// <summary>
        /// 【启动按钮】点击事件
        /// 底层逻辑：先写脉冲数(190)，再写启动指令+方向(83)
        /// </summary>
        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (!CheckConnection()) return;  // 快速校验连接状态

            SetBusyState(true);
            try
            {
                // ① 解析用户输入的脉冲数（加校验避免异常）
                if (!int.TryParse(txtPulseCount.Text, out int pulseCount) || pulseCount <= 0)
                {
                    MessageBox.Show("请输入有效的脉冲数！", "参数错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ② 写入脉冲数到寄存器190（注意：Hsl的Write重载会自动处理类型转换）
                OperateResult writePulseResult = await Task.Run(() =>
                    _modbus.Write("190", pulseCount));

                if (!writePulseResult.IsSuccess)
                {
                    MessageBox.Show($"写入脉冲数失败：{writePulseResult.Message}");
                    return;  // 提前返回，不执行启动
                }

                // ③ 写入启动指令+方向到寄存器83
                OperateResult startResult = await Task.Run(() =>
                    _modbus.Write("83", (short)_motorParams.RunDirection));

                if (startResult.IsSuccess)
                {
                    MessageBox.Show($"启动成功！方向：{(_motorParams.RunDirection == 1 ? "正转" : "反转")}",
                        "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"启动失败：{startResult.Message}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetBusyState(false);
            }
        }

        /// <summary>
        /// 【切换方向按钮】点击事件
        /// 逻辑：1↔2 切换，并更新界面显示
        /// </summary>
        private void btnToggleDir_Click(object sender, EventArgs e)
        {
            // 三元运算符简洁切换：如果是1则变2，否则变1
            _motorParams.RunDirection = _motorParams.RunDirection == 1 ? (ushort)2 : (ushort)1;
            UpdateDirectionLabel();  // 立即更新界面显示
        }

        /// <summary>
        /// 辅助方法：更新方向Label的显示文本
        /// 为什么单独抽出来？因为多个地方需要更新这个显示（初始化、切换、加载配置等）
        /// </summary>
        private void UpdateDirectionLabel()
        {
            lblDirection.Text = _motorParams.RunDirection == 1 ? "正转 →" : "反转 ←";
            lblDirection.ForeColor = _motorParams.RunDirection == 1 ? Color.Green : Color.Red;
        }

        // ========== ⑤ 扩展功能：回零、保存、加载、删除 ==========

        /// <summary>
        /// 【软件回零】点击事件
        /// 寄存器84写入1，触发设备回零流程
        /// </summary>
        private async void btnHome_Click(object sender, EventArgs e)
        {
            if (!CheckConnection()) return;

            SetBusyState(true);
            try
            {
                OperateResult result = await Task.Run(() => _modbus.Write("84", (short)1));

                if (result.IsSuccess)
                {
                    MessageBox.Show("✅ 回零指令已发送！\n请等待电机触发限位开关后自动停止。",
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"❌ 回零失败：{result.Message}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetBusyState(false);
            }
        }

        /// <summary>
        /// 【保存当前位置】点击事件
        /// 流程：读取寄存器85(32位坐标) → 创建记录 → 添加到列表 → 保存XML
        /// </summary>
        private async void btnSavePosition_Click(object sender, EventArgs e)
        {
            if (!CheckConnection()) return;

            SetBusyState(true);
            try
            {
                // ① 读取当前绝对位置（寄存器85，32位有符号整数）
                OperateResult<int> readResult = await Task.Run(() => _modbus.ReadInt32("85"));

                if (!readResult.IsSuccess)
                {
                    MessageBox.Show($"读取位置失败：{readResult.Message}");
                    return;
                }

                // ② 创建新记录
                int currentPos = readResult.Content;
                var newRecord = new PositionRecord
                {
                    Name = $"点位_{DateTime.Now:HHmmss}",  // 默认名称：点位_时分秒
                    PositionValue = currentPos,
                    SaveTime = DateTime.Now
                };

                // ③ 添加到列表（BindingList会自动通知UI刷新）
                _savedPositions.Add(newRecord);

                // ④ 同步保存到本地XML文件
                SaveDataToFile();

                MessageBox.Show($"✅ 已保存：{newRecord.Name}\n位置值：{currentPos}",
                    "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                SetBusyState(false);
            }
        }

        /// <summary>
        /// 【移动到保存位置】点击事件
        /// 核心算法：目标位置 - 当前位置 = 移动距离 → 计算方向+脉冲数 → 执行相对移动
        /// </summary>
        private async void btnLoadPosition_Click(object sender, EventArgs e)
        {
            if (!CheckConnection()) return;
            if (lstPositions.SelectedItem == null)
            {
                MessageBox.Show("请先在列表中选择一个点位！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetBusyState(true);
            try
            {
                // ① 获取选中的点位记录
                var selectedRecord = (PositionRecord)lstPositions.SelectedItem;

                // ② 读取当前实际位置（用于计算差值）
                OperateResult<int> readResult = await Task.Run(() => _modbus.ReadInt32("85"));
                if (!readResult.IsSuccess)
                {
                    MessageBox.Show($"获取当前位置失败：{readResult.Message}");
                    return;
                }

                // ③ 计算移动参数
                int currentPos = readResult.Content;
                int targetPos = selectedRecord.PositionValue;
                int difference = targetPos - currentPos;  // 差值 = 目标 - 当前

                // ④ 边界处理：已经在目标位置
                if (difference == 0)
                {
                    MessageBox.Show("✅ 电机已经在目标位置，无需移动！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // ⑤ 计算方向和脉冲数（关键逻辑！）
                ushort direction = difference > 0 ? (ushort)1 : (ushort)2;  // 正差值→正转(1)，负差值→反转(2)
                int movePulses = Math.Abs(difference);  // 脉冲数取绝对值

                // ⑥ 执行移动：先写脉冲数，再写启动指令
                await Task.Run(() => _modbus.Write("190", movePulses));  // 寄存器190：目标脉冲数
                OperateResult moveResult = await Task.Run(() => _modbus.Write("83", (short)direction));  // 寄存器83：启动

                if (moveResult.IsSuccess)
                {
                    MessageBox.Show($"🚀 正在移动至【{selectedRecord.Name}】\n" +
                        $"目标位置：{targetPos} | 移动距离：{movePulses}脉冲 | 方向：{(direction == 1 ? "正转" : "反转")}",
                        "执行中", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"❌ 移动指令失败：{moveResult.Message}", "错误",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                SetBusyState(false);
            }
        }

        /// <summary>
        /// 【删除选中点位】点击事件
        /// 注意：先确认再删除，避免误操作
        /// </summary>
        private void btnDeletePosition_Click(object sender, EventArgs e)
        {
            if (lstPositions.SelectedItem == null)
            {
                MessageBox.Show("请先选择要删除的点位！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRecord = (PositionRecord)lstPositions.SelectedItem;

            // 二次确认对话框
            var result = MessageBox.Show(
                $"⚠️ 确定要删除点位【{selectedRecord.Name}】吗？\n此操作不可恢复！",
                "确认删除",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _savedPositions.Remove(selectedRecord);  // BindingList会自动刷新UI
                SaveDataToFile();  // 同步更新本地文件
                MessageBox.Show("✅ 已删除", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ========== ⑥ 辅助方法（提高代码复用性）==========

        /// <summary>
        /// 快速校验连接状态 + 提示用户
        /// 为什么需要这个？因为10个按钮里有8个都要先检查连接，抽出来避免重复代码
        /// </summary>
        private bool CheckConnection()
        {
            if (!_motorParams.IsConnected)
            {
                MessageBox.Show("⚠️ 请先连接设备！", "未连接",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 设置界面忙碌状态（禁用按钮 + 显示等待光标）
        /// 目的：防止用户在异步操作期间重复点击导致逻辑混乱
        /// </summary>
        private void SetBusyState(bool isBusy)
        {
            // 批量设置按钮的Enabled属性
            btnConnect.Enabled = !isBusy;
            btnDisconnect.Enabled = !isBusy && _motorParams.IsConnected;
            btnStart.Enabled = !isBusy && _motorParams.IsConnected;
            btnToggleDir.Enabled = !isBusy && _motorParams.IsConnected;
            btnHome.Enabled = !isBusy && _motorParams.IsConnected;
            btnSavePosition.Enabled = !isBusy && _motorParams.IsConnected;
            btnLoadPosition.Enabled = !isBusy && _motorParams.IsConnected && lstPositions.SelectedItem != null;
            btnDeletePosition.Enabled = !isBusy && lstPositions.SelectedItem != null;

            // 改变鼠标光标，给用户视觉反馈
            this.Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;

            // 刷新界面，立即生效
            Application.DoEvents();
        }

        /// <summary>
        /// 根据连接状态和选中项，更新所有按钮的可用状态
        /// 与SetBusyState的区别：这个是"逻辑状态"更新，SetBusyState是"临时忙碌"状态
        /// </summary>
        private void UpdateButtonStates()
        {
            bool isConnected = _motorParams.IsConnected;

            btnConnect.Enabled = !isConnected;
            btnDisconnect.Enabled = isConnected;
            btnStart.Enabled = isConnected;
            btnToggleDir.Enabled = isConnected;
            btnHome.Enabled = isConnected;
            btnSavePosition.Enabled = isConnected;
            btnLoadPosition.Enabled = isConnected && lstPositions.SelectedItem != null;
            btnDeletePosition.Enabled = lstPositions.SelectedItem != null;
        }

        // ========== ⑦ 本地文件读写（XML序列化）==========

        /// <summary>
        /// 保存点位列表到XML文件
        /// 使用XmlSerializer的原因：.NET内置、人类可读、调试方便
        /// </summary>
        private void SaveDataToFile()
        {
            try
            {
                // 使用using确保文件流正确关闭，避免文件被占用
                using (StreamWriter sw = new StreamWriter(_saveFilePath))
                {
                    // 创建序列化器，指定要序列化的类型
                    XmlSerializer serializer = new XmlSerializer(typeof(BindingList<PositionRecord>));

                    // 执行序列化（注意：BindingList可能需要特殊处理，如果报错可改为List<PositionRecord>）
                    serializer.Serialize(sw, new List<PositionRecord>(_savedPositions));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"💾 保存文件失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 从XML文件加载点位列表
        /// </summary>
        private void LoadDataFromFile()
        {
            // 文件不存在说明是首次运行，直接返回
            if (!File.Exists(_saveFilePath)) return;

            try
            {
                using (StreamReader sr = new StreamReader(_saveFilePath))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<PositionRecord>));
                    var loadedList = (List<PositionRecord>)serializer.Deserialize(sr);

                    if (loadedList != null)
                    {
                        // 清空旧数据，添加新数据（保持BindingList引用不变，避免解除绑定）
                        _savedPositions.Clear();
                        foreach (var item in loadedList)
                        {
                            _savedPositions.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 加载失败时静默处理，避免影响程序启动
                // 可以在调试时打开下面这行查看错误
                // MessageBox.Show($"📂 加载文件失败：{ex.Message}");
            }
        }

        // ========== ⑧ 窗体生命周期事件 ==========

        /// <summary>
        /// 窗体关闭时自动断开串口，避免资源泄漏
        /// 重要：串口是系统级资源，不关闭会导致下次无法打开！
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_motorParams.IsConnected)
            {
                try
                {
                    _modbus.Close();
                }
                catch
                {
                    // 关闭时出错也不阻止程序退出
                }
            }
        }

        /// <summary>
        /// ListBox选中项变化时，更新按钮状态
        /// 目的：没选中点位时，"加载"和"删除"按钮应该禁用
        /// </summary>
        private void lstPositions_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        /// <summary>
        /// 脉冲数输入框失去焦点时，同步更新参数对象
        /// 为什么用Leave事件？因为用户输完按Tab或点别处时触发，比TextChanged更合适
        /// </summary>
        private void txtPulseCount_Leave(object sender, EventArgs e)
        {
            if (int.TryParse(txtPulseCount.Text, out int value) && value > 0)
            {
                _motorParams.PulseCount = value;
            }
            else
            {
                // 输入非法时恢复默认值并提示
                txtPulseCount.Text = _motorParams.PulseCount.ToString();
                MessageBox.Show("请输入大于0的整数！", "参数错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 频率输入框同理
        private void txtFrequency_Leave(object sender, EventArgs e)
        {
            if (int.TryParse(txtFrequency.Text, out int value) && value > 0)
            {
                _motorParams.PulseFrequency = value;
            }
            else
            {
                txtFrequency.Text = _motorParams.PulseFrequency.ToString();
            }
        }
    }
}

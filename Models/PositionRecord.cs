using System;
using System.Xml.Serialization;

namespace MotorControlWinForm.Models
{
    /// <summary>
    /// 保存的点位记录 - 用于XML序列化
    /// [XmlRoot] 和 [XmlElement] 是XmlSerializer要求的特性，告诉序列化器如何处理字段
    /// </summary>
    [XmlRoot("PositionRecord")]
    [XmlType("PositionRecord")]
    public class PositionRecord
    {
        private string _name;
        private int _positionValue;
        private DateTime _saveTime;

        [XmlElement("Name")]
        public string Name
        {
            get => _name;
            set => _name = value;
        }

        [XmlElement("PositionValue")]
        public int PositionValue
        {
            get => _positionValue;
            set => _positionValue = value;
        }

        [XmlElement("SaveTime")]
        public DateTime SaveTime
        {
            get => _saveTime;
            set => _saveTime = value;
        }

        // 重写ToString()，方便在ListBox/ComboBox中显示友好的名称
        public override string ToString()
        {
            return $"{Name} (位置:{PositionValue})";
        }
    }
}
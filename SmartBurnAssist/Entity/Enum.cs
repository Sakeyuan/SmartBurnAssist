using System;
using System.ComponentModel;
using System.Reflection;

namespace SmartBurnAssist.Entity
{
    public enum FlashSize
    {
        [Description("4 Mbits")]
        Size4 = 4,

        [Description("8 Mbits")]
        Size8 = 8,

        [Description("16 Mbits")]
        Size16 = 16,

        [Description("32 Mbits")]
        Size32 = 32,

        [Description("64 Mbits")]
        Size64 = 64,

        [Description("128 Mbits")]
        Size128 = 128
    }

    public static class EnumHelper
    {
        public static string GetEnumDescription(Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var attribute = (DescriptionAttribute)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
            return attribute == null ? value.ToString() : attribute.Description;
        }
    }
}

using System;

namespace SmartBurnAssist
{
    public class ProgramFlashLog
    {
        /// <summary>
        /// ID (使用雪花ID)
        /// </summary>
        //public long Id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string BarCode { get; set; }
        /// <summary>
        /// 型号
        /// </summary>
        public string ModelName { get; set; }
        /// <summary>
        /// 质控码
        /// </summary>
        public string QcCode { get; set; }

        /// <summary>
        /// 序列码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 插件版本
        /// </summary>
        public string ChipVersion { get; set; }

        /// <summary>
        /// 匹配的型号
        /// </summary>
        public string SelectedModel { get; set; }

        /// <summary>
        /// 烧录程序类型 CPLD/FPGA
        /// </summary>
        public string ArcType { get; set; }

        /// <summary>
        /// 烧录程序所在目录
        /// </summary>
        public string SelectedPath { get; set; }
        /// <summary>
        /// 烧录文件名称
        /// </summary>
        public string FileName { get; set; }
        /// <summary>
        /// 烧录文件存档路径
        /// </summary>
        public string FileStoragePath { get; set; }
        /// <summary>
        /// 烧录是否成功
        /// </summary>
        public bool Result { get; set; }
        /// <summary>
        /// 烧录错误信息
        /// </summary>
        public string Error { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        public string OpUser { get; set; }
        /// <summary>
        /// 烧录时间
        /// </summary>
        public DateTime StartTime { get; set; }
        public DateTime FinishTime { get; set; }
    }
}

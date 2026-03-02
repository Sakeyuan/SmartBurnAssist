using System;

namespace SmartBurnAssist
{
    public class DownloadLog
    {
        /// <summary>
        /// ID (使用雪花ID) PKey
        /// </summary>
        //public long Id { get; set; }
        /// <summary>
        /// 条码 (建索引)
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
        /// 底层软件使用版本说明文件名称
        /// </summary>
        public string VersionSpecFile { get; set; }

        public string CPLDPath { get; set; }
        public string FPGAPath { get; set; }

        /// <summary>
        /// CPLD下载结果
        /// </summary>
        public int CPLDResult { get; set; }
        
        /// <summary>
        /// FPGA下载结果
        /// </summary>
        public int FPGAResult { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Result { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string Error { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        public string OpUser { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime StartTime { get; set; }
        public DateTime FinishTime { get; set; }
    }
}

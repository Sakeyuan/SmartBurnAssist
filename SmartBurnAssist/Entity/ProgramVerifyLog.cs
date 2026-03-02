using System;

namespace SmartBurnAssist
{
    public class ProgramVerifyLog
    {
        /// <summary>
        /// ID (使用雪花ID)
        /// </summary>
        //public long Id { get; set; }
        /// <summary>
        /// 条码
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
        /// 验证的程序类型 FPGA、（TODO）
        /// </summary>
        public string ArcType { get; set; }

        /// <summary>
        /// 验证程序所在目录
        /// </summary>
        public string SelectedPath { get; set; }
        /// <summary>
        /// 验证文件名称
        /// </summary>
        public string FileName { get; set; }
        /// <summary>
        /// 验证文件存档路径
        /// </summary>
        public string FileStoragePath { get; set; }
        /// <summary>
        /// 验证是否成功
        /// </summary>
        public bool Result { get; set; }
        /// <summary>
        /// 验证错误信息
        /// </summary>
        public string Error { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        public string OpUser { get; set; }
        /// <summary>
        /// 验证时间
        /// </summary>
        public DateTime StartTime { get; set; }
        public DateTime FinishTime { get; set; }
    }
}

using System;
using NPOI.SS.UserModel;
using System.Data;
using System.IO;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.Util;
using System.Reflection;
using System.Collections.Generic;

namespace SmartBurnAssist
{
    public class NPOIExcel
    {
        #region Public Functions

        /// <summary>
        /// 打开Excel文件
        /// </summary>
        /// <param name="fstream"></param>
        /// <param name="extension">Excel格式类型：.xlsx 或 .xls</param>
        /// <returns>IWorkbook 对象</returns>
        public static IWorkbook OpenExcel(FileStream fstream, string extension)
        {
            IWorkbook workbook;
            if (extension == ".xlsx")
            {
                workbook = new XSSFWorkbook(fstream);
            }
            else
            {
                workbook = new HSSFWorkbook(fstream);
            }
            return workbook;
        }

        /// <summary>
        /// 获取Excel sheet 名称列表
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string[] GetWorkbookSheetNames(string fileName)
        {
            string extension = Path.GetExtension(fileName);
            if (extension != ".xls" && extension != ".xlsx") return null;

            using (FileStream fstream = System.IO.File.OpenRead(fileName))
            {
                //判断excel的版本
                IWorkbook workbook;
                if (extension == ".xlsx")
                {
                    workbook = new XSSFWorkbook(fstream);
                }
                else
                {
                    workbook = new HSSFWorkbook(fstream);
                }

                return GetWorkbookSheetNames(workbook);
            }
        }

        /// <summary>
        /// 获取Excel sheet 名称列表
        /// </summary>
        /// <param name="workbook"></param>
        /// <returns></returns>
        public static string[] GetWorkbookSheetNames(IWorkbook workbook)
        {
            string[] sheetNames = new string[workbook.NumberOfSheets];
            for (int i = 0; i < workbook.NumberOfSheets; ++i)
            {
                //获取sheet
                ISheet sheet = workbook.GetSheetAt(i);
                sheetNames[i] = sheet.SheetName;
            }

            return sheetNames;
        }

        /// <summary>
        /// 读取Excel表头，假设第一行为表头
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="sheetName"></param>
        /// <returns></returns>
        public static string[] ReadExcelHeaders(string fileName, string sheetName)
        {
            string extension = Path.GetExtension(fileName);
            if (extension != ".xls" && extension != ".xlsx") return null;

            using (FileStream fstream = System.IO.File.OpenRead(fileName))
            {
                IWorkbook workbook;
                // 判断excel的版本
                if (extension == ".xlsx")
                {
                    workbook = new XSSFWorkbook(fstream);
                }
                else
                {
                    workbook = new HSSFWorkbook(fstream);
                }

                ISheet sheet = workbook.GetSheet(sheetName);
                if (sheet == null) return null;
                return ReadExcelHeaders(sheet);
            }
        }

        /// <summary>
        /// 读取Excel表头，假设第一行为表头
        /// </summary>
        /// <param name="sheet"></param>
        /// <returns></returns>
        public static string[] ReadExcelHeaders(ISheet sheet)
        {
            // 读取第一行获取列名称
            IRow row = sheet.GetRow(0);
            if (row == null) return Array.Empty<string>();
            var headers = GetRowValues(row);
            return headers;
        }

        /// <summary>
        /// 读取excel所有sheet
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static DataSet ReadExcel(string fileName)
        {
            //判断是否是excel文件
            string extension = Path.GetExtension(fileName);
            if (extension != ".xls" && extension != ".xlsx") return null;

            using (FileStream fsRead = System.IO.File.OpenRead(fileName))
            {

                IWorkbook workbook;
                //判断excel的版本
                if (extension == ".xlsx")
                {
                    workbook = new XSSFWorkbook(fsRead);
                }
                else
                {
                    workbook = new HSSFWorkbook(fsRead);
                }

                DataSet ds = new DataSet();
                for (int i = 0; i < workbook.NumberOfSheets; ++i)
                {
                    var dt = ReadExcelToDataTable(workbook.GetSheetAt(i));
                    ds.Tables.Add(dt);
                }
                return ds;
            }
        }

        /// <summary>
        /// 读取excel指定sheet
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="sheetName"></param>
        /// <param name="columns"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">
        /// ArgumentException: 如果工作簿中没有找到具有指定名称的工作表
        /// </exception>
        public static DataTable ReadExcel(string fileName, string sheetName, params string[] columns)
        {
            string extension = Path.GetExtension(fileName);
            if (extension != ".xls" && extension != ".xlsx") return null;

            using (FileStream fstream = System.IO.File.OpenRead(fileName))
            {
                IWorkbook workbook;
                // 判断excel的版本
                if (extension == ".xlsx")
                {
                    workbook = new XSSFWorkbook(fstream);
                }
                else
                {
                    workbook = new HSSFWorkbook(fstream);
                }

                // GetSheet 可能会抛异常，外部调用注意处理
                ISheet sheet = workbook.GetSheet(sheetName);
                return ReadExcel(sheet, columns);
            }
        }

        /// <summary>
        /// 读取excel指定sheet
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="columns"></param>
        /// <returns></returns>
        public static DataTable ReadExcel(ISheet sheet, params string[] columns)
        {
            var dt = ReadExcelToDataTable(sheet, columns);
            return dt;
        }
        #endregion

        #region Private Functions
        private static DataTable ReadExcelToDataTable(ISheet sheet, params string[] columns)
        {
            DataTable dt = new DataTable(sheet.SheetName);

            // 先读取第一行获取列名称
            IRow row = sheet.GetRow(0);
            if (row == null) return dt;
            var headers = new List<string>(GetRowValues(row));
            if (headers.Count == 0) return dt;

            if (columns == null || columns.Length == 0)
            {
                // 添加列名称
                for (int i = 0; i < headers.Count; ++i)
                {
                    var column = headers[i];
                    if (column == string.Empty) column = $"Column{i + 1}";
                    dt.Columns.Add(column, typeof(string));
                }

                //读取每行数据
                for (int i = 1; i <= sheet.LastRowNum; i++)
                {
                    row = sheet.GetRow(i);
                    if (row == null) continue;

                    string[] values = GetRowValues(row, dt.Columns.Count);
                    if (values.Length == dt.Columns.Count)
                    {
                        dt.Rows.Add(values);
                    }
                }
            }
            else
            {
                // 记录列索引
                List<int> columnIds = new List<int>();
                foreach (string column in columns)
                {
                    int index = headers.IndexOf(column);
                    if (index >= 0)
                    {
                        dt.Columns.Add(column, typeof(string));
                        columnIds.Add(index);
                    }
                }

                if (dt.Columns.Count == 0) return dt;

                for (int i = 1; i <= sheet.LastRowNum; i++)
                {
                    row = sheet.GetRow(i);
                    if (row == null) continue;

                    string[] values = new string[dt.Columns.Count];
                    bool emptyRow = true;
                    for (int j = 0; j < values.Length; ++j)
                    {
                        int cellnum = columnIds[j];
                        values[j] = GetRowCellValue(row, cellnum);
                        if (values[j] != string.Empty) emptyRow = false;
                    }
                    if (!emptyRow)
                    {
                        dt.Rows.Add(values);
                    }
                }
            }

            return dt;
        }

        private static string[] GetRowValues(IRow row, int columnCount = -1)
        {
            if (row == null) return Array.Empty<string>();

            if (columnCount <= 0) columnCount = row.Cells.Count;
            if (columnCount == 0) return Array.Empty<string>();

            string[] values = new string[columnCount];
            bool emptyRow = true;
            for (int i = 0; i < columnCount; ++i)
            {
                values[i] = GetRowCellValue(row, i);
                if (values[i] != string.Empty) emptyRow = false;
            }

            if (emptyRow)
            {
                return Array.Empty<string>();
            }
            else
            {
                return values;
            }
        }

        private static string GetRowCellValue(IRow row, int cellnum)
        {
            ICell cell = row.GetCell(cellnum, MissingCellPolicy.CREATE_NULL_AS_BLANK); //一个单元格
            // If this is not part of a merge cell,
            // just get this cell's value like normal.
            if (!cell.IsMergedCell)
            {
                return GetCellValue(cell); //获取单元格的值
            }
            // Otherwise, we need to find the value of this merged cell.
            else
            {
                // Loop through all merge regions in this sheet.
                var sheet = row.Sheet;
                for (int k = 0; k < sheet.NumMergedRegions; ++k)
                {
                    var mergeRegion = sheet.GetMergedRegion(k);
                    // If this merged region contains this cell.
                    if (mergeRegion.FirstRow <= cell.RowIndex && cell.RowIndex <= mergeRegion.LastRow &&
                        mergeRegion.FirstColumn <= cell.ColumnIndex && cell.ColumnIndex <= mergeRegion.LastColumn)
                    {
                        // Find the top-most and left-most cell in this region.
                        var firstRegionCell = sheet.GetRow(mergeRegion.FirstRow).GetCell(mergeRegion.FirstColumn);
                        return GetCellValue(firstRegionCell);
                    }
                }
                return string.Empty;
            }
        }

        private static string GetCellValue(ICell cell)
        {
            if (cell == null)
                return string.Empty;
            switch (cell.CellType)
            {
                case CellType.Blank:  // 空数据类型 这里类型注意一下，不同版本NPOI大小写可能不一样,有的版本是Blank（首字母大写)
                    return string.Empty;
                case CellType.Boolean:  // bool类型
                    return cell.BooleanCellValue.ToString().Trim();
                case CellType.Error:
                    return cell.ErrorCellValue.ToString().Trim();
                case CellType.Numeric:  // 数字类型
                    if (HSSFDateUtil.IsCellDateFormatted(cell))  // 日期类型
                    {
                        return cell.DateCellValue.ToString().Trim();
                    }
                    else  // 其它数字
                    {
                        return cell.NumericCellValue.ToString().Trim();
                    }
                case CellType.String:  // string 类型
                    return cell.StringCellValue.Trim();
                case CellType.Formula:  // 带公式类型
                    try
                    {
                        string formula = cell.ToString();
                        IFormulaEvaluator evaluator;
                        if (cell.Sheet.Workbook is XSSFWorkbook)
                        {
                            evaluator = new XSSFFormulaEvaluator(cell.Sheet.Workbook);
                        }
                        else
                        {
                            evaluator = new HSSFFormulaEvaluator(cell.Sheet.Workbook);
                        }
                        evaluator.EvaluateInCell(cell);
                        return cell.ToString().Trim();
                    }
                    catch
                    {
                        return cell.ToString().Trim();
                    }
                case CellType.Unknown:  // 无法识别类型
                default:  // 默认类型
                    return cell.ToString().Trim();
            }
        }

        /// <summary>
        /// 创建单元格格式
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="align">对齐方式：0靠左，1居中，2靠右</param>
        /// <param name="Ubo">是否有边框</param>
        /// <param name="ffont">字体</param>
        /// <returns></returns>
        private static ICellStyle CellSet(ISheet sheet, int align, bool Ubo, IFont ffont)
        {
            ICellStyle fCellStyle = sheet.Workbook.CreateCellStyle();  // 单元格格式

            if (Ubo)
            {
                fCellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;  // 左边框
                fCellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;  // 右边框
                fCellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;  // 上边框
                fCellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;  // 下边框
            }
            fCellStyle.VerticalAlignment = VerticalAlignment.Center;  // 上下居中
            if (align == 0)
            {
                fCellStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Left; // 靠左
            }
            else if (align == 1)
            {
                fCellStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;  // 左右居中
            }
            else if (align == 2)
            {
                fCellStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Right;  // 靠右
            }
            else
            {
                fCellStyle.Alignment = NPOI.SS.UserModel.HorizontalAlignment.Center;  // 左右居中
            }

            // fCellStyle.WrapText = true;  // 自动换行
            fCellStyle.SetFont(ffont);

            return fCellStyle;
        }

        /// <summary>
        /// 创建单元格字体
        /// </summary>
        /// <param name="sheet"></param>
        /// <param name="bold">字体是否加粗</param>
        /// <param name="fontSize">字体字号</param>
        /// <returns></returns>
        private static IFont CellFontStyleSet(ISheet sheet, bool bold, int fontSize)
        {
            IFont ffont = sheet.Workbook.CreateFont();

            ffont.Color = HSSFColor.Black.Index;  // 颜色
            ffont.IsBold = bold;  // 加粗
            ffont.FontHeightInPoints = fontSize;  // 字号
            ffont.FontName = "宋体";  // 字体

            return ffont;
        }

        public static void DataTableToExcel(DataTable dt, string fileName)
        {
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet(dt.TableName);

            // 设置表格列宽
            for (int columnIndex = 0; columnIndex < dt.Columns.Count; columnIndex++)
            {
                sheet.SetColumnWidth(columnIndex, 20 * 256);
            }
            ICellStyle cellStyle = CellSet(sheet, 0, true, CellFontStyleSet(sheet, false, 11));

            // 标题
            IRow row = sheet.CreateRow(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                ICell cell = row.CreateCell(i);
                cell.CellStyle = cellStyle;
                cell.SetCellValue(dt.Columns[i].Caption);
            }
            // 启用表头筛选
            //sheet.SetAutoFilter(new CellRangeAddress(0, 0, 0, row.LastCellNum - 1));

            // 内容
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                row = sheet.CreateRow(i + 1);

                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    ICell cell = row.CreateCell(j);
                    cell.CellStyle = cellStyle;
                    cell.SetCellValue(dt.Rows[i][j].ToString());
                }
            }
            using (FileStream fs = File.Open(fileName, FileMode.Create))
            {
                workbook.Write(fs);
            }
        }

        public static void SaveDataTableToExcel(DataTable dataTable, string filePath)
        {
            IWorkbook workbook = new XSSFWorkbook(); // 创建 .xlsx 文件
            ISheet sheet = workbook.CreateSheet("Sheet1");

            // 写入表头
            IRow headerRow = sheet.CreateRow(0);
            for (int i = 0; i < dataTable.Columns.Count; i++)
            {
                headerRow.CreateCell(i).SetCellValue(dataTable.Columns[i].ColumnName);
            }

            // 写入数据行
            for (int rowIndex = 0; rowIndex < dataTable.Rows.Count; rowIndex++)
            {
                IRow row = sheet.CreateRow(rowIndex + 1);
                for (int colIndex = 0; colIndex < dataTable.Columns.Count; colIndex++)
                {
                    row.CreateCell(colIndex).SetCellValue(dataTable.Rows[rowIndex][colIndex].ToString());
                }
            }

            // 保存文件
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }
        }

        #endregion
    }
}

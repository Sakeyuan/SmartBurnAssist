using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CommonLibrary
{
    public static class CustomDataTableExtensions
    {
        public static void ForEach(this DataTable table, Action<DataRow> action)
        {
            foreach (DataRow row in table.Rows)
            {
                action(row);
            }
        }

        public static int Count(this DataTable table)
        {
            return table.Rows.Count;
        }

        public static int Count(this DataTable table, Func<DataRow, bool> predicate)
        {
            //return table.AsEnumerable().Count(predicate);
            int count = 0;
            table.ForEach(row => { if (predicate(row)) ++count; });
            return count;
        }

        #region FindIndex
        /// <summary>
        /// 查找与 match 定义的条件相匹配的第一个元素，返回该元素的从零开始的索引。
        /// </summary>
        /// <param name="table"></param>
        /// <param name="match"></param>
        /// <returns>
        /// 如果打到与 match 条件相匹配的一个元素，则返回该元素的从零开始的索引，否则返回-1。
        /// </returns>
        public static int FindIndex(this DataTable table, Predicate<DataRow> match)
        {
            return table.DoFindIndex(0, table.Rows.Count, match);
        }

        /// <summary>
        /// 查找从 startIndex 开始与 match 定义的条件相匹配的第一个元素，返回该元素的从零开始的索引。
        /// </summary>
        /// <param name="table"></param>
        /// <param name="startIndex"></param>
        /// <param name="match"></param>
        /// <returns>
        /// 如果打到与 match 条件相匹配的一个元素，则返回该元素的从零开始的索引，否则返回-1。
        /// </returns>
        public static int FindIndex(this DataTable table, int startIndex, Predicate<DataRow> match)
        {
            return table.DoFindIndex(startIndex, table.Rows.Count, match);
        }

        /// <summary>
        /// 查找从 startIndex 开始的 count 个元素中与 match 定义的条件相匹配的第一个元素，返回该元素的从零开始的索引。
        /// </summary>
        /// <param name="table"></param>
        /// <param name="startIndex"></param>
        /// <param name="count"></param>
        /// <param name="match"></param>
        /// <returns>
        /// 如果打到与 match 条件相匹配的一个元素，则返回该元素的从零开始的索引，否则返回-1。
        /// </returns>
        public static int FindIndex(this DataTable table, int startIndex, int count, Predicate<DataRow> match)
        {
            return table.DoFindIndex(startIndex, startIndex + count, match);
        }

        private static int DoFindIndex(this DataTable table, int start, int end, Predicate<DataRow> match)
        {
            for (int i = start; i < end; ++i)
            {
                if (match(table.Rows[i])) return i;
            }

            return -1;
        }
        #endregion FindIndex
    }

    public static class CustomDataRowCollectionExtensions
    {
        /// <summary>
        /// 查找与条件 match 相匹配的第一个元素
        /// </summary>
        /// <param name="rows"></param>
        /// <param name="match"></param>
        /// <returns>
        /// 返回与条件 match 相匹配的第一个 DataRow 元素，如果没有找到匹配的元素，则返回 null
        /// </returns>
        public static DataRow Find(this DataRowCollection rows, Predicate<DataRow> match)
        {
            foreach (DataRow row in rows)
            {
                if (match(row)) return row;
            }

            return null;
        }
    }
}

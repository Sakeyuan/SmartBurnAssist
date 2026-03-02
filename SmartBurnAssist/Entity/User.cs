using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBurnAssist
{
    public class User
    {
        /// <summary>
        /// 工号
        /// </summary>
        //public string EmpId { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        public string Department { get; set; }
        /// <summary>
        /// 班组
        /// </summary>
        public string Team { get; set; }
        /// <summary>
        /// 系统用户权限
        /// </summary>
        public int SystemRole { get; set; }
        /// <summary>
        /// 管理员用户权限
        /// </summary>
        public int AdminRole { get; set; }
        /// <summary>
        /// 是否禁用
        /// </summary>
        public bool Disabled { get; set; } 
        /// <summary>
        /// 是否删除
        /// </summary>
        //public bool DelFlag { get; set; }

        public string CreateUser { get; set; }

        public DateTime CreateTime { get; set; }

        public DateTime UpdateTime { get; set; }

    }
}

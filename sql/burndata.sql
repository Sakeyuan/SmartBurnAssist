
-- ----------------------------
-- Table structure for SnowFlakeIdTime
-- ----------------------------
DROP TABLE IF EXISTS `SnowFlakeIdTime`;
CREATE TABLE `SnowFlakeIdTime` (
  `Id` int(11) NOT NULL DEFAULT 0,
  `LastTime` datetime(3) NOT NULL COMMENT '上一次生成ID的时间',
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

-- ----------------------------
-- Records of SnowFlakeIdTime
-- ----------------------------
INSERT INTO `SnowFlakeIdTime` VALUES (1, current_timestamp);


-- ----------------------------
-- Table structure for DownloadLog
-- ----------------------------
DROP TABLE IF EXISTS `DownloadLog`;
CREATE TABLE `DownloadLog` (
  `BarCode` varchar(128) NOT NULL COMMENT '条码',
  `ModelName` varchar(64) DEFAULT NULL COMMENT '型号',
  `QcCode` varchar(16) DEFAULT NULL COMMENT '质控码',
  `Code` varchar(32) DEFAULT NULL COMMENT '序列码',
  `ChipVersion` varchar(16) DEFAULT NULL COMMENT '插件版本',
  `SelectedModel` varchar(128) DEFAULT NULL COMMENT '匹配的型号',
  `VersionSpecFile` varchar(255) DEFAULT NULL COMMENT '底层软件使用版本说明文件名称',
  `CPLDPath` varchar(255) DEFAULT '' COMMENT 'CPLD路径',
  `FPGAPath` varchar(255) DEFAULT '' COMMENT 'FPGA路径',
  `CPLDResult` int(11) DEFAULT 0 COMMENT 'CPLD下载结果码',
  `FPGAResult` int(11) DEFAULT 0 COMMENT 'FPGA下载结果码',
  `Result` tinyint(1) DEFAULT 0 COMMENT '结果',
  `Error` varchar(1024) DEFAULT '' COMMENT '错误信息',
  `OpUser` varchar(40) DEFAULT NULL COMMENT '操作员',
  `StartTime` datetime NOT NULL,
  `FinishTime` datetime DEFAULT NULL,
  KEY `idx_downloadlog_barcode` (`BarCode`) USING BTREE,
  KEY `idx_downloadlog_starttime` (`StartTime`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

-- ----------------------------
-- Table structure for ProgramFlashLog
-- ----------------------------
DROP TABLE IF EXISTS `ProgramFlashLog`;
CREATE TABLE `ProgramFlashLog` (
  `BarCode` varchar(128) NOT NULL COMMENT '条码',
  `ModelName` varchar(64) DEFAULT '' COMMENT '型号',
  `QcCode` varchar(16) DEFAULT '' COMMENT '质控码',
  `Code` varchar(32) DEFAULT NULL COMMENT '序列码',
  `ChipVersion` varchar(16) DEFAULT '' COMMENT '插件版本',
  `SelectedModel` varchar(128) DEFAULT '' COMMENT '匹配的型号',
  `ArcType` varchar(16) DEFAULT '' COMMENT '烧录程序类型 CPLD/FPGA',
  `SelectedPath` varchar(255) DEFAULT '' COMMENT '烧录程序所在目录',
  `FileName` varchar(255) DEFAULT '' COMMENT '烧录文件名称',
  `FileStoragePath` varchar(255) DEFAULT '' COMMENT '烧录文件存档路径',
  `Result` tinyint(1) DEFAULT 0 COMMENT '结果',
  `Error` varchar(1024) DEFAULT '' COMMENT '错误信息',
  `OpUser` varchar(40) DEFAULT '' COMMENT '操作员',
  `StartTime` datetime NOT NULL,
  `FinishTime` datetime DEFAULT NULL,
  KEY `idx_programflashlog_barcode` (`BarCode`) USING BTREE,
  KEY `idx_programflashlog_starttime` (`StartTime`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;


-- ----------------------------
-- Table structure for ProgramVerifyLog
-- ----------------------------
DROP TABLE IF EXISTS `ProgramVerifyLog`;
CREATE TABLE `ProgramVerifyLog` (
  `BarCode` varchar(128) NOT NULL COMMENT '条码',
  `ModelName` varchar(64) DEFAULT '' COMMENT '型号',
  `QcCode` varchar(16) DEFAULT '' COMMENT '质控码',
  `Code` varchar(32) DEFAULT NULL COMMENT '序列码',
  `ChipVersion` varchar(16) DEFAULT '' COMMENT '插件版本',
  `SelectedModel` varchar(128) DEFAULT '' COMMENT '匹配的型号',
  `ArcType` varchar(16) DEFAULT '' COMMENT '验证程序类型 CPLD/FPGA',
  `SelectedPath` varchar(255) DEFAULT '' COMMENT '验证程序所在目录',
  `FileName` varchar(255) DEFAULT '' COMMENT '验证文件名称',
  `FileStoragePath` varchar(255) DEFAULT '' COMMENT '验证文件存档路径',
  `Result` tinyint(1) DEFAULT 0 COMMENT '结果',
  `Error` varchar(1024) DEFAULT '' COMMENT '错误信息',
  `OpUser` varchar(40) DEFAULT '' COMMENT '操作员',
  `StartTime` datetime NOT NULL,
  `FinishTime` datetime DEFAULT NULL,
  KEY `idx_programflashlog_barcode` (`BarCode`) USING BTREE,
  KEY `idx_programflashlog_starttime` (`StartTime`) USING BTREE
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;


-- ----------------------------
-- Table structure for User
-- ----------------------------
DROP TABLE IF EXISTS `User`;
CREATE TABLE `User` (
  `Name` varchar(40) NOT NULL COMMENT '用户名',
  `Password` varchar(64) DEFAULT NULL COMMENT '密码',
  `Department` varchar(64) DEFAULT '' COMMENT '部门',
  `Team` varchar(40) DEFAULT '' COMMENT '班组',
  `SystemRole` int(11) DEFAULT 0 COMMENT '系统用户标识',
  `AdminRole` int(11) DEFAULT 0 COMMENT '管理员标识',
  `Disabled` tinyint(1) DEFAULT 0 COMMENT '是否禁用',
  `CreateUser` varchar(40) DEFAULT '' COMMENT '创建者',
  `CreateTime` datetime DEFAULT current_timestamp(),
  `UpdateTime` datetime DEFAULT NULL,
  PRIMARY KEY (`Name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;

-- ----------------------------
-- Add default admin User, password is new user default password
-- ----------------------------
INSERT INTO `User` (Name, Password, SystemRole, AdminRole, Disabled, CreateTime, UpdateTime) VALUES ('admin', '96e79218965eb72c92a549dd5a330112', 1, 1, 0, CURRENT_TIMESTAMP(), CURRENT_TIMESTAMP());


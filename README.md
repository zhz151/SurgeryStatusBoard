# 手术状态看板系统

## 项目概述
这是一个用于医院手术室的状态看板系统，包含前台家属查看页面和后台数据管理页面。

## 功能特点
- 实时显示手术状态：待手术、手术中、手术完成
- 自动刷新：数据每5秒更新，页面每10秒切换
- 数据持久化：使用SQL Server数据库存储数据
- 后台管理：完整的病人信息录入和状态更新功能

## 运行步骤
1. 安装依赖：确保已安装.NET 7.0 SDK
2. 数据库迁移：
   - 运行 run-migrations.bat
3. 启动项目：
   - dotnet run
   - 或使用Visual Studio 2022打开

## 访问地址
- 前台看板：https://localhost:5001/
- 后台管理：https://localhost:5001/admin

## 技术栈
- ASP.NET Core 8.0
- Blazor Server
- Entity Framework Core
- SQL Server
- Bootstrap 5
- Font Awesome

## 项目结构
- Models/：数据模型
- Data/：数据库上下文
- Services/：业务逻辑服务
- Pages/：页面组件
- wwwroot/：静态资源

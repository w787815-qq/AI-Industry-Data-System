# AI 行业数据融合应用系统

这是一个包含 C# 后端代码和 HTML/JavaScript 前端页面的项目，实现了数据治理与合规、权限与安全管理、服务接口管理、模型部署与调度、模型注册与版本管理、可视化与决策支持等功能。

## 文件结构
- **Backend/**: 包含 C# 文件，分为 UI 层、业务逻辑层 (BL) 和模型层 (Model)。
  - `DataGovernanceandComplianceUi.cs`: 数据治理与合规 UI 层。
  - `DataGovernanceandComplianceBl.cs`: 数据治理与合规业务逻辑。
  - `DataGovernanceandComplianceModel.cs`: 数据治理与合规数据模型和数据库操作。
  - `AccessControlandSecurityManagementUi.cs`: 权限与安全管理 UI 层。
  - `AccessControlandSecurityManagementBl.cs`: 权限与安全管理业务逻辑。
  - `AccessControlandSecurityManagementModel.cs`: 权限与安全管理数据模型。
  - `APIandServiceManagementModel.cs`: 服务接口管理模型（部分代码，截断）。
- **Frontend/**: 包含 HTML 和内嵌 JavaScript 的前端页面。
  - `DataGovernanceandCompliance.html`: 数据治理与合规页面。
  - `ModelDeploymentandScheduling.html`: 模型部署与调度页面。
  - `APIandServiceManagement.html`: 服务接口管理页面。
  - `VisualizationandDecisionSupport.html`: 可视化与决策支持页面。
  - `ModelRegistrationandVersionManagement.html`: 模型注册与版本管理页面。

## 注意事项
- **C# 文件**：包含语法错误（如 `pulic` 应为 `public`）和截断代码（如 `APIandServiceManagementModel.cs` 不完整）。使用前需修正。
- **HTML 文件**：依赖外部资源（如 Bootstrap、jQuery）。运行前需确保 `/css/` 和 `/js/` 路径正确。
- **数据库依赖**：C# 代码引用 `DatabaseHelper` 和 SQL 操作，需配置数据库连接。

## 运行要求
- **后端**：.NET Framework 或 .NET Core，安装 Microsoft.EntityFrameworkCore、System.Data.SqlClient 等依赖。
- **前端**：浏览器环境，需提供 Bootstrap 和 jQuery 文件。

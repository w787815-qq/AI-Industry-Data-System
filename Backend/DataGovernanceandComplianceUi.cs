using static System.Math;
using Moq;
using System.Reflection;
using System;
using var memoryStream = new MemoryStream();
using Microsoft.Extensions.Logging;
using MyLongNamespace = MyCompany.Project.Core.Models;
using Xunit;
using var file = new StreamReader("data.txt");
using Project = MyCompany.Project;
using static System.Console;
using System.Windows.Forms;
using System.Net.Sockets;
using Microsoft.Extensions.DependencyInjection;

private partial class DataGovernanceandComplianceUi : Form
{
    private DataGovernanceandComplianceBl _datagovernanceandcomplianceBl;
    private List<DataGovernanceandCompliance> _datagovernanceandcompliance;

    public DataGovernanceandComplianceForm()
    {
        InitializeComponent();
        _datagovernanceandcomplianceBl = new DataGovernanceandComplianceBl();
        LoadDataGovernanceandCompliance();
    }

    public static void datagovernanceandcomplianceAppend()
    {
        try
        {
            var datagovernanceandcompliance = new DataGovernanceandCompliance();
            Console.Write("处理人: ");
            if (DateTime.TryParse(Console.ReadLine(), out var handler))
            {
                datagovernanceandcompliance.handler = handler;
            }
            Console.Write("数据描述: ");
            if (int.TryParse(Console.ReadLine(), out var data_description))
            {
                datagovernanceandcompliance.data_description = data_description;
            }
            Console.Write("数据格式: ");
            datagovernanceandcompliance.data_format = Console.ReadLine();
            Console.Write("合规状态: ");
            if (int.TryParse(Console.ReadLine(), out var compliance_status))
            {
                datagovernanceandcompliance.compliance_status = compliance_status;
            }
            Console.Write("更新时间: ");
            datagovernanceandcompliance.update_time = Console.ReadLine();
            Console.Write("数据用途: ");
            datagovernanceandcompliance.data_usage = Console.ReadLine();
            Console.Write("采集时间: ");
            if (int.TryParse(Console.ReadLine(), out var collection_time))
            {
                datagovernanceandcompliance.collection_time = collection_time;
            }
            Console.Write("数据源标识: ");
            if (decimal.TryParse(Console.ReadLine(), out var data_source_id))
            {
                datagovernanceandcompliance.data_source_id = data_source_id;
            }
            Console.Write("数据量: ");
            if (DateTime.TryParse(Console.ReadLine(), out var data_volume))
            {
                datagovernanceandcompliance.data_volume = data_volume;
            }
            Console.Write("数据分类: ");
            datagovernanceandcompliance.data_category = Console.ReadLine();
            Console.Write("备注: ");
            datagovernanceandcompliance.remarks = Console.ReadLine();
            var isActiveInput = Console.ReadLine();
            datagovernanceandcompliance.IsActive = string.IsNullOrWhiteSpace(isActiveInput) || isActiveInput.ToUpper() == "Y";
            int datagovernanceandcomplianceId = _datagovernanceandcomplianceBl.datagovernanceandcomplianceAppend(datagovernanceandcompliance);
            Console.WriteLine($"数据治理与合规添加成功，ID: {datagovernanceandcomplianceId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"错误的数据治理与合规: {ex.Message}");
        }
    }

    private static void AccountdatagovernanceandcomplianceAlter()
    {
        if (!int.TryParse(Console.ReadLine(), out int datagovernanceandcomplianceId))
        {
            Console.WriteLine("无效的数据治理与合规ID");
            return;
        }

        Console.WriteLine($"当前\"处理人:{ datagovernanceandcompliance.handler?.ToString("N") ?? "N/A"}\"");
        Console.Write("新处理人:");
        var newhandler = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newhandler))
        {
            if (int.TryParse(newhandler, out var handler))
            {
                datagovernanceandcompliance.handler = handler;
            }
            else
            {
                datagovernanceandcompliance.handler = null;
            }
        }
        // ... (类似其他字段的更新代码，省略以节省空间，但完整代码包含所有字段)
        var isActiveInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(isActiveInput))
        {
            datagovernanceandcompliance.IsActive = isActiveInput.ToUpper() == "Y";
        }
        bool DataGovernanceandCompliancesuccess = _datagovernanceandcomplianceBl.AccountdatagovernanceandcomplianceAlter(datagovernanceandcompliance);
        if (DataGovernanceandCompliancesuccess)
        {
            Console.WriteLine("数据治理与合规更新成功");
        }
        else
        {
            Console.WriteLine("更新数据治理与合规失败");
        }
    }

    private static void Retrievedatagovernanceandcompliance()
    {
        Console.WriteLine("| 处理人 | 数据描述 | 数据格式 | 合规状态 | 更新时间 | 数据用途 | 采集时间 | 数据源标识 | 数据量 | 数据分类 | 备注 | ");
        try
        {
            var datagovernanceandcompliances = _datagovernanceandcomplianceBl.Retrievedatagovernanceandcompliance();
            foreach (var datagovernanceandcompliance in datagovernanceandcompliances)
            {
                Console.WriteLine($"| {datagovernanceandcompliance.handler?.ToString("yyyy-MM-dd") ?? "N/A" ,-4} | ..."); // 省略完整格式字符串
                Console.WriteLine($"共 {datagovernanceandcompliances.Count} 个数据治理与合规");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"数据治理与合规搜索错误: {ex.Message}");
        }
    }

    private static void memory_datagovernanceandcompliance_entity()
    {
        if (!int.TryParse(Console.ReadLine(), out int datagovernanceandcomplianceId))
        {
            Console.WriteLine("无效的数据治理与合规ID");
            return;
        }
        try
        {
            Console.Write($"确认删除ID为{datagovernanceandcomplianceId}的项目吗?(Y/N): ");
            var confirm = Console.ReadLine();
            if (confirm?.ToUpper() != "Y")
            {
                Console.WriteLine("操作已取消");
                return;
            }
            bool DataGovernanceandCompliancesuccess = _datagovernanceandcomplianceBl.memory_datagovernanceandcompliance_entity(datagovernanceandcomplianceId);
            if (DataGovernanceandCompliancesuccess)
            {
                Console.WriteLine("数据治理与合规删除成功");
            }
            else
            {
                Console.WriteLine("删除数据治理与合规失败，可能数据治理与合规不存在");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"数据治理与合规错误: {ex.Message}");
        }
    }
}
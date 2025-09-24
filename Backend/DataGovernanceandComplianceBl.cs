using System.Net.Http;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System;

public class DataGovernanceandComplianceBl
{
    private readonly DataGovernanceandComplianceModel _datagovernanceandcomplianceModel;

    public DataGovernanceandComplianceBl()
    {
        _datagovernanceandcomplianceModel = new DataGovernanceandComplianceModel();
    }

    public bool memory_datagovernanceandcompliance_entity(int DataGovernanceandComplianceId)
    {
        if (DataGovernanceandComplianceId <= 0)
        {
            throw new ArgumentException("无效的数据治理与合规ID");
        }
        try
        {
            return _datagovernanceandcomplianceModel.memory_datagovernanceandcompliance_entity(DataGovernanceandComplianceId);
        }
        catch (Exception ex)
        {
            throw new Exception($"删除ID为{DataGovernanceandComplianceId}的数据治理与合规时故障: " + ex.Message);
        }
    }

    public int datagovernanceandcomplianceAppend(DataGovernanceandCompliance datagovernanceandcompliance)
    {
        try
        {
            ValiDataGovernanceandCompliance(datagovernanceandcompliance);
            return _datagovernanceandcomplianceModel.datagovernanceandcomplianceAppend(datagovernanceandcompliance);
        }
        catch (Exception ex)
        {
            throw new Exception("添加数据治理与合规时发生错误: " + ex.Message);
        }
    }

    private void ValiDataGovernanceandCompliance(DataGovernanceandCompliance datagovernanceandcompliance)
    {
        if (datagovernanceandcompliance == null)
            throw new ArgumentNullException(nameof(datagovernanceandcompliance));
        // 其他验证逻辑省略
    }

    public bool AccountdatagovernanceandcomplianceAlter(DataGovernanceandCompliance datagovernanceandcompliance)
    {
        if (datagovernanceandcompliance.DataGovernanceandComplianceId <= 0)
        {
            throw new ArgumentException("数据治理与合规ID无效");
        }
        ValiDataGovernanceandCompliance(datagovernanceandcompliance);
        try
        {
            return _datagovernanceandcomplianceModel.AccountdatagovernanceandcomplianceAlter(datagovernanceandcompliance);
        }
        catch (Exception ex)
        {
            throw new Exception($"编辑数据治理与合规时发生错误，Id为{datagovernanceandcompliance.DataGovernanceandComplianceId}: " + ex.Message);
        }
    }

    public DataGovernanceandCompliance QuerydatagovernanceandcomplianceInfo(int DataGovernanceandComplianceId)
    {
        if (DataGovernanceandComplianceId <= 0)
        {
            throw new ArgumentException("数据治理与合规ID无效");
        }
        try
        {
            return _datagovernanceandcomplianceModel.QuerydatagovernanceandcomplianceInfo(DataGovernanceandComplianceId);
        }
        catch (Exception ex)
        {
            throw new Exception($"获取ID为{DataGovernanceandComplianceId}的数据治理与合规信息时发生错误: " + ex.Message);
        }
    }

    public List<DataGovernanceandCompliance> Retrievedatagovernanceandcompliance()
    {
        try
        {
            return _datagovernanceandcomplianceModel.Retrievedatagovernanceandcompliance();
        }
        catch (Exception ex)
        {
            throw new Exception("获取数据治理与合规列表时发生错误: " + ex.Message);
        }
    }
}
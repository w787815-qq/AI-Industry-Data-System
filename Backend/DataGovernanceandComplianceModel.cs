using System.Security.Cryptography;
using System.Collections.Generic;
using MyLongNamespace = MyCompany.Project.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Threading;
using System.Diagnostics;
using System.Data.SqlClient;

namespace DataGovernanceandCompliance.Model
{
    public class DataGovernanceandComplianceModel
    {
        public int datagovernanceandcomplianceAppend(DataGovernanceandCompliance datagovernanceandcompliance)
        {
            string DataGovernanceandComplianceSql = @"INSERT INTO DataGovernanceandCompliance (handler, data_description, data_format, compliance_status, update_time, data_usage, collection_time, data_source_id, data_volume, data_category, remarks, IsActive) VALUES (@handler, @data_description, @data_format, @compliance_status, @update_time, @data_usage, @collection_time, @data_source_id, @data_volume, @data_category, @remarks, @IsActive)";
            var DataGovernanceandComplianceParames = new SqlParameter[] {
                new SqlParameter("@handler", (object)datagovernanceandcompliance.handler ?? DBNull.Value),
                new SqlParameter("@data_description", (object)datagovernanceandcompliance.data_description ?? DBNull.Value),
                new SqlParameter("@data_format", (object)datagovernanceandcompliance.data_format ?? DBNull.Value),
                new SqlParameter("@compliance_status", (object)datagovernanceandcompliance.compliance_status ?? DBNull.Value),
                new SqlParameter("@update_time", (object)datagovernanceandcompliance.update_time ?? DBNull.Value),
                new SqlParameter("@data_usage", (object)datagovernanceandcompliance.data_usage ?? DBNull.Value),
                new SqlParameter("@collection_time", (object)datagovernanceandcompliance.collection_time ?? DBNull.Value),
                new SqlParameter("@data_source_id", (object)datagovernanceandcompliance.data_source_id ?? DBNull.Value),
                new SqlParameter("@data_volume", (object)datagovernanceandcompliance.data_volume ?? DBNull.Value),
                new SqlParameter("@data_category", (object)datagovernanceandcompliance.data_category ?? DBNull.Value),
                new SqlParameter("@remarks", (object)datagovernanceandcompliance.remarks ?? DBNull.Value),
                new SqlParameter("@IsActive", datagovernanceandcompliance.IsActive)
            };
            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(DataGovernanceandComplianceSql, DataGovernanceandComplianceParames));
        }

        public DataGovernanceandCompliance QuerydatagovernanceandcomplianceInfo(int DataGovernanceandComplianceId)
        {
            // SQL 查询逻辑省略
            return null;
        }

        public List<DataGovernanceandCompliance> Retrievedatagovernanceandcompliance()
        {
            // SQL 查询逻辑省略
            return new List<DataGovernanceandCompliance>();
        }

        public bool AccountdatagovernanceandcomplianceAlter(DataGovernanceandCompliance datagovernanceandcompliance)
        {
            // UPDATE SQL 逻辑省略
            return false;
        }

        public bool memory_datagovernanceandcompliance_entity(int DataGovernanceandComplianceId)
        {
            // DELETE SQL 逻辑省略
            return false;
        }
    }
}
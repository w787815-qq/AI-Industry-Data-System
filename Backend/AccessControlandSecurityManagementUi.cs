using System.Threading;
using static System.Math;
using Microsoft.EntityFrameworkCore;
using System.IO.Ports;
using System.Globalization;
using System.Security.Cryptography;
using System.Data;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Xml;
using System.Collections.Generic;

public partial class AccessControlandSecurityManagementUi : Form
{
    AccessControlandSecurityManagementBl _accesscontrolandsecuritymanagementBl;
    protected List<AccessControlandSecurityManagement> _accesscontrolandsecuritymanagement;

    public AccessControlandSecurityManagementUi()
    {
        InitializeComponent();
        _accesscontrolandsecuritymanagementBl = new AccessControlandSecurityManagementBl();
        LoadAccessControlandSecurityManagement();
    }

    public void AccountaccesscontrolandsecuritymanagementAlter()
    {
        // 更新逻辑省略
    }

    private void memory_accesscontrolandsecuritymanagement_entity()
    {
        // 删除逻辑省略
    }

    private void Retrieveaccesscontrolandsecuritymanagement()
    {
        // 检索逻辑省略
    }

    public void accesscontrolandsecuritymanagementAppend()
    {
        // 添加逻辑省略
    }
}
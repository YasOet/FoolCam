using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class PermissionHandler
{
    public static async Task<bool> ReqStorageReadPermissionAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.StorageRead>();
        }
        return status == PermissionStatus.Granted;
    }
    public static async Task<bool> ReqStorageWritePermissionAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.StorageWrite>();
        }
        return status == PermissionStatus.Granted;
    }

    public static async Task<bool> CheckPermission()
    {
        var status = await ReqStorageReadPermissionAsync();
        status = await ReqStorageWritePermissionAsync();

        return true;
    }
}

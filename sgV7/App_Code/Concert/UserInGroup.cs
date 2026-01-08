using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for UserInGroup
/// </summary>
public class UserInGroup
{
    public int Id { get; set; }
    public string NationCode { get; set; }
    public int UserGroupId { get; set; }

    public bool IsActive { get; set; }


}
using System.ComponentModel.DataAnnotations;

namespace App.DTO.Identity;

public class LogoutInfo
{
    public string RefreshToken {get;set;} = default!;
}
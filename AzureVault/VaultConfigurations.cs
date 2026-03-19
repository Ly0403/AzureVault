using System.ComponentModel.DataAnnotations;

internal sealed record VaultConfigurations
{
    public string Test { get; set; } = string.Empty;
    [Required]
    public string TestRequired { get; set; } = string.Empty;
};

using System.ComponentModel.DataAnnotations;

namespace CargoTrack.Entity.Entities.Enums
{
    public enum CargoDirection
    {
        [Display(Name = "Tümü")] All = 0,
        [Display(Name = "Giden")] Outgoing = 1,
        [Display(Name = "Gelen")] Incoming = 2
    }
}

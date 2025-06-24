using System.ComponentModel.DataAnnotations;

namespace SestWeb.Domain.Entities.PoçoWeb.File
{
    public enum FileType
    {
        [Display(Name = "sesttr.project")]
        SestTR_Project = 0,

        [Display(Name = "sesttr.monitoring")]
        SestTR_Monitoring = 1,

        [Display(Name = "sesttr.retroanalysis")]
        SestTR_Retroanalysis = 2
    }
}

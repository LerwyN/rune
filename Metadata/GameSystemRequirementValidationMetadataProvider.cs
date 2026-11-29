using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using RUNE.Models.Entities;

namespace RUNE.Metadata;

public sealed class GameSystemRequirementValidationMetadataProvider : IValidationMetadataProvider
{
    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        if (context.Key.ContainerType == typeof(GameSystemRequirement)
            && context.Key.Name == nameof(GameSystemRequirement.Game))
        {
            context.ValidationMetadata.PropertyValidationFilter = new ValidateNeverAttribute();
        }
    }
}




namespace CleanArchConsoleApp.Application.FeatureName.Queries.GetPageOfMyEntities.Models
{
    using NetActive.CleanArchitecture.Application.Interfaces;

    public class FeatureNameListModel : IModel<KeyType>
    {
        public KeyType Id { get; set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public required string Name { get; set; }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    }
}
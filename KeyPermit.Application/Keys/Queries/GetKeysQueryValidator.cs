using FluentValidation;

namespace KeyPermit.Application.Keys.Queries;

public sealed class GetKeysQueryValidator : AbstractValidator<GetKeysQuery>
{
    public GetKeysQueryValidator()
    {
        RuleFor(q => q.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(q => q.PageSize)
            .InclusiveBetween(1, 50);
    }
}
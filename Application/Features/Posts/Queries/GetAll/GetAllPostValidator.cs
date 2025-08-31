using FluentValidation;


namespace Application.Features.Posts.Queries.GetAll;

public class GetAllPostValidator : AbstractValidator<GetAllPostsQuery>
{
    public GetAllPostValidator()
    {
    }
}

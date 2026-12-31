using Coursary.Catalog.API.Features.Courses;
using Coursary.Catalog.API.Repositories;

namespace Coursary.Catalog.API.Features.Categories;

public class Category: BaseEntity
{
    public string Name { get; set; } = default!;

    public List<Course>? Courses { get; set; }
}
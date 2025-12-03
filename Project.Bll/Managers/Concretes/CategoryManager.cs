using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;

namespace Project.Bll.Managers.Concretes
{
    public class CategoryManager(ICategoryRepository repository, IMapper mapper) : BaseManager<CategoryDto, Category>(repository, mapper), ICategoryManager
    {
        private readonly ICategoryRepository _repository = repository;
    }
}

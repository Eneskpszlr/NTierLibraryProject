using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;

namespace Project.Bll.Managers.Concretes
{
    public class AuthorManager(IAuthorRepository repository, IMapper mapper) : BaseManager<AuthorDto, Author>(repository, mapper), IAuthorManager
    {
        private readonly IAuthorRepository _repository = repository;
    }
}

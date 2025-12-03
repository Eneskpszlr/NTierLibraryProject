using AutoMapper;
using Project.Bll.Dtos;
using Project.Bll.Managers.Abstracts;
using Project.Dal.Repositories.Abstracts;
using Project.Entities.Models;

namespace Project.Bll.Managers.Concretes
{
    public class BookTagManager(IBookTagRepository repository, IMapper mapper) : BaseManager<BookTagDto, BookTag>(repository, mapper), IBookTagManager
    {
        private readonly IBookTagRepository _repository = repository;
    }
}
